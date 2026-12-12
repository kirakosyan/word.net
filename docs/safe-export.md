# Export a document for review

For .NET 8 or 10, install `wordnet` and import `WordNet`. For digital or scanned PDF input or PNG previews, also install the matching `wordnet.Ocr`. [Deployment requirements](interoperability.md) cover native libraries and local language data. The example below takes a DOCX and produces a PDF with managed layout.

## Check content, fonts and output before replacing a file

The example allows a font substitution and rejects all other warnings. It also rejects two informational events. Adjust the exact codes to your workflow. Use Strict for documents where every recognized loss must stop the export.

```csharp
using System;
using System.IO;
using WordNet;

static void Export(string inputPath, string pdfPath)
{
    var options = new ConversionOptions(FidelityMode.BestEffort)
    {
        LossPolicy = ConversionLossPolicy.AllowOnly("Font.Substituted")
            .AlsoReject("Html.HiddenContent", "Field.UnsupportedUsedCachedResult")
    };
    // Optional example for a face you have rights to use and embed
    // using var font = File.OpenRead("ExampleSans-Regular.ttf");
    // options.Fonts.Sources.Add(new FontSource("Example Sans", font));

    using var source = File.OpenRead(inputPath);
    var converter = new WordConverter();
    var check = converter.Inspect(source, DocumentFormat.Docx, DocumentFormat.Pdf,
        options, includeLayout: true);
    foreach (var item in check.Diagnostics)
        Console.WriteLine($"{item.Code} ({item.Count}) {item.Message}");
    foreach (var face in check.Fonts)
        Console.WriteLine($"{face.RequestedFamily} -> {face.ResolvedFamily}");
    if (check.WouldRejectPolicy)
        throw new InvalidOperationException(string.Join(", ", check.PolicyRejections));

    source.Position = 0;
    string path = Path.GetFullPath(pdfPath);
    string temporary = Path.Combine(Path.GetDirectoryName(path)!, Path.GetRandomFileName());
    using (var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write))
    {
        try
        {
            var saved = converter.Convert(source, output, DocumentFormat.Docx,
                DocumentFormat.Pdf, options);
            foreach (var item in saved.Diagnostics) Console.WriteLine(item.Code);
            output.Flush(flushToDisk: true);
        }
        catch
        {
            output.Dispose();
            File.Delete(temporary);
            throw;
        }
    }
    try { File.Move(temporary, path, overwrite: true); }
    finally { File.Delete(temporary); }
}
```

Use distinct input and output paths. Reopen a nonseekable source from the same immutable bytes after inspection. Check the actual conversion result too. The policy still runs when a writer finds a new problem. A stream copy can fail partway through, so stage in the destination directory and replace the file only after a successful close. File replacement semantics depend on the filesystem.

## Choose the review decision explicitly

For a supported DOCX with tracked changes, use the editing session below instead of direct conversion. Inspect comments and resolve them explicitly before a non-Word export. A retained comment blocks PDF export. Keep the original file. The accepted view removes deleted text and rows.

```csharp
using var source = File.OpenRead("reviewed.docx");
var reviewed = WordDocument.Load(source, DocumentFormat.Docx,
    new ReviewLoadOptions(), out var loaded, new ConversionOptions());
foreach (var item in loaded.Diagnostics) Console.WriteLine(item.Code);
var current = reviewed.CreateReviewView(ReviewDecision.Accept);
using var staged = new MemoryStream();
var saved = current.Save(staged, DocumentFormat.Pdf);
```

## Recover from common findings

| Code | Action |
| --- | --- |
| `Revisions.Accepted` | Inspect the original in review mode. Choose acceptance or rejection before exporting. |
| `Html.HiddenContent` or `Html.Visibility` | Check the intended visible copy. Remove drafts and simplify visibility rules before import. |
| `Link.UnsupportedTarget` | Supply an absolute HTTP, HTTPS or mailto target. Keep bookmarks simple. |
| `Font.Substituted` or `Font.MissingGlyph` | Register licensed faces for each requested weight and slant. Recheck coverage and pagination. |
| `Text.Formatting` or `Text.TableStructure` | Use DOCX when recipients need editable formatting, cells or clickable targets. |
| `Pdf.ImageAlternativeText` | Choose an appropriate [tagged PDF profile](interoperability.md) or keep the editable DOCX. |

[Full diagnostic reference](diagnostics.md) · [Creating reports and editing templates](editing-and-templates.md)
