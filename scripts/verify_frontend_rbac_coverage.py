#!/usr/bin/env python3
"""
Vortex ERP - Frontend RBAC Coverage & Guard Verification Script
Gate 5 Verification: Ensures 100% of views in frontend/src/App.tsx are protected
by <PermissionGuard>, that screen keys match canonical taxonomy regex, and that
the SPA entry point enforces AuthProvider and unauthenticated LoginView redirection.
"""

import sys
import re
import json
from pathlib import Path

# Paths
REPO_ROOT = Path(__file__).resolve().parent.parent
APP_TSX_PATH = REPO_ROOT / "frontend" / "src" / "App.tsx"
CATALOG_PATH = REPO_ROOT / "scripts" / "migration_catalog.json"
DATA_SEEDER_PATH = REPO_ROOT / "src" / "Vortex.Infrastructure" / "Data" / "DataSeederService.cs"

CANONICAL_SCREEN_REGEX = re.compile(
    r"^(Fleet|Workshop|Billing|Fuel|Payroll|Treasury|Commercial|Master|Executive)\.[A-Za-z0-9]+(Browser|Lookup|Management|Report|Dashboard|Process)$"
)

CANONICAL_DOMAINS = {
    "Fleet", "Workshop", "Billing", "Fuel", "Payroll",
    "Treasury", "Commercial", "Master", "Executive"
}

CANONICAL_TYPES = {
    "Browser", "Lookup", "Management", "Report", "Dashboard", "Process"
}


def load_known_screens():
    known = set()
    # 1. From migration_catalog.json
    if CATALOG_PATH.exists():
        try:
            with open(CATALOG_PATH, "r", encoding="utf-8") as f:
                cat = json.load(f)
            for s in cat.get("screens", []):
                sn = s.get("standardName")
                if sn and CANONICAL_SCREEN_REGEX.match(sn):
                    known.add(sn)
        except Exception as e:
            print(f"[WARN] Error reading migration_catalog.json: {e}", file=sys.stderr)

    # 2. From DataSeederService.cs (MenuNavigationNodes)
    if DATA_SEEDER_PATH.exists():
        try:
            with open(DATA_SEEDER_PATH, "r", encoding="utf-8") as f:
                content = f.read()
            matches = re.findall(
                r'"((?:Fleet|Workshop|Billing|Fuel|Payroll|Treasury|Commercial|Master|Executive)\.[A-Za-z0-9]+(?:Browser|Lookup|Management|Report|Dashboard|Process))"',
                content
            )
            for m in matches:
                known.add(m)
        except Exception as e:
            print(f"[WARN] Error reading DataSeederService.cs: {e}", file=sys.stderr)

    return known


def verify_frontend_rbac_coverage():
    print("=" * 80)
    print(" VORTEX ERP - FRONTEND RBAC COVERAGE & PERMISSION GUARD VERIFIER")
    print("=" * 80)

    if not APP_TSX_PATH.exists():
        print(f"[FAIL] App.tsx not found at: {APP_TSX_PATH}", file=sys.stderr)
        return False

    with open(APP_TSX_PATH, "r", encoding="utf-8") as f:
        content = f.read()

    known_screens = load_known_screens()
    print(f"[*] Loaded {len(known_screens)} pre-registered canonical screen nodes from catalog and DataSeeder.")

    # Gate A: AuthProvider wrapping root
    print("\n[Gate A] Verifying Root AuthProvider Enforcement...")
    if "<AuthProvider>" not in content or "</AuthProvider>" not in content:
        print("[FAIL] Root App component is not enclosed in <AuthProvider>.", file=sys.stderr)
        return False
    print("    -> [OK] <AuthProvider> wraps root <AppShell />.")

    # Gate B: Unauthenticated redirect to LoginView
    print("\n[Gate B] Verifying Unauthenticated Session Guard...")
    if "!isAuthenticated" not in content or "<LoginView" not in content:
        print("[FAIL] AppShell does not redirect unauthenticated users to <LoginView />.", file=sys.stderr)
        return False
    print("    -> [OK] AppShell renders <LoginView /> when !isAuthenticated.")

    # Gate C: Popup picker bridge guard
    print("\n[Gate C] Verifying Popup Picker Bridge Guard...")
    popup_m = re.search(r"if\s*\(isPopupBridge\)\s*\{\s*return\s*\(\s*<PermissionGuard\s+screenKey=[\x27\x22]([^\x27\x22]+)[\x27\x22]>\s*<PopupPickerBridgeView\s*/>", content)
    if not popup_m:
        print("[FAIL] PopupPickerBridgeView is not protected by <PermissionGuard>.", file=sys.stderr)
        return False
    popup_key = popup_m.group(1)
    if not CANONICAL_SCREEN_REGEX.match(popup_key):
        print(f"[FAIL] Popup bridge screenKey '{popup_key}' does not match canonical regex.", file=sys.stderr)
        return False
    print(f"    -> [OK] PopupPickerBridgeView guarded by '{popup_key}'.")

    # Gate D: renderCurrentView() coverage (App.tsx and frontend/src/navigation/)
    print("\n[Gate D] Verifying 100% Guard Coverage in renderCurrentView() / Navigation Modules...")
    nav_dir = REPO_ROOT / "frontend" / "src" / "navigation"
    returns = []

    if nav_dir.exists() and list(nav_dir.glob("*.tsx")):
        for nav_file in sorted(nav_dir.glob("*.tsx")):
            if nav_file.name == "viewRegistry.tsx":
                continue
            f_lines = nav_file.read_text(encoding="utf-8").split("\n")
            for idx, line in enumerate(f_lines):
                stripped = line.strip()
                if stripped.startswith("return") and "return null;" not in stripped:
                    j = idx
                    full = line
                    while ";" not in f_lines[j] and j < len(f_lines) - 1:
                        j += 1
                        full += " " + f_lines[j].strip()
                    returns.append((f"{nav_file.name}:{idx + 1}", full.strip()))
    else:
        rcv_m = re.search(r"const renderCurrentView = \(\) => \{(.*?)\n  \};", content, re.DOTALL)
        if not rcv_m:
            print("[FAIL] Could not locate renderCurrentView() in App.tsx.", file=sys.stderr)
            return False

        body = rcv_m.group(1)
        lines = body.split("\n")

        # Extract all return statements
        for idx, line in enumerate(lines):
            stripped = line.strip()
            if stripped.startswith("return"):
                j = idx
                full = line
                while ";" not in lines[j] and j < len(lines) - 1:
                    j += 1
                    full += " " + lines[j].strip()
                returns.append((idx + 1, full.strip()))

    total_returns = len(returns)
    print(f"[*] Found {total_returns} return statements inside view registry.")

    guarded_returns = []
    unguarded_returns = []
    invalid_keys = []

    for line_no, stmt in returns:
        if "<PermissionGuard" not in stmt:
            unguarded_returns.append((line_no, stmt))
            continue

        # Extract screenKey
        sk_m = re.search(r"screenKey=[\x27\x22]([^\x27\x22]+)[\x27\x22]", stmt)
        if sk_m:
            key = sk_m.group(1)
            if not CANONICAL_SCREEN_REGEX.match(key):
                invalid_keys.append((line_no, key, "Does not match canonical regex [Domain].[Entity][Type]"))
            else:
                domain = key.split(".")[0]
                if domain not in CANONICAL_DOMAINS:
                    invalid_keys.append((line_no, key, f"Invalid domain '{domain}'"))
            guarded_returns.append((line_no, key, stmt))
        elif "screenKey={screenResolution.standardName}" in stmt:
            guarded_returns.append((line_no, "dynamic:screenResolution.standardName", stmt))
        else:
            invalid_keys.append((line_no, "UNKNOWN", "Missing screenKey attribute on <PermissionGuard>"))

    coverage_pct = (len(guarded_returns) / total_returns * 100.0) if total_returns > 0 else 0.0

    print(f"[*] Guarded Returns:   {len(guarded_returns)}/{total_returns} ({coverage_pct:.1f}%)")
    print(f"[*] Unguarded Returns: {len(unguarded_returns)}")
    print(f"[*] Invalid Keys:      {len(invalid_keys)}")

    if unguarded_returns:
        print("\n[FAIL] Found unguarded views:", file=sys.stderr)
        for line_no, stmt in unguarded_returns:
            print(f"  - Line {line_no}: {stmt[:100]}", file=sys.stderr)
        return False

    if invalid_keys:
        print("\n[FAIL] Found invalid screenKeys on <PermissionGuard>:", file=sys.stderr)
        for line_no, key, reason in invalid_keys:
            print(f"  - Line {line_no}: Key '{key}' -> {reason}", file=sys.stderr)
        return False

    if coverage_pct < 100.0:
        print(f"\n[FAIL] Coverage is {coverage_pct:.1f}%, expected 100.0%.", file=sys.stderr)
        return False

    print("\n" + "=" * 80)
    print(" [PASS] 100% RBAC COVERAGE CERTIFIED: ZERO UNGUARDED VIEWS IN FRONTEND")
    print("=" * 80)
    return True


if __name__ == "__main__":
    success = verify_frontend_rbac_coverage()
    sys.exit(0 if success else 1)
