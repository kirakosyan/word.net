using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using UglyToad.PdfPig;
using Xunit;

namespace WordNet.Tests;

public sealed class WordPdfRegressionTests
{
    private static readonly XNamespace W = TestDocuments.W;
    private static readonly string[] FixedTableLines = { "Description with several", "short words" };

    [Theory]
    [InlineData("footnote.doc", "Test text", "TestEndnote", true)]
    [InlineData("endingnote.doc", "Text, text", "Ending note text", false)]
    public void BinaryNotesStayAttachedAndReachPdf(string file, string body, string endnote, bool hasFootnote)
    {
        byte[] source = File.ReadAllBytes(Path.Combine(TestDocuments.FixtureDirectory, "apache-poi", file));
        byte[] Convert(DocumentFormat target, out ConversionResult result)
        {
            using var input = new MemoryStream(source);
            using var output = new MemoryStream();
            result = new WordConverter().Convert(input, output, DocumentFormat.Doc, target,
                new ConversionOptions(FidelityMode.BestEffort), TestContext.Current.CancellationToken);
            return output.ToArray();
        }
        using var pdf = PdfDocument.Open(Convert(DocumentFormat.Pdf, out var result));
        string text = Assert.Single(pdf.GetPages()).Text;
        Assert.Contains(body, text, StringComparison.Ordinal);
        Assert.Contains(endnote, text, StringComparison.Ordinal);
        Assert.Equal(hasFootnote, text.Contains("TestFootnote"));
        Assert.DoesNotContain("TestComment", text, StringComparison.Ordinal);
        Assert.Equal(hasFootnote, result.Diagnostics.Any(d => d.Code == "Doc.OtherStories"));
        byte[] editable = Convert(DocumentFormat.Docx, out _);
        P1FieldTests.Validate(editable);
        var document = P1FieldTests.Xml(editable, "word/document.xml");
        CheckNote("endnote", endnote);
        if (hasFootnote) CheckNote("footnote", "TestFootnote");

        void CheckNote(string kind, string expected)
        {
            string id = Assert.Single(document.Descendants(W + (kind + "Reference"))).Attribute(W + "id")!.Value;
            var part = P1FieldTests.Xml(editable, "word/" + kind + "s.xml");
            var note = Assert.Single(part.Descendants(W + kind), n => (string?)n.Attribute(W + "id") == id);
            Assert.Equal(expected, string.Concat(note.Descendants(W + "t").Select(t => t.Value)));
        }
    }

    [Fact]
    public void FixedTableMatchesWordTextOriginsAndWrappedLines()
    {
        using var pdf = Export("Fidelity103", "table-fixed.docx");
        var page = Assert.Single(pdf.GetPages());
        var letters = page.Letters;
        Assert.InRange(letters[0].StartBaseLine.X, 72.45, 72.55);
        Assert.InRange(Assert.Single(letters, l => l.Value == "7").StartBaseLine.X, 197.45, 197.65);
        var firstCell = letters.TakeWhile(l => l.Value != "7").GroupBy(l => l.StartBaseLine.Y)
            .Select(line => string.Concat(line.Select(l => l.Value)).Trim()).ToArray();
        Assert.Equal(FixedTableLines, firstCell);
    }

    [Fact]
    public void LongFootnoteFitsTwoPagesWithoutLosingOrRepeatingAnyLine()
    {
        using var pdf = Export("Fidelity103", "notes-continuation.docx");
        Assert.Equal(2, pdf.NumberOfPages);
        Assert.StartsWith("Body with a marked note.", pdf.GetPage(1).Text, StringComparison.Ordinal);
        string text = string.Concat(pdf.GetPages().Select(p => p.Text));
        string completeNote = string.Concat(Enumerable.Range(1, 60).Select(i =>
            "Note line " + i.ToString("D2", CultureInfo.InvariantCulture) + " with explicit metrics."));
        Assert.EndsWith(completeNote, text, StringComparison.Ordinal);
        Assert.EndsWith("Note line 49 with explicit metrics.", pdf.GetPage(1).Text, StringComparison.Ordinal);
        Assert.StartsWith("Note line 50 with explicit metrics.", pdf.GetPage(2).Text, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("maintenance-inspection.docx")]
    [InlineData("maintenance-explicit.docx")]
    [InlineData("maintenance-inherited.docx")]
    public void InspectionReportKeepsRepeatingHeadersRowsAndContinuedNotes(string name)
    {
        using var pdf = Export("PdfLayout", name);
        var pages = pdf.GetPages().Select(p => p.Text).ToArray();
        if (name == "maintenance-explicit.docx")
        {
            Assert.Equal(3, pages.Length);
            CheckSignOffBaseline(2, 398.33);
            Assert.EndsWith("Part 044Result 044", pages[0], StringComparison.Ordinal);
            Assert.StartsWith("Item numberInspection resultPart 045", pages[1], StringComparison.Ordinal);
            Assert.EndsWith("Observation 025", pages[1], StringComparison.Ordinal);
            Assert.StartsWith("Observation 026", pages[2], StringComparison.Ordinal);
        }
        if (name == "maintenance-inherited.docx")
        {
            Assert.Equal(4, pages.Length);
            CheckSignOffBaseline(3, 438.89);
            Assert.EndsWith("Part 025Result 025", pages[0], StringComparison.Ordinal);
            Assert.EndsWith("Part 051Result 051", pages[1], StringComparison.Ordinal);
            Assert.StartsWith("Item numberInspection resultPart 052", pages[2], StringComparison.Ordinal);
            Assert.EndsWith("Observation 022", pages[2], StringComparison.Ordinal);
            Assert.StartsWith("Observation 023", pages[3], StringComparison.Ordinal);
        }
        Assert.True(pages.Count(p => p.Contains("Item numberInspection result")) >= 2);
        foreach (string page in pages.Where(p => p.Contains("Part ")))
            Assert.Contains("Item numberInspection result", page, StringComparison.Ordinal);
        string text = string.Concat(pages).Replace("Item numberInspection result", "");
        string rows = string.Concat(Enumerable.Range(1, 64).Select(i => "Part " + Number(i) + "Result " + Number(i)));
        Assert.StartsWith("Maintenance inspection" + rows + "Signed findings", text, StringComparison.Ordinal);
        string notes = string.Concat(Enumerable.Range(1, 72).Select(i => "Observation " + Number(i)));
        Assert.EndsWith(notes, text, StringComparison.Ordinal);
        Assert.Contains("Observation 072", pages[pages.Length - 1], StringComparison.Ordinal);
        void CheckSignOffBaseline(int number, double expected)
        {
            var page = pdf.GetPage(number);
            var initial = Assert.Single(page.Letters, letter => letter.Value == "S");
            Assert.InRange(page.Height - initial.StartBaseLine.Y, expected - 0.25, expected + 0.25);
        }
        static string Number(int value) => value.ToString("D3", CultureInfo.InvariantCulture);
    }

    [Fact]
    public void SelectingOnlyAContinuationPagePreservesItsEntireNoteText()
    {
        var options = new ConversionOptions(FidelityMode.BestEffort);
        options.Pdf.Pages.Add(new PageRange(3, 3));
        using var pdf = Export("PdfLayout", "maintenance-explicit.docx", options);
        var page = Assert.Single(pdf.GetPages());
        string expected = string.Concat(Enumerable.Range(26, 47).Select(i => "Observation " + i.ToString("D3", CultureInfo.InvariantCulture)));
        Assert.Equal(expected, page.Text);
    }

    [Fact]
    public void ContinuationBeyondPageLimitLeavesTheDestinationIntact()
    {
        string file = Path.Combine(TestDocuments.FixtureDirectory, "PdfLayout", "maintenance-explicit.docx");
        using var input = File.OpenRead(file);
        using var output = new MemoryStream();
        output.WriteByte(42);
        var error = Assert.Throws<InvalidDataException>(() => new WordConverter().Convert(input, output, DocumentFormat.Docx,
            DocumentFormat.Pdf, new ConversionOptions(FidelityMode.BestEffort, maximumPages: 2), TestContext.Current.CancellationToken));
        Assert.Contains("Limit.Pages", error.Message, StringComparison.Ordinal);
        Assert.Equal(new byte[] { 42 }, output.ToArray());
        Assert.Equal(1, output.Position);
    }

    private static PdfDocument Export(string directory, string file, ConversionOptions? options = null)
    {
        byte[] source = File.ReadAllBytes(Path.Combine(TestDocuments.FixtureDirectory, directory, file));
        P1FieldTests.Validate(source);
        using var input = new MemoryStream(source);
        using var output = new MemoryStream();
        new WordConverter().Convert(input, output, DocumentFormat.Docx, DocumentFormat.Pdf,
            options ?? new ConversionOptions(FidelityMode.BestEffort), TestContext.Current.CancellationToken);
        byte[] bytes = output.ToArray();
        if (options == null) TypographyTests.Save(Path.ChangeExtension(file, ".pdf"), bytes);
        return PdfDocument.Open(bytes);
    }
}
