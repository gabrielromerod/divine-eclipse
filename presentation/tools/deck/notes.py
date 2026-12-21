"""Package the same UTF-8 speaker notes inside the PDF and alongside it."""
from __future__ import annotations

import argparse
import json
import textwrap
from pathlib import Path

import pymupdf as pdf

ATTACHMENT = 'speaker-notes.txt'


def speaker_notes(manifest):
    lines = ['Divine Eclipse · War of the Pantheons', 'Solana Blitz v11 · Speaker notes and sources']
    for slide in manifest:
        title = next(item['text'] for item in slide['items'] if item['role'] == 'Title')
        heading = f"Slide {slide['index']:02}    {' '.join(title.split())}"
        lines.extend(['', '', heading, '─' * len(heading)])
        for key, label in [('cues', 'Notes'), ('sources', 'Sources')]:
            lines.extend(['', label])
            for point in slide['notes'][key]:
                lines.append(textwrap.fill(point, 88, initial_indent='• ', subsequent_indent='  ',
                                           break_long_words=False, break_on_hyphens=False))
    return ('\n'.join(lines) + '\n').encode('utf-8')


def write_notes_copy(pdf_path):
    """Read back the saved PDF to preserve the exact attachment bytes."""
    with pdf.open(pdf_path) as document:
        assert document.embfile_names() == [ATTACHMENT]
        pdf_path.with_name(ATTACHMENT).write_bytes(document.embfile_get(ATTACHMENT))


def check_notes_copy(document):
    assert document.embfile_names() == [ATTACHMENT]
    raw = document.embfile_get(ATTACHMENT)
    copy = Path(document.name).with_name(ATTACHMENT)
    assert copy.read_bytes() == raw, f'{copy} differs from the PDF attachment.'
    return raw


def attach(folder):
    manifest = json.loads((folder / 'manifest.json').read_text(encoding='utf-8'))
    source = folder / 'stage/projection.pdf'
    destination = folder / 'validated/divine-eclipse.pdf'
    with pdf.open(source) as document:
        assert len(document) == len(manifest) == 12 and not document.embfile_names()
        assert not destination.exists()
        item = document.embfile_add(ATTACHMENT, speaker_notes(manifest),
                                    desc='Slide-by-slide speaker notes and sources')
        document.xref_set_key(item, 'Subtype', '/text#2Fplain')
        # PyMuPDF's high-level save always sets UseAttachments for a document
        # with attachments. The underlying MuPDF writer preserves the original
        # PageMode, leaving the entire first slide visible on open.
        options = pdf.mupdf.PdfWriteOptions()
        options.do_preserve_metadata = 1
        pdf.mupdf.pdf_save_document(pdf.mupdf.PdfDocument(document.this), str(destination), options)
    write_notes_copy(destination)


def check_attachment(folder, document, manifest):
    raw = check_notes_copy(document)
    assert raw == speaker_notes(manifest), 'Attached cues or sources differ from the slide notes.'
    assert raw.decode('utf-8').count('\nSlide ') == len(manifest)
    # Verify the actual PDF attachment leaves every audience-facing page and
    # clickable area unchanged, including the two relative file links.
    with pdf.open(folder / 'stage/projection.pdf') as original:
        assert len(original) == len(document) == 12
        assert original.pagemode == document.pagemode
        assert original.get_toc() == document.get_toc()
        for before, after in zip(original, document, strict=True):
            assert before.rect == after.rect and before.get_text() == after.get_text()
            assert before.get_links() == after.get_links(), ('Changed links', before.number + 1)
            assert before.get_pixmap(dpi=96).samples == after.get_pixmap(dpi=96).samples, (
                'Attachment changed the projection', before.number + 1)
    print('Verified identical attached and standalone notes for 12 slides. All pixels and links match the projection.')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('folder', type=Path)
    args = parser.parse_args()
    attach(args.folder)
