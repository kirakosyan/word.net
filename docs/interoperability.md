# Interoperability, typography and import

Version 1.6.2 includes the 1.6.0 typography, layout and template-format profiles
and two subsequent import patches. The [published release](https://github.com/kirakosyan/word.net/releases/tag/v1.6.2)
and [combination matrix](roadmap-138-source-matrix.json) identify the platform
and document boundaries.

## 1.5.0 release profile

Version 1.5.0 introduced the bounded roadmap #102 additions. See the
[release notes](releases/1.5.0.md) and [capability matrix](roadmap-102-capability-matrix.json)
for supported combinations and their runtime qualification. Further compatibility
work is planned in [roadmap #138](https://github.com/kirakosyan/word.net/issues/138).

## 1.4.0 roadmap #99 profile

Version 1.4.0 extends the 1.3.0 profiles with the bounded changes in
[roadmap-99-implementation.md](roadmap-99-implementation.md): direct HTML/ODT PDF export,
chart binding, scalar fields, structural comparison and qualified layout/native/object
combinations. The [1.4.0 release notes](releases/1.4.0.md) record compatibility and
qualification requirements. Earlier release receipts below remain historical evidence.

## Released 1.3.0 profile

Release 1.3.0 adds `Typography.ExtendedBidi`, `Typography.Devanagari`, caller `Fonts.MathFamily` and qualified ordinary native tagged/UA output. Earlier typography exclusions below describe the legacy profile; the new opt-in subset, exact language/font requirements and remaining combination rejections are specified in [P2 objects and typography](p2-objects-typography.md).

Bucket 4 merged in PR #37 as `44c9e3629f95ed2c984a325a384174303550cb53`, completing #20, #21, #22, #23, #25, #26 and #27 within the profiles below. These APIs are
included in published 1.2.0; see the [release evidence](release-1.2.0-readiness.md).
Earlier package and PR qualifications retain their historical scope.
The [architecture decision](interoperability-design.md) preceded implementation.

## Supported matrix and deployment

At the 1.2.0 checkpoint the converter had 36 directed Word exchanges: the original
28, two HTML exports, two HTML imports and four RTF exchanges. The published 1.5.0
profile has 40 enabled directions; see the [roadmap #99 profile](roadmap-99-implementation.md).
`DocumentFormat.Rtf` is appended;
existing enum values and constructors remain. `WordDocument.Load` accepts HTML/RTF;
`Save` writes RTF. Public additions match all five target frameworks and contain no
provider types. XPS remains output-only.

HTML, RTF, PDF tagging and outlined SVG are managed and offline. PNG, PDF input/OCR
and opt-in typography require matching `wordnet.Ocr` and native assets. No font
or resource discovery, Office automation, script execution or implicit fetching occurs.
Configure options/collections before concurrent calls. Input/output staging, caller
stream ownership, Strict losses and cancellation contracts remain. Native calls have
cooperative checkpoints; host isolation supplies hard deadlines and RSS limits.

## 1.7.0 import and preview changes

`WordConverter.CanPreview` and editing sessions use the same reader list, including DOTX, ODT and OTT. SVG uses managed layout. PNG requires `wordnet.Ocr`. Direct conversion still uses the [format pair table](../README.md#supported-formats). Managed, untagged PDF 1.7 draws single underline, strike and RGB run shading on ordinary horizontal text, including wrapped lines and cells. Native typography, tagged/archive combinations and XPS retain their separate limits.

A DOCX HYPERLINK field with an absolute HTTP, HTTPS or mailto address may carry a simple bookmark switch with up to 256 letters, digits, underscores, hyphens or periods. An external address keeps its fragment. Ambiguous targets and local-only HYPERLINK fields receive a link loss. Ordinary internal Word hyperlink anchors remain separate. The accepted-state reader removes deleted rows before indexing surviving headers and cells. Deletion with vertical merges or protected row controls fails explicitly.

## Safe HTML input

HTML `hidden`, `display:none`, and `visibility:hidden` or `collapse` omit subtrees before normal content mapping. Conflicting overrides and unsupported visibility selectors can stop conversion. These rules cover the simple CSS profile only. Supply a sanitized visible copy for private material. The importer does not compute a full browser cascade. Direct container text shares paragraph styling, white-space preservation includes inline and table-cell boundaries, linked images keep their target, and each caption becomes content immediately before its table.

`HtmlInputOptions.Images` maps exact, case-sensitive resource names to copied
`TemplateImage` values. Data PNG/JPEG base64 images are also accepted. Other images
produce a loss and alternative-text fallback. CSS resource functions/imports,
external stylesheets, scripts, events, frames and active objects never execute/load.

HTML5 recovery uses AngleSharp without a browsing context. Editable paragraphs,
headings, inline bold/italic/underline/strike, fonts/sizes/colors/backgrounds, links,
nested lists and merged/nested tables are mapped through the shared model. Ordinary
whitespace collapses across inline boundaries; `pre`/`pre-wrap` retain it.
Simple compound tag/class/id selectors use specificity, source order and important
precedence; inline declarations otherwise win. Font properties inherit. Inline backgrounds
paint nested text through transparent children until the nearest block; a nearer opaque
background overrides them. Explicit nonempty image alt text overrides a decorative caller
resource; explicit empty alt and a decorative resource with no element alt remain artifacts.

Lengths use 72 pt/in, 96 px/in, cm/mm and font-relative em. Font-size percentages are
relative to inherited size; table/cell percentages use their containing width.
Table widths, cell padding/shading and image physical sizes retain supported geometry.
Named/hex RGB colors and the documented simple selector subset are bounded; browser
layout, flex/grid, positioned CSS, advanced selectors and unsupported declarations
produce `Html.Css` losses. Stylesheets, declarations, matching work, DOM depth/nodes,
decoded images and aggregate bytes are admitted before mapping.

```csharp
var converter = new WordConverter();
var options = new ConversionOptions(FidelityMode.BestEffort);
options.HtmlInput.Images.Add("logo", new TemplateImage(pngBytes, 72, 36, "Company logo"));
using var html = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(
    "<h1>Invoice</h1><p>Amount <b>42.50</b></p><img src='logo' alt='Company logo'>"));
using var word = new MemoryStream();
converter.Convert(html, word, DocumentFormat.Html, DocumentFormat.Docx, options);
```

## RTF exchange

The own RTF 1.9.1 byte reader/writer handles escaped delimiters, signed UTF-16
Unicode escapes and fallback counts, declared single-byte ANSI code pages, run and
paragraph appearance, first-level list definitions, non-nested basic tables and
PNG/JPEG hex/binary pictures with physical goals. Group state/numeric arguments,
Unicode expansion, lists/fonts/colors, binary/picture bytes and output are bounded.
Word-style repeated row definitions are accepted only after complete cells with identical
edges; nested/incomplete/mismatched definitions fail. Word `shppict` PNG/JPEG containers
retain the primary raster once and skip the adjacent redundant `nonshppict` fallback.
A fallback without a supported primary reports a loss. Cell terminators end the final
paragraph; explicit empty final paragraphs are retained.

Unknown controls/destinations, OLE, linked objects, field execution, unsupported
picture scale/table offsets, nested lists/tables and cell merges are omitted or
flattened with `Rtf.*` diagnostics. DBCS byte runs and Symbol character mapping are
outside this profile. Special charset bytes retain their Latin-1 code values with an
`Rtf.FontCharset` loss in BestEffort/Lenient; Strict rejects atomically. Unicode escapes
retain their specified values without a symbol-font mapping. Cached field
results can remain visible, but instructions never execute. This is an interchange
subset, not complete historical RTF fidelity. Use `CanConvert` for format pairs.
Independent LibreOffice-produced input and a separate LibreOffice reader qualify
editable Unicode, emphasis, lists/tables and image frames; round trips are supplementary.

## Optional Arabic typography

Set `options.Typography.Enabled = true` and supply appropriate static TrueType
Arabic faces through `options.Fonts.Sources`. Regular, bold and italic requests need
matching faces. Fallback covers complete grapheme clusters; Unicode marks and
surrogate pairs are never separated into fallback characters. The first native
profile accepts BMP Arabic, Latin, decimal digits, combining marks and common
punctuation in horizontal ordinary text paragraphs. Source DOCX `bidi`/HTML `dir`
and `Typography.Direction` determine base direction. Source alignment remains physical.

HarfBuzz supplies glyph IDs, UTF-16 clusters, advances and mark offsets. Bounded own
TrueType decoding preserves signed deltas, implied half points and composite
transforms without executing hinting. PDF and SVG use actual shaped outlines.
PDF includes embedded-font invisible word carriers with UTF-16BE ActualText; Unicode
extraction and word searches retain marks. Search highlights have word granularity.
Extractors can insert layout line breaks between visually reordered carriers; remove
those layout breaks when comparing a single logical source line.

```csharp
var options = new ConversionOptions();
options.Typography.Enabled = true;
options.Typography.Direction = TextDirection.Auto;
options.Fonts.Sources.Add(FontSource.FromFile("Noto Sans Arabic", callerArabicFontPath));
byte[] pdf = new WordConverter().ConvertToPdf(docxBytes, options);
```

The managed Latin path is unchanged when this option is absent. Native token length
is capped at 16,384 UTF-16 units, glyph work defaults to one million per layout pass,
font bytes/outline points/path operations use aggregate admission budgets, and
composite cycles/depth/expansion are checked before path access. Native faces/fonts,
buffers and per-call caches are disposed. Concurrency shares no mutable native state.

Directional embedding/isolate controls, ambiguous style changes within joined Arabic
words, other scripts/supplementary characters, fields/bookmarks/notes/drawings/tabs,
justified/distributed native text, vertical text and words wider than their column
are rejected explicitly. The bounded bidi algorithm covers the qualified simple
strong/number/neutral runs; it does not implement every Unicode bracket/embedding
case. Indic shaping, CJK line breaking and hyphenation remain separate follow-ups.
Native typography with tagged/PDF-UA, PDF/A output or XPS is explicitly unsupported in this
increment. English-only OCR is unchanged.

<a id="unreleased-source-east-asian-line-breaking"></a>
### 1.6.0 profile: East Asian line breaking

The 1.6.0 #165 profile adds `Typography.EastAsianLineBreak` with `Japanese`,
`SimplifiedChinese` and `TraditionalChinese` selections. `None` is the default
and preserves the existing layout. The initial managed profile uses the same
Unicode 17 default UAX #14 rules for all three selections, including conservative
small-kana/nonstarter handling; it does not claim complete language-specific
tailoring. It intersects break opportunities with extended grapheme boundaries,
keeps ordinary and nonbreaking spaces in the logical text, and never splits an
unbreakable span merely to make it fit.

The current profile renders ordinary left-aligned, single-run body paragraphs to
untagged PDF 1.7, without selected pages, stories or columns. The selected font
must cover the complete run; configure an appropriate caller-supplied face.
Existing family substitutions operate at run
granularity and retain their diagnostics; per-glyph fallback is not qualified.
Native shaping, combining marks, emoji/supplementary characters, zero-width and
word-joiner controls, tables, images, fields, links, vertical text and accessible
or archival output are rejected. An unbreakable span wider than the column fails
with `Layout.LineBreakWidth`. The existing bounded local English hyphenation
dictionary can be selected for admitted mixed text, subject to its own limits and
search-geometry diagnostic.

Independent LibreOffice measurements match the tested plain Japanese and traditional
Chinese samples within 0.5 points. Japanese punctuation differs by up to 1.2 points,
and a simplified Chinese sample wraps `123.45` differently, moving glyphs by up to
44.7 points horizontally and 16.01 vertically. The original tolerances are unchanged.
`Layout.EastAsianPunctuationReference` and `Layout.EastAsianMixedReference` reject
the affected cases in Strict and warn in BestEffort/Lenient. An initial test using
CID-keyed CFF Noto faces also failed in the existing CFF converter; the qualified
fixtures are independently converted TrueType subsets and that CFF limitation stays open.
The [testing record](testing.md) describes the conformance data and independent
controls for this profile.

```csharp
var options = new ConversionOptions(FidelityMode.BestEffort);
options.Typography.EastAsianLineBreak = EastAsianLineBreakLanguage.Japanese;
options.Fonts.Sources.Add(FontSource.FromFile("Noto Sans CJK JP", callerFontPath));
```

<a id="unreleased-source-local-dictionary-hyphenation"></a>
### 1.6.0 profile: local dictionary hyphenation

The 1.6.0 #164 profile accepts a caller-supplied `HyphenationLexicon` for explicitly
selected `en` or `en-US`. Entries contain ASCII letters and internal break
markers, for example `ex-tra-or-di-nary`; the immutable lexicon copies entries
and never discovers or downloads a dictionary. It admits at most 25,000 words
and 1 MiB of ASCII entries. `HyphenationOptions` controls minimum prefix and
suffix lengths, consecutive hyphenated lines, and aggregate lookup/candidate work.
The default null lexicon leaves existing output unchanged.

The initial profile admits only plain left-aligned or justified one-run body paragraphs on a
single physical page in ordinary managed PDF. It rejects selected-page, native,
tagged, archival, preview, multicolumn, structured-owner, tabs/manual breaks, authored soft-hyphen,
unbreakable overlong-token and multipage combinations. A visible font-outline
hyphen is excluded from searchable text; a single invisible text carrier retains
the original word. The carrier's search highlight covers the first line rather
than both visible fragments. BestEffort/Lenient report
`Hyphenation.SearchGeometry`, and Strict rejects that loss before output is copied.
Justified lines also report `Hyphenation.JustificationApproximation`: the tested
LibreOffice reference differs by 0.58 points in one word origin and 2.26 points
in the following line's top position, above the unchanged 0.5-point tolerance.
Independent readers, dictionary points, font-outline checks and corruption
controls are recorded in the [observation](measurements/roadmap-138-hyphenation-reference.json).
This does not qualify arbitrary dictionaries, scripts, paragraph owners or full
#164 acceptance.

```csharp
var options = new ConversionOptions(FidelityMode.BestEffort);
options.Hyphenation.Dictionary = new HyphenationLexicon("en-US", new[] { "ex-tra-or-di-nary" });
```

## Semantic PDF and PDF/UA-1

`Pdf.Accessibility = PdfAccessibility.Tagged` exports source heading/P, list
L/LI/Lbl/LBody, table/TR/TH/TD, Figure/Alt and Link relationships. Actual page MCIDs,
parent-tree entries and annotation OBJRs map back to source order through wrapping
and pagination. Header/footer furniture, repeated table headers, decorative images
and drawing rules are artifacts. Simple column-header scope and horizontal cell
spans are supported; explicit complex vertical-merge associations are outside UA-1.

Set `Pdf.Language` explicitly to the document language using a supported BCP 47 language[-Script][-Region] tag and supply the source
title, a heading hierarchy starting at level one without upward skips, meaningful image alt text and marked column-header rows. `TemplateImage` has
an additive five-argument constructor with `decorative: true` and empty alt. DOCX
preserves the decorative extension; HTML `alt=''` explicitly marks decoration.
Missing alt is different from explicit decoration. Language runs are not inferred;
this initial profile assumes the caller-specified document language applies throughout.

`PdfAccessibility.PdfUa1` requires those semantics even under BestEffort. It rejects
unsupported notes/text boxes, missing link relationships/destinations, vertically
merged tables and, in the released profile, combination with PDF/A. Native
typography requires its separately qualified profile. Ordinary PDF/PDF-A
remain the defaults. Tagged mode reports missing semantics; tags alone do not establish
UA compliance. Generated REF/PAGEREF/TOC links, repeated-header links and decorative-image
links without a source Link relationship omit the annotation with `Pdf.LinkSemantics`
in Tagged BestEffort/Lenient; Strict and UA-1 reject before copying output. Their visual
content remains. Parent-tree keys are sorted across page and annotation entries.
Only the bounded authored profile has independent UA-1 qualification.

```csharp
WordDocument document = WordDocument.Create();
document.Title = "Invoice";
document.AddParagraph("Invoice", headingLevel: 1);
document.AddParagraph("Amount due: 42.50");
var options = new ConversionOptions();
options.Pdf.Accessibility = PdfAccessibility.PdfUa1;
options.Pdf.Language = "en-US";
using var output = new MemoryStream();
document.Save(output, DocumentFormat.Pdf, options);
```

The tagged serializer buffers bounded generated tokens, discovers actual page and
annotation references, appends sequential structure objects and rewrites offsets.
It reimplements the public token-writer interface for final xref; there is no private
reflection or guessed object-ID range. UTF-16BE hex preserves accessible descriptions.

<a id="unreleased-source-anchor-ordered-text-boxes"></a>
### 1.6.0 profile: anchor-ordered text boxes

The 1.6.0 #154 profile adds `PdfTextBoxReadingOrder.AnchorOrder` as an explicit caller
choice for tagged PDF and PDF/UA-1. The default `Reject` keeps the existing
profile. An admitted unrotated, unlinked text box must be the only meaningful
item in its own ordinary body paragraph, anchored at that paragraph with
top-and-bottom wrapping on a one-column page. It may contain ordinary text
paragraphs and supported links. The structure tree places its content at the
source anchor without duplicating it; page selection rebuilds the relevant
page and link associations. The caller is responsible for choosing this order.

Authored text-box descriptions and titles are retained in editable DOCX but
remain outside this semantic profile; other destinations report
`Shape.TextBoxAlternative` when they cannot retain them. Notes, mixed or cell/story
owners, linked/rotated/fitted boxes, native typography and arbitrary placement or
wrapping remain outside this increment. The [independent observation](measurements/roadmap-138-accessible-box-reference.json)
checks veraPDF, source order, page/annotation ParentTree mappings and corruption
controls. It does not establish screen-reader or live Word behavior, published
package availability or complete #154 acceptance.

```csharp
options.Pdf.Accessibility = PdfAccessibility.PdfUa1;
options.Pdf.TextBoxReadingOrder = PdfTextBoxReadingOrder.AnchorOrder;
```

<a id="unreleased-source-accessible-vector-figures"></a>
### 1.6.0 profile: accessible vector figures

The 1.6.0 #155 profile adds `PdfOptions.VectorSemantics` for tagged PDF and PDF/UA-1.
The default `Reject` preserves the previous behavior. `DescribedAtAnchor`
requires a nonempty authored description on every admitted vector and places a
Figure with that alternative at its source anchor in the logical structure.
`Decorative` explicitly declares all admitted vectors decorative, requires each
to have no authored description, and marks their paint as artifacts. Neither
policy infers an author's intent. Separate vector titles are rejected.

The bounded profile admits the existing unrotated line, ellipse, rounded rectangle,
rectangle, triangle and diamond geometry. Each vector must be the sole item in an
ordinary top-level body paragraph on a one-column page, unlayered and anchored to
the paragraph with top-and-bottom wrapping and zero vertical offset. Figure fill
and stroke share one semantic owner; page selection removes omitted owners. The
explicit text-box anchor-order profile can be selected for separate paragraphs in
the same document. Native typography, notes, histories, groups, adjustments,
rotations, cell/story owners and arbitrary placement remain outside this increment.
The separately selected tagged archival profile below admits these bounded vector
cases. Unsupported or hidden vectors cannot be silently omitted from
accessible output, even under Lenient. The [independent observation](measurements/roadmap-138-accessible-vectors-reference.json)
records structure, geometry, schema and PDF/UA checks; it does not establish
screen-reader or live Word behavior, published-package availability, or full #155
acceptance.

```csharp
options.Pdf.Accessibility = PdfAccessibility.PdfUa1;
options.Pdf.VectorSemantics = PdfVectorSemantics.DescribedAtAnchor;
```

<a id="unreleased-source-general-angle-text-boxes"></a>
### 1.6.0 profile: general-angle text boxes

The 1.6.0 #160 profile preserves the signed DrawingML rotation value, in units of 1/60000
degree, on editable rectangular DOCX text boxes. In ordinary managed PDF, XPS
and SVG previews, the frame and supported content rotate around the frame center;
the axis-aligned bounds of the four transformed corners determine page admission
and wrap exclusion. Text stays selectable in PDF/XPS, and admitted inline PNG/JPEG
pixels remain embedded rather than flattening the box into an image. A safe PDF
link retains its target; its hit rectangle encloses the transformed content and
therefore includes extra area for a non-cardinal angle. XPS link loss follows the
existing destination diagnostic.

This is a diagnosed non-strict profile. In five independently authored samples,
LibreOffice 24.2.7.2 rotated the frame but positioned the box text horizontally;
the PDF/XPS/SVG output instead rotates that text with the frame.
The measured origin differences of 31–52 points exceed the unchanged 0.5-point
comparison tolerance. `Shape.RotationReference` makes this disagreement explicit:
Strict rejects the new arbitrary-angle cases and the new rotated image/link
combinations before publishing output; BestEffort/Lenient render with a warning.
Non-cardinal PDF links additionally report `Shape.RotatedLinkBounds`. This is an
independent reference disagreement, not a determination of Microsoft Word behavior.

The simple managed paragraph profile admits unanchored, untransformed inline
images and safe links when autofit is off. Bounded text-only shrink-to-fit keeps
its existing minimum-size and work limits. Fitted images/links, flipped boxes,
upright text intent, transformed linked chains, nested structured content,
native shaping, tagged and archival output are unsupported or diagnosed under
their existing fidelity rules. Rotated boxes whose frame or stroke extends beyond
the physical page are rejected. The [testing record](testing.md) describes the
reference measurements and controls.

<a id="unreleased-source-linear-gradients"></a>
### 1.6.0 profile: linear gradients

The 1.6.0 #162 profile preserves anchored, unrotated `ellipse`, `roundRect`, `rect`,
`triangle` and `diamond` shapes with an explicit linear fill. A gradient has two
to eight strictly increasing stops from 0 to 100000, an explicit cardinal angle
of 0, 90, 180 or 270 degrees, and opaque RGB colors or untransformed `accent1`
through `accent6` colors resolved from a complete retained local theme. Editable
DOCX keeps the stop positions, angle, scaling flag and admitted theme references.
The existing solid RGB stroke profile can be used separately.

Managed ordinary PDF uses clipped axial shading, XPS uses a clipped linear brush,
and SVG preview uses a vector gradient. Each extends its first and last color
beyond the endpoint stops and interpolates the encoded sRGB components linearly.
Duplicate or unordered stops are rejected rather than reordered. Aggregate source
and expanded paint-work limits apply across repeated pages and layout passes: at
most 4,096 total stops, with 512 bytes of expansion budget per stop. PDF also
limits the product of physical pages and shading resources to 4,096, with 4,096
bytes of expansion budget per resulting resource; both budgets are checked against
`MaximumExpandedBytes`. There is no remote theme or color lookup. When a local theme remaps an accent to a different color, the
editable mapping survives and managed output uses that mapping; LibreOffice instead
rendered the original accent in the independent reference. Strict rejects this
unqualified difference and BestEffort/Lenient report `Shape.GradientThemeMapping`.
Unsupported angles, transformations, color effects, alpha, groups,
and tagged, archival or native output remain outside this profile. Strict and
editable sessions reject unsupported vectors; ordinary BestEffort/Lenient can
omit them only with a diagnostic. The [independent observation](measurements/roadmap-138-gradients-reference.json)
records format structure, sampled colors, clipping and the corrected XPS-rendering
failure. Live Word validation and broader #162 acceptance remain open.

<a id="unreleased-source-tagged-archival-pdf"></a>
### 1.6.0 profile: tagged archival PDF

The 1.6.0 #156 profile adds `PdfConformance.PdfA2a`, which requires the explicit
`PdfAccessibility.PdfUa1` profile, document language and title. It embeds the
document fonts, an archive output intent, PDF/A-2a and PDF/UA-1 identification
in one XMP packet, and the existing logical structure and annotation ownership.
Both the archive and accessibility rules must pass: archive validation alone does
not prove reading order or accessibility. Existing ordinary PDF, PDF/A-2b and
ordinary PDF/UA options and defaults remain separate.

The tested managed subset includes ordinary headings, paragraphs, simple tables,
links and described/decorative alpha images; supported chart/equation alternatives;
and separately opted-in text boxes and vectors at their bounded anchors. Mixing positioned
drawings with charts/equations, notes, native typography and unqualified owners or
placements reject before output is copied. Source-semantic requirements and loss
diagnostics still apply. Independent validators and structure checks are recorded
in the [observation](measurements/roadmap-138-accessible-archive-reference.json);
they do not certify arbitrary documents, screen-reader behavior, live Word, public
packages or complete #156 acceptance.

```csharp
options.Pdf.Conformance = PdfConformance.PdfA2a;
options.Pdf.Accessibility = PdfAccessibility.PdfUa1;
options.Pdf.Language = "en-US";
```

## Physical pages and previews

`Pdf.Pages.Add(new PageRange(first, last))` selects one-based physical source pages,
inclusive, ascending, nonoverlapping and in range. Empty means all pages. Complete
layout happens first, retaining source PAGE/NUMPAGES, section parity and displayed
labels; destinations/outlines map to included pages. Missing/excluded destinations
produce a loss; the UA profile requires valid included link destinations.

`WordConverter.RenderPages` accepts readable input and returns immutable copied
`PagePreview` bytes, source physical identity, label and point/pixel dimensions.
`PreviewOptions` selects pages, SVG/PNG, DPI 36–600 and an aggregate pixel limit.
SVG 1.1 contains self-contained outlined, non-selectable text, escaped XML and data
images. PNG uses an internally staged selected-page PDF and optional native rasterizer.
Bounds apply to all preview dimensions at the selected DPI, not only PNG. Crop/rotation,
image frames, aspect ratio, actual ink and aggregate bytes are checked. Raster intermediates
omit annotations, so links to other source pages do not create preview destination losses.
Font parsing, decoded outlines and SVG paths are cached across pages within each render
call; unique glyphs consume the outline budget once. New glyphs and aggregate output
retain their admission bounds; concurrent calls do not share mutable caches.

```csharp
var selection = new PreviewOptions { Format = PreviewFormat.Png, Dpi = 144 };
selection.Pages.Add(new PageRange(2, 3));
using var source = new MemoryStream(docxBytes);
DocumentPreview preview = new WordConverter().RenderPages(source, DocumentFormat.Docx, selection);
foreach (PagePreview page in preview.Pages)
    File.WriteAllBytes($"page-{page.SourcePage}.png", page.GetBytes());
```

<a id="unreleased-source-preview-layout-snapshots"></a>
### 1.6.0 profile: preview layout snapshots

The 1.6.0 source for #167 can attach an immutable snapshot to the same `RenderPages`
layout used for the selected preview pages. Configure `PreviewOptions.Layout` to
enable it. `MaximumFragments` bounds the number of positioned items (1–100,000),
and the conversion expanded-byte and cancellation limits also apply. Text is absent
by default; `IncludeText = true` explicitly returns the emitted item text.

```csharp
var options = new PreviewOptions { Layout = new LayoutSnapshotOptions { MaximumFragments = 5000 } };
DocumentPreview rendered = new WordConverter().RenderPages(source, DocumentFormat.Docx, options);
foreach (LayoutFragment fragment in rendered.Layout!.Fragments)
    if (fragment.Source != null && fragment.Bounds != null)
        Console.WriteLine($"{fragment.Source}: page {fragment.Page}, x={fragment.Bounds.X}, y={fragment.Bounds.Y}");
```

For simple top-level managed body paragraphs without fields, controls, lists,
bookmarks, notes, images, text boxes or objects, `Source` identifies the paragraph
using the same part/path form as diagnostics. `Bounds` is the union of measured
glyph boxes in points with the origin at the page's upper-left corner. One source
paragraph can yield several fragments or pages. The item order is the layout's
emitted order, not a semantic reading-order promise. `ExtendsOutsidePage` reports
page-boundary overflow; it is not a general clipping analysis. Source identities
are valid for the captured source revision and are not permanent across edits.

The snapshot also maps ordinary paragraphs in direct, rectangular body-table
cells from `word/document.xml`. For these items, `CellSource` identifies the
containing source `w:tc`, while `Source` still identifies the paragraph. Bounds
describe the emitted glyphs, not the cell rectangle. Repeated header fragments on
different pages retain the same source-cell location. Source identities are tied
to the inspected document bytes; neither a changed document nor a different
conversion configuration can reuse them as a promise of identical geometry.
Merged, nested or structurally wrapped cells, explicitly sized row heights,
controls and other unqualified owners remain outside this cell profile. Cell-owner
inspection is bounded by the expansion budget and 100,000 work items.
In the [independent comparison](measurements/roadmap-138-layout-cells-reference.json),
the short table's glyph origins differ from a pinned-font LibreOffice rendering
by at most 0.11 point. A longer repeated-header table preserves page count and text
order but differs by 0.81 and 0.45 point on its two pages, above the unchanged
0.25-point glyph-origin tolerance. This reference difference remains open; the
snapshot describes the emitted preview and is not a cross-editor fidelity guarantee.

For admitted DOCX body and simple-cell text, `RunSource` can identify the direct
`w:r` containing one `w:t` that produced a fragment. `Source` remains the paragraph;
the fragment bounds describe emitted glyphs, not necessarily the entire run. A run
can produce several fragments or pages. The identity is omitted when runs are
coalesced for rendering, a run is wrapped or has multiple text elements, different
XML namespaces make a source path ambiguous, or its owner and geometry are
otherwise unqualified. Capturing these identities does not
change the rendered preview; the same snapshot size and privacy limits apply.
The [independent run comparison](measurements/roadmap-138-layout-runs-reference.json)
checks source paths and PDF/SVG glyph ink. Its two direct body runs agree with the
pinned-font office reference within 0.1 point. The table-cell and following
hyperlink positions differ by 5.5 and 5.95 points, respectively, exceeding the
unchanged 0.25-point tolerance in that historical observation. A later
[plain fixed-table correction](document-fidelity.md#unreleased-source-plain-fixed-table-geometry)
passes the same comparison at the unchanged tolerance. A later follow-up covers
partially specified margins and their table/cell ownership. A later small-grid
uniform-border subset is compared separately; other bordered tables and placements
retain unresolved differences.

An untransformed inline raster image in a direct `word/document.xml` body
paragraph containing only that image can also expose `ObjectSource` for its source
`w:drawing`. Its `Bounds` describe the image frame emitted by that preview;
`Source` still identifies the paragraph. This profile excludes linked or wrapped
owners, mixed content, anchored, cropped, tiled, rotated or flipped images,
unsupported transformations, image effects and placeholder images. Alternative
text is not included in the snapshot. Image-owner inspection shares the same
bounded work and expansion budget. Source locations identify the captured revision
and are not stable editing identities.
The [independent image observation](measurements/roadmap-138-layout-images-reference.json)
checks source identity, image pixels and the frame against PDF and SVG output. In
the included specimen with omitted inline distances LibreOffice places the image
9.05 points farther right, outside the unchanged 0.5-point tolerance. Setting all
four distances explicitly to zero makes the horizontal positions agree in the
contrast; default handling and cross-editor placement remain unresolved.

Only positioned items are listed. Unqualified owners, transformed/native text,
fields and generated items return null bounds with an `UnavailableReason`, and
`HasUnmappedGraphics` reports non-text shapes without pretending to locate them.
Other run, cell, object, note and story identities, arbitrary clipping, review displays and
cross-edit identity remain open; requesting a detached review-display snapshot
fails explicitly. The [independent observation](measurements/roadmap-138-layout-snapshot-reference.json)
checks two simple paragraphs against font outlines, SVG and PDF. Issue #167
tracks the remaining inspection requirements.

## Digital PDF reconstruction

`PdfImport.ReconstructLayout = true` opts into known one/two/three-column horizontal
LTR prose, baseline/indent paragraph grouping, complete axis-aligned ruled grids and
supported PNG/JPEG illustrations. Set `PdfImport.Columns` explicitly; this does not
claim arbitrary column discovery. Editable cells preserve measured column widths;
text/images are assigned once. First-line and hanging indents remain in one paragraph,
and adjacent same-size/bold/italic glyphs become compact editable runs with line breaks.
Spacing is assigned after ordering all flow blocks, including table leading gaps and
inline-image fallback heights. Page-relative anchors share an existing flow paragraph.
Orthogonal image frames retain supported position,
rotation/flip and dimensions. Element/grid-search/pixel/byte work is bounded.

Forms, rotated/bidi text, borderless tables, shear/clipping and ambiguous grids use
diagnosed fallback; no original editable structure is invented. Diagnostic confidence
is a geometric heuristic. Vertical flow/pagination around columns and tables remains
approximate and reports `Pdf.ReconstructionFlow`. All PDF imports retain the
`Pdf.Reconstruction` loss. Scanned pages still require explicit English OCR; enabling
reconstruction does not bypass that requirement. The original import default remains.

## OCR metadata

Set `OcrMetadata.Enabled = true` alongside explicitly provisioned English OCR.
`ConversionResult.OcrPages` is empty by default. Immutable page/word/line/paragraph
regions expose uncalibrated provider confidence, polygon/AABB and nullable UTF-16 spans
into `OcrPage.Text`. That canonical editable body text uses LF within paragraphs and
one LF between paragraphs; `DocumentTextStart` counts canonical body text across
mixed digital/OCR pages. Later editing or lossy export can change those offsets.
Unmapped regions have null starts/zero length and a diagnostic.

Coordinates are top-left points, 72/inch, on the original displayed page/crop/rotation
plane before OCR correction, rather than raw unrotated PDF user-space coordinates.
Only the winning recognition candidate retains TSV. Its actual rotation, deskew and
translated canvas transforms are inverted before clipping to the original raster and
scaling to page dimensions. Default budgets are 50,000 regions and 4 MiB estimated
metadata, further constrained by expansion limits. Native text/TSV buffers are freed
before immutable results escape. Ordinary diagnostics never include recognized body
text. Confidence is not calibrated accuracy; no handwriting or new OCR language is added.

## Independent evidence and limits

Run `dotnet run --project examples/WordNet.Interoperability -- artifacts/sample` for
a self-contained HTML → editable Word/RTF, PDF/UA and SVG example.
See [testing](testing.md) for exact build/runtime evidence and commands. Authored
fixtures and pinned font hashes/licenses are in `Fixtures/Interoperability`.
Independent ReportLab ground truth, LibreOffice, MuPDF, HarfBuzz/FontTools/FriBidi and
pinned veraPDF supplement schema and regression tests. Qualification on Linux x64
does not qualify Windows/ARM64, actual Framework 4.6.2, Word/Aspose, Android/macOS or
trimming/AOT. No universal accessibility, browser, typography or PDF recovery claim follows.
