#!/usr/bin/env python3
"""
Vortex ERP - Endpoint Result<T> Unwrap Gate
Detects endpoints in src/Vortex.Api/Endpoints/** returning Results.Ok(result)
directly when the invoked service method returns Task<Result<T>>.
"""

import pathlib
import re
import sys

if hasattr(sys.stdout, "reconfigure"):
    sys.stdout.reconfigure(encoding="utf-8", errors="replace")

DECL_PAT = re.compile(r"Task<(.+)>\s+(\w+)\s*\(")
CALL_PAT = re.compile(r"var\s+(result|res|response)\s*=\s*await\s+([a-zA-Z_]\w*)\.(\w+)\s*\(")
OK_PAT = re.compile(r"return\s+Results\.Ok\(\s*(result|res|response)\s*\)\s*;")
GUARD_PAT = re.compile(r"\b(IsSuccess|IsFailure)\b|ToHttpResult|MapFailureOrOk")

ALLOWLIST: set[tuple[str, str]] = set()


def collect_method_signatures(app_dir: pathlib.Path) -> tuple[set[str], set[str]]:
    result_methods: set[str] = set()
    non_result_methods: set[str] = set()
    for path in app_dir.rglob("*.cs"):
        for line in path.read_text(encoding="utf-8", errors="ignore").splitlines():
            match = DECL_PAT.search(line)
            if not match:
                continue
            ret, name = match.group(1).strip(), match.group(2)
            if re.search(r"(?<![A-Za-z0-9_])Result<", ret):
                result_methods.add(name)
            else:
                non_result_methods.add(name)
    return result_methods, non_result_methods


def find_leaks(repo_root: pathlib.Path) -> list[tuple[str, int, str]]:
    result_methods, non_result_methods = collect_method_signatures(repo_root / "src" / "Vortex.Application")
    leaks: list[tuple[str, int, str]] = []
    endpoints_dir = repo_root / "src" / "Vortex.Api" / "Endpoints"

    for path in sorted(endpoints_dir.rglob("*.cs")):
        rel = str(path.relative_to(repo_root)).replace("\\", "/")
        lines = path.read_text(encoding="utf-8", errors="ignore").splitlines()
        for idx, line in enumerate(lines):
            ok_match = OK_PAT.search(line)
            if not ok_match:
                continue
            var_name = ok_match.group(1)
            window = "\n".join(lines[max(0, idx - 12) : idx + 1])
            if GUARD_PAT.search(window):
                continue
            calls = list(CALL_PAT.finditer(window))
            if not calls:
                continue
            last_call = calls[-1]
            if last_call.group(1) != var_name:
                continue
            method_name = last_call.group(3)
            if (rel, method_name) in ALLOWLIST:
                continue
            if method_name in result_methods and method_name not in non_result_methods:
                leaks.append((rel, idx + 1, method_name))

    return leaks


def main() -> int:
    repo_root = pathlib.Path(__file__).resolve().parent.parent
    leaks = find_leaks(repo_root)
    print("==============================================================================")
    print(" Vortex ERP - Verificador de Desempaquetado Result<T> en Endpoints")
    print("==============================================================================")
    if not leaks:
        print("[PASS] 0 endpoints devuelven Result<T> crudo mediante Results.Ok(result).")
        return 0

    by_file: dict[str, list[tuple[int, str]]] = {}
    for rel, line_no, method_name in leaks:
        by_file.setdefault(rel, []).append((line_no, method_name))

    print(f"[FAIL] {len(leaks)} endpoint(s) en {len(by_file)} archivo(s) devuelven Result<T> sin desempaquetar:")
    for rel, items in sorted(by_file.items()):
        summary = ", ".join(f"L{ln}:{m}" for ln, m in items)
        print(f"  - {rel} ({len(items)}): {summary}")
    return 1


if __name__ == "__main__":
    raise SystemExit(main())
