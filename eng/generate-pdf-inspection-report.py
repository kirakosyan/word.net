"""Create the synthetic mixed-table and footnote PDF regression fixture."""
import argparse
from pathlib import Path
import runpy

ooxml = runpy.run_path(str(Path(__file__).with_name("generate-fidelity-reductions.py")))
paragraph = ooxml["p"]
w = ooxml["W"]


def row(left, right, spacing, header=False):
    properties = "<w:trPr><w:tblHeader/></w:trPr>" if header else ""
    return "<w:tr>" + properties + "".join(
        '<w:tc><w:tcPr><w:tcW w:type="dxa" w:w="2900"/></w:tcPr>' + paragraph(text, spacing, size=22) + "</w:tc>"
        for text in (left, right)) + "</w:tr>"


def build(output, explicit_spacing, inherited_spacing):
    spacing = ooxml["EXPLICIT"] if explicit_spacing else ""
    table = ('<w:tbl><w:tblPr><w:tblW w:type="dxa" w:w="5800"/><w:tblLayout w:type="fixed"/></w:tblPr>'
             '<w:tblGrid><w:gridCol w:w="2900"/><w:gridCol w:w="2900"/></w:tblGrid>'
             + row("Item number", "Inspection result", spacing, header=True)
             + "".join(row(f"Part {i:03}", f"Result {i:03}", spacing) for i in range(1, 65)) + "</w:tbl>")
    body = paragraph("Maintenance inspection", spacing, size=30) + table
    body += paragraph("Signed findings", spacing, size=22).replace("</w:p>", '<w:r><w:footnoteReference w:id="1"/></w:r></w:p>')
    note = "".join(paragraph(f"Observation {i:03}", ooxml["EXPLICIT"], 20) for i in range(1, 73))
    notes = f'<w:footnotes xmlns:w="{w}"><w:footnote w:id="1">{note}</w:footnote></w:footnotes>'
    extras = {"word/footnotes.xml": notes}
    if inherited_spacing:
        extras["word/styles.xml"] = (f'<w:styles xmlns:w="{w}"><w:docDefaults><w:pPrDefault><w:pPr>'
                                     '<w:spacing w:after="160" w:line="278" w:lineRule="auto"/>'
                                     '</w:pPr></w:pPrDefault></w:docDefaults></w:styles>')
    parts = ooxml["package"](body, extras)
    ooxml["write_zip"](output, parts)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("output", type=Path)
    spacing = parser.add_mutually_exclusive_group()
    spacing.add_argument("--explicit-spacing", action="store_true")
    spacing.add_argument("--inherited-spacing", action="store_true")
    args = parser.parse_args()
    build(args.output, args.explicit_spacing, args.inherited_spacing)
