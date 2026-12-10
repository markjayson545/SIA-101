"""Apply exact practice edits to an existing SIA-101 working copy; no SQL or Git operations."""
import argparse
import json
import os
from pathlib import Path
import sys

PACK = Path(__file__).resolve().parent

def read_source(path):
    raw = path.read_bytes()
    bom = raw.startswith(b'\xef\xbb\xbf')
    text = raw.decode('utf-8-sig')
    newline = '\r\n' if '\r\n' in text else '\n'
    return text.replace('\r\n', '\n'), bom, newline

def safe_path(root, name):
    result = (root / name).resolve()
    if not result.is_relative_to(root):
        raise ValueError(f'Path outside repository/pack: {name}')
    return result

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('repo', help='Path to existing SIA-101 repository root')
    parser.add_argument('example', help='Exercise directory relative to pack root')
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument('--check', action='store_true', help='Validate without writing')
    mode.add_argument('--apply', action='store_true', help='Validate then apply changes')
    args = parser.parse_args()
    repo = Path(args.repo).resolve()
    if not (repo / 'lab3' / 'IT4bSoapServer.asmx.cs').is_file() or not (repo / 'lab5' / 'MovieApi.csproj').is_file():
        raise ValueError('Expected the SIA-101 repository root containing lab3 and lab5.')
    manifest = json.loads(safe_path(PACK, args.example + '/changes.json').read_text(encoding='utf-8'))
    planned = {}
    for edit in manifest['edits']:
        path = safe_path(repo, edit['path'])
        if 'create' in edit:
            if path.exists() or path in planned:
                raise ValueError(f'New file already exists: {edit["path"]}')
            planned[path] = (edit['create'], False, '\n')
            continue
        if path not in planned:
            if not path.is_file():
                raise ValueError(f'Missing source file: {edit["path"]}')
            planned[path] = read_source(path)
        text, bom, newline = planned[path]
        before = edit['before']
        if edit['after'] in text:
            raise ValueError(f'{edit["path"]}: replacement already present. Use a fresh practice branch or compare CODE-CHANGES.md. No edits have been written.')
        matches = text.count(before)
        if matches != 1:
            raise ValueError(f'{edit["path"]}: expected one anchor, found {matches}. Your source may differ or the example is already applied. No edits have been written. Use CODE-CHANGES.md manually.')
        planned[path] = (text.replace(before, edit['after'], 1), bom, newline)
    print(manifest['title'])
    for path in planned:
        print('  ' + str(path.relative_to(repo)))
    if args.check:
        print('All edits match. No files written.')
        return
    # All matching checks are complete. Each file is replaced atomically; this is not a multi-file transaction.
    for path, (text, bom, newline) in planned.items():
        path.parent.mkdir(parents=True, exist_ok=True)
        data = text.replace('\n', newline).encode('utf-8')
        if bom:
            data = b'\xef\xbb\xbf' + data
        import tempfile
        fd, name = tempfile.mkstemp(prefix='.sia-practice-', dir=path.parent)
        try:
            with os.fdopen(fd, 'wb') as stream:
                stream.write(data)
            os.replace(name, path)
        finally:
            if os.path.exists(name):
                os.unlink(name)
    print('Source edits applied. Review git diff; follow README for SQL, migrations, build and tests.')

if __name__ == '__main__':
    try:
        main()
    except (OSError, ValueError, KeyError) as exc:
        print(f'Error: {exc}', file=sys.stderr)
        sys.exit(1)
