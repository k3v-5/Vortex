#!/usr/bin/env python3
"""
Vortex ERP - Escáner de Prevención de Fuga de Secretos (Zero Trust Gate)
Verifica que ningún archivo del proyecto activo contenga credenciales, tokens o secretos en texto plano.
"""

import sys
import sys as _s; _s.stdout.reconfigure(encoding='utf-8', errors='replace') if hasattr(_s.stdout, 'reconfigure') else None
import subprocess
import re
from pathlib import Path

SUSPICIOUS_PATTERNS = [
    # 1. Password no vacío en cadenas de conexión (excluye interpolaciones {var} y mock passwords de test)
    (
        re.compile(r'Password=(?!;)(?!\$)(?!\{)(?!\s*["\';])(?!test[;\'"\s])(?!placeholder[;\'"\s])([^;\'"\s]{2,})', re.IGNORECASE),
        "Contraseña en texto plano dentro de cadena de conexión ('Password=...')",
    ),
    # 2. SigningKey con valor literal hardcodeado en JSON/C# (excluyendo placeholders)
    (
        re.compile(r'["\']SigningKey["\']\s*:\s*["\'](?!__)(?!ENV)([A-Za-z0-9+/=_\-!]{10,})["\']', re.IGNORECASE),
        "Jwt:SigningKey con valor hardcodeado en archivo de configuración",
    ),
    # 3. DefaultPassword con valor literal en configuración
    (
        re.compile(r'["\']DefaultPassword["\']\s*:\s*["\'](?!__)(?!ENV)([^"\']{3,})["\']', re.IGNORECASE),
        "Seed:DefaultPassword con valor hardcodeado en archivo de configuración",
    ),
    # 4. POSTGRES_PASSWORD con literal en docker-compose
    (
        re.compile(r'POSTGRES_PASSWORD:\s*(?![$][{])([A-Za-z0-9_\-!]{3,})', re.IGNORECASE),
        "POSTGRES_PASSWORD literal sin parametrizar en docker-compose",
    ),
    # 5. Claves privadas PEM
    (
        re.compile(r'-----BEGIN (?:RSA |EC |OPENSSH )?PRIVATE KEY-----'),
        "Clave privada PEM detectada",
    ),
    # 6. AWS Access Keys
    (
        re.compile(r'\b(AKIA[0-9A-Z]{16})\b'),
        "AWS Access Key ID detectada",
    ),
]

EXCLUDE_DIRS = {
    "vortexlegacy",
    "rara",
    "node_modules",
    "bin",
    "obj",
    ".git",
    "testresults",
    ".secrets",
}

EXCLUDE_EXTENSIONS = {
    ".dll",
    ".exe",
    ".pdb",
    ".png",
    ".jpg",
    ".jpeg",
    ".gif",
    ".ico",
    ".svg",
    ".woff",
    ".woff2",
    ".ttf",
    ".eot",
    ".zip",
    ".tar",
    ".gz",
}

ALLOWLIST_FILES = {
    ".env.example",
    "scripts/verify_no_secrets.py",
}

SEARCH_ROOTS = [
    "src",
    "tests",
    "infra",
    "scripts",
    "docs",
    "frontend/src",
]

ROOT_FILES = [
    "docker-compose.yml",
    "Directory.Build.props",
    ".gitignore",
]


def collect_target_files(repo_root: Path) -> list[Path]:
    collected = set()

    # 1. Archivos en directorios clave
    for root_name in SEARCH_ROOTS:
        root_dir = repo_root / root_name
        if root_dir.is_dir():
            for p in root_dir.rglob("*"):
                if p.is_file() and not is_excluded(str(p.relative_to(repo_root))):
                    collected.add(p)

    # 2. Archivos raíz
    for fname in ROOT_FILES:
        rf = repo_root / fname
        if rf.is_file() and not is_excluded(fname):
            collected.add(rf)

    # 3. Cualquier archivo rastreado por git que no esté excluido
    try:
        res = subprocess.run(["git", "ls-files"], cwd=str(repo_root), capture_output=True, text=True, check=True)
        for line in res.stdout.splitlines():
            line = line.strip().strip('"')
            if not line:
                continue
            path = repo_root / line
            if path.is_file() and not is_excluded(str(path.relative_to(repo_root))):
                collected.add(path)
    except Exception:
        pass

    return sorted(collected)


def is_excluded(rel_path_str: str) -> bool:
    norm = rel_path_str.replace("\\", "/").lower()
    parts = norm.split("/")
    for part in parts:
        if part in EXCLUDE_DIRS:
            return True
    ext = Path(norm).suffix
    if ext in EXCLUDE_EXTENSIONS:
        return True
    if norm in ALLOWLIST_FILES:
        return True
    return False


def scan_file(file_path: Path, repo_root: Path) -> list[str]:
    rel_path = file_path.relative_to(repo_root)
    rel_str = str(rel_path).replace("\\", "/")

    findings = []
    try:
        content = file_path.read_text(encoding="utf-8", errors="ignore")
    except Exception:
        return []

    lines = content.splitlines()
    for idx, line in enumerate(lines, start=1):
        if "pragma: allowlist secret" in line or "verify_no_secrets" in line:
            continue

        for pattern, description in SUSPICIOUS_PATTERNS:
            match = pattern.search(line)
            if match:
                findings.append(f"{rel_str}:{idx} - {description} (match: '{match.group(0)[:40]}...')")

    return findings


def main() -> int:
    repo_root = Path(__file__).resolve().parent.parent
    print("==============================================================================")
    print(" 🛡️ Vortex ERP - Escáner de Prevención de Secretos (Zero Trust Gate)")
    print(f" Raíz: {repo_root}")
    print("==============================================================================")

    files = collect_target_files(repo_root)
    print(f"[*] Total de archivos auditados: {len(files)}")

    total_findings = []
    for file_path in files:
        file_findings = scan_file(file_path, repo_root)
        if file_findings:
            total_findings.extend(file_findings)

    if total_findings:
        print(f"\n❌ SE HAN DETECTADO {len(total_findings)} SECRETO(S) EN EL PROYECTO:")
        for finding in total_findings:
            print(f"   [!] {finding}")
        print("\nAcción requerida: Mueve estos valores a variables de entorno (.env) o OpenBao.")
        return 1

    print("✅ [CERO HALLAZGOS] Ningún secreto expuesto en los archivos del proyecto.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
