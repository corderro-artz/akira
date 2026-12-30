"""Writes the reference pages of the manual from the comments in the code.

    dotnet tool restore
    python docs/reference.py           # after changing a comment or a signature
    python docs/reference.py --check   # fail if the pages in the repository are out of date

  docs/manual/reference   the public API
  docs/manual/internals   internal and private code, for contributors

DocFX reads the code and this script writes the pages. They are committed, because the website, GitHub
and Context7 show them without building the code. The index.md of each section is written by hand.
"""
import html
import re
import shutil
import subprocess
import sys
from pathlib import Path
from urllib.parse import unquote

import yaml

DOCS = Path(__file__).resolve().parent
DATA = DOCS / 'obj' / 'reference'
SOURCE = 'https://github.com/vaporsoft-dev/akira/blob/main/'
SECTIONS = {True: 'reference', False: 'internals'}

# Namespace -> folder, and what the package or source folder contains.
PACKAGES = {
    'Vaporsoft.Akira': ('core', 'The snapshots, the options and everything that all platforms share.'),
    'Vaporsoft.Akira.Windows': ('windows', 'Reads WMI.'),
    'Vaporsoft.Akira.Linux': ('linux', 'Reads `/proc`, `/sys` and `/etc`.'),
    'Vaporsoft.Akira.MacOS': ('macos', 'Reads IOKit, `sysctl` and other system libraries.'),
    'Vaporsoft.Akira.Shared': ('shared', 'Source files that are part of both the Linux and the macOS package.'),
}
GROUPS = {
    '': 'Main types',
    'Snapshots': 'Snapshots',
    'Codes': 'Codes',
    'Providers': 'Providers',
    'Sources': 'Sources',
}
TYPES = ('Class', 'Struct', 'Interface', 'Enum', 'Delegate')


def load():
    """Runs DocFX and returns every type and member by its ID, and the names of what they refer to."""
    shutil.rmtree(DATA, ignore_errors=True)
    run = subprocess.run(
        ['dotnet', 'docfx', 'metadata', str(DOCS / 'docfx.json')], cwd=DOCS, capture_output=True, text=True)
    if run.returncode:
        sys.exit(run.stdout + run.stderr)

    items, names = {}, {}
    for path in DATA.glob('Vaporsoft.*.yml'):
        page = yaml.load(path.read_text('utf-8'), getattr(yaml, 'CSafeLoader', yaml.SafeLoader))
        for item in page['items']:
            items[item['uid']] = item
        for other in page.get('references') or []:
            names[other['uid']] = other.get('nameWithType')
    return items, names


class Reference:
    """Renders the pages of all types."""

    def __init__(self, items, names):
        self.items = items
        self.names = names
        self.types = [i for i in items.values() if i['type'] in TYPES]

    def is_public(self, item):
        parent = self.items.get(item['uid'].split('(')[0].rpartition('.')[0])
        if parent and parent['type'] in TYPES and not self.is_public(parent):
            return False
        if parent and parent['type'] in ('Enum', 'Interface'):
            return True
        return re.match(r'(public|protected) ', item['syntax']['content']) is not None

    def page(self, type_, public):
        """The path of a page, relative to docs/manual."""
        name = re.sub(r'[<`].*', '', type_['id'])
        return f"{SECTIONS[public]}/{PACKAGES[type_['namespace']][0]}/{name}.md"

    def link(self, uid, origin, text=None):
        """A link to a type or member, or only its name if there is no page to show it on."""
        item = self.items.get(uid)
        if not item:
            return f'`{text or self.names[uid]}`'

        type_ = item if item['type'] in TYPES else self.items[item['parent']]
        public = self.is_public(item)
        text = f"`{text or item['nameWithType' if item is not type_ and type_ is not origin[0] else 'name'].split('(')[0]}`"
        if origin[1] and not public:
            return text

        anchor = '' if item is type_ else f'#{anchor_of(item)}'
        if (type_, public) != origin:
            return f'[{text}]({relative(self.page(type_, public), self.page(*origin))}{anchor})'
        return f'[{text}]({anchor})' if anchor and not value_of(item) else text

    def prose(self, text, origin):
        """Converts the markup of a comment to Markdown on one line."""
        text = re.sub(r'<xref href="([^"]+)"[^>]*></xref>', lambda m: self.link(unquote(m[1]), origin), text or '')
        text = re.sub(r'<code>(.*?)</code>', lambda m: f'`{html.unescape(m[1])}`', text, flags=re.S)
        return ' '.join(text.split())

    def type_link(self, text, origin):
        """Links the name of a type, such as CpuStatus? or SnapshotResult<BiosSnapshot>?."""
        for name in reversed(re.findall(r'\w+', text)):
            for type_ in self.types:
                if type_['id'] == name and type_['namespace'] in ('Vaporsoft.Akira', origin[0]['namespace']):
                    return self.link(type_['uid'], origin, text)
        return f'`{text}`'

    def details(self, item, origin):
        """The parameters, the result and the exceptions of a type or member."""
        syntax = item['syntax']
        lines = []
        for title, key in (('Type parameters', 'typeParameters'), ('Parameters', 'parameters')):
            described = [p for p in syntax.get(key) or [] if p.get('description')]
            if described:
                lines += [f'**{title}**', '']
                lines += [f"- `{p['id']}` - {self.prose(p['description'], origin)}" for p in described] + ['']
        if (syntax.get('return') or {}).get('description'):
            lines += ['**Returns**', '', self.prose(syntax['return']['description'], origin), '']
        if item.get('exceptions'):
            lines += ['**Exceptions**', '']
            lines += [f"- {self.link(e['type'], origin)} - {self.prose(e['description'], origin)}"
                      for e in item['exceptions']] + ['']
        if '<pre>' not in item.get('remarks', '<pre>'):
            lines += [self.prose(item['remarks'], origin), '']
        return lines

    def member(self, item, origin):
        """A section with the declaration, for members that are more than a value."""
        lines = [f"### {html.escape(item['name'], quote=False)} {{ #{anchor_of(item)} }}", '',
                 '```csharp', item['syntax']['content'], '```', '']
        summary = self.prose(item.get('summary'), origin)
        if summary and summary != self.prose(origin[0].get('summary'), origin):
            lines += [summary, '']
        return lines + self.details(item, origin)

    def type_page(self, type_, public):
        origin = (type_, public)
        whole = self.is_public(type_) == public
        lines = [f"# {html.escape(type_['name'], quote=False)}", '',
                 f"Namespace `{type_['namespace']}` · [Source]({SOURCE}{source_path(type_)})", '']
        if whole:
            lines += ['```csharp', type_['syntax']['content'], '```', '',
                      self.prose(type_.get('summary'), origin), ''] + self.details(type_, origin)
        else:
            lines += [f"The internal and private members of {self.link(type_['uid'], origin)}.", '']

        members = self.members(type_, public)
        if type_['type'] == 'Enum':
            lines += ['## Values', '', '| Value | Name | Meaning |', '| --- | --- | --- |']
            for item in members:
                name, _, number = item['syntax']['content'].partition(' = ')
                lines.append(f"| {cell(f'`{number}`')} | `{name}` | "
                             f"{cell(self.prose(item['summary'], origin))} |")
            return lines + ['']

        for title, kind in (('Constructors', 'Constructor'), ('Fields', 'Field'),
                            ('Properties', 'Property'), ('Methods', 'Method')):
            items = [i for i in members if i['type'] == kind]
            values = [i for i in items if value_of(i)]
            others = [i for i in items if not value_of(i)]
            if items:
                lines += [f'## {title}', '']
            if values:
                lines += ['| Name | Type | Description |', '| --- | --- | --- |']
                for item in values:
                    value_type, name = value_of(item)
                    lines.append(f"| {cell(f'`{name}`')} | "
                                 f"{cell(self.type_link(value_type, origin))} | "
                                 f"{cell(self.prose(item['summary'], origin))} |")
                lines.append('')
            for item in others:
                lines += self.member(item, origin)
        return lines

    def members(self, type_, public):
        return [self.items[uid] for uid in type_.get('children') or []
                if uid in self.items and self.is_public(self.items[uid]) == public]

    def index_page(self, namespace, types, public):
        lines = [f"# {namespace}", '', PACKAGES[namespace][1], '']
        for folder, title in GROUPS.items():
            group = [t for t in types if folder_of(t) == folder]
            if group:
                lines += [f'## {title}', '', '| Type | Description |', '| --- | --- |']
                for type_ in group:
                    name = html.escape(type_['name'], quote=False)
                    path = self.page(type_, public).rpartition('/')[2]
                    lines.append(f"| [{name}]({path}) | {cell(self.summary(type_, namespace, public))} |")
                lines.append('')
        return lines

    def summary(self, type_, namespace, public):
        """The first sentence of a type, as seen from the index of its package."""
        text = self.prose(type_.get('summary'), (type_, public))
        text = re.split(r'(?<=[.])\s+(?=[A-Z])', text)[0]
        return text if self.is_public(type_) == public else f'Members that are not public. {text}'

    def pages(self):
        """Every page as its path and text."""
        for public in SECTIONS:
            for namespace in PACKAGES:
                types = sorted((t for t in self.types if t['namespace'] == namespace
                                and (self.is_public(t) == public or not public and self.members(t, public))),
                               key=lambda t: t['name'])
                if not types:
                    continue
                folder = f'{SECTIONS[public]}/{PACKAGES[namespace][0]}'
                yield f'{folder}/index.md', self.index_page(namespace, types, public)
                for type_ in types:
                    yield self.page(type_, public), self.type_page(type_, public)


def anchor_of(item):
    """A heading of its own, or that of the table for a member that only holds a value."""
    if re.match(r'\w+ = ', item['syntax']['content']):
        return 'values'
    if value_of(item):
        return {'Field': 'fields', 'Property': 'properties'}[item['type']]
    return re.sub(r'[^a-z0-9]+', '-', item['name'].lower()).strip('-')


def value_of(item):
    """The type and name of a member that only holds a value, such as a property of a snapshot."""
    match = re.match(r'(?:(?:public|private|internal|protected|static|readonly|const) )*'
                     r'(\S+(?: \S+>\??)*) (\w+(?: = .+)?)(?: \{ get;(?: init;)? \})?$', item['syntax']['content'])
    if item['type'] in ('Field', 'Property') and match and 'override' not in match[1] and 'abstract' not in match[1]:
        return match[1], match[2]
    return None


def source_path(type_):
    """Return the repository-relative source path, including in a linked Git worktree."""
    source = type_['source']
    remote = source.get('remote', {}).get('path')
    return remote if remote else Path(source['path']).resolve().relative_to(DOCS.parent.resolve()).as_posix()


def folder_of(type_):
    folder = source_path(type_).split('/')[2:-1]
    return folder[0] if folder else ''


def relative(path, origin):
    (section, package, name), (own_section, own_package, _) = path.split('/'), origin.split('/')
    if section != own_section:
        return f'../../{path}'
    return name if package == own_package else f'../{package}/{name}'


def text_of(lines):
    """The text of a page. A single table gets the space of the table of contents."""
    hide = [] if any(line.startswith('### ') for line in lines) else ['---', 'hide:', '  - toc', '---', '']
    return re.sub(r'\n{3,}', '\n\n', '\n'.join(hide + lines)).strip() + '\n'


def cell(text):
    return text.replace('|', '\\|')


def main():
    manual = DOCS / 'manual'
    new = {manual / path: text_of(lines) for path, lines in Reference(*load()).pages()}
    old = {path for section in SECTIONS.values() for path in (manual / section).glob('*/*.md')}
    changed = [p for p, text in new.items() if p not in old or p.read_text('utf-8') != text]
    removed = old - new.keys()

    if '--check' in sys.argv:
        if changed or removed:
            names = '\n'.join(sorted(str(p.relative_to(DOCS)) for p in [*changed, *removed]))
            sys.exit(f'Out of date. Run "python docs/reference.py" and commit the result:\n{names}')
        return

    for path in removed:
        path.unlink()
    for path in changed:
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(new[path], 'utf-8', newline='\n')
    print(f'{len(new)} pages, {len(changed)} written, {len(removed)} removed')


if __name__ == '__main__':
    main()
