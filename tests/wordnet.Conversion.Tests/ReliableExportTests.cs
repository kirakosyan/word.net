using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using SkiaSharp;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Rendering.Skia;
using WordNet.Examples;
using Xunit;
using static WordNet.Tests.P1FieldTests;
using F = WordNet.DocumentFormat;

namespace WordNet.Tests;

// Authored examples exercise public APIs. Check OOXML, annotations, selectable text and paint independently.
public sealed class ReliableExportTests
{
    private static readonly string[] SpacedCells = { "  a   b  ", "  c  " };
    private static readonly string[] Widths = { "4900", "1400", "2600" };
    private static readonly string[][] OneCell = { new[] { "one" } };
    private static readonly XNamespace W = TestDocuments.W;
    private static CancellationToken Token => TestContext.Current.CancellationToken;
    private static ConversionOptions Best => new ConversionOptions(FidelityMode.BestEffort);
    private static byte[] Doc(string body) => TestDocuments.Docx(TestDocuments.Body(body));
    private static byte[] Bytes(string text) => Encoding.UTF8.GetBytes(text);
    private static byte[] Export(byte[] data, F from, F to, ConversionOptions? options = null)
    {
        using var input = new MemoryStream(data);
        using var output = new MemoryStream();
        new WordConverter().Convert(input, output, from, to, options ?? new ConversionOptions(), Token);
        if (to == F.Docx) Validate(output.ToArray());
        return output.ToArray();
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(1, 3)]
    [InlineData(2, 3)]
    [InlineData(0, 1)]
    public void DeletedRowsDoNotSurviveAcceptance(int index, int count)
    {
        string rows = string.Concat(Enumerable.Range(0, count).Select(i => "<w:tr><w:trPr>"
            + (i == 0 ? "<w:tblHeader/>" : "") + (i == index ? "<w:del w:id='6' w:author='A'/>" : "")
            + "</w:trPr><w:tc><w:p><w:r><w:t>" + (i == index ? "Old 350" : i == 0 ? "Rate" : "125") + "</w:t></w:r></w:p></w:tc></w:tr>"));
        byte[] data = Doc("<w:tbl><w:tblPr/><w:tblGrid><w:gridCol w:w='4200'/></w:tblGrid>" + rows + "</w:tbl><w:p><w:r><w:t>Done</w:t></w:r></w:p>");
        Validate(data);
        using var pdf = PdfDocument.Open(Export(data, F.Docx, F.Pdf, Best));
        string expected = count == 1 ? "Done" : index == 0 ? "125125Done" : "Rate125Done";
        Assert.Equal(expected, Assert.Single(pdf.GetPages()).Text);
        Assert.Equal(expected, Encoding.UTF8.GetString(Export(data, F.Docx, F.Text, Best)).Replace("\n", ""));
        using var input = new MemoryStream(data);
        WordDocument loaded = WordDocument.Load(input, F.Docx, out var result, Best, Token);
        Assert.Contains(result.Diagnostics, d => d.Code == "Revisions.Accepted");
        byte[] saved = Save(loaded, F.Docx);
        Validate(saved);
        var body = Xml(saved, "word/document.xml");
        Assert.Equal(count - 1, body.Descendants(W + "tr").Count());
        Assert.Equal(index == 0 ? 0 : 1, body.Descendants(W + "tblHeader").Count());
        Assert.Equal(count > 1, body.Descendants(W + "tbl").Any());
        Assert.Throws<NotSupportedException>(() => Export(data, F.Docx, F.Pdf));
    }

    [Theory]
    [InlineData("<p hidden>draft</p>")]
    [InlineData("<style>.hidden{display:NONE ! important}</style><p class='hidden' style='display:block'>draft</p>")]
    [InlineData("<p><span hidden=''><b>draft</b></span></p>")]
    [InlineData("<div style='display:none'><p>draft<img src='missing'></p></div>")]
    [InlineData("<style>.private {visibility:hidden!important}</style><p class='private'>draft</p>")]
    [InlineData("<table><tr hidden='false'><td>draft</td></tr><tr><td>ok</td></tr></table>")]
    public void HiddenSubtreesAreOmittedBeforeMapping(string html)
    {
        byte[] data = Bytes("<p>First</p>" + html + "<p>Last</p>");
        string expected = html.Contains("<table>") ? "FirstokLast" : "FirstLast";
        var xml = Xml(Export(data, F.Html, F.Docx), "word/document.xml");
        Assert.Equal(expected, string.Concat(xml.Descendants(W + "t").Select(e => e.Value)));
        using var pdf = PdfDocument.Open(Export(data, F.Html, F.Pdf));
        Assert.Equal(expected, pdf.GetPage(1).Text);
        using var input = new MemoryStream(data);
        Assert.Contains(new WordConverter().Inspect(input, F.Html, F.Docx, cancellationToken: Token).Diagnostics, d => d.Code == "Html.HiddenContent");
    }

    [Theory]
    [InlineData("<p hidden style='display:block'>private</p>")]
    [InlineData("<style>@media screen { p { display:none } }</style><p>private</p>")]
    [InlineData("<p style='visibility:hidden'><b style='visibility:visible'>private</b></p>")]
    [InlineData("<style>div span{display:none}</style><div><span>private</span></div>")]
    public void UnresolvedVisibilityStopsExport(string html)
    {
        Assert.Contains("Html.Visibility", Assert.Throws<NotSupportedException>(() => Export(Bytes(html), F.Html, F.Pdf, Best)).Message, StringComparison.Ordinal);
    }

    [Fact]
    public void VerticalMergeAcrossDeletedRowCannotBeSilentlyReassigned()
    {
        byte[] data = Doc("<w:tbl><w:tblPr/><w:tblGrid><w:gridCol w:w='4000'/></w:tblGrid>"
            + "<w:tr><w:trPr><w:del w:id='6' w:author='A'/></w:trPr><w:tc><w:tcPr><w:vMerge w:val='restart'/></w:tcPr><w:p/></w:tc></w:tr>"
            + "<w:tr><w:tc><w:tcPr><w:vMerge/></w:tcPr><w:p/></w:tc></w:tr></w:tbl>");
        Assert.Contains("Review.Structure", Assert.Throws<NotSupportedException>(() => Export(data, F.Docx, F.Pdf, Best)).Message, StringComparison.Ordinal);
    }

    [Fact]
    public void HiddenWordRunsStayOutOfPlainText()
    {
        byte[] data = Doc("<w:p><w:r><w:t>Public</w:t></w:r><w:r><w:rPr><w:vanish/></w:rPr><w:t>Private</w:t></w:r></w:p>");
        Assert.Equal("Public", Encoding.UTF8.GetString(Export(data, F.Docx, F.Text, Best)));
    }

    [Fact]
    public void CaptionsKeepUnitsAndLinksExactlyOnceInReadingOrder()
    {
        byte[] data = Bytes("<table><caption>Cost <a href='https://example.org/units'>SEK</a></caption>"
            + "<tr><td>Lunch<table><caption><b>Tax</b></caption><tr><td>25%</td></tr></table></td><td>140</td></tr></table>");
        byte[] bytes = Export(data, F.Html, F.Docx);
        var xml = Xml(bytes, "word/document.xml");
        Assert.Equal("Cost SEKLunchTax25%140", string.Concat(xml.Descendants(W + "t").Select(e => e.Value)));
        Assert.Equal("SEK", Assert.Single(xml.Descendants(W + "hyperlink")).Value);
        Assert.Equal(2, xml.Descendants(W + "tbl").Count());
        Assert.Single(xml.Descendants(W + "b"));
        using var pdf = PdfDocument.Open(Export(Bytes("<table><caption>Cost in SEK</caption><tr><td>Lunch</td><td>140</td></tr></table>"), F.Html, F.Pdf));
        Assert.Equal("Cost in SEKLunch140", pdf.GetPage(1).Text);
    }

    [Fact]
    public void InlineTextInheritsContainerStylesAndWhitespaceAtRunBoundaries()
    {
        var xml = Xml(Export(Bytes("<div style='color:#ff0000;font-weight:bold'>  Price <i>42</i>  USD </div>"
            + "<table><tr><td style='white-space:pre-wrap'>  a   b  </td><td><span style='white-space:pre'>  c  </span></td></tr></table>"), F.Html, F.Docx), "word/document.xml");
        var first = xml.Descendants(W + "p").First();
        Assert.Equal("Price 42 USD", first.Value);
        Assert.All(first.Descendants(W + "r"), r =>
        {
            Assert.Single(r.Descendants(W + "b"));
            Assert.Equal("FF0000", (string?)Assert.Single(r.Descendants(W + "color")).Attribute(W + "val"));
        });
        Assert.Equal(SpacedCells, xml.Descendants(W + "tc").Select(c => c.Value));
    }

    [Fact]
    public void ImageLinksAndFieldBookmarksRetainExactTargets()
    {
        const string target = "https://example.org/products#Rates";
        byte[] data = Doc("<w:p>" + Field("HYPERLINK \"https://example.org/products\" \\l \"Rates\"", "Prices") + "</w:p>");
        using var pdf = PdfDocument.Open(Export(data, F.Docx, F.Pdf));
        Assert.Equal(target, Assert.Single(pdf.GetPage(1).GetHyperlinks()).Uri);
        Assert.Equal("Prices", pdf.GetPage(1).Text);
        Assert.Contains(target, Encoding.UTF8.GetString(Export(data, F.Docx, F.Html)), StringComparison.Ordinal);
        string image = Convert.ToBase64String(File.ReadAllBytes(Path.Combine(TestDocuments.FixtureDirectory, "color-grid.png")));
        byte[] html = Bytes($"<p><a href='{target}'><img src='data:image/png;base64,{image}' alt=''></a></p>");
        byte[] docx = Export(html, F.Html, F.Docx);
        var link = Assert.Single(Xml(docx, "word/document.xml").Descendants(W + "hyperlink"));
        Assert.Single(link.Descendants(W + "drawing"));
        var relationship = Assert.Single(Xml(docx, "word/_rels/document.xml.rels").Root!.Elements(), e => (string?)e.Attribute("Id") == (string?)link.Attribute(XName.Get("id", TestDocuments.R)));
        Assert.Equal(target, (string?)relationship.Attribute("Target"));
        using var imagePdf = PdfDocument.Open(Export(html, F.Html, F.Pdf));
        Assert.Equal(target, Assert.Single(imagePdf.GetPage(1).GetHyperlinks()).Uri);
    }

    [Theory]
    [InlineData("\r\n")]
    [InlineData("\r")]
    [InlineData("\n")]
    public void CreationAndMergingNormalizeLineEndingsOnlyOnSave(string newline)
    {
        var doc = WordDocument.Create();
        string value = "A" + newline + "B";
        doc.AddParagraph(value, cancellationToken: Token);
        doc.AddParagraph(new[] { new DocumentText("C\r"), new DocumentText("\nD", new TextFormatting { Bold = true }) }, cancellationToken: Token);
        doc.AddParagraph("value", cancellationToken: Token);
        doc.Replace("value", value, cancellationToken: Token);
        using var template = new MemoryStream(Doc("<w:p>" + Field("MERGEFIELD Name") + "</w:p>"));
        var merged = WordDocument.Load(template, F.Docx, out _, cancellationToken: Token);
        merged.Merge(new { Name = value }, cancellationToken: Token);
        Assert.Equal("A\nB", Encoding.UTF8.GetString(Export(Save(merged, F.Docx), F.Docx, F.Text, Best)));
        byte[] bytes = Save(doc, F.Docx);
        Validate(bytes);
        XDocument xml = Xml(bytes, "word/document.xml");
        Assert.Equal(3, xml.Descendants(W + "br").Count());
        Assert.DoesNotContain(xml.Descendants(W + "t"), t => t.Value.Contains('\n') || t.Value.Contains('\r'));
        Assert.Equal(value, doc.Paragraphs[0].Text);
        Assert.Equal("C\r\nD", doc.Paragraphs[1].Text);
        const string expected = "A\nB\nC\nD\nA\nB";
        Assert.Equal(expected, Encoding.UTF8.GetString(Export(bytes, F.Docx, F.Text, Best)));
        Assert.Equal(expected, Encoding.UTF8.GetString(Export(Save(doc, F.Doc), F.Doc, F.Text, Best)));
    }

    [Fact]
    public async Task PolicyCollectsBlockedFindingsAndLeavesOutputUnchanged()
    {
        byte[] data = Bytes("<div hidden>draft</div><p>Public</p>");
        string[] blocked = { "Html.HiddenContent" };
        ConversionOptions options = Best;
        options.LossPolicy = ConversionLossPolicy.AllowOnly("Font.Substituted").AlsoReject(blocked);
        blocked[0] = "other";
        var converter = new WordConverter();
        using var source = new MemoryStream(data);
        DocumentInspection inspection = await converter.InspectAsync(source, F.Html, F.Docx, options, cancellationToken: Token);
        Assert.True(inspection.WouldRejectPolicy);
        Assert.False(inspection.WouldRejectStrict);
        Assert.Equal("Html.HiddenContent", Assert.Single(inspection.PolicyRejections));
        Assert.Equal(InspectionScope.Unassessed, inspection.Coverage.Serialization);
        Assert.Equal(InspectionScope.Unassessed, inspection.Coverage.Revisions);
        Assert.Equal(InspectionScope.Partial, inspection.Coverage.Content);
        using var target = new MemoryStream();
        target.WriteByte(7); source.Position = 0;
        var error = await Assert.ThrowsAsync<NotSupportedException>(() => converter.ConvertAsync(source, target, F.Html, F.Docx, options, Token));
        Assert.Contains("Html.HiddenContent", error.Message, StringComparison.Ordinal);
        Assert.Equal(new byte[] { 7 }, target.ToArray());
        var font = Bytes("<p style='font-family:MissingFace'>Visible</p>");
        using var pdf = PdfDocument.Open(Export(font, F.Html, F.Pdf, options));
        Assert.Equal("Visible", pdf.GetPage(1).Text);
        options.LossPolicy = ConversionLossPolicy.Reject("Font.Substituted");
        Assert.Throws<NotSupportedException>(() => Export(font, F.Html, F.Pdf, options));
    }

    [Fact]
    public void PolicyStopsAmbiguousLinksAndEditingCountsTargetsAcrossOperations()
    {
        byte[] data = Doc("<w:p>" + Field("HYPERLINK \"https://example.org/a#one\" \\l \"two\"", "Label") + "</w:p>");
        var options = Best;
        options.LossPolicy = ConversionLossPolicy.Reject("Link.UnsupportedTarget");
        Assert.Contains("Link.UnsupportedTarget", Assert.Throws<NotSupportedException>(() => Export(data, F.Docx, F.Html, options)).Message, StringComparison.Ordinal);
        var document = WordDocument.Create(new ConversionOptions(maximumCharacters: 32));
        var runs = new[] { DocumentText.Hyperlink("Label", "https://example.org/a") };
        document.AddParagraph(runs, cancellationToken: Token);
        Assert.Throws<InvalidDataException>(() => document.AddParagraph(runs, cancellationToken: Token));
        Assert.Equal("https://example.org/a", Assert.Single(Assert.Single(document.Paragraphs).Runs).LinkTarget);
    }

    [Fact]
    public void PolicyRejectsInheritedAndLateFindingsWithoutWriting()
    {
        var doc = WordDocument.Create(Best);
        doc.AddImage(new TemplateImage(File.ReadAllBytes(Path.Combine(TestDocuments.FixtureDirectory, "color-grid.png")), 20, 20, "Logo"), Token);
        var options = Best;
        options.LossPolicy = ConversionLossPolicy.Reject("Pdf.ImageAlternativeText", "Revisions.Accepted");
        using var output = new MemoryStream();
        Assert.Contains("Pdf.ImageAlternativeText", Assert.Throws<NotSupportedException>(() => doc.Save(output, F.Pdf, options, Token)).Message, StringComparison.Ordinal);
        Assert.Equal(0, output.Length);
        using var input = new MemoryStream(Doc("<w:p><w:ins w:id='1' w:author='A'><w:r><w:t>kept</w:t></w:r></w:ins></w:p>"));
        var loaded = WordDocument.Load(input, F.Docx, out _, Best, Token);
        Assert.Contains("Revisions.Accepted", Assert.Throws<NotSupportedException>(() => loaded.Save(output, F.Docx, options, Token)).Message, StringComparison.Ordinal);
        Assert.Equal(0, output.Length);
    }

    [Fact]
    public void PlainTextPreflightAndExportCountOneFindingPerParagraph()
    {
        byte[] data = Doc("<w:p><w:r><w:rPr><w:b/><w:color w:val='AA1100'/></w:rPr><w:t>Alert</w:t></w:r></w:p>"
            + "<w:tbl><w:tblPr/><w:tblGrid><w:gridCol w:w='4000'/></w:tblGrid><w:tr><w:tc><w:p/></w:tc></w:tr></w:tbl>");
        var converter = new WordConverter();
        using var input = new MemoryStream(data);
        ConversionOptions options = Best;
        options.LossPolicy = ConversionLossPolicy.Reject("Text.Formatting");
        DocumentInspection inspection = converter.Inspect(input, F.Docx, F.Text, options, cancellationToken: Token);
        Assert.True(inspection.WouldRejectStrict);
        Assert.True(inspection.WouldRejectPolicy);
        Assert.Equal(InspectionScope.Partial, inspection.Coverage.Revisions);
        Assert.Equal("Text.Formatting", Assert.Single(inspection.PolicyRejections));
        Assert.Throws<NotSupportedException>(() => Export(data, F.Docx, F.Text, options));
        Assert.Throws<NotSupportedException>(() => Export(data, F.Docx, F.Text, new ConversionOptions { LossPolicy = ConversionLossPolicy.AllowOnly("Text.Formatting", "Text.TableStructure", "Table.Geometry") }));
        input.Position = 0;
        using var output = new MemoryStream();
        ConversionResult result = converter.Convert(input, output, F.Docx, F.Text, Best, Token);
        foreach (string code in new[] { "Text.Formatting", "Text.TableStructure" })
        {
            Assert.Equal(1, Assert.Single(inspection.Diagnostics, d => d.Code == code).Count);
            Assert.Equal(1, Assert.Single(result.Diagnostics, d => d.Code == code).Count);
        }
    }

    [Theory]
    [InlineData(F.Docx)]
    [InlineData(F.Dotx)]
    [InlineData(F.Odt)]
    [InlineData(F.Ott)]
    public void TemplateAndDocumentPreviewsAgreeWithPdf(F format)
    {
        var document = WordDocument.Create();
        document.AddParagraph("Preview me", cancellationToken: Token);
        byte[] source = Save(document, format);
        var converter = new WordConverter();
        Assert.True(WordConverter.CanPreview(format));
        Assert.False(WordConverter.CanPreview(F.Xps));
        Assert.Equal(format == F.Docx, converter.CanConvert(format, F.Doc));
        using var pdf = PdfDocument.Open(Export(source, format, F.Pdf));
        Assert.Equal("Preview me", pdf.GetPage(1).Text);
        foreach (PreviewFormat kind in new[] { PreviewFormat.Svg, PreviewFormat.Png })
        {
            using var stream = new MemoryStream(source);
            var preview = converter.RenderPages(stream, format, new PreviewOptions { Format = kind, Dpi = 72 }, cancellationToken: Token);
            Assert.Equal(pdf.NumberOfPages, preview.SourcePageCount);
            byte[] page = Assert.Single(preview.Pages).GetBytes();
            if (kind == PreviewFormat.Svg)
                Assert.NotEmpty(XDocument.Parse(Encoding.UTF8.GetString(page)).Descendants(XName.Get("path", "http://www.w3.org/2000/svg")));
            else
            {
                using SKBitmap bitmap = SKBitmap.Decode(page);
                Assert.Contains(bitmap.Pixels, p => p.Red < 120);
            }
        }
    }

    [Fact]
    public void InvoiceAndReportNeedNoInputFile()
    {
        var invoice = AutomationRecipes.CreateInvoice(Token);
        byte[] bytes = Save(invoice, F.Docx);
        Validate(bytes);
        XDocument xml = Xml(bytes, "word/document.xml");
        Assert.Equal(Widths, xml.Descendants(W + "gridCol").Select(e => e.Attribute(W + "w")!.Value));
        Assert.Equal("1080", (string?)Assert.Single(xml.Descendants(W + "pgMar")).Attribute(W + "left"));
        using var pdf = PdfDocument.Open(Save(invoice, F.Pdf));
        Assert.Contains("Total EUR 265.00", Assert.Single(pdf.GetPages()).Text, StringComparison.Ordinal);
        Assert.Equal("https://example.org/terms#payment", Assert.Single(pdf.GetPage(1).GetHyperlinks().Select(l => l.Uri).Distinct()));
        var report = AutomationRecipes.CreateReport(Token);
        byte[] reportBytes = Save(report, F.Docx);
        Validate(reportBytes);
        using (var word = global::DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Open(new MemoryStream(reportBytes), false))
        {
            string footer = Assert.Single(word.MainDocumentPart!.FooterParts).Footer!.OuterXml;
            Assert.Contains("PAGE", footer, StringComparison.Ordinal);
            Assert.Contains("NUMPAGES", footer, StringComparison.Ordinal);
            Assert.Single(word.MainDocumentPart.HeaderParts);
        }
        foreach (byte[] result in new[] { Save(report, F.Pdf), Export(reportBytes, F.Docx, F.Pdf) })
        {
            using var output = PdfDocument.Open(result);
            Assert.Equal(2, output.NumberOfPages);
            Assert.Contains("Summary", output.GetPage(1).Text, StringComparison.Ordinal);
            Assert.Contains("Forecast", output.GetPage(2).Text, StringComparison.Ordinal);
            Assert.Contains("Page 1 of 2", output.GetPage(1).Text, StringComparison.Ordinal);
            Assert.Contains("Page 2 of 2", output.GetPage(2).Text, StringComparison.Ordinal);
            Assert.All(output.GetPages(), page => Assert.Contains("Quarterly report", page.Text, StringComparison.Ordinal));
        }
    }

    [Fact]
    public void InvalidAuthoringInputsRollBack()
    {
        var doc = WordDocument.Create();
        doc.AddParagraph("Keep", cancellationToken: Token);
        Assert.Throws<InvalidDataException>(() => doc.SetPageMargins(500, 60, 500, 60, Token));
        Assert.Throws<ArgumentException>(() => doc.AddFixedTable(OneCell, Array.Empty<double>(), cancellationToken: Token));
        Assert.Throws<ArgumentException>(() => DocumentText.Hyperlink("unsafe", "file:///tmp/doc"));
        Assert.Throws<ArgumentException>(() => doc.SetFooter(new[] { new DocumentText("\f") }, Token));
        Assert.Equal("Keep", Assert.Single(doc.Paragraphs).Text);
        Assert.Empty(Xml(Save(doc, F.Docx), "word/document.xml").Descendants(W + "tbl"));
    }

    [Fact]
    public void ManagedPdfPaintsHighlightUnderlineAndStrikeAcrossLinesAndCells()
    {
        const string text = "MMMM MMMM MMMM MMMM MMMM MMMM MMMM MMMM MMMM MMMM MMMM MMMM MMMM";
        byte[] html = Bytes("<p style='text-decoration:line-through;background-color:#ffff00;font-size:20pt'>" + text + "</p>"
            + "<table><tr><td style='font-size:20pt'><u>MMMMMM</u></td></tr></table>");
        using var pdf = PdfDocument.Open(Export(html, F.Html, F.Pdf), SkiaRenderingParsingOptions.Instance);
        pdf.AddSkiaPageFactory();
        var page = Assert.Single(pdf.GetPages());
        var baselines = page.Letters.Where(l => l.Value == "M").Select(l => (int)Math.Round((page.Height - l.StartBaseLine.Y) * 2)).Distinct().OrderBy(y => y).ToArray();
        Assert.True(baselines.Length >= 3);
        using SKBitmap bitmap = pdf.GetPageAsSKBitmap(1, 2, SKColors.White);
        foreach (int y in baselines.Take(baselines.Length - 1))
        {
            Assert.Contains(Enumerable.Range(100, 100), x => bitmap.GetPixel(x, y - 27).Blue < 10 && bitmap.GetPixel(x, y - 27).Red > 230);
            Assert.Contains(Enumerable.Range(y - 15, 7), line => Enumerable.Range(101, 90).All(x => bitmap.GetPixel(x, line).Red < 120));
        }
        Assert.Contains(Enumerable.Range(baselines.Last() + 2, 6), line => Enumerable.Range(120, 90).All(x => bitmap.GetPixel(x, line).Red < 120));
    }
}
