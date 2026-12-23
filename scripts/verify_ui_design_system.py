#!/usr/bin/env python3
"""
Vortex ERP - Verificador de Sistema de Diseño y Métricas Anti-Regresión de UI.
Escanea todo frontend/src/ (views/, components/, hooks/, navigation/, api/, App.tsx, main.tsx,
excluyendo test/, i18n/, vortex-tokens.ts y definiciones de tokens CSS --vtx-* en index.css).
Modo Ratchet: Garantiza que los conteos en views/ no aumenten respecto a ui_design_system_baseline.json
y reporta las fugas exactas globales en todo frontend/src/ para llevar la línea base a 0.
"""

from __future__ import annotations

import argparse
import json
import re
import sys
from collections import Counter
from pathlib import Path

if hasattr(sys.stdout, "reconfigure"):
    sys.stdout.reconfigure(encoding="utf-8", errors="replace")

REPO_ROOT = Path(__file__).resolve().parent.parent
FRONTEND_SRC = REPO_ROOT / "frontend" / "src"
VIEWS_DIR = FRONTEND_SRC / "views"
BASELINE_PATH = REPO_ROOT / "scripts" / "ui_design_system_baseline.json"

RAW_PATTERNS = {
    "button": re.compile(r"<button\b"),
    "input": re.compile(r"<input\b"),
    "select": re.compile(r"<select\b"),
    "textarea": re.compile(r"<textarea\b"),
    "table": re.compile(r"<table\b"),
}

STYLE_PATTERNS = {
    "hex": re.compile(r"['\"`]#[0-9a-fA-F]{3,8}\b"),
    "tw_arb_hex": re.compile(
        r"\b(?:bg|text|border|ring|from|to|via|fill|stroke|divide|outline)-\[#[0-9a-fA-F]{3,8}(?:/\d+)?\]"
    ),
    "rgb": re.compile(r"\brgba?\(\s*\d"),
    "hsl": re.compile(r"\bhsla?\(\s*\d"),
    "tw_color": re.compile(
        r"\b(?:bg|text|border|ring|from|to|via|fill|stroke|divide|outline)-(?:slate|gray|zinc|neutral|stone|red|orange|amber|yellow|lime|green|emerald|teal|cyan|sky|blue|indigo|violet|purple|fuchsia|pink|rose)-\d{2,3}\b"
    ),
    "tw_wb": re.compile(r"\b(?:bg|text|border)-(?:white|black)\b"),
    "text_zinc": re.compile(r"\btext-zinc-\d{2,3}\b"),
    "text_white": re.compile(r"\btext-white\b"),
    "bg_black": re.compile(r"\bbg-black\b"),
    "dark_variant": re.compile(r"\bdark:[a-z-]+"),
    "inline_style": re.compile(r"style=\{\{"),
    "radius_px": re.compile(r"rounded-\[\d+px\]"),
    "font_px": re.compile(r"text-\[\d+px\]"),
}

CORE_PATTERN = re.compile(r"<(Vortex[A-Z]\w+)\b")
ENGINE_PATTERN = re.compile(r"<(DynamicBrowserGrid|LookupPicker|DynamicCrudModal)\b")
FIXED_SLATE_WHITE_PATTERN = re.compile(r"\b(?:text-slate-\d{2,3}|bg-white|bg-slate-\d{2,3})\b")
TOKEN_DEF_LINE_RE = re.compile(r"--vtx-[a-zA-Z0-9-]+\s*:\s*#[0-9a-fA-F]{3,8}\s*;")


def _is_excluded(path: Path) -> bool:
    if not path.is_file() or path.suffix not in (".ts", ".tsx", ".css"):
        return True
    if "test" in path.parts or "i18n" in path.parts or "node_modules" in path.parts:
        return True
    if path.name == "vortex-tokens.ts":
        return True
    return False


def _is_vortex_core_primitive(path: Path) -> bool:
    try:
        rel = path.relative_to(FRONTEND_SRC).as_posix()
    except ValueError:
        return False
    return rel.startswith("components/vortex/")


def _read_scannable_text(path: Path) -> str:
    txt = path.read_text(encoding="utf-8", errors="ignore")
    if path.name == "index.css":
        # Exclude official --vtx-* CSS variable token definitions while retaining non-token rules.
        txt = TOKEN_DEF_LINE_RE.sub("", txt)
    return txt


def scan_scope(files: list[Path], *, allow_core_raw: bool = False):
    total_lines = 0
    raw_counts: Counter[str] = Counter()
    style_counts: Counter[str] = Counter()
    fixed_slate_white_leaks = 0
    files_with_raw = 0
    files_with_style_leak = 0
    clean_files = 0
    core_usage: Counter[str] = Counter()
    engine_files = 0
    leaking_files: list[str] = []

    for f in files:
        content = _read_scannable_text(f)
        lines = content.count("\n")
        total_lines += lines
        fixed_slate_white_leaks += len(FIXED_SLATE_WHITE_PATTERN.findall(content))

        is_tsx = f.suffix == ".tsx"
        if is_tsx and not (allow_core_raw and _is_vortex_core_primitive(f)):
            file_raw = {k: len(pat.findall(content)) for k, pat in RAW_PATTERNS.items()}
        else:
            file_raw = {k: 0 for k in RAW_PATTERNS}
        file_raw_total = sum(file_raw.values())
        raw_counts.update(file_raw)

        hex_count = len(STYLE_PATTERNS["hex"].findall(content)) + len(STYLE_PATTERNS["tw_arb_hex"].findall(content))
        rgb_count = len(STYLE_PATTERNS["rgb"].findall(content))
        hsl_count = len(STYLE_PATTERNS["hsl"].findall(content))
        tw_color_count = len(STYLE_PATTERNS["tw_color"].findall(content)) + len(STYLE_PATTERNS["tw_wb"].findall(content))

        file_style = {
            "hex": hex_count,
            "tw_arb_hex": len(STYLE_PATTERNS["tw_arb_hex"].findall(content)),
            "rgb": rgb_count,
            "hsl": hsl_count,
            "tw_color": tw_color_count,
            "text_zinc": len(STYLE_PATTERNS["text_zinc"].findall(content)),
            "text_white": len(STYLE_PATTERNS["text_white"].findall(content)),
            "bg_black": len(STYLE_PATTERNS["bg_black"].findall(content)),
            "dark_variant": len(STYLE_PATTERNS["dark_variant"].findall(content)),
            "inline_style": len(STYLE_PATTERNS["inline_style"].findall(content)),
            "radius_px": len(STYLE_PATTERNS["radius_px"].findall(content)),
            "font_px": len(STYLE_PATTERNS["font_px"].findall(content)),
        }
        style_counts.update(file_style)

        if is_tsx:
            cores = CORE_PATTERN.findall(content)
            core_usage.update(cores)
            if ENGINE_PATTERN.search(content):
                engine_files += 1

        if file_raw_total > 0:
            files_with_raw += 1
        has_color_leak = (hex_count + rgb_count + hsl_count + tw_color_count) > 0
        if has_color_leak:
            files_with_style_leak += 1

        if file_raw_total > 0 or has_color_leak:
            leaking_files.append(f.relative_to(FRONTEND_SRC).as_posix())
        elif is_tsx:
            clean_files += 1

    tsx_count = sum(1 for f in files if f.suffix == ".tsx")
    total_raw = sum(raw_counts.values())

    metrics = {
        "viewCount": tsx_count,
        "fileCount": len(files),
        "totalLines": total_lines,
        "rawControls": {
            "button": raw_counts["button"],
            "input": raw_counts["input"],
            "select": raw_counts["select"],
            "textarea": raw_counts["textarea"],
            "table": raw_counts["table"],
            "total": total_raw,
        },
        "styleLeaks": {
            "fixedSlateWhiteLeaks": fixed_slate_white_leaks,
            "hexColors": style_counts["hex"],
            "arbitraryHexColors": style_counts["tw_arb_hex"],
            "rgbColors": style_counts["rgb"],
            "hslColors": style_counts["hsl"],
            "twPaletteColors": style_counts["tw_color"],
            "textZincLeaks": style_counts["text_zinc"],
            "textWhiteLeaks": style_counts["text_white"],
            "bgBlackLeaks": style_counts["bg_black"],
            "darkVariants": style_counts["dark_variant"],
            "inlineStyles": style_counts["inline_style"],
            "arbitraryRadii": style_counts["radius_px"],
            "arbitraryFontPx": style_counts["font_px"],
        },
        "adoption": {
            "cleanViews": clean_files,
            "viewsWithRawControls": files_with_raw,
            "viewsWithColorLeaks": files_with_style_leak,
            "viewsUsingModularEngines": engine_files,
            "coreComponentInstances": sum(core_usage.values()),
        },
    }
    return metrics, core_usage, leaking_files


def scan_all_frontend():
    all_files = sorted([f for f in FRONTEND_SRC.rglob("*") if not _is_excluded(f)])
    view_files = [f for f in all_files if "views" in f.parts]
    non_view_files = [f for f in all_files if "views" not in f.parts]

    view_metrics, view_core_usage, _ = scan_scope(view_files, allow_core_raw=False)
    non_view_metrics, _, non_view_leaks = scan_scope(non_view_files, allow_core_raw=True)
    global_metrics, global_core_usage, global_leaks = scan_scope(all_files, allow_core_raw=True)

    return view_metrics, non_view_metrics, global_metrics, view_core_usage, global_core_usage, non_view_leaks, global_leaks


def load_or_create_baseline(current_metrics):
    if not BASELINE_PATH.exists():
        with open(BASELINE_PATH, "w", encoding="utf-8") as f:
            json.dump(current_metrics, f, indent=2)
        print(f"[*] Creada nueva línea base de diseño UI en {BASELINE_PATH}")
        return current_metrics, True

    with open(BASELINE_PATH, "r", encoding="utf-8") as f:
        return json.load(f), False


def compare_and_ratchet(current, baseline):
    regressions = []
    ratchet_decreased = False

    fixed_leaks = current["styleLeaks"].get("fixedSlateWhiteLeaks", 0)
    if fixed_leaks > 0:
        regressions.append(
            f"Fugas fijas text-slate-*/bg-white/bg-slate-* detectadas en views/**/*: {fixed_leaks} (tolerancia: 0)"
        )

    for k in ["total", "button", "input", "select", "textarea", "table"]:
        curr_val = current["rawControls"][k]
        base_val = baseline["rawControls"].get(k, curr_val)
        if curr_val > base_val:
            regressions.append(
                f"Regresión en controles crudos '{k}': subió de {base_val} a {curr_val} (+{curr_val - base_val})"
            )
        elif curr_val < base_val:
            ratchet_decreased = True

    for k in ["hexColors", "rgbColors", "hslColors", "twPaletteColors", "darkVariants"]:
        curr_val = current["styleLeaks"].get(k, 0)
        base_val = baseline["styleLeaks"].get(k, curr_val)
        if curr_val > base_val:
            regressions.append(
                f"Regresión en estilos fuera de tokens '{k}': subió de {base_val} a {curr_val} (+{curr_val - base_val})"
            )
        elif curr_val < base_val:
            ratchet_decreased = True

    return regressions, ratchet_decreased


def _print_scope_summary(label: str, m: dict) -> None:
    raw = m["rawControls"]
    st = m["styleLeaks"]
    ad = m["adoption"]
    print(f" [{label}] {m['fileCount']} archivos ({m['viewCount']} .tsx, {m['totalLines']:,} líneas)")
    print(
        f"   • Controles Crudos   : {raw['total']:,} "
        f"(<input>: {raw['input']:,}, <button>: {raw['button']:,}, <select>: {raw['select']:,}, "
        f"<table>: {raw['table']:,}, <textarea>: {raw['textarea']:,})"
    )
    print(
        f"   • Fugas de Color     : TW={st['twPaletteColors']:,} "
        f"(slate/white={st['fixedSlateWhiteLeaks']:,}, text-zinc={st['textZincLeaks']:,}, "
        f"text-white={st['textWhiteLeaks']:,}, bg-black={st['bgBlackLeaks']:,}, dark:={st['darkVariants']:,}) | "
        f"hex={st['hexColors']:,} (bg-[#..]={st['arbitraryHexColors']:,}), rgb={st['rgbColors']:,}, hsl={st['hslColors']:,}"
    )
    print(
        f"   • Estilos Inline/PX  : style={{}}={st['inlineStyles']:,}, "
        f"font-px={st['arbitraryFontPx']:,}, radius-px={st['arbitraryRadii']:,} | "
        f"Núcleo={ad['coreComponentInstances']:,}"
    )


def main():
    parser = argparse.ArgumentParser(description="Verificador de Sistema de Diseño UI Vortex")
    parser.add_argument(
        "--update-baseline",
        action="store_true",
        help="Actualiza scripts/ui_design_system_baseline.json cuando disminuyen las métricas en views/.",
    )
    args = parser.parse_args()

    print("=" * 84)
    print(" 🎨 VORTEX ERP - VERIFICADOR DE SISTEMA DE DISEÑO Y ADOPCIÓN DE COMPONENTES")
    print("=" * 84)

    view_m, non_view_m, global_m, _, _, non_view_leaks, _ = scan_all_frontend()
    _print_scope_summary("GLOBAL frontend/src", global_m)
    print("-" * 84)
    _print_scope_summary("VIEWS (baseline ratchet)", view_m)
    print("-" * 84)
    _print_scope_summary("CORE / COMPONENTS / HOOKS / NAV / APP / CSS", non_view_m)
    if non_view_leaks:
        print(f"   • Archivos no-vista con fugas ({len(non_view_leaks)}): {', '.join(non_view_leaks[:12])}")
    print("-" * 84)

    baseline, created = load_or_create_baseline(view_m)
    if created:
        print("[OK] Línea base inicial establecida. Modo ratchet activo.")
        return 0

    regressions, ratchet_decreased = compare_and_ratchet(view_m, baseline)

    if regressions:
        print("\n❌ REGRESIONES DE DISEÑO UI DETECTADAS (Anti-Patrón de Controles Crudos):")
        for reg in regressions:
            print(f"   [FAIL] {reg}")
        print("\nPara corregir: Utiliza componentes del núcleo (frontend/src/components/vortex/)")
        print("en lugar de tags HTML crudos (<input>, <button>, <select>, <table>) y clases de color Tailwind.\n")
        return 1

    if ratchet_decreased:
        if args.update_baseline:
            baseline_payload = {
                "viewCount": view_m["viewCount"],
                "totalLines": view_m["totalLines"],
                "rawControls": view_m["rawControls"],
                "styleLeaks": {
                    k: view_m["styleLeaks"][k]
                    for k in [
                        "fixedSlateWhiteLeaks",
                        "hexColors",
                        "rgbColors",
                        "twPaletteColors",
                        "darkVariants",
                        "inlineStyles",
                        "arbitraryRadii",
                        "arbitraryFontPx",
                    ]
                },
                "adoption": view_m["adoption"],
            }
            with open(BASELINE_PATH, "w", encoding="utf-8") as f:
                json.dump(baseline_payload, f, indent=2)
            print("[RATCHET] Línea base actualizada con mejoras en views/.")
        else:
            print(
                "[PASS] Mejora detectada en views/ respecto a ui_design_system_baseline.json "
                "(ejecute con --update-baseline para fijar el nuevo mínimo)."
            )
    else:
        print("[PASS] Cero regresiones respecto a la línea base de diseño. Ratchet preservado.")

    print("=" * 84)
    return 0


if __name__ == "__main__":
    sys.exit(main())
