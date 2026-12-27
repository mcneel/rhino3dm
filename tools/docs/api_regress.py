"""No silent Python / JS API regressions: the committed typings against the last release.

    python3 tools/docs/api_regress.py [--baseline <git ref>]

Reads src/rhino3dm/__init__.pyi and src/js/rhino3dm.d.ts from the working tree and from the
baseline release (api/removals.toml `baseline`, a git tag) and fails when a class or member of
the baseline is gone or no longer accepts the calls it accepted:

  - a class, function, property, enum value or attribute removed
  - a property that was read-write and is now read-only; static <-> instance
  - Python: an overload whose parameter names no current overload starts with (extra
    parameters must have defaults); JS: an overload whose arity no current overload covers

Additions and type changes are not regressions. The typings are what the built modules expose
(round.sh drift fails when they are stale) and cover hand bindings as well as generated ones,
so this sees the whole surface. Intended removals are listed in api/removals.toml.
"""

import argparse
import os
import re
import subprocess
import sys
import tomllib

ROOT = os.path.normpath(os.path.join(os.path.dirname(__file__), '..', '..'))
PYI = 'src/rhino3dm/__init__.pyi'
DTS = 'src/js/rhino3dm.d.ts'
REMOVALS = os.path.join(ROOT, 'api', 'removals.toml')


def split_top(s):
    """split on commas outside brackets / quotes"""
    out, depth, cur, quote = [], 0, '', None
    for ch in s:
        if quote:
            cur += ch
            if ch == quote:
                quote = None
            continue
        if ch in '\'"':
            quote = ch
        elif ch in '([{<':
            depth += 1
        elif ch in ')]}>':
            depth -= 1
        elif ch == ',' and depth == 0:
            out.append(cur.strip())
            cur = ''
            continue
        cur += ch
    if cur.strip():
        out.append(cur.strip())
    return out


# ---- Python ---------------------------------------------------------------------------------

PY_CLASS = re.compile(r'^(\s*)class (\w+)')
PY_DEF = re.compile(r'^(\s*)def (\w+)\((.*)\)\s*(->.*)?:\s*(\.\.\.)?\s*$')
PY_ATTR = re.compile(r'^(\s*)(\w+)\s*(:[^=]*)?(=.*)?$')


def py_params(arglist):
    """[(name, has_default)] without self / cls and the / * markers"""
    out = []
    for a in split_top(arglist):
        if a in ('/', '*') or a.startswith('**'):
            continue
        name = a.split(':')[0].split('=')[0].strip().lstrip('*')
        if name in ('self', 'cls'):
            continue
        out.append((name, '=' in a))
    return tuple(out)


def parse_pyi(text):
    """{(class, member): {'kind': ..., 'shapes': {params}}}; module level is class ''"""
    api, stack, decos, in_doc = {}, [], [], False
    for line in text.splitlines():
        s = line.strip()
        if in_doc:
            if '"""' in s:
                in_doc = False
            continue
        if s.startswith('"""'):
            if not (len(s) >= 6 and s.endswith('"""')):
                in_doc = True
            continue
        if not s or s.startswith('#'):
            continue
        indent = len(line) - len(line.lstrip())
        while stack and indent <= stack[-1][0]:
            stack.pop()
        owner = '.'.join(n for _, n in stack)
        m = PY_CLASS.match(line)
        if m:
            api[(owner, m.group(2))] = {'kind': 'class', 'shapes': set()}
            stack.append((indent, m.group(2)))
            decos = []
            continue
        if s.startswith('@'):
            decos.append(s[1:])
            continue
        m = PY_DEF.match(line)
        if m:
            name = m.group(2)
            e = api.setdefault((owner, name), {'kind': None, 'shapes': set()})
            if 'property' in decos:
                e['kind'] = e['kind'] if e['kind'] == 'property rw' else 'property ro'
            elif any(d.endswith('.setter') for d in decos):
                e['kind'] = 'property rw'
            else:
                e['kind'] = 'static' if 'staticmethod' in decos else 'method'
                e['shapes'].add(py_params(m.group(3)))
            decos = []
            continue
        m = PY_ATTR.match(line)
        if m and not s.startswith(('import ', 'from ')):
            api.setdefault((owner, m.group(2)), {'kind': 'attribute', 'shapes': set()})
        decos = []
    return api


def py_accepts(cur_shapes, base):
    names = [n for n, _ in base]
    for cur in cur_shapes:
        if [n for n, _ in cur[:len(base)]] == names and all(d for _, d in cur[len(base):]):
            return True
        # a required parameter that became optional still accepts the call
    return False


# ---- JS -------------------------------------------------------------------------------------

JS_TYPE = re.compile(r'^\t(?:export )?(?:declare )?(?:abstract )?(class|interface|enum|namespace|type) (\w+)')
JS_FUNC = re.compile(r'^\t(?:export )?(?:declare )?function (\w+)\((.*)\)')
JS_MEMBER = re.compile(r'^\t\t((?:static |readonly |get |set )*)(\w+)(\??)(\(.*)?(?::.*)?[;,]?\s*$')


def js_arity(arglist):
    """(min, max) of a parameter list; max None for a rest parameter"""
    lo, hi = 0, 0
    for a in split_top(arglist):
        name = a.split(':')[0].strip()
        if name.startswith('...'):
            return lo, None
        hi += 1
        if not name.endswith('?') and '=' not in a:
            lo = hi
    return lo, hi


def js_args(rest):
    """the parameter list of `(a, b): T`: up to the matching paren"""
    depth = 0
    for i, ch in enumerate(rest):
        depth += ch in '([{<'
        depth -= ch in ')]}>'
        if depth == 0:
            return rest[1:i]
    return rest[1:]


def parse_dts(text):
    api, owner, in_comment = {}, None, False
    for line in text.splitlines():
        s = line.strip()
        if in_comment:
            in_comment = '*/' not in s
            continue
        if s.startswith('/*'):
            in_comment = '*/' not in s
            continue
        if not s or s.startswith('//'):
            continue
        m = JS_TYPE.match(line)
        if m:
            owner = m.group(2)
            api[('', owner)] = {'kind': m.group(1), 'shapes': set()}
            continue
        m = JS_FUNC.match(line)
        if m:
            e = api.setdefault(('', m.group(1)), {'kind': 'function', 'shapes': set()})
            e['shapes'].add(js_arity(m.group(2)))
            continue
        if line.startswith('\t}'):
            owner = None
            continue
        m = JS_MEMBER.match(line)
        if not (m and owner):
            continue
        mods, name, args = m.group(1), m.group(2), m.group(4)
        static = 'static ' in mods
        if args is not None:
            e = api.setdefault((owner, name), {'kind': 'static' if static else 'method', 'shapes': set()})
            if 'get ' in mods or 'set ' in mods:
                e['kind'] = 'property rw' if 'set ' in mods or e['kind'] == 'property rw' else 'property ro'
            else:
                e['shapes'].add(js_arity(js_args(args)))
        else:
            kind = 'property ro' if 'readonly ' in mods else 'property rw'
            api[(owner, name)] = {'kind': ('static ' if static else '') + kind, 'shapes': set()}
    return api


def js_accepts(cur_shapes, base):
    blo, bhi = base
    for lo, hi in cur_shapes:
        if lo <= blo and (hi is None or (bhi is not None and hi >= bhi)):
            return True
    return False


# ---- compare --------------------------------------------------------------------------------

def compare(base, cur, accepts):
    """[(class, member, problem)]"""
    out = []
    for key, b in sorted(base.items()):
        c = cur.get(key)
        if c is None:
            out.append((key, 'removed'))
            continue
        bk, ck = b['kind'], c['kind']
        if bk == 'property rw' and ck == 'property ro' or bk.startswith('static ') != ck.startswith('static ') \
                and 'property' in bk + ck:
            out.append((key, '%s -> %s' % (bk, ck)))
        elif {bk, ck} == {'static', 'method'}:
            out.append((key, '%s -> %s' % (bk, ck)))
        for shape in sorted(b['shapes'], key=repr):
            if not accepts(c['shapes'], shape):
                out.append((key, 'overload %s no longer accepted' % (shape,)))
    return out


def name(key):
    return '.'.join(p for p in key if p)


def git_show(ref, path):
    r = subprocess.run(['git', '-C', ROOT, 'show', '%s:%s' % (ref, path)], capture_output=True, text=True)
    if r.returncode:
        sys.exit('api_regress: cannot read %s at %s (fetch the tag?): %s' % (path, ref, r.stderr.strip()))
    return r.stdout


def main():
    with open(REMOVALS, 'rb') as f:
        cfg = tomllib.load(f)
    p = argparse.ArgumentParser(description=__doc__.split('\n')[0])
    p.add_argument('--baseline', default=cfg['baseline'])
    args = p.parse_args()
    allowed = {}
    for r in cfg.get('removed', []):
        for lang in (['py', 'js'] if r['lang'] == 'both' else [r['lang']]):
            allowed[(lang, r['member'])] = r
    bad, used = [], set()
    for lang, path, parse, accepts in (('py', PYI, parse_pyi, py_accepts), ('js', DTS, parse_dts, js_accepts)):
        base = parse(git_show(args.baseline, path))
        with open(os.path.join(ROOT, path)) as f:
            cur = parse(f.read())
        for key, problem in compare(base, cur, accepts):
            n = name(key)
            # a removed class lists once; its members are covered by it
            if any((lang, n.rsplit('.', i)[0]) in allowed for i in range(1, n.count('.') + 1)) \
                    and problem == 'removed':
                used.update((lang, n.rsplit('.', i)[0]) for i in range(1, n.count('.') + 1))
                continue
            if (lang, n) in allowed:
                used.add((lang, n))
                continue
            bad.append('%s  %s: %s' % (lang, n, problem))
        print('api_regress: %s %d names at %s, %d now' % (lang, len(base), args.baseline, len(cur)))
    stale = sorted('%s  %s' % k for k in allowed if k not in used)
    if stale:
        print('api_regress: listed in api/removals.toml but still present (fine before the regeneration lands):')
        print('\n'.join('  ' + s for s in stale))
    if bad:
        print('api_regress: %d REGRESSION(S) against %s (list intended ones in api/removals.toml):' % (len(bad), args.baseline))
        print('\n'.join('  ' + b for b in bad))
        return 1
    print('API OK: nothing in the %s Python / JS surface was removed or narrowed' % args.baseline)
    return 0


if __name__ == '__main__':
    sys.exit(main())
