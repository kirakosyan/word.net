# Binary Word profile

The DOC adapter implements a bounded subset of Microsoft's published
[MS-DOC specification](https://learn.microsoft.com/en-us/openspecs/office_file_formats/ms-doc/).
OpenMcdf handles the compound container; wordnet owns the format mapping.

## Retained content

- Main-story text in Unicode and compressed Windows-1252 pieces.
- Paragraph boundaries, tabs, manual line breaks and headings 1–6.
- Physical left, center and right paragraph alignment (`sprmPJc80`), including cells
  and supported style inheritance. Other justification forms produce diagnostics.
- Bold and italic runs, paragraph/character style inheritance and direct Boolean
  overrides, including the four MS-DOC toggle operands.
- Absolute half-point font sizes, RGB and indexed colors; simple decimal/bullet lists
  with up to nine levels and supported start overrides.
- Next-page sections, page dimensions/orientation/margins, paragraph spacing/indents,
  page-break-before and keep controls.
- Top-level editable tables, up to 63 physical cells per row, and contiguous repeating
  header rows. Multiple cell paragraphs, horizontal/vertical spans and non-splitting row
  flags are retained. Absolute preferred widths, unequal cell widths and per-side padding are
  retained; missing geometry uses an equal-width fallback.
- Inline PNG/JPEG encoded bytes and physical dimensions through PICF/OfficeArt BLIPs.
  See the [image profile](document-fidelity.md) for bounds and unsupported transforms.
- Paragraph and character formatting across multiple 512-byte formatting pages.
  Import also handles supported piece modifiers and indirect table properties.

The writer creates Word 97 compound documents with a stylesheet, text piece table,
character and paragraph formatting pages, and their indexes. It emits a final paragraph
outside tables, as required by the format. Adjacent tables need a separating paragraph.

## Explicit limits

DOC import still requires `FidelityMode.BestEffort`: arbitrary typography, borders,
shading and advanced properties are outside the semantic model.
`Doc.Formatting` reports this on every import. Unknown properties receive additional
grouped diagnostics. Output reports loss of code semantics and interactive hyperlinks.

Development source reads automatically referenced footnotes and endnotes, preserving
their body anchors, paragraphs and supported run formatting in PDF and editable DOCX.
The reader uses consecutive decimal numbering per note type and reports
`Doc.NoteNumbering`. Custom reference symbols and hidden or field-contained
references are rejected. The input indexes follow
[MS-DOC footnotes](https://learn.microsoft.com/en-us/openspecs/office_file_formats/ms-doc/f7e96a05-aad7-4acb-a06d-bfa430ac1fcc).

Nested tables fail explicitly. Invalid merges or content in continuation cells fail
instead of dropping content. Dense row formatting that exceeds a DOC formatting page
fails explicitly. Hidden text is omitted with a diagnostic; field display text is
retained for unsupported field instructions. Supported default, first and even
header/footer stories are imported by section. Comments, text-box stories, OLE objects
and revision history remain outside the binary profile. Encryption is rejected. Binary output currently
diagnoses loss of image alternative text, custom label styling and unsupported effects.

The parser validates range order, page bounds, record sizes, style references/cycles,
indirect-property recursion, table terminators and row/cell counts. Parsing failures
leave destination streams untouched. Bounds do not constitute a process-memory sandbox.

## Independent verification

The test corpus includes Word 97 table files from Apache POI, a file exercising indirect
table properties, a merged table, and plain/styled/layout documents independently
written by Apache POI 5.4.1. Provenance and hashes are in the fixture READMEs.

`eng/DocInteropCheck.java` checks exported heading style, bold/italic runs, three table
rows, two cells per row, cell text and the repeating header through Apache POI 5.4.1.
With Java 11+ and Apache `poi`, `poi-scratchpad` 5.4.1 and their Maven dependencies in
an external `jars` directory:

```sh
java -cp "jars/*" eng/DocInteropCheck.java rich.doc
java -cp "jars/*" eng/DocInteropCheck.java --generate-plain tests/wordnet.Conversion.Tests/Fixtures/apache-poi/empty.doc plain.doc
java -cp "jars/*" eng/DocInteropCheck.java --generate-emphasis tests/wordnet.Conversion.Tests/Fixtures/apache-poi/empty.doc poi-emphasis.doc
java -cp "jars/*" eng/DocInteropCheck.java --generate-alignment tests/wordnet.Conversion.Tests/Fixtures/apache-poi/simple-table.doc poi-alignment.doc
java -cp "jars/*" eng/DocInteropCheck.java --check-alignment aligned.doc
java -cp "jars/*" eng/DocInteropCheck.java --generate-appearance tests/wordnet.Conversion.Tests/Fixtures/apache-poi/empty.doc poi-appearance.doc
java -cp "jars/*" eng/DocInteropCheck.java --check-fidelity fidelity.doc tests/wordnet.Conversion.Tests/Fixtures/color-grid.png
```

Create `rich.doc` by converting this Markdown through DOCX to DOC using the public
`WordConverter` API and best-effort mode:

```markdown
# A heading

Plain **bold** and *italic*.

| Name | Value |
| --- | --- |
| Alpha | One |
| Beta | Two |
```

The verifier deliberately uses POI's paragraph-based table access: its default table
iterator assumes a newer table-depth convention and misses legacy Word 97 tables.
This check is structural interoperability, not a Microsoft Word rendering check.
The alignment checker expects three paragraphs containing `Align`, with physical
left, center and right alignment in that order. The mapping follows the published
[paragraph property values](https://learn.microsoft.com/en-us/openspecs/office_file_formats/ms-doc/484822ee-a9d9-4af4-8423-29fda67a6a58).

The fidelity checker expects the synthetic blue 18-point title, a 120/240-point table,
a decimal list starting at three with a nested bullet, and the 80×40-pixel color-grid
image displayed at 120×60 points. It independently reads these values and image bytes.

`--generate-layout` adds original paragraph geometry and margins to the Apache template.
`--check-layout-corpus` validates exported `layout-corpus.docx` converted to DOC: two
portrait/landscape sections, paragraph spacing/indents, a wide cell with two editable
paragraphs, and vertical start/continuation flags. Section records and merge flags follow
the published [section properties](https://learn.microsoft.com/en-us/openspecs/office_file_formats/ms-doc/46c3ec54-53ff-4c0a-b0d6-07ad15d2546e),
[PlcfSed](https://learn.microsoft.com/en-us/openspecs/office_file_formats/ms-doc/68a959a6-11e0-4f3e-9a99-76ca8cc4dddc)
and [TCGRF](https://learn.microsoft.com/en-us/openspecs/office_file_formats/ms-doc/11bf5b1c-943f-421d-bbf3-39088cd1b8dd) definitions.
