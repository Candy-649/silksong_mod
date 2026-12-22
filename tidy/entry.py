"""The register of decisions (decisions.md), read a part at a time: it is far too long to read whole.

    py tidy/entry.py                 every entry in one line: its number, its name and the start of its rule
    py tidy/entry.py D149 D181       those entries, whole
    py tidy/entry.py D109 gull       the paragraphs and sentences of an entry that say a word (any case)
    py tidy/entry.py -g "half a second"   the entries that say something, with the sentence that does
"""
import io
import os
import re
import sys

sys.stdout = io.TextIOWrapper(sys.stdout.buffer, encoding='utf-8')
HERE = os.path.dirname(os.path.abspath(__file__))
TEXT = open(os.path.join(HERE, 'decisions.md'), encoding='utf-8').read().replace('\r', '')


def entries():
    group = ''
    for part in re.split(r'(?m)^(?=## |### )', TEXT):
        head = part.split('\n', 1)[0]
        if head.startswith('## '):
            group = head[3:4]
        number = re.match(r'### (D\d+) (.*)', head)
        if number:
            yield number.group(1), number.group(2), group, part


def rule(part):
    now = re.search(r'(?ms)^- Now:\s*(.*?)(?=^- [A-Z]|\Z)', part)
    return re.sub(r'\s+', ' ', now.group(1)).strip() if now else ''


def sentences(part):
    return re.split(r'(?<=[.;:!?。；])\s+', re.sub(r'\s+', ' ', part))


args = sys.argv[1:]
if not args:
    for number, name, group, part in entries():
        text = rule(part)
        print(f'{number} [{group}] {name}: {text[:420]}{"…" if len(text) > 420 else ""}')
elif args[0] == '-g':
    word = ' '.join(args[1:]).lower()
    for number, name, group, part in entries():
        hits = [s for s in sentences(part) if word in s.lower()]
        for hit in hits[:4]:
            print(f'{number} {name}: … {hit[:600]}')
elif all(re.fullmatch(r'D\d+', a) for a in args):
    for number, name, group, part in entries():
        if number in args:
            print(part)
else:
    word = ' '.join(args[1:]).lower()
    for number, name, group, part in entries():
        if number == args[0]:
            print(f'### {number} {name}')
            for sentence in sentences(part):
                if word in sentence.lower():
                    print('-', sentence[:1500])
