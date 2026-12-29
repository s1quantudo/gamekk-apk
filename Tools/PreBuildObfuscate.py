#!/usr/bin/env python3
"""
GameKK Build-Time Pre-Build Obfuscator (Dot 10 - DevSecOps Clean)
==================================================================
Runs ONLY on the ephemeral CI checkout right before Unity builds Android APK / Windows PC.
NEVER modifies tracked source files in the developer workspace.

Protections applied:
1. Dynamic XOR string encryption for sensitive literals (URLs, IPs, internal protocol/admin/
   security markers) using a fresh per-build random XOR salt & generated GkkStrDec.cs helper.
2. Safe identifier renaming of GameKK-custom internal methods/constants (Paint.PaintOrganic*,
   Paint.PaintObsidian*, Paint.PaintTabCardDecor, PhucLoi, HoatDong, AdminPanel, DauGia,
   TinNhan, OfflineAutoScr, GameKKSecurity) with a strict safelist protecting all Unity
   callbacks, serialized fields, interfaces, MultiTabManager, and MainFuctions.
3. Automated post-obfuscation syntax balance & safelist verification gate.
"""

import os
import re
import secrets
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SCRIPTS_DIR = ROOT / "Assets" / "Scripts" / "Assembly-CSharp"

# Absolute safelist: NEVER rename any of these identifiers
SAFELIST = {
    # Unity MonoBehaviour / ScriptableObject callbacks
    "Awake", "Start", "Update", "FixedUpdate", "LateUpdate", "OnGUI", "OnEnable", "OnDisable",
    "OnDestroy", "OnApplicationQuit", "OnApplicationPause", "OnApplicationFocus",
    "OnBecameVisible", "OnBecameInvisible", "OnValidate", "Reset", "OnDrawGizmos",
    "OnRenderObject", "OnPostRender", "OnPreRender", "OnWillRenderObject",
    "OnCollisionEnter", "OnCollisionExit", "OnCollisionStay", "OnTriggerEnter", "OnTriggerExit",
    # Interfaces & core game engine methods
    "perform", "onChatFromMe", "onCancelChat", "onMessage", "onConnectionFail",
    "onDisconnected", "onConnectOK", "sendMessage", "isConnected", "setHandler", "connect",
    "close", "onKbAction", "paint", "update", "updateKey", "switchToMe", "keyPress",
    "gI", "mgI", "init", "load", "save", "reset", "clear", "show", "hide", "open",
    "ToString", "Equals", "GetHashCode", "GetType", "Dispose", "CompareTo", "Clone",
    "MoveNext", "Current", "GetEnumerator", "Add", "Remove", "Contains", "Count", "Length",
    # Project-specific protected classes & bridges
    "MainFuctions", "MultiTabManager", "TouchKeyLayout", "NsoFPS",
    "NsoServerConfig", "Main", "GameCanvas", "GameScr", "GameMidlet", "Session_ME",
    "Controller", "Service", "LoginScr", "SelectServerScr", "SelectCharScr", "CreateCharScr",
    "RegisterScr", "MapScr", "SplashScr", "Paint", "mScreen", "mGraphics", "mFont",
    "mResources", "Command", "Char", "Item", "Mob", "Npc", "TileMap", "InfoDlg", "MsgDlg",
    "InputDlg", "Input2Dlg", "ChatPopup", "ChatTextField", "TField", "Scroll", "MyVector",
    "Message", "myReader", "myWriter", "RMS", "Sound", "ScaleGUI", "GkkStrDec",
    "GkkAssetPackManager", "MapBackgroundDirect", "FlySwordVisuals", "CustomVfxRenderer", "SpineVfxRenderer", "CharSpineRenderer", "VfxSpineDto", "GkkQuadBatcher", "J2meKeypadOverlay", "J2meKeypadTheme", "GameContext", "__TabState", "_InitTabState", "_S",
    "Enter", "BindThread", "CreateThread", "StartThread", "QueueWorkItem",
    "W1", "W2", "W3", "W4", "W5",
    # UnityEngine / System common names
    "Application", "Screen", "Input", "Time", "Debug", "Mathf", "Color", "Rect", "Vector2",
    "Vector3", "Texture2D", "GUI", "GUIStyle", "Event", "KeyCode", "PlayerPrefs", "Resources",
    "AndroidJavaClass", "AndroidJavaObject", "RuntimePlatform", "ScreenOrientation",
    "String", "Object", "Exception", "Thread", "Encoding", "Buffer", "SHA256", "HMACSHA256",
    "StringComparison", "StringBuilder", "Ordinal", "OrdinalIgnoreCase", "UTF8",
    "identifier", "platform", "width", "height",
}

# Targeted GameKK custom files whose unique internal methods can be safely renamed
TARGET_DECLARATION_FILES = {
    "Paint.cs",
    "GameKKSecurity.cs",
    "PhucLoi.cs",
    "HoatDong.cs",
    "AdminPanel.cs",
    "DauGia.cs",
    "TinNhan.cs",
    "TinNhanMail.cs",
    "OfflineAutoScr.cs",
}

# Only rename Paint.cs methods matching these GameKK-custom prefixes
PAINT_CUSTOM_PREFIXES = (
    "PaintOrganic",
    "PaintObsidian",
    "PaintTabCardDecor",
    "PaintCardBronzeInlays",
    "paintSeigaiha",
    "paintDiamond",
    "paintFrameInnerCorners",
    "paintCloseButtonX",
)

# Sensitive runtime string patterns to dynamically XOR-encrypt at build time
SENSITIVE_STR_PATTERNS = [
    re.compile(r"https?://", re.IGNORECASE),
    re.compile(r"\b\d{1,3}(?:\.\d{1,3}){3}\b"),
    re.compile(r"GameKK_UnifiedAPK", re.IGNORECASE),
    re.compile(r"Phiên bản giả mạo|Phiên bản client", re.IGNORECASE),
    re.compile(r"com\.gamekk", re.IGNORECASE),
    re.compile(r"NJlink"),
    re.compile(r"wap\.teamobi", re.IGNORECASE),
    re.compile(r"apkAdmin|AdminPanel", re.IGNORECASE),
]

CS_KEYWORDS = {
    "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked",
    "class", "const", "continue", "decimal", "default", "delegate", "do", "double", "else",
    "enum", "event", "explicit", "extern", "false", "finally", "fixed", "float", "for",
    "foreach", "goto", "if", "implicit", "in", "int", "interface", "internal", "is", "lock",
    "long", "namespace", "new", "null", "object", "operator", "out", "override", "params",
    "private", "protected", "public", "readonly", "ref", "return", "sbyte", "sealed", "short",
    "sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw", "true",
    "try", "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort", "using", "virtual",
    "void", "volatile", "while", "var", "async", "await", "yield", "partial", "where", "get",
    "set", "global", "nameof",
}


def lex_csharp(src: str):
    """
    Exact C# lexer returning list of (kind, text, start, end).
    Kinds: WS, COMMENT, PP, STRING, VERBATIM_STRING, INTERP_STRING, CHAR, IDENT, NUMBER, PUNCT
    """
    tokens = []
    n = len(src)
    i = 0
    line_start = True

    while i < n:
        ch = src[i]

        # Whitespace
        if ch in " \t\r\n":
            j = i + 1
            while j < n and src[j] in " \t\r\n":
                j += 1
            tok = src[i:j]
            tokens.append(("WS", tok, i, j))
            if "\n" in tok:
                line_start = True
            i = j
            continue

        # Preprocessor directive (#if, #else, #endif, #region, etc.)
        if ch == "#" and line_start:
            j = src.find("\n", i)
            if j == -1:
                j = n
            tokens.append(("PP", src[i:j], i, j))
            i = j
            continue

        line_start = False

        # Comments
        if ch == "/" and i + 1 < n:
            nxt = src[i + 1]
            if nxt == "/":
                j = src.find("\n", i)
                if j == -1:
                    j = n
                tokens.append(("COMMENT", src[i:j], i, j))
                i = j
                continue
            if nxt == "*":
                j = src.find("*/", i + 2)
                j = n if j == -1 else j + 2
                tokens.append(("COMMENT", src[i:j], i, j))
                i = j
                continue

        # Interpolated / Verbatim strings (do not touch contents)
        if (ch == "$" and i + 1 < n and src[i + 1] == '"') or (
            ch in ("$", "@") and i + 2 < n and src[i : i + 3] in ('$@"', '@$"')
        ):
            if src[i : i + 3] in ('$@"', '@$"'):
                j = i + 3
                while j < n:
                    if src[j] == '"':
                        if j + 1 < n and src[j + 1] == '"':
                            j += 2
                            continue
                        j += 1
                        break
                    j += 1
                tokens.append(("INTERP_STRING", src[i:j], i, j))
                i = j
                continue
            else:
                j = i + 2
                while j < n:
                    if src[j] == "\\":
                        j += 2
                        continue
                    if src[j] == '"':
                        j += 1
                        break
                    j += 1
                tokens.append(("INTERP_STRING", src[i:j], i, j))
                i = j
                continue

        if ch == "@" and i + 1 < n and src[i + 1] == '"':
            j = i + 2
            while j < n:
                if src[j] == '"':
                    if j + 1 < n and src[j + 1] == '"':
                        j += 2
                        continue
                    j += 1
                    break
                j += 1
            tokens.append(("VERBATIM_STRING", src[i:j], i, j))
            i = j
            continue

        # Regular string literal
        if ch == '"':
            j = i + 1
            while j < n:
                if src[j] == "\\":
                    j += 2
                    continue
                if src[j] == '"':
                    j += 1
                    break
                j += 1
            tokens.append(("STRING", src[i:j], i, j))
            i = j
            continue

        # Char literal
        if ch == "'":
            j = i + 1
            while j < n:
                if src[j] == "\\":
                    j += 2
                    continue
                if src[j] == "'":
                    j += 1
                    break
                j += 1
            tokens.append(("CHAR", src[i:j], i, j))
            i = j
            continue

        # Identifier (optional @ prefix for escaped identifier)
        if ch.isalpha() or ch == "_":
            j = i + 1
            while j < n and (src[j].isalnum() or src[j] == "_"):
                j += 1
            tokens.append(("IDENT", src[i:j], i, j))
            i = j
            continue

        # Number
        if ch.isdigit():
            j = i + 1
            while j < n and (src[j].isalnum() or src[j] in "._"):
                j += 1
            tokens.append(("NUMBER", src[i:j], i, j))
            i = j
            continue

        # Punctuation / Operator
        tokens.append(("PUNCT", ch, i, i + 1))
        i += 1

    return tokens


def unescape_cs_string(raw_lit: str):
    """Unescape a regular C# string literal ("..."). Returns None if unsupported escape."""
    if len(raw_lit) < 2 or raw_lit[0] != '"' or raw_lit[-1] != '"':
        return None
    inner = raw_lit[1:-1]
    out = []
    i = 0
    n = len(inner)
    while i < n:
        ch = inner[i]
        if ch != "\\":
            out.append(ch)
            i += 1
            continue
        if i + 1 >= n:
            return None
        esc = inner[i + 1]
        simple = {
            "n": "\n", "r": "\r", "t": "\t", "\\": "\\",
            '"': '"', "'": "'", "0": "\0", "a": "\a", "b": "\b", "f": "\f", "v": "\v",
        }
        if esc in simple:
            out.append(simple[esc])
            i += 2
        elif esc == "u" and i + 6 <= n:
            try:
                out.append(chr(int(inner[i + 2 : i + 6], 16)))
                i += 6
            except ValueError:
                return None
        else:
            return None
    return "".join(out)


def should_encrypt_string(val: str) -> bool:
    if not val or len(val) < 4:
        return False
    for pat in SENSITIVE_STR_PATTERNS:
        if pat.search(val):
            return True
    return False


def logical_type_filename(path: Path) -> str:
    """Map partial class filenames (e.g. Paint.OrganicDecor.cs) back to their anchor filename (Paint.cs)."""
    stem = path.stem.split(".", 1)[0]
    return f"{stem}.cs"


def collect_all_cs_files():
    files = []
    for p in sorted(SCRIPTS_DIR.rglob("*.cs")):
        if p.name == "GkkStrDec.cs":
            continue
        files.append(p)
    return files


def discover_safe_rename_candidates(all_files):
    """
    Find GameKK-internal methods in TARGET_DECLARATION_FILES that are 100% safe to rename
    across root + W1..W5 without touching Unity callbacks, interfaces, overrides, or collisions.
    """
    # Step 1: scan all string literals & all existing identifiers across the entire project
    all_idents = set()
    all_string_contents = set()
    # Track identifiers that ever appear NOT followed by '(' (fields, locals, types, delegates)
    non_call_idents = set()
    # Map method_name -> set of distinct filenames declaring it as a method
    decl_files_by_name = {}
    # Candidate declarations from root TARGET_DECLARATION_FILES
    candidates = set()

    method_decl_re = re.compile(
        r"^\s*(?:(?:public|private|protected|internal|static|sealed|new|unsafe|async|extern|override|virtual|abstract)\s+)+"
        r"(?:[\w<>\[\],\.\?]+\s+)"
        r"([A-Za-z_][A-Za-z0-9_]*)\s*\(",
        re.MULTILINE,
    )

    for path in all_files:
        text = path.read_text(encoding="utf-8-sig", errors="replace")
        tokens = lex_csharp(text)
        sig = [(k, t) for (k, t, _, _) in tokens if k not in ("WS", "COMMENT", "PP")]
        for si, (kind, tok) in enumerate(sig):
            if kind == "IDENT":
                all_idents.add(tok)
                nxt = sig[si + 1][1] if si + 1 < len(sig) else ""
                if nxt != "(":
                    non_call_idents.add(tok)
            elif kind == "STRING":
                val = unescape_cs_string(tok)
                if val:
                    all_string_contents.add(val)

        # Track method declarations per logical type filename (handles partial classes cleanly)
        type_file = logical_type_filename(path)
        for m in method_decl_re.finditer(text):
            line = m.group(0)
            name = m.group(1)
            if name in CS_KEYWORDS:
                continue
            decl_files_by_name.setdefault(name, set()).add(type_file)

            # Check if this is a target declaration file (or one of its partial files in any subfolder)
            if type_file in TARGET_DECLARATION_FILES:
                # Never rename override/virtual/abstract/extern methods
                if re.search(r"\b(override|virtual|abstract|extern)\b", line):
                    continue
                if type_file == "Paint.cs":
                    if any(name.startswith(pref) for pref in PAINT_CUSTOM_PREFIXES):
                        candidates.add(name)
                elif type_file == "GameKKSecurity.cs":
                    # All methods in GameKKSecurity are internal to GameKK
                    if len(name) >= 5:
                        candidates.add(name)
                else:
                    # Other GameKK custom screens: only methods >= 8 chars to avoid short generic helpers
                    if len(name) >= 8:
                        candidates.add(name)

    # Filter candidates rigorously
    safe_map = {}
    counter = 0
    for name in sorted(candidates):
        if name in SAFELIST or name in CS_KEYWORDS:
            continue
        # Must NOT appear in any string literal (prevents reflection / Invoke / Coroutine breakage)
        if name in all_string_contents:
            continue
        # Must NEVER appear as a field/local/type/delegate (every occurrence is a method decl or call)
        if name in non_call_idents:
            continue
        # Must only be declared in ONE distinct filename (root + W1..W5 share the same filename)
        decl_files = decl_files_by_name.get(name, set())
        if len(decl_files) != 1:
            continue
        # Generate guaranteed-unique short identifier
        while True:
            new_name = f"_k{counter:x}"
            counter += 1
            if new_name not in all_idents and new_name not in safe_map.values():
                break
        safe_map[name] = new_name

    return safe_map


def is_safe_runtime_string_position(sig_tokens, idx):
    """
    Check whether token sig_tokens[idx] (a STRING) is safe to replace with a runtime
    method call global::GkkStrDec.D(...).
    Rejects: const declarations, case labels, attributes [...], default parameter values,
    preprocessor/using lines, and binary concatenation inside const/attribute contexts.
    """
    # Look back up to 20 significant tokens within the current statement/expression
    paren_depth = 0
    bracket_depth = 0
    saw_assign = False
    for k in range(idx - 1, max(-1, idx - 24), -1):
        kind, tok = sig_tokens[k]
        if tok == ")":
            paren_depth += 1
        elif tok == "(":
            if paren_depth == 0:
                # Inside parameter list or attribute argument list!
                # Check if preceding token is ']' or attribute or method decl
                if saw_assign:
                    # Could be a default parameter: void Foo(string x = "abc")
                    return False
                # Check if inside [Attr("...")]
                for m in range(k - 1, max(-1, k - 8), -1):
                    mk, mt = sig_tokens[m]
                    if mt == "[":
                        return False
                    if mt in (";", "{", "}", "="):
                        break
            else:
                paren_depth -= 1
        elif tok == "]":
            bracket_depth += 1
        elif tok == "[":
            if bracket_depth == 0:
                return False
            bracket_depth -= 1
        elif tok == "=" and paren_depth == 0 and bracket_depth == 0:
            saw_assign = True
        elif tok in (";", "{", "}") and paren_depth == 0 and bracket_depth == 0:
            break
        elif kind == "IDENT" and tok in ("const", "case", "using") and paren_depth == 0 and bracket_depth == 0:
            return False

    # Also check immediate next significant token: if ':', it's a switch case label
    if idx + 1 < len(sig_tokens) and sig_tokens[idx + 1][1] == ":":
        return False

    return True


def transform_file(path: Path, rename_map: dict, build_salt: int):
    raw = path.read_text(encoding="utf-8-sig")
    tokens = lex_csharp(raw)

    # Build list of significant (non-WS, non-COMMENT, non-PP) tokens with mapping
    sig_tokens = []
    tok_to_sig = {}
    for idx, (kind, text, start, end) in enumerate(tokens):
        if kind not in ("WS", "COMMENT", "PP"):
            tok_to_sig[idx] = len(sig_tokens)
            sig_tokens.append((kind, text))

    out_parts = []
    strings_encrypted = 0
    idents_renamed = 0
    changed = False

    for idx, (kind, text, start, end) in enumerate(tokens):
        if kind == "IDENT" and text in rename_map:
            # Never rename if preceded by 'namespace'
            sidx = tok_to_sig[idx]
            prev_tok = sig_tokens[sidx - 1][1] if sidx > 0 else ""
            if prev_tok != "namespace":
                out_parts.append(rename_map[text])
                idents_renamed += 1
                changed = True
                continue
        elif kind == "STRING":
            val = unescape_cs_string(text)
            if val is not None and should_encrypt_string(val):
                sidx = tok_to_sig[idx]
                if is_safe_runtime_string_position(sig_tokens, sidx):
                    seed = secrets.randbelow(251) + 3
                    raw_bytes = val.encode("utf-8")
                    enc = [
                        b ^ ((seed + build_salt + i * 29 + 17) & 0xFF)
                        for i, b in enumerate(raw_bytes)
                    ]
                    arr_lit = ",".join(str(b) for b in enc)
                    out_parts.append(f"global::GkkStrDec.D(new byte[]{{{arr_lit}}},{seed})")
                    strings_encrypted += 1
                    changed = True
                    continue

        out_parts.append(text)

    if changed:
        new_src = "".join(out_parts)
        path.write_text(new_src, encoding="utf-8")

    return changed, strings_encrypted, idents_renamed


def write_decoder_helper(build_salt: int):
    helper_cs = f"""using System.Text;

public static class GkkStrDec
{{
    public static string D(byte[] a, int s)
    {{
        if (a == null || a.Length == 0) return string.Empty;
        byte[] b = new byte[a.Length];
        for (int i = 0; i < a.Length; i++)
        {{
            b[i] = (byte)(a[i] ^ ((s + {build_salt} + i * 29 + 17) & 0xFF));
        }}
        return Encoding.UTF8.GetString(b);
    }}
}}
"""
    helper_meta = """fileFormatVersion: 2
guid: d4c8a91b2f7e43c19055e28ab713f09c
MonoImporter:
  externalObjects: {}
  serializedVersion: 2
  defaultReferences: []
  executionOrder: 0
  icon: {instanceID: 0}
  userData: 
  assetBundleName: 
  assetBundleVariant: 
"""
    (SCRIPTS_DIR / "GkkStrDec.cs").write_text(helper_cs, encoding="utf-8")
    (SCRIPTS_DIR / "GkkStrDec.cs.meta").write_text(helper_meta, encoding="utf-8")


def verify_all_files(all_files):
    """Post-obfuscation verification: syntax balance, Unity callbacks, MultiTab contract, zero plaintext IP."""
    errors = []

    for path in all_files + [SCRIPTS_DIR / "GkkStrDec.cs"]:
        text = path.read_text(encoding="utf-8-sig")
        if "160.30.21.229" in text:
            errors.append(f"Plaintext IP leaked in {path}")

        tokens = lex_csharp(text)
        # Note: #if/#else blocks can conditionally open/close braces in rare cases,
        # so we check balance across non-PP tokens and report any mismatch.
        counts = {"{": 0, "}": 0, "(": 0, ")": 0, "[": 0, "]": 0}
        has_pp_branch = False
        for kind, tok, _, _ in tokens:
            if kind == "PP" and tok.lstrip().startswith(("#if", "#else", "#elif")):
                has_pp_branch = True
            elif kind == "PUNCT" and tok in counts:
                counts[tok] += 1
        if not has_pp_branch:
            if counts["{"] != counts["}"]:
                errors.append(f"Brace mismatch in {path}: {{={counts['{']} }}={counts['}']}")
            if counts["("] != counts[")"]:
                errors.append(f"Paren mismatch in {path}: (={counts['(']} )={counts[')']}")
            if counts["["] != counts["]"]:
                errors.append(f"Bracket mismatch in {path}: [={counts['[']} ]={counts[']']}")

    def find_cs(filename: str):
        matches = list(SCRIPTS_DIR.rglob(filename))
        return matches[0] if matches else None

    # Verify Unity callbacks intact in Main.cs
    main_path = find_cs("Main.cs")
    if not main_path:
        errors.append("Missing Main.cs")
    else:
        main_cs = main_path.read_text(encoding="utf-8-sig")
        for cb in ("void Start(", "void Update(", "void OnGUI(", "void OnApplicationQuit("):
            if cb not in main_cs:
                errors.append(f"Missing Unity callback '{cb}' in Main.cs")

    # Verify Phase 3 GameContext multi-tab architecture contract (zero W1..W5 clones)
    if (SCRIPTS_DIR / "GameInstances").exists():
        errors.append("Legacy GameInstances directory still exists; W1..W5 must be removed in Phase 3")
    gc_path = find_cs("GameContext.cs")
    gc_states_path = find_cs("GameContext.States.cs")
    if not gc_path or not gc_states_path:
        errors.append("Missing GameContext.cs or GameContext.States.cs")
    else:
        gc_txt = gc_path.read_text(encoding="utf-8-sig")
        for req in ("[ThreadStatic]", "Scope Enter(", "BindThread(", "StartThread("):
            if req not in gc_txt:
                errors.append(f"Missing required GameContext primitive '{req}' in GameContext.cs")
    rms_path = find_cs("RMS.cs")
    if not rms_path or "RmsPrefix" not in rms_path.read_text(encoding="utf-8-sig"):
        errors.append("Missing GameContext.Current.RmsPrefix routing in RMS.cs")
    tab_disp_path = find_cs("MultiTabManager.Dispatch.cs")
    if not tab_disp_path or "GameContext.Enter(" not in tab_disp_path.read_text(encoding="utf-8-sig"):
        errors.append("Missing GameContext.Enter dispatch in MultiTabManager.Dispatch.cs")
    gs_paint_path = find_cs("GameScr.Paint.cs")
    if not gs_paint_path:
        errors.append("Missing GameScr.Paint.cs")
    else:
        gs_paint = gs_paint_path.read_text(encoding="utf-8-sig")
        if "IsRootTab" not in gs_paint or "MainFuctions.Paint(" not in gs_paint:
            errors.append("Missing IsRootTab guard around MainFuctions.Paint(g) in GameScr.Paint.cs")

    if errors:
        print("[PreBuildObfuscate] VERIFICATION FAILED:")
        for e in errors:
            print("  ERROR:", e)
        sys.exit(1)


def main():
    if not SCRIPTS_DIR.is_dir():
        print(f"[PreBuildObfuscate] ERROR: Scripts dir not found: {SCRIPTS_DIR}")
        sys.exit(1)

    build_salt = secrets.randbelow(200) + 19
    all_files = collect_all_cs_files()
    rename_map = discover_safe_rename_candidates(all_files)

    write_decoder_helper(build_salt)

    files_modified = 0
    total_strings = 0
    total_idents = 0
    for path in all_files:
        changed, n_str, n_id = transform_file(path, rename_map, build_salt)
        if changed:
            files_modified += 1
            total_strings += n_str
            total_idents += n_id

    verify_all_files(all_files)

    print(
        f"[PreBuildObfuscate] OK: scanned={len(all_files)} files, modified={files_modified}, "
        f"unique_renamed_symbols={len(rename_map)}, identifier_refs_rewritten={total_idents}, "
        f"runtime_strings_encrypted={total_strings}, build_salt={build_salt}"
    )


if __name__ == "__main__":
    main()
