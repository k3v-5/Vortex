#!/usr/bin/env python3
"""Verify ES/EN dictionary parity and detect t('English', 'Spanish') anti-patterns."""

from __future__ import annotations

import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
I18N_DIR = ROOT / "frontend" / "src" / "i18n"
SRC_DIR = ROOT / "frontend" / "src"

T_CALL_HEAD_RE = re.compile(r"\bt\(\s*(?=['\"])")


def _read_js_string(txt: str, start: int, max_len: int = 2000) -> tuple[str, int] | None:
    n = len(txt)
    if start >= n or txt[start] not in ("'", '"'):
        return None
    quote = txt[start]
    i = start + 1
    limit = min(n, start + max_len)
    out: list[str] = []
    while i < limit:
        ch = txt[i]
        if ch == "\\":
            if i + 1 < limit:
                out.append(txt[i + 1])
                i += 2
                continue
            return None
        if ch == quote:
            return "".join(out), i + 1
        out.append(ch)
        i += 1
    return None


def iter_t_two_arg_calls(txt: str):
    """Linear-time, non-backtracking scanner for t('arg1', 'arg2') calls."""
    n = len(txt)
    for m in T_CALL_HEAD_RE.finditer(txt):
        arg1 = _read_js_string(txt, m.end())
        if arg1 is None:
            continue
        k, pos = arg1
        while pos < n and txt[pos].isspace():
            pos += 1
        if pos >= n or txt[pos] != ",":
            continue
        pos += 1
        while pos < n and txt[pos].isspace():
            pos += 1
        arg2 = _read_js_string(txt, pos)
        if arg2 is None:
            continue
        yield m.start(), k


def parse_ts_dictionary(filepath: Path) -> tuple[dict[str, str], list[str]]:
    """Parse a flat TypeScript Record<string, string> file and report duplicate keys."""
    txt = filepath.read_text(encoding="utf-8")
    entries: dict[str, str] = {}
    dups: list[str] = []
    n = len(txt)
    for line in txt.splitlines():
        s = line.lstrip()
        if not s or s[0] not in ("'", '"'):
            continue
        parsed_key = _read_js_string(s, 0)
        if parsed_key is None:
            continue
        key, pos = parsed_key
        sn = len(s)
        while pos < sn and s[pos].isspace():
            pos += 1
        if pos >= sn or s[pos] != ":":
            continue
        pos += 1
        while pos < sn and s[pos].isspace():
            pos += 1
        parsed_val = _read_js_string(s, pos)
        if parsed_val is None:
            continue
        val, _ = parsed_val
        if key in entries:
            dups.append(key)
        entries[key] = val
    return entries, dups


def extract_keys(filename: str) -> set[str]:
    entries, _ = parse_ts_dictionary(I18N_DIR / filename)
    return set(entries.keys())


def _part_sort_key(path: Path) -> tuple[int, str]:
    m = re.search(r"Part(\d+)\.ts$", path.name)
    return (int(m.group(1)) if m else 0, path.name)


def validate_phrase_dictionaries(errors: list[str]) -> tuple[dict[str, str], dict[str, str]]:
    es_parts = sorted(I18N_DIR.glob("esPhraseDictionaryPart*.ts"), key=_part_sort_key)
    en_parts = sorted(I18N_DIR.glob("enPhraseDictionaryPart*.ts"), key=_part_sort_key)

    if not es_parts or not en_parts:
        errors.append("Missing esPhraseDictionaryPart*.ts or enPhraseDictionaryPart*.ts files.")
        return {}, {}

    es_all: dict[str, str] = {}
    en_all: dict[str, str] = {}

    for p in es_parts:
        part_dict, dups = parse_ts_dictionary(p)
        if dups:
            errors.append(f"Duplicate keys in {p.name}: {sorted(set(dups))[:20]}")
        overlap = sorted(set(es_all.keys()) & set(part_dict.keys()))
        if overlap:
            errors.append(f"Cross-file duplicate ES phrase keys in {p.name}: {overlap[:20]}")
        es_all.update(part_dict)

    for p in en_parts:
        part_dict, dups = parse_ts_dictionary(p)
        if dups:
            errors.append(f"Duplicate keys in {p.name}: {sorted(set(dups))[:20]}")
        overlap = sorted(set(en_all.keys()) & set(part_dict.keys()))
        if overlap:
            errors.append(f"Cross-file duplicate EN phrase keys in {p.name}: {overlap[:20]}")
        en_all.update(part_dict)

    phrase_index = I18N_DIR / "phraseDictionaries.ts"
    if not phrase_index.exists():
        errors.append("Missing frontend/src/i18n/phraseDictionaries.ts")
    else:
        idx_txt = phrase_index.read_text(encoding="utf-8")
        for p in es_parts + en_parts:
            if p.stem not in idx_txt:
                errors.append(f"{p.name} is not imported/spread in phraseDictionaries.ts")

    es_values = set(es_all.values())
    en_keys = set(en_all.keys())
    only_es_vals = sorted(es_values - en_keys)
    # Allow intentional EN->ES synonym keys only when their Spanish target exists in ES_PHRASE_DICTIONARY
    # (already strictly verified by dangling_en_vals below).
    dangling_en_vals = sorted(set(en_all.values()) - set(es_all.keys()))

    if only_es_vals:
        errors.append(
            f"ES_PHRASE_DICTIONARY English values missing from EN_PHRASE_DICTIONARY ({len(only_es_vals)}): {only_es_vals[:15]}"
        )
    if dangling_en_vals:
        errors.append(
            f"EN_PHRASE_DICTIONARY Spanish values missing from ES_PHRASE_DICTIONARY keys ({len(dangling_en_vals)}): {dangling_en_vals[:15]}"
        )

    return es_all, en_all


def main() -> int:
    errors: list[str] = []

    for group in ["BaseDictionary", "ExtendedDictionary", "NavDictionary"]:
        for prefix in ["es", "en"]:
            fname = f"{prefix}{group}.ts"
            _, dups = parse_ts_dictionary(I18N_DIR / fname)
            if dups:
                errors.append(f"Duplicate keys in {fname}: {sorted(set(dups))}")
        es = extract_keys(f"es{group}.ts")
        en = extract_keys(f"en{group}.ts")
        only_es = sorted(es - en)
        only_en = sorted(en - es)
        if only_es or only_en:
            errors.append(f"{group} parity mismatch: only_es={only_es} only_en={only_en}")

    es_phrases, en_phrases = validate_phrase_dictionaries(errors)

    all_base_keys = (
        extract_keys("esBaseDictionary.ts")
        | extract_keys("esExtendedDictionary.ts")
    )
    en_base_keys = (
        extract_keys("enBaseDictionary.ts")
        | extract_keys("enExtendedDictionary.ts")
    )

    bad_calls: list[str] = []
    for p in sorted(SRC_DIR.rglob("*")):
        if p.suffix not in (".ts", ".tsx") or "test" in p.parts or "i18n" in p.parts:
            continue
        txt = p.read_text(encoding="utf-8", errors="ignore")
        if "t(" not in txt:
            continue
        for pos, k in iter_t_two_arg_calls(txt):
            if k not in en_base_keys or k not in all_base_keys:
                ln = txt[:pos].count("\n") + 1
                bad_calls.append(f"{p.relative_to(ROOT)}:{ln} missing key {k!r}")

    if bad_calls:
        errors.append(
            f"{len(bad_calls)} t(key, fallback) calls missing from ES/EN dictionaries:\n  "
            + "\n  ".join(bad_calls[:30])
        )

    if errors:
        print("[FAIL] i18n parity check failed:")
        for e in errors:
            print(" -", e)
        return 1

    print(
        f"[PASS] 100% ES/EN dictionary parity (Phrase ES={len(es_phrases)}, EN={len(en_phrases)}) "
        "and zero missing t(key, fallback) keys."
    )
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
