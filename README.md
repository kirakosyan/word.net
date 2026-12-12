# wordnet

[![NuGet version](https://img.shields.io/nuget/v/wordnet?style=flat-square&logo=nuget&label=NuGet)](https://www.nuget.org/packages/wordnet)
[![NuGet downloads](https://img.shields.io/nuget/dt/wordnet?style=flat-square&label=downloads)](https://www.nuget.org/packages/wordnet)
[![Build and tests](https://img.shields.io/github/actions/workflow/status/kirakosyan/word.net/ci.yml?branch=main&style=flat-square&label=build)](https://github.com/kirakosyan/word.net/actions/workflows/ci.yml)
[![MIT license](https://img.shields.io/badge/license-MIT-64748b?style=flat-square)](https://github.com/kirakosyan/word.net/blob/main/LICENSE)
[![Donate on Patreon](https://img.shields.io/badge/Donate-Patreon-FF424D?style=flat-square&logo=patreon&logoColor=white)](https://www.patreon.com/16981794/join)

**Document conversion and automation for .NET.** Create, edit and convert Word documents with local processing, bounded resource use and explicit fidelity diagnostics.

**Version 1.7.0.** Use matching versions of `wordnet`, `wordnet.Fonts` and `wordnet.Ocr`. See the [release notes](https://github.com/kirakosyan/word.net/blob/main/docs/releases/1.7.0.md) and [published releases](https://github.com/kirakosyan/word.net/releases). The [capability matrix](https://github.com/kirakosyan/word.net/blob/main/docs/roadmap-138-source-matrix.json) lists bounded feature combinations. The [1.6.2 fidelity measurements](https://github.com/kirakosyan/word.net/blob/main/docs/fidelity-1.6.2.md) record independent rendering differences. [Roadmap #138](https://github.com/kirakosyan/word.net/issues/138) tracks the remaining work.

- Convert DOC and DOCX to and from PDF, Markdown, text, EPUB, MOBI, AZW3, HTML and RTF. Export Word documents to XPS.
- Populate templates with mail-merge fields, repeated table rows, conditional content and caller-supplied images.
- Compose documents and export editable DOCX or selectable-text PDF without Microsoft Office or a remote service.
- Add optional local English OCR for scanned PDFs.
- Render managed PDF/XPS and SVG previews, with optional PNG previews and documented PDF/A-2b and PDF/UA-1 profiles.
- Inspect documents before conversion and enforce configurable resource limits with explicit fidelity diagnostics.

Windows and Linux · x64 and ARM64 · MIT licensed

[Quick start](#quick-start) · [Automation recipes](#automation-recipes) · [Supported formats](#supported-formats) · [Documentation](#documentation)

## Install

```sh
dotnet add package wordnet
```

The public namespace is `WordNet`. NuGet package and assembly names use `wordnet`.
The core package includes `wordnet.Fonts` and supports managed document export without native providers.

| Task | Core package | Additional requirements |
| --- | --- | --- |
| Create, edit and convert Word files, populate templates, read HTML or ODT | `wordnet` | Embedded Liberation, Carlito and Caladea fonts arrive through `wordnet.Fonts` |
| Export PDF or XPS, render SVG previews, read DOTX and OTT templates | `wordnet` | See the format pairs below |
| Read digital PDFs, render PNG previews or use native typography | `wordnet` | `wordnet.Ocr` |
| Extract editable text from English printed scans | `wordnet` | `wordnet.Ocr`, local Tesseract 5 and `eng.traineddata` |

For **all PDF input**, including digital PDFs, install the optional provider at the same version:

```sh
dotnet add package wordnet.Ocr
```

This provider also supplies PNG previews and optional native typography. English OCR additionally requires a local Tesseract 5 library and `eng.traineddata`.
See the [OCR setup guide](https://github.com/kirakosyan/word.net/blob/main/docs/interoperability.md) and [deployment requirements](https://github.com/kirakosyan/word.net/blob/main/docs/testing.md).

## New in 1.7.0

- Build an invoice or a numbered two-page report from C# with margins, page breaks, headers, footers, page fields, links and fixed table widths.
- [Inspect and control exports](https://github.com/kirakosyan/word.net/blob/main/docs/safe-export.md) with per-call diagnostic rules that also apply to the final writer.
- Keep accepted rows, HTML captions, links, whitespace and Windows line endings consistent. Hidden HTML subtrees are omitted. Managed PDF paints single underlines, strikethrough and RGB highlighting on ordinary text.
- Preview DOTX, ODT and OTT through the same layout used for PDF.

## Previous versions

### 1.6.3

- PDF export omits hidden DOCX text, prints endnotes in first-reference order and ignores cached page-break markers.
- Fixed tables, repeated headers and long footnotes follow the [measured Word cases](https://github.com/kirakosyan/word.net/blob/main/tests/wordnet.Conversion.Tests/Fixtures/PdfLayout/README.md). Binary DOC imports automatic footnotes and endnotes.
- Editable DOCX retains table and cell theme fills, empty glossaries and nested inline controls in ordinary headers and footers.

### 1.6.2

Preserve wrapped HTML/ebook lists, Word hyphens and Markdown character references. Accept inert EPUB chapter DOCTYPE declarations and bound HTML/Markdown parser work with cooperative cancellation. See the [patch notes](https://github.com/kirakosyan/word.net/blob/main/docs/releases/1.6.2.md) for fidelity diagnostics and limits.

### 1.6.1

Fix resource amplification in document imports, with configurable block/run/image-placement limits and bounded PDF decoding. Ordinary multipage scanned PDFs and long text inputs remain supported. See the [patch notes](https://github.com/kirakosyan/word.net/blob/main/docs/releases/1.6.1.md) for admission behavior.

### 1.6.0

- Bounded DOCX theme/table handling, typed-control ownership and creation, and selected fragment composition.
- Explicit review displays and comparison options, deeper bounded reports, cross-tab placement and conservative table formulas.
- Selected chart, vector, text-box and equation extensions with diagnostics for known reference differences.
- Bounded typography, accessible and tagged archival output profiles, DOTX/OTT identities and preview-layout inspection.
- Template inspection and a narrow in-process DOCX-to-PDF policy plan; general policy enforcement remains open.

These are bounded profiles, not blanket support for arbitrary combinations. See the [1.6.0 release notes](https://github.com/kirakosyan/word.net/blob/main/docs/releases/1.6.0.md), [source matrix](https://github.com/kirakosyan/word.net/blob/main/docs/roadmap-138-source-matrix.json) and linked feature profiles before adopting them. Use matching versions of all three packages.

### 1.5.0

- Improved DOCX defaults, paragraph marks, managed table sizing and footnote layout.
- Typed custom-property fields, deterministic numeric/date pictures, bounded nested IF fields and STYLEREF running headers.
- Opt-in checkbox, list, date and rich-text content controls with explicit local XML binding.
- Mixed and master-detail report regions, count/sum cross-tabs and caller-supplied document fragments.
- Bounded formatting revisions, whole-paragraph moves, matching-section comparison and header/footer text revisions.
- Quarter-turn and shrink-to-fit text boxes, linked box chains and editable line, ellipse and rounded-rectangle shapes.

See the [1.5.0 release notes](https://github.com/kirakosyan/word.net/blob/main/docs/releases/1.5.0.md) and [capability matrix](https://github.com/kirakosyan/word.net/blob/main/docs/roadmap-102-capability-matrix.json) for migration guidance and supported combinations. The 1.5.0 drawing extensions require ordinary managed fixed output; tagged/archive PDF and native typography combinations remain outside that earlier profile. Use matching versions of all three packages.

## Quick start

This .NET 8 or 10 example allows font substitution and blocks other warnings. It stages a PDF beside the destination before replacing the existing file.

```csharp
using System;
using System.IO;
using System.Threading;
using WordNet;

using var source = File.OpenRead("input.docx");
using var staged = new MemoryStream();
using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(30));

var options = new ConversionOptions(
    FidelityMode.BestEffort,
    maximumInputBytes: 16 * 1024 * 1024,
    maximumOutputBytes: 32 * 1024 * 1024,
    maximumPages: 100)
{
    LossPolicy = ConversionLossPolicy.AllowOnly("Font.Substituted")
        .AlsoReject("Field.UnsupportedUsedCachedResult")
};

var converter = new WordConverter();
ConversionResult result = await converter.ConvertAsync(
    source, staged, DocumentFormat.Docx, DocumentFormat.Pdf,
    options, cancellation.Token);

foreach (ConversionDiagnostic diagnostic in result.Diagnostics)
    Console.WriteLine($"{diagnostic.Code}: {diagnostic.Message}");

string output = Path.GetFullPath("output.pdf");
string temporary = Path.Combine(Path.GetDirectoryName(output)!, Path.GetRandomFileName());
using (var file = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write))
    staged.WriteTo(file);
try { File.Move(temporary, output, overwrite: true); }
finally { File.Delete(temporary); }
```

Strict mode is the default and rejects detected unsupported features before copying output. Best effort retains supported content and reports losses. Lenient mode additionally approximates documented layout problems. Malformed input, resource limits, cancellation and I/O errors can still fail in every mode.

For DOCX byte arrays, `ConvertToPdf` and `ConvertToHtml` offer in-memory shortcuts with overloads that return diagnostics.

DOC and PDF import always report formatting or reconstruction loss and require best effort or lenient mode. Use `Inspect` / `InspectAsync` for preflight diagnostics, source locations, font mappings and optional fixed-page layout. `CanConvert` describes format pairs; it does not guarantee support for every feature in a document.

See [conversion usage](https://github.com/kirakosyan/word.net/blob/main/docs/interoperability.md) and [diagnostics](https://github.com/kirakosyan/word.net/blob/main/docs/diagnostics.md).

## Automation recipes

`WordDocument` provides bounded creation, editing, composition and template sessions:

```csharp
using System.IO;
using WordNet;

WordDocument document = WordDocument.Create();
document.SetPageMargins(60, 72, 60, 72);
document.SetHeader(new[] { new DocumentText("Quarterly report") });
document.SetFooter(new[] { new DocumentText("Page "), DocumentText.PageNumber(),
    new DocumentText(" of "), DocumentText.PageCount() });
document.AddParagraph("Summary", headingLevel: 1);
document.AddParagraph("Completed 18 projects this quarter.");
document.AddPageBreak();
document.AddFixedTable(new[] { new[] { "Region", "Projects" }, new[] { "North", "18" } },
    new[] { 250d, 140d }, firstRowIsHeader: true);
document.AddParagraph(new[] { DocumentText.Hyperlink("Project site", "https://example.org/projects") });

using var output = new MemoryStream();
document.Save(output, DocumentFormat.Docx);
File.WriteAllBytes("report.docx", output.ToArray());
```

From a source checkout, one command generates a complete invoice and a two-section report, each as editable DOCX and PDF:

```sh
dotnet run --project examples/WordNet.Automation -c Release -- artifacts/automation-sample
```

The sample also writes `created-invoice` and `created-report` as both DOCX and PDF using only C# inputs. The template invoice includes repeated line items, a caller-provided logo, optional payment terms and totals calculated in application code. The report includes a summary table, header/footer and page fields refreshed during PDF layout. Both recipes print load, edit and save diagnostics and stage conversions before replacing files.

See the [recipe instructions](https://github.com/kirakosyan/word.net/blob/main/examples/WordNet.Automation/README.md) and [editing and template guide](https://github.com/kirakosyan/word.net/blob/main/docs/editing-and-templates.md) for syntax, limits and expected losses.

To populate an existing template containing a `MERGEFIELD Customer` field:

```csharp
using System;
using System.IO;
using WordNet;

var options = new ConversionOptions(FidelityMode.BestEffort);
using var template = File.OpenRead("template.docx");
WordDocument document = WordDocument.Load(
    template, DocumentFormat.Docx, out ConversionResult loadResult, options);
foreach (ConversionDiagnostic diagnostic in loadResult.Diagnostics)
    Console.WriteLine($"{diagnostic.Code}: {diagnostic.Message}");

DocumentEditResult mergeResult = document.Merge(new { Customer = "Example Company" });
foreach (ConversionDiagnostic diagnostic in mergeResult.Diagnostics)
    Console.WriteLine($"{diagnostic.Code}: {diagnostic.Message}");

using var output = new MemoryStream();
ConversionResult result = document.Save(output, DocumentFormat.Docx);
foreach (ConversionDiagnostic diagnostic in result.Diagnostics)
    Console.WriteLine($"{diagnostic.Code}: {diagnostic.Message}");

File.WriteAllBytes("letter.docx", output.ToArray());
```

Templates use caller-supplied data and images. They do not execute arbitrary code or fetch remote resources.

## Supported formats

Word means DOC and DOCX. `WordConverter.CanPreview(format)` identifies inputs with a document reader. Preview and editing sessions accept those formats subject to provider and content requirements. Check `converter.CanConvert(from, to)` for direct conversion pairs. XPS is output-only.

| Format | Implemented profile |
| --- | --- |
| DOCX ↔ DOC | Editable text, styles, lists, tables and supported raster drawings; binary DOC retains a documented subset |
| PDF ↔ Word | Managed selectable-text PDF export; digital text/simple raster import and optional English OCR |
| Markdown / text ↔ Word | Unicode text, headings, emphasis, links, lists and supported pipe tables; formatting losses are diagnosed |
| HTML ↔ Word | UTF-8 HTML5, bounded CSS, nested lists/tables, merged cells, embedded raster images and safe links |
| RTF ↔ Word | Bounded Unicode/code-page text, emphasis, paragraphs, basic lists/tables and PNG/JPEG |
| EPUB ↔ Word | EPUB package/spine reading and EPUB 3 writing with the supported XHTML/CSS/image subset |
| MOBI / AZW3 ↔ Word | Unencrypted MOBI 6 and standalone KF8 profiles; no DRM or hybrid containers |
| Word → XPS | Positioned text, embedded fonts, raster images and shared fixed-page layout |
| DOCX ↔ ODT | Bounded ODF 1.3 text/styles/lists/masters/tables/inline PNG/JPEG; explicit feature/style losses |
| DOTX ↔ DOCX / ODT / OTT | Bounded Word template content. DOTX also exports directly to PDF and XPS |
| OTT ↔ ODT / DOCX | Bounded ODF template content. OTT also exports directly to PDF |
| HTML / ODT → PDF | Direct bounded reader-to-layout pipeline; supported text, lists, tables, images and page settings |

The shared layout profile includes section geometry, wrapping and pagination, table widths/merges/repeated headers, bounded drawings, notes and page fields. Optional profiles cover Arabic typography, semantic PDF/UA and previews. These capabilities have specific combination and fidelity limits.

PDF import reconstructs editable content; it does not recover arbitrary original tables, styles or pagination. OCR targets English printed text, with optional rotation/deskew and known two-column reading order. Handwriting is outside the profile.

Password encryption/decryption and DOCX/PDF digital signatures are not implemented and are excluded from the current roadmap at the owner's request. Password-protected input and signed-document workflows remain unsupported; no confidentiality, signature-validity or signer-trust utility is provided. Release 1.3.0 implements the bounded chart/equation subset described above; advanced charts and general mathematical layout remain unsupported. Default DOCX loads render revisions in their accepted state with diagnostics; Strict rejects revision/comment loss. The merged opt-in review profile preserves its declared subset separately. Complete Word pagination parity and arbitrary drawing/CSS behavior are not guaranteed.

See the [fidelity profile](https://github.com/kirakosyan/word.net/blob/main/docs/document-fidelity.md), [DOC subset](https://github.com/kirakosyan/word.net/blob/main/docs/doc-format.md) and [interoperability guide](https://github.com/kirakosyan/word.net/blob/main/docs/interoperability.md).

## English OCR

Add matching `wordnet.Ocr`, then provide a local **Tesseract 5 C API library** and
a directory containing `eng.traineddata`. Native dependencies must match the application
process architecture. Configure `EnglishOcrOptions` with absolute data-directory and
native-library paths, and pass it to `ConversionOptions(englishOcr: ...)`.

On Linux, provision `libtesseract5`, `libfontconfig1` and usable fallback fonts.
On Windows, supply the absolute Tesseract DLL path. Recognition runs locally; models
are never downloaded during conversion. Orientation correction, two-column prose order
and word/line confidence metadata are optional; confidence is not an accuracy guarantee.

See [OCR setup and tests](https://github.com/kirakosyan/word.net/blob/main/docs/testing.md#reproduce-locally),
[the prerequisite script](https://github.com/kirakosyan/word.net/blob/main/eng/prepare-ocr-tests.ps1)
and [OCR metadata](https://github.com/kirakosyan/word.net/blob/main/docs/interoperability.md#ocr-metadata).
Tesseract and language data are supplied by the host, not included in the NuGet package.

## Frameworks and platforms

The library targets `net462`, `net472`, `netstandard2.0`, `net8.0` and `net10.0` with matching public APIs.

| Target | Qualification and requirements |
| --- | --- |
| .NET 8 / .NET 10 | Native Windows/Linux x64 and ARM64 conversion/OCR source and package suites |
| .NET Framework 4.7.2+ | Windows x64; actual 4.7.2 requires the legacy JIT configuration below; 4.8.1 tested with default settings |
| .NET Framework 4.6.2 asset | Builds and executes on Framework 4.8.1; actual 4.6.2 execution remains unqualified |
| .NET Standard 2.0 | Portable fallback with explicit asset-consumption checks on modern .NET |
| Android / macOS | Deferred; no release support claim |

Applications running on **actual Framework 4.7.2 x64** must configure the legacy JIT, preserving existing binding redirects:

```xml
<configuration>
  <runtime>
    <useLegacyJit enabled="1" />
  </runtime>
</configuration>
```

The library cannot configure its host runtime. Compilation and package compatibility are separate from runtime qualification. See [minimum-runtime requirements](https://github.com/kirakosyan/word.net/blob/main/docs/minimum-runtime-qualification.md) and [build-specific test evidence](https://github.com/kirakosyan/word.net/blob/main/docs/testing.md).

## Streams and resource limits

Caller streams remain open. Reading and writing begin at their current positions; output is not truncated. Supply distinct streams and a fresh destination.

Output is staged inside the converter. Parsing, fidelity and admission-limit failures leave caller output untouched; cancellation or I/O errors during final copying can leave partial output. Opening a destination with `File.Create` already truncates it, which is why the quick start stages in memory first.

Defaults bound input to 16 MiB, output to 32 MiB, expansion to 64 MiB, ZIP entries to 1,024, characters to four million, nesting to 64 and pages to 1,000. The 1.6.1 source also bounds imported paragraphs/tables/notes to 131,072, run allocations to 262,144 and image placements to 10,000. Expansion budgets cover aggregate PDF document streams, per-page PDF image decoding, encoded image resources and repeated DOC property work. These are admission checks, not hard CPU/RSS limits. Async methods use async stream I/O; parsers, renderers and most native calls execute synchronously.

Package XML entities and DTDs are prohibited. EPUB chapters accept inert DOCTYPE declarations and predefined HTML character references; DTDs are never loaded and custom entities are rejected. HTML depth and Markdown link-work checks also run during parsing. Conversion does not execute scripts/macros or fetch remote resources. For untrusted workloads and hard deadlines, use [isolated hosting](https://github.com/kirakosyan/word.net/blob/main/docs/hosting.md).

## Build and test

Install the pinned SDK from [global.json](https://github.com/kirakosyan/word.net/blob/main/global.json), plus .NET 8/10 runtimes. Provision local OCR prerequisites in the same PowerShell process that launches tests:

```powershell
./eng/prepare-ocr-tests.ps1
dotnet restore wordnet.sln --locked-mode
dotnet build wordnet.sln -c Release --no-restore
dotnet test tests/wordnet.Conversion.Tests -c Release -f net8.0 --no-build --no-restore
dotnet test tests/wordnet.Conversion.Tests -c Release -f net10.0 --no-build --no-restore
dotnet format wordnet.sln --verify-no-changes --no-restore
./eng/pack.ps1
```

Linux requires Tesseract, fontconfig and the documented fonts. Run Framework tests only on a compatible Windows host. See [testing](https://github.com/kirakosyan/word.net/blob/main/docs/testing.md) for full prerequisites and platform limits, and the [comparison harness](https://github.com/kirakosyan/word.net/blob/main/docs/comparison.md) for 24 independently authored business fixtures and office-reference measurements.

## Documentation

| Guide | Contents |
| --- | --- |
| [Usage](https://github.com/kirakosyan/word.net/blob/main/docs/interoperability.md) | Conversion, OCR and configuration examples |
| [Editing and templates](https://github.com/kirakosyan/word.net/blob/main/docs/editing-and-templates.md) | Creation, editing, composition and merge controls |
| [Architecture](https://github.com/kirakosyan/word.net/blob/main/docs/architecture.md) | Engine boundaries, providers and resource contracts |
| [Diagnostics](https://github.com/kirakosyan/word.net/blob/main/docs/diagnostics.md) | Fidelity reports and preflight remediation |
| [Testing](https://github.com/kirakosyan/word.net/blob/main/docs/testing.md) | Build/test setup, independent validation and platform evidence |
| [Comparison harness](https://github.com/kirakosyan/word.net/blob/main/docs/comparison.md) | Reproducible corpus and optional licensed reference comparisons |
| [Initial 1.5.0 fidelity measurements](https://github.com/kirakosyan/word.net/blob/main/docs/fidelity-138-initial.md) | Released-source/public-package measurements, retained failures and outstanding controls |
| [Implementation plan](https://github.com/kirakosyan/word.net/blob/main/docs/implementation-plan.md) | Delivered work and remaining scope |
| [Release notes](https://github.com/kirakosyan/word.net/blob/main/docs/releases/1.7.0.md) | Version scope, qualification and publication gates |
| [Release procedure](https://github.com/kirakosyan/word.net/blob/main/docs/releasing.md) | Package qualification and manual publishing |
| [Contributing](https://github.com/kirakosyan/word.net/blob/main/AGENTS.md) | Engineering and validation requirements |

## License and support

[MIT](https://github.com/kirakosyan/word.net/blob/main/LICENSE) · Copyright © 2026 Armen Kirakosyan.

Implementation uses independently authored code, published specifications and appropriately licensed dependencies. See [third-party and font notices](https://github.com/kirakosyan/word.net/blob/main/THIRD_PARTY_NOTICES.md).

Report bugs and feature requests through [GitHub Issues](https://github.com/kirakosyan/word.net/issues).
To support development, [donate on Patreon](https://www.patreon.com/16981794/join).
