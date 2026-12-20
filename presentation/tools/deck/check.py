"""Check the deck against simulated room m3 and the two funded Devnet rooms."""
from __future__ import annotations

import argparse
import hashlib
import itertools
import json
import os
import re
import subprocess
import unicodedata
from html import unescape
from pathlib import Path
from xml.etree import ElementTree as ET
from zipfile import ZipFile

import pymupdf as pdf
from notes import ATTACHMENT, check_attachment

ROOT = Path(__file__).resolve().parents[2]
EVIDENCE = ROOT.parent / 'art/evidence/online'
RELEASE = Path(os.environ.get('DECK_EVIDENCE_DIR', ROOT.parent / 'docs')).resolve()
BLITZ = RELEASE.parent / 'art/evidence/online/blitz'
REVISION = 'e9b781b4'
FUNDED_CAPTURES = {
    'blitz/browser/W01Entry4': 'a5bdccaf3b4ab672cfae404bda39addd2d1040eed0c1dc7661b1f783e6353b8a',
    'blitz/browser/W01Allies': '1aef2ee0f51552843dac96da462b84318a11a1e89564616f704bf6e6bd6cc959',
    'blitz/browser/W01ResultsFinal': 'cdfd2e2c27a040a9ca9ec2b23676c4bf171c112abb9044013f07cccd1ca87b12',
    'blitz/browser/W02Refund': 'b74bbb03264be5a2898a1de06bc841700b1fbcaa6302215da46a845d73f12f67',
}
TRAILER = '../site/media/the-pact.mp4'
LOCAL_RECORD = '../site/evidence.html'
NS = {
    'a': 'http://schemas.openxmlformats.org/drawingml/2006/main',
    'p': 'http://schemas.openxmlformats.org/presentationml/2006/main',
    'r': 'http://schemas.openxmlformats.org/officeDocument/2006/relationships',
}


def words(s):
    # PDF readers add spaces to widely tracked capitals.
    return ''.join(unicodedata.normalize('NFKC', s).split())


def text(node):
    return ''.join(node.itertext())


def rectangle(item):
    x, y = item['left'], item['top']
    return pdf.Rect(x, y, x + item['width'], y + item['height'])


def deck_rect(page, bounds):
    return pdf.Rect(bounds) * pdf.Matrix(1280 / page.rect.width, 720 / page.rect.height)


def verify_film(required=True, movie=None):
    movie = movie or (ROOT / 'deck' / TRAILER).resolve()
    raw = movie.with_suffix('.vtt').read_text(encoding='utf-8-sig')
    assert raw.startswith('WEBVTT')
    captions = ' '.join(raw.split())
    assert 'Would you trust the god who has to kill you?' in captions
    assert 'I am the dawn.' in captions
    if not required:
        print('Review only. The final MP4 check was deferred.')
        return
    assert movie.is_file(), 'Missing film at ' + str(movie)
    fact = json.loads(subprocess.check_output([
        'ffprobe', '-v', 'error', '-protocol_whitelist', 'file',
        '-show_entries', 'format=duration:stream=codec_type,width,height,channels',
        '-of', 'json', str(movie),
    ]))
    length = float(fact['format']['duration'])
    assert abs(length - 165) < 0.5
    video = next(s for s in fact['streams'] if s['codec_type'] == 'video')
    assert video['width'] > 0 and video['height'] > 0
    assert any(s['codec_type'] == 'audio' and s['channels'] > 0 for s in fact['streams'])
    timings = re.findall(r'(?m)^(\d\d:\d\d:\d\d\.\d{3}) --> (\d\d:\d\d:\d\d\.\d{3})', raw)

    def seconds(code):
        h, m, s = code.split(':')
        return int(h) * 3600 + int(m) * 60 + float(s)

    assert timings and all(0 <= seconds(start) < seconds(end) <= length + 0.1 for start, end in timings)
    print(f"Verified {movie.name}, {length:.2f} seconds, {video['width']} × {video['height']}, audio and {len(timings)} English caption cues.")


def check_released(require_film):
    """Read the actual shipped links and notes without rendering or network access."""
    pptx = ROOT / 'deck/divine-eclipse.pptx'
    with ZipFile(pptx) as archive, pdf.open(pptx.with_suffix('.pdf')) as document:
        assert len(document) == 12
        for nr, label, target in ((8, 'View all match evidence', LOCAL_RECORD), (12, 'Watch The Pact', TRAILER)):
            slide = ET.fromstring(archive.read(f'ppt/slides/slide{nr}.xml'))
            rels = ET.fromstring(archive.read(f'ppt/slides/_rels/slide{nr}.xml.rels'))
            run, = (r for r in slide.findall('.//a:r', NS) if text(r) == label)
            rid = run.find('a:rPr/a:hlinkClick', NS).get('{' + NS['r'] + '}id')
            link, = (r for r in rels if r.get('Id') == rid)
            assert link.get('TargetMode') == 'External' and link.get('Target') == target
            page = document[nr - 1]
            hit, = (r for r in page.get_links() if (r.get('file') or r.get('uri')) == target)
            assert words(page.get_textbox(hit['from'] + (-2, -10, 2, 10))) == words(label)
            path = (pptx.parent / link.get('Target')).resolve()
            assert path == (Path(document.name).parent / (hit.get('file') or hit.get('uri'))).resolve()
            if target == TRAILER:
                movie = path
            else:
                assert path.is_file()
            print(f'Both exports link “{label}” to {target} on slide {nr}.')
        assert document.embfile_names() == [ATTACHMENT]
        sections = document.embfile_get(ATTACHMENT).decode('utf-8').split('\nSlide ')[1:]
        assert len(sections) == 12
        for nr, block in enumerate(sections, 1):
            assert block.startswith(f'{nr:02} ')
            xml = ET.fromstring(archive.read(f'ppt/notesSlides/notesSlide{nr}.xml'))
            body, = (s for s in xml.findall('.//p:sp', NS) if s.find('.//p:ph[@type="body"]', NS) is not None)
            native = ''.join(text(p) for p in body.findall('p:txBody/a:p', NS))
            assert words(native) == words(block.split('\n', 2)[2].replace('•', '')), ('Notes mismatch', nr)
        print('All 12 sets of speaker notes and sources match the PDF attachment.')
    verify_film(require_film, movie)


def check_funded(links):
    def read(name):
        return json.loads((BLITZ / (name + '.json')).read_text())

    evidence = (RELEASE / 'devnet-evidence.md').read_text().split('## Loader receipts')[0]
    handoff = (RELEASE / 'handoff-presentation.md').read_text()
    release_notes = (RELEASE.parent / 'README.md').read_text()
    assert 'Both funded checks passed' in release_notes and all(url in release_notes for url in links[2:])
    assert '2 of 2 funded rooms verified' in evidence, 'Recheck the funded room status before exporting.'
    assert 'before combat' in evidence and 'test SOL' in evidence and 'W02 funding refund' in evidence
    assert '535057940' in evidence and all(url in handoff for url in links[2:])
    assert all(url in evidence for url in links)
    assert all(Path(key).name + '.jpg' in handoff for key in FUNDED_CAPTURES)
    assert '30-second intervals' in evidence and '50/50' in handoff

    proof, browser = read('W01-proof'), read('browser/W01')
    receipt = {r['id']: r for r in proof['ops']}
    event, room, journal, metrics = browser['approval'], proof['roomInfo'], proof['journal'], proof['metrics']
    assert proof['batch'] == browser['batch'] == event['scenario'] == 'W01'
    assert proof['id'] == event['id'] == 'm4' and proof['state'] == 'Settled'
    assert proof['mode'] == event['mode'] == 'solana' and proof['cluster'] == event['cluster'] == 'devnet'
    assert proof['currency'] == 'test USDC' and proof['program'] in links[2]
    assert event['owner'] == proof['browser'] and event['seat'] == 0 and browser['paymentAcknowledged']
    assert event['purpose'] == 'ticket' and event['amount'] == 2_000_000
    assert browser['ticketSignature'] == receipt['deposit:0']['signature']
    assert room['closed'] and not room['cancelled'] and room['delegated']
    assert room['received'] == [2_000_000] * 4 and proof['pot'] == sum(room['received'])
    assert journal['sealed'] and journal['root'] == room['root'] == metrics['programRoot']
    assert len({e['id'] for e in proof['events']}) == journal['sequence'] == metrics['events'] == 53
    assert sum(key.startswith('checkpoint:') for key in receipt) == metrics['checkpoints'] == 14
    base = {r.get('commit', r['url']) for r in proof['ops'] if 'commit' in r or '?cluster=devnet' in r['url']}
    assert len(base) == proof['finalizedBaseTransactions'] == metrics['verifiedBaseSignatures'] == 22
    assert all(url in evidence for url in base)
    assert links[:2] == [receipt['return']['url'], receipt['return']['commit']]
    assert links[4:6] == [receipt['deposit:0']['url'], receipt['settle']['url']]

    assert len(set(proof['bots'])) == 3 and proof['browser'] not in proof['bots']
    assert [(r['champion'], r['place'], r['payout'], r['wallet'] in proof['bots']) for r in proof['results']] == [
        ('Ra', 1, 3_544_997, True), ('Zeus', 2, 1_394_999, False),
        ('Pachamama', 3, 1_485_000, True), ('Susanoo', 4, 425_000, True)]
    assert proof['results'][1]['wallet'] == proof['browser']
    awards = {r['wallet']: r['payout'] for r in proof['results']}
    assert room['amounts'] == metrics['credits'] == metrics['received']
    assert sum(awards.values()) == 6_849_996 and room['reserve'] == proof['reserve'] == 1_150_004
    assert sum(awards.values()) + room['reserve'] == proof['pot']
    assert proof['accountsAtZero'] == 15 and metrics['unallocated'] == proof['unallocated'] == 0
    for i, (entry, paid) in enumerate(zip(proof['payments'], proof['settled'], strict=True)):
        assert entry['signature'] == receipt[f'deposit:{i}']['signature'] and entry['amount'] == 2_000_000
        assert entry['wallet'] == paid['wallet'] and paid['status'] == 'paid'
        assert paid['amount'] == room['amounts'][i] == awards[entry['wallet']]
        assert paid['signature'] == receipt['settle']['signature']
    assert len({e['wallet'] for e in proof['payments']}) == 4

    check_balances(proof, read, awards)
    print('Checked W01 deposits, 53 events, 14 checkpoints, 22 finalized base receipts, payouts and balances.')

    cancelled, browser = read('W02-proof'), read('browser/W02')
    ops = {r['id']: r for r in cancelled['ops']}
    room, journal = cancelled['roomInfo'], cancelled['journal']
    assert cancelled['batch'] == browser['batch'] == 'W02'
    assert cancelled['cluster'] == 'devnet' and cancelled['mode'] == 'solana'
    assert cancelled['currency'] == 'test USDC' and cancelled['program'] == proof['program']
    assert cancelled['id'] == browser['cancel']['id'] == 'm6'
    assert browser['cancel']['was'] == 'Funding' and browser['cancel']['now'] == cancelled['state'] == 'Cancelled'
    assert browser['cancel']['paidSeats'] == 1 and browser['paymentAcknowledged']
    assert browser['ticketSignature'] == ops['deposit:1']['signature']
    assert room['closed'] and room['cancelled'] and room['delegated']
    assert room['received'] == room['amounts'] == [0, 2_000_000, 0, 0]
    assert cancelled['pot'] == sum(room['received']) and room['reserve'] == cancelled['reserve'] == cancelled['unallocated'] == 0
    assert journal['sealed'] and journal['root'] == room['root']
    assert [e['id'].split(':')[1] for e in cancelled['events']] == ['join', 'cancel']
    assert cancelled['accountsAtZero'] == journal['sequence'] == 2
    entry, = cancelled['payments']
    back, = cancelled['settled']
    assert entry['amount'] == back['amount'] == 2_000_000 and back['status'] == 'paid'
    assert entry['wallet'] == back['wallet'] == cancelled['browser'] == browser['approval']['owner']
    assert [r['champion'] for r in cancelled['results'] if r['wallet'] == entry['wallet']] == ['Amaterasu']
    assert entry['signature'] == browser['ticketSignature'] and back['signature'] == ops['settle']['signature']
    assert len([r for r in cancelled['ops'] if 'slot' in r]) == cancelled['finalizedBaseTransactions'] == 5
    assert all(r['url'] in evidence for r in cancelled['ops']) and ops['return']['commit'] in evidence
    assert links[6:] == [ops['deposit:1']['url'], ops['settle']['url']]
    check_balances(cancelled, read, {cancelled['browser']: 2_000_000})
    print('Checked W02 cancellation during funding, five finalized base receipts and a full ticket refund to the payer.')

    audit = read('funded-rooms')
    assert audit['cluster'] == 'devnet' and audit['sqliteQuickCheck'] == 'ok'
    assert all(audit[field] == 0 for field in ('foreignKeyErrors', 'duplicateDeposits', 'duplicateCredits',
                                              'duplicateTransferIds', 'duplicateEventIds', 'openBalances'))
    for row, match in zip(audit['rooms'], (proof, cancelled), strict=True):
        assert row['name'] == match['batch'] and row['room'] == match['id'] and row['state'] == match['state']
        assert row['settlementTransactions'] == 1 and row['returnedRootMatches']
        assert row['receipt'] == next(op['url'] for op in match['ops'] if op['id'] == 'settle')
        assert row['deposits'] == len(match['payments']) and row['credits'] == len(match['settled'])
        assert row['events'] == len(match['events']) and row['checkpoints'] == match.get('metrics', {}).get('checkpoints', 0)
        assert row['amountIn'] == match['pot'] and row['amountOut'] == sum(e['amount'] for e in match['settled'])
        assert row['treasuryRemainder'] == match['reserve'] and row['unallocated'] == 0
        assert all(row[key] == match[key] for key in ('accountsAtZero', 'finalizedBaseTransactions'))
    print(f'Both rooms match the combined release audit for {REVISION}.')


def check_balances(proof, read, awards):
    # Test USDC amounts are integers in millionths. Check balances taken before
    # each subsequent top-up so a later test cannot change the result.
    before, after, delta = (read(proof['batch'] + suffix) for suffix in ('-before', '-after', '-deltas'))
    assert before['slot'] == delta['beforeSlot'] < delta['afterSlot'] == after['slot']
    assert before['mint'] == proof['mint'] == after['mint']
    assert sum(c['change'] for c in delta['checks']) == delta['totalChange'] == 0
    assert set(awards) | {proof['treasury']} <= {record['wallet'] for record in before['wallets']}
    for a, b, c in zip(before['wallets'], after['wallets'], delta['checks'], strict=True):
        assert a['account'] == b['account'] == c['account'] and a['wallet'] == b['wallet']
        assert a['testUsdcBaseUnits'] == c['before'] and b['testUsdcBaseUnits'] == c['after']
        assert c['after'] - c['before'] == c['change'] == c['credit'] - c['ticket']
        if a['wallet'] == proof['treasury']:
            assert c['change'] == proof['reserve']
        elif a['wallet'] in awards:
            assert c['credit'] == awards[a['wallet']] and c['ticket'] == 2_000_000
            if a['wallet'] == proof['browser']:
                assert c['change'] == (-605_001 if proof['batch'] == 'W01' else 0)
                assert a['lamports'] - b['lamports'] == 10_000


def check_sources(manifest):
    audit = json.loads((EVIDENCE / 'trio/audit.json').read_text())
    assert audit['mode'] == 'simulated' and not audit['anchored']
    assert audit['residue'] == 0 and audit['eventIds'] == audit['eventDigestsVerified'] == 40
    assert audit['accountsAtZero'] == 15 and audit['pot'] == 4 * 2_000_000
    assert audit['alliances'][0]['seq'] == 35 and audit['alliances'][0]['shares'] == [400_000] * 2
    assert [(s['champion'], s['role'], s['place']) for s in audit['seats'][:2]] == [
        ('Athena', 'bot', 1), ('Amaterasu', 'WebGL', 2)]
    assert audit['seats'][1]['altarTicks'] * 50_000 + 400_000 == 450_000
    assert audit['pot'] // 10 == 4 * 200_000
    roster = (RELEASE.parent / 'README.md').read_text().split('## Team\n')[1].split('\n## ')[0]
    assert all(REVISION in ' '.join(manifest[n-1]['notes']['sources']) for n in (6, 7, 8, 11))
    names = [item['text'] for item in manifest[10]['items'] if item['role'].startswith('Team member')]
    assert len(names) == 4 and names == re.findall(r'^\| \*\*(.+?)\*\* \|', roster, re.M)
    links = [item['url'] for slide in manifest[6:8] for item in slide['items'] if 'url' in item]
    assert links.pop() == LOCAL_RECORD and len(links) == 8
    local = unescape((ROOT / 'deck' / LOCAL_RECORD).read_text(encoding='utf-8'))
    guide = (ROOT / 'deck/README.md').read_text(encoding='utf-8')
    assert REVISION in guide and all(link in local and link in guide for link in links)
    assert 'id="w01"' in local and 'id="w02"' in local
    assert [i['capture'] for slide in manifest[5:8] for i in slide['media'] if 'capture' in i] == list(FUNDED_CAPTURES)
    if os.environ.get('DECK_EVIDENCE_DIR') or (BLITZ / 'W01-proof.json').is_file():
        check_funded(links)
    else:
        print('Using the packaged W01 and W02 captures. The release receipts are absent from this checkout.')


def check_notes(archive, data):
    nr = data['index']
    notes = ET.fromstring(archive.read(f'ppt/notesSlides/notesSlide{nr}.xml'))
    body = next(shape for shape in notes.findall('.//p:sp', NS)
                if shape.find('.//p:ph[@type="body"]', NS) is not None)
    rows = body.findall('p:txBody/a:p', NS)
    expected = ['Notes', *data['notes']['cues'], '', '', 'Sources', *data['notes']['sources']]
    assert [text(n) for n in rows] == expected, ('Notes', nr)
    for p, value in zip(rows, expected):
        if value in ('Notes', 'Sources'):
            assert p.find('a:r/a:rPr[@b="1"]', NS) is not None
            assert p.find('a:pPr/a:buChar', NS) is None
        elif value:
            assert p.find('a:pPr/a:buChar', NS) is not None, ('Missing bullet', nr, value)


def check_printed_notes(folder, manifest):
    # Reading the XML alone would miss an empty print area or an overflowing
    # source paragraph. Match the visible, printed notes below each thumbnail.
    with pdf.open(folder / 'notes-review/divine-eclipse.pdf') as document:
        assert len(document) == len(manifest)
        for page, data in zip(document, manifest, strict=True):
            clip = pdf.Rect(0, 301, page.rect.width, 680)
            visible = page.get_text(clip=clip).replace('•', '')
            expected = ''.join(['Notes', *data['notes']['cues'], 'Sources', *data['notes']['sources']])
            assert words(visible) == words(expected), ('Missing printed notes', data['index'])
            assert len(page.get_image_info()) == len(data['media']), ('Missing slide preview', data['index'])
    print('Verified the printed slide preview, speaker cues and source list on all 12 native notes pages.')


def check_page(archive, page, data):
    nr = data['index']
    slide = ET.fromstring(archive.read(f'ppt/slides/slide{nr}.xml'))
    rels = ET.fromstring(archive.read(f'ppt/slides/_rels/slide{nr}.xml.rels'))
    targets = {r.get('Id'): r.get('Target') for r in rels}
    links = [i['url'] for i in data['items'] if 'url' in i]
    assert links == [r.get('Target') for r in rels if r.get('TargetMode') == 'External']
    assert links == [targets[h.get('{' + NS['r'] + '}id')] for h in slide.findall('.//a:hlinkClick', NS)]
    assert links == [l.get('uri') or l.get('file') for l in page.get_links()], ('PDF links', nr)
    if nr == 12:
        assert links == [TRAILER]
    assert all(s.startswith('https://') or s in (TRAILER, LOCAL_RECORD) for s in links)
    assert abs(page.rect.width / page.rect.height - 16/9) < .001
    assert {v[3].split('+')[-1] for v in page.get_fonts()} == {'Cinzel-Regular', 'SourceSans3-Regular'}

    # All text must survive as editable PowerPoint text and searchable PDF text.
    expected = ''.join(v['text'] for v in data['items'])
    assert words(expected) == words(text(slide)), ('PowerPoint text', nr)
    assert words(expected) == words(page.get_text()), ('PDF text', nr)
    frame = pdf.Rect(0, 0, 1280, 720)
    for a, b in itertools.combinations(data['items'] + data['media'], 2):
        # A full-bleed cinematic plate intentionally sits under the type.
        if a in data['media'] and rectangle(a) == frame or b in data['media'] and rectangle(b) == frame:
            continue
        assert not rectangle(a).intersects(rectangle(b)), ('Overlapping boxes', nr, a, b)
    for item in data['items'] + data['media']:
        assert frame.contains(rectangle(item)), ('Box outside slide', nr, item)
    for block in page.get_text('dict', flags=0)['blocks']:
        for line in block['lines']:
            for span in line['spans']:
                bounds = deck_rect(page, span['bbox'])
                assert frame.contains(bounds), ('Text outside PDF', nr, span)
                # Baselines must stay within their source box. PDF font bounds
                # can extend above or below the actual uppercase glyphs.
                origin = pdf.Point(span['origin']) * pdf.Matrix(1280 / page.rect.width, 720 / page.rect.height)
                matches = [i for i in data['items'] if words(span['text']) in words(i['text'])]
                assert any(rectangle(i).x0 - 2 <= bounds.x0 and bounds.x1 <= rectangle(i).x1 + 2 and
                           rectangle(i).y0 <= origin.y <= rectangle(i).y1 for i in matches), (nr, span['text'])

    pictures = slide.findall('.//p:pic', NS)
    exports = page.get_image_info(xrefs=True)
    assert len(exports) == len(pictures) == len(data['media'])
    for item, picture, export in zip(data['media'], pictures, exports):
        alt = picture.find('p:nvPicPr/p:cNvPr', NS).get('descr')
        assert item['alt'] == alt
        key = picture.find('p:blipFill/a:blip', NS).get('{' + NS['r'] + '}embed')
        pic = archive.read(targets[key].lstrip('/'))
        assert page.parent.extract_image(export['xref'])['image'] == pic, ('PDF recompressed an image', nr)
        actual = deck_rect(page, export['bbox'])
        assert max(abs(a-b) for a, b in zip(rectangle(item), actual)) < 1.2, ('Picture changed size', nr)
        if 'capture' in item:
            key = item['capture']
            original = (BLITZ.parent if key.startswith('blitz/') else EVIDENCE) / (key + '.jpg')
            if key in FUNDED_CAPTURES:
                assert hashlib.sha256(pic).hexdigest() == FUNDED_CAPTURES[key], ('Changed funded capture', item)
            if original.exists() or key not in FUNDED_CAPTURES or os.environ.get('DECK_EVIDENCE_DIR'):
                assert pic == original.read_bytes(), ('Changed capture', item)
            assert picture.find('p:blipFill/a:srcRect', NS) is None, 'Cropped screenshot'


def check(folder, require_film):
    manifest = json.loads((folder / 'manifest.json').read_text())
    pptx = folder / 'validated/divine-eclipse.pptx'
    report = json.loads((folder / 'stage/validation.json').read_text())
    assert report['finalSha256'] == hashlib.sha256(pptx.read_bytes()).hexdigest()
    assert report['presentationLayout']['finding_count'] == 0
    assert report['presentationLayout']['speaker_notes_slides_checked'] == 12
    check_sources(manifest)
    check_printed_notes(folder, manifest)
    with ZipFile(pptx) as archive, pdf.open(pptx.with_suffix('.pdf')) as document:
        assert len(document) == len(manifest) == 12
        check_attachment(folder, document, manifest)
        assert len([k for k in archive.namelist() if k.endswith('.fntdata')]) == 3
        themes = [k for k in archive.namelist() if re.search(r'/theme/theme\d+\.xml$', k)]
        assert themes and all(ET.fromstring(archive.read(k)).get('name') == 'War of the Pantheons' for k in themes)
        for page, data in zip(document, manifest):
            check_notes(archive, data)
            check_page(archive, page, data)
    word_count = sum(len(c.split()) for d in manifest for c in d['notes']['cues'])
    count = sum(len(slide['media']) for slide in manifest)
    links = sum('url' in item for slide in manifest for item in slide['items'])
    assert (count, links) == (17, 11)
    print(f'Verified 12 slides, both typefaces, {count} pictures, {links} links and {word_count} cue words.')
    verify_film(require_film)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('revision', nargs='?')
    parser.add_argument('--allow-pending-film', action='store_true')
    args = parser.parse_args()
    if not __debug__:
        raise RuntimeError('Use Python without optimization to keep checks active.')
    if args.revision:
        check(ROOT / '.work/deck' / args.revision, not args.allow_pending_film)
    else:
        check_released(not args.allow_pending_film)
