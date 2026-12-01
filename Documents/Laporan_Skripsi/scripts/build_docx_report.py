# -*- coding: utf-8 -*-
"""
Generator Dokumen Resmi Microsoft Word (.docx) & Gabungan Markdown (Bab 1–Bab 4)
Format standar skripsi Indonesia: A4, Margin 4-3-3-3 cm, Times New Roman 12 pt, spasi 1,5.
"""

from pathlib import Path
import re
from docx import Document
from docx.shared import Cm, Pt, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_ALIGN_VERTICAL
from docx.oxml import OxmlElement, parse_xml
from docx.oxml.ns import qn, nsdecls

BASE_DIR = Path(__file__).resolve().parents[1]
CHAPTER_FILES = [
    BASE_DIR / "Bab_01_Pendahuluan.md",
    BASE_DIR / "Bab_02_Tinjauan_Pustaka.md",
    BASE_DIR / "Bab_03_Metodologi_dan_Perancangan.md",
    BASE_DIR / "Bab_04_Hasil_dan_Pembahasan.md",
]
MERGED_MD = BASE_DIR / "Laporan_Lengkap_Bab1_Bab4.md"
OUT_DOCX = BASE_DIR / "Laporan_Skripsi_Bab1_Bab4.docx"


def write_merged_markdown():
    cover = (
        "# LAPORAN PENELITIAN / SKRIPSI (BAB 1 – BAB 4)\n\n"
        "**Judul Proyek:** *Under the Same Sky (Tokimemo TA)* — Perancangan dan Implementasi *Serious Game* Simulasi Adaptasi Sosiokultural Mahasiswa Indonesia di Tiongkok Berbasis Data Survei dan SQLite pada Unity 6  \n"
        "**Penulis:** Dio Stania Adinata (`[NIM]`)  \n"
        "**Program Studi / Fakultas:** `[PROGRAM STUDI]` — `[NAMA UNIVERSITAS]`  \n"
        "**Pembimbing:** `[NAMA DOSEN PEMBIMBING]`  \n"
        "**Versi Dokumen:** 2 Desember 2026\n\n"
        "---\n\n"
    )
    parts = [cover]
    for cf in CHAPTER_FILES:
        parts.append(cf.read_text(encoding="utf-8").strip())
        parts.append("\n\n---\n\n")
    MERGED_MD.write_text("".join(parts).rstrip("-\n ") + "\n", encoding="utf-8")
    print("Saved merged Markdown:", MERGED_MD)


def set_run_font(run, name="Times New Roman", size_pt=12, bold=False, italic=False, color=None):
    run.font.name = name
    rPr = run._element.get_or_add_rPr()
    rFonts = rPr.find(qn("w:rFonts"))
    if rFonts is None:
        rFonts = OxmlElement("w:rFonts")
        rPr.insert(0, rFonts)
    rFonts.set(qn("w:ascii"), name)
    rFonts.set(qn("w:hAnsi"), name)
    rFonts.set(qn("w:cs"), name)
    run.font.size = Pt(size_pt)
    run.bold = bold
    run.italic = italic
    if color:
        run.font.color.rgb = color


def add_inline_formatted(paragraph, text, size_pt=12, base_bold=False, base_italic=False, _top=True):
    """Recursively parse markdown inline tokens: **bold**, *italic*, `code`, [link](url), LaTeX math."""
    if _top:
        text = re.sub(r"\[([^\]]+)\]\([^\)]+\)", r"\1", text)
        replacements = [
            (r"\\times", "×"),
            (r"\\rightarrow", "→"),
            (r"\\ge\b", "≥"),
            (r"\\le\b", "≤"),
            (r"\\text\{([^}]*)\}", r"\1"),
            (r"\\operatorname\{([^}]*)\}", r"\1"),
            (r"\\Delta", "Δ"),
            (r"\\left\(", "("),
            (r"\\right\)", ")"),
            (r"\\!", ""),
            (r"\\frac\{([^}]*)\}\{([^}]*)\}", r"(\1 / \2)"),
        ]
        for pat, rep in replacements:
            text = re.sub(pat, rep, text)
        text = text.replace("$$", "").replace("$", "")

    token_pat = re.compile(r"(\*\*\*(.+?)\*\*\*|\*\*(.+?)\*\*|\*([^*\n]+?)\*|`([^`]+?)`)")
    pos = 0
    for m in token_pat.finditer(text):
        if m.start() > pos:
            r = paragraph.add_run(text[pos:m.start()])
            set_run_font(r, size_pt=size_pt, bold=base_bold, italic=base_italic)
        if m.group(2) is not None:
            add_inline_formatted(paragraph, m.group(2), size_pt=size_pt, base_bold=True, base_italic=True, _top=False)
        elif m.group(3) is not None:
            add_inline_formatted(paragraph, m.group(3), size_pt=size_pt, base_bold=True, base_italic=base_italic, _top=False)
        elif m.group(4) is not None:
            add_inline_formatted(paragraph, m.group(4), size_pt=size_pt, base_bold=base_bold, base_italic=True, _top=False)
        elif m.group(5) is not None:
            r = paragraph.add_run(m.group(5))
            set_run_font(r, name="Consolas", size_pt=max(9.5, size_pt - 1.5), bold=base_bold, italic=base_italic)
        pos = m.end()
    if pos < len(text):
        r = paragraph.add_run(text[pos:])
        set_run_font(r, size_pt=size_pt, bold=base_bold, italic=base_italic)


def set_cell_shading(cell, fill_hex):
    tcPr = cell._tc.get_or_add_tcPr()
    shd = parse_xml(f'<w:shd {nsdecls("w")} w:fill="{fill_hex}"/>')
    tcPr.append(shd)


def set_table_borders(table):
    tblPr = table._tbl.tblPr
    borders = parse_xml(
        f'<w:tblBorders {nsdecls("w")}>'
        '<w:top w:val="single" w:sz="6" w:space="0" w:color="444444"/>'
        '<w:bottom w:val="single" w:sz="6" w:space="0" w:color="444444"/>'
        '<w:insideH w:val="single" w:sz="4" w:space="0" w:color="BBBBBB"/>'
        '<w:left w:val="single" w:sz="4" w:space="0" w:color="BBBBBB"/>'
        '<w:right w:val="single" w:sz="4" w:space="0" w:color="BBBBBB"/>'
        '<w:insideV w:val="single" w:sz="4" w:space="0" w:color="BBBBBB"/>'
        '</w:tblBorders>'
    )
    tblPr.append(borders)


def add_page_number_footer(section):
    footer = section.footer
    p = footer.paragraphs[0]
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r1 = p.add_run()
    set_run_font(r1, size_pt=10)
    fld1 = parse_xml(r'<w:fldChar %s w:fldCharType="begin"/>' % nsdecls("w"))
    instr = parse_xml(r'<w:instrText %s xml:space="preserve"> PAGE </w:instrText>' % nsdecls("w"))
    fld2 = parse_xml(r'<w:fldChar %s w:fldCharType="end"/>' % nsdecls("w"))
    r1._r.append(fld1)
    r1._r.append(instr)
    r1._r.append(fld2)


def add_cover_page(doc):
    for _ in range(2):
        doc.add_paragraph()

    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = p.add_run("LAPORAN TUGAS AKHIR / SKRIPSI")
    set_run_font(r, size_pt=14, bold=True)

    p2 = doc.add_paragraph()
    p2.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p2.paragraph_format.space_before = Pt(18)
    p2.paragraph_format.space_after = Pt(18)
    p2.paragraph_format.line_spacing = 1.5
    r2 = p2.add_run(
        "PERANCANGAN DAN IMPLEMENTASI SERIOUS GAME SIMULASI ADAPTASI "
        "SOSIOKULTURAL MAHASISWA INDONESIA DI TIONGKOK BERBASIS DATA SURVEI "
        "DAN SQLITE PADA UNITY 6\n(UNDER THE SAME SKY / TOKIMEMO TA)"
    )
    set_run_font(r2, size_pt=14, bold=True)

    for _ in range(3):
        doc.add_paragraph()

    p3 = doc.add_paragraph()
    p3.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p3.paragraph_format.line_spacing = 1.5
    r3 = p3.add_run("Disusun Oleh:\n\n")
    set_run_font(r3, size_pt=12)
    r4 = p3.add_run("Dio Stania Adinata\n")
    set_run_font(r4, size_pt=12, bold=True)
    r5 = p3.add_run("NIM: [NIM]\n\nDosen Pembimbing:\n[NAMA DOSEN PEMBIMBING]")
    set_run_font(r5, size_pt=12)

    for _ in range(4):
        doc.add_paragraph()

    p4 = doc.add_paragraph()
    p4.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p4.paragraph_format.line_spacing = 1.5
    r6 = p4.add_run("[PROGRAM STUDI]\n[FAKULTAS]\n[NAMA UNIVERSITAS]\n2026")
    set_run_font(r6, size_pt=12, bold=True)


def render_markdown_table(doc, table_lines):
    rows_data = []
    for line in table_lines:
        stripped = line.strip().strip("|")
        cells = [c.strip() for c in stripped.split("|")]
        rows_data.append(cells)
    # Remove separator row (---)
    if len(rows_data) >= 2 and all(re.match(r"^:?-{2,}:?$", c.replace(" ", "")) for c in rows_data[1]):
        header = rows_data[0]
        body = rows_data[2:]
    else:
        header = rows_data[0]
        body = rows_data[1:]

    ncols = len(header)
    tbl = doc.add_table(rows=1 + len(body), cols=ncols)
    tbl.alignment = WD_TABLE_ALIGNMENT.CENTER
    set_table_borders(tbl)

    # Header row
    hdr_row = tbl.rows[0]
    trPr = hdr_row._tr.get_or_add_trPr()
    trPr.append(parse_xml(f'<w:tblHeader {nsdecls("w")}/>'))
    for j, htxt in enumerate(header):
        cell = hdr_row.cells[j]
        cell.vertical_alignment = WD_ALIGN_VERTICAL.CENTER
        set_cell_shading(cell, "D9E2F3")
        p = cell.paragraphs[0]
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.paragraph_format.space_before = Pt(3)
        p.paragraph_format.space_after = Pt(3)
        p.paragraph_format.line_spacing = 1.15
        add_inline_formatted(p, htxt, size_pt=9.5, base_bold=True)

    for i, rdata in enumerate(body):
        row = tbl.rows[i + 1]
        for j in range(ncols):
            val = rdata[j] if j < len(rdata) else ""
            cell = row.cells[j]
            cell.vertical_alignment = WD_ALIGN_VERTICAL.CENTER
            if i % 2 == 1:
                set_cell_shading(cell, "F7F9FC")
            p = cell.paragraphs[0]
            p.paragraph_format.space_before = Pt(2.5)
            p.paragraph_format.space_after = Pt(2.5)
            p.paragraph_format.line_spacing = 1.15
            # Center short numeric/status cells
            if len(val) <= 16 and any(ch.isdigit() for ch in val) or val in ("**LULUS**", "LULUS", "GAGAL"):
                p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            else:
                p.alignment = WD_ALIGN_PARAGRAPH.LEFT
            add_inline_formatted(p, val, size_pt=9.5)

    sp = doc.add_paragraph()
    sp.paragraph_format.space_before = Pt(0)
    sp.paragraph_format.space_after = Pt(6)


def parse_chapter_into_doc(doc, md_path: Path):
    doc.add_page_break()
    lines = md_path.read_text(encoding="utf-8").splitlines()
    i = 0
    embedded_images = 0
    while i < len(lines):
        line = lines[i]
        s = line.strip()

        if not s or s == "---":
            i += 1
            continue

        # Table block
        if s.startswith("|") and "|" in s[1:]:
            tlines = []
            while i < len(lines) and lines[i].strip().startswith("|"):
                tlines.append(lines[i])
                i += 1
            render_markdown_table(doc, tlines)
            continue

        # Image line: ![alt](path)
        m_img = re.match(r"^!\[([^\]]*)\]\(([^\)]+)\)$", s)
        if m_img:
            rel_path = m_img.group(2)
            img_path = BASE_DIR / rel_path
            if img_path.exists():
                p_img = doc.add_paragraph()
                p_img.alignment = WD_ALIGN_PARAGRAPH.CENTER
                p_img.paragraph_format.space_before = Pt(8)
                p_img.paragraph_format.space_after = Pt(4)
                p_img.paragraph_format.keep_with_next = True
                run_img = p_img.add_run()
                run_img.add_picture(str(img_path), width=Cm(13.8))
                embedded_images += 1
            i += 1
            continue

        # Headings
        if s.startswith("# "):
            p = doc.add_paragraph()
            p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            p.paragraph_format.space_before = Pt(0)
            p.paragraph_format.space_after = Pt(6)
            p.paragraph_format.line_spacing = 1.15
            p.paragraph_format.keep_with_next = True
            r = p.add_run(s[2:].strip())
            set_run_font(r, size_pt=14, bold=True)
            i += 1
            continue

        if s.startswith("## "):
            p = doc.add_paragraph()
            p.alignment = WD_ALIGN_PARAGRAPH.LEFT
            p.paragraph_format.space_before = Pt(14)
            p.paragraph_format.space_after = Pt(6)
            p.paragraph_format.line_spacing = 1.5
            p.paragraph_format.keep_with_next = True
            add_inline_formatted(p, s[3:].strip(), size_pt=12, base_bold=True)
            i += 1
            continue

        if s.startswith("### "):
            p = doc.add_paragraph()
            p.alignment = WD_ALIGN_PARAGRAPH.LEFT
            p.paragraph_format.space_before = Pt(10)
            p.paragraph_format.space_after = Pt(4)
            p.paragraph_format.line_spacing = 1.5
            p.paragraph_format.keep_with_next = True
            add_inline_formatted(p, s[4:].strip(), size_pt=12, base_bold=True)
            i += 1
            continue

        # Display math block $$...$$
        if s.startswith("$$") and s.endswith("$$"):
            p = doc.add_paragraph()
            p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            p.paragraph_format.space_before = Pt(6)
            p.paragraph_format.space_after = Pt(6)
            add_inline_formatted(p, s, size_pt=11.5, base_italic=True)
            i += 1
            continue

        # Bullet / numbered list
        m_ul = re.match(r"^(\s*)-\s+(.*)$", line)
        m_ol = re.match(r"^(\s*)(\d+)\.\s+(.*)$", line)
        if m_ul:
            indent_level = len(m_ul.group(1)) // 2
            p = doc.add_paragraph()
            p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
            p.paragraph_format.left_indent = Cm(0.75 + indent_level * 0.6)
            p.paragraph_format.first_line_indent = Cm(-0.4)
            p.paragraph_format.line_spacing = 1.5
            p.paragraph_format.space_after = Pt(3)
            r_bul = p.add_run("•  ")
            set_run_font(r_bul, size_pt=12)
            add_inline_formatted(p, m_ul.group(2), size_pt=12)
            i += 1
            continue

        if m_ol:
            indent_level = len(m_ol.group(1)) // 2
            p = doc.add_paragraph()
            p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
            p.paragraph_format.left_indent = Cm(0.75 + indent_level * 0.6)
            p.paragraph_format.first_line_indent = Cm(-0.55)
            p.paragraph_format.line_spacing = 1.5
            p.paragraph_format.space_after = Pt(3)
            r_num = p.add_run(f"{m_ol.group(2)}. ")
            set_run_font(r_num, size_pt=12)
            add_inline_formatted(p, m_ol.group(3), size_pt=12)
            i += 1
            continue

        # Caption lines (*Gambar ...* or **Tabel ...**)
        if s.startswith("*Gambar ") and s.endswith("*"):
            p = doc.add_paragraph()
            p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            p.paragraph_format.space_before = Pt(2)
            p.paragraph_format.space_after = Pt(10)
            p.paragraph_format.line_spacing = 1.15
            add_inline_formatted(p, s[1:-1], size_pt=10, base_italic=True)
            i += 1
            continue

        if s.startswith("**Tabel "):
            p = doc.add_paragraph()
            p.alignment = WD_ALIGN_PARAGRAPH.LEFT
            p.paragraph_format.space_before = Pt(8)
            p.paragraph_format.space_after = Pt(4)
            p.paragraph_format.line_spacing = 1.15
            p.paragraph_format.keep_with_next = True
            add_inline_formatted(p, s, size_pt=10.5)
            i += 1
            continue

        # Footnote line (*\*Catatan: ...*)
        if s.startswith("*\\*Catatan:") or s.startswith("*Catatan:"):
            p = doc.add_paragraph()
            p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
            p.paragraph_format.space_before = Pt(2)
            p.paragraph_format.space_after = Pt(8)
            p.paragraph_format.line_spacing = 1.15
            clean_note = s.strip("*").replace("\\*", "*")
            add_inline_formatted(p, clean_note, size_pt=9.5, base_italic=True)
            i += 1
            continue

        # Regular paragraph
        p = doc.add_paragraph()
        p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
        p.paragraph_format.line_spacing = 1.5
        p.paragraph_format.space_after = Pt(6)
        add_inline_formatted(p, s, size_pt=12)
        i += 1

    return embedded_images


def build_docx():
    doc = Document()

    # Configure A4 page & standard Indonesian thesis margins (4-3-3-3 cm)
    for sec in doc.sections:
        sec.page_width = Cm(21.0)
        sec.page_height = Cm(29.7)
        sec.left_margin = Cm(4.0)
        sec.top_margin = Cm(3.0)
        sec.right_margin = Cm(3.0)
        sec.bottom_margin = Cm(3.0)
        sec.different_first_page_header_footer = True
        add_page_number_footer(sec)

    # Default Normal style
    normal = doc.styles["Normal"]
    normal.font.name = "Times New Roman"
    normal.font.size = Pt(12)

    add_cover_page(doc)

    total_imgs = 0
    for cf in CHAPTER_FILES:
        total_imgs += parse_chapter_into_doc(doc, cf)

    doc.save(OUT_DOCX)
    print(f"Saved Word report: {OUT_DOCX} (paragraphs={len(doc.paragraphs)}, tables={len(doc.tables)}, embedded_images={total_imgs})")


if __name__ == "__main__":
    write_merged_markdown()
    build_docx()
