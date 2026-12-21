"""Pack project fonts, document properties and printable speaker notes in the PowerPoint."""
from __future__ import annotations

import argparse
import io
import os
import re
import struct
from pathlib import Path
from xml.etree import ElementTree as ET
from zipfile import ZIP_DEFLATED, ZipFile

from fontTools.ttLib import TTFont

ROOT = Path(__file__).resolve().parents[2]
REL = 'http://schemas.openxmlformats.org/officeDocument/2006/relationships'
TITLE = 'Divine Eclipse, War of the Pantheons'
FONTS = {'Cinzel': ('cinzel500',), 'Source Sans 3': ('sourcesans3400', 'sourcesans3700')}
NS = {'p': 'http://schemas.openxmlformats.org/presentationml/2006/main',
      'a': 'http://schemas.openxmlformats.org/drawingml/2006/main'}
for prefix, namespace in NS.items():
    ET.register_namespace(prefix, namespace)


def printable_notes(xml):
    """Supply the master positions omitted by the presentation export.

    The note sheets are 540 by 720 points. The master and each page must use
    the same placeholder indices. Impress otherwise prints blank notes.
    """
    root = ET.fromstring(xml)
    positions = {
        'hdr': (0, 34, 5, 236, 19), 'dt': (1, 278, 5, 228, 19),
        'sldImg': (2, 34, 30, 472, 265.5), 'body': (3, 34, 315, 472, 365),
        'ftr': (4, 34, 688, 380, 19), 'sldNum': (5, 430, 688, 76, 19),
    }
    drawing = '{' + NS['a'] + '}'
    for shape in root.findall('.//p:sp', NS):
        tag = shape.find('p:nvSpPr/p:nvPr/p:ph', NS)
        kind = tag.get('type')
        idx, x, y, width, height = positions[kind]
        tag.set('idx', str(idx))
        props = shape.find('p:spPr', NS)
        xfrm = ET.Element(drawing + 'xfrm')
        props.insert(0, xfrm)
        ET.SubElement(xfrm, drawing + 'off', x=str(int(x*12700)), y=str(int(y*12700)))
        ET.SubElement(xfrm, drawing + 'ext', cx=str(int(width*12700)), cy=str(int(height*12700)))
        if kind != 'body':
            continue
        body = shape.find('p:txBody/a:bodyPr', NS)
        body.attrib.update(wrap='square', anchor='t', lIns='0', rIns='0', tIns='0', bIns='0')
        source = False
        for row in shape.findall('p:txBody/a:p', NS):
            source |= ''.join(row.itertext()) == 'Sources'
            for run in row.findall('a:r', NS):
                fmt = run.find('a:rPr', NS)
                if fmt is None:
                    fmt = ET.Element(drawing + 'rPr')
                    run.insert(0, fmt)
                fmt.set('sz', '1450' if fmt.get('b') else ('1100' if source else '1300'))
                ET.SubElement(fmt, drawing + 'latin', typeface='Source Sans 3')
    return ET.tostring(root, encoding='utf-8', xml_declaration=True)


def embed_font(data):
    """Wrap the unchanged sfnt in an uncompressed Embedded OpenType 2.01 header."""
    font = TTFont(io.BytesIO(data))
    os2 = font['OS/2']
    assert os2.fsType == 0, 'This build only embeds the supplied unrestricted fonts'
    header = struct.pack(
        '<4I10sBBIHH11I', 0, len(data), 0x20001, 0,
        font.getTableData('OS/2')[32:42], 1, 0, os2.usWeightClass,
        os2.fsType, 0x504C,
        *(getattr(os2, 'ulUnicodeRange' + str(i)) for i in range(1, 5)),
        os2.ulCodePageRange1, os2.ulCodePageRange2,
        font['head'].checkSumAdjustment, 0, 0, 0, 0,
    )
    for key in (1, 2, 5, 4, None):
        text = (font['name'].getDebugName(key) if key else '').encode('utf-16-le')
        header += struct.pack('<HH', 0, len(text)) + text
    return struct.pack('<I', len(header) + len(data)) + header[4:] + data


def get_font(name):
    local = ROOT / '.work' / 'type' / (name + '.ttf')
    if os.environ.get('DECK_USE_PACKAGE') != '1' and local.exists():
        return local.read_bytes()
    # With the checked-in deck, a clean checkout can rebuild without the
    # production font directory. Copy the exact sfnt from its EOT payload.
    with ZipFile(ROOT / 'deck' / 'divine-eclipse.pptx') as source:
        data = source.read('ppt/fonts/' + name + '.fntdata')
    total, size, version, flags = struct.unpack('<4I', data[:16])
    assert len(data) == total and version == 0x20001 and flags == 0
    return data[-size:]


def package(source, destination):
    with ZipFile(source) as archive:
        parts = {k: archive.read(k) for k in archive.namelist()}

    def change(key, old, new):
        assert parts[key].count(old.encode()) == 1, key
        parts[key] = parts[key].replace(old.encode(), new.encode(), 1)

    presentation = 'ppt/presentation.xml'
    change('[Content_Types].xml', '</Types>',
           '<Default Extension="fntdata" ContentType="application/x-fontdata"/></Types>')
    change(presentation, '<p:presentation ',
           '<p:presentation embedTrueTypeFonts="1" saveSubsetFonts="0" ')
    font_list = '<p:embeddedFontLst xmlns:r="' + REL + '">'
    for family, names in FONTS.items():
        font_list += '<p:embeddedFont><p:font typeface="' + family + '"/>'
        for style, name in zip(('regular', 'bold'), names):
            key = 'rId' + name
            parts['ppt/fonts/' + name + '.fntdata'] = embed_font(get_font(name))
            change('ppt/_rels/presentation.xml.rels', '</Relationships>',
                   f'<Relationship Type="{REL}/font" Target="fonts/{name}.fntdata" '
                   f'Id="{key}"/></Relationships>')
            font_list += f'<p:{style} r:id="{key}"/>'
        font_list += '</p:embeddedFont>'
    change(presentation, '</p:presentation>', font_list + '</p:embeddedFontLst></p:presentation>')

    # Apply the same theme name to slide and notes masters in the PowerPoint UI.
    for key, raw in parts.items():
        if re.search(r'/theme/theme\d+\.xml$', key):
            parts[key] = re.sub(rb'<a:theme name="[^"]*"', b'<a:theme name="War of the Pantheons"', raw, count=1)
        elif re.fullmatch(r'ppt/notes(Master|Slide)s/notes\1\d+\.xml', key):
            parts[key] = printable_notes(raw)

    # Use the project title and the actual slide and notes counts.
    count = len(re.findall(rb'<p:sldId ', parts[presentation]))
    for key, remove in [('docProps/core.xml', ('dc:creator', 'lastModifiedBy')),
                        ('docProps/app.xml', ('ap:Application',))]:
        for tag in remove:
            parts[key] = re.sub(f'<{tag}>[^<]*</{tag}>'.encode(), b'', parts[key])
    change('docProps/core.xml', '<dc:title>Presentation</dc:title>', '<dc:title>' + TITLE + '</dc:title>')
    change('docProps/app.xml', 'Converted Presentation', 'Widescreen')
    for tag in ('Slides', 'Notes'):
        change('docProps/app.xml', f'<ap:{tag}>0</ap:{tag}>', f'<ap:{tag}>{count}</ap:{tag}>')

    with ZipFile(destination, 'x', compression=ZIP_DEFLATED, compresslevel=6) as archive:
        for key, data in parts.items():
            archive.writestr(key, data)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('source', type=Path)
    parser.add_argument('destination', type=Path)
    args = parser.parse_args()
    package(args.source, args.destination)
