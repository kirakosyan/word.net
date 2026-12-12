using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using WordNet.Internal;
using WordNet.Model;

namespace WordNet;

public sealed partial class WordDocument
{
    /// <summary>Sets margins in points for the final section. The margins must leave a positive printable area.</summary>
    public void SetPageMargins(double left, double top, double right, double bottom, CancellationToken cancellationToken = default)
    {
        _ = Edit((m, _) =>
        {
            PageSettings section = FinalPage(m);
            section.Left = left; section.Top = top; section.Right = right; section.Bottom = bottom;
            section.Validate();
            return 1;
        }, cancellationToken, objectAware: true);
    }

    /// <summary>Appends an explicit page break in its own paragraph in the final section.</summary>
    public void AddPageBreak(CancellationToken cancellationToken = default) => AddParagraph("\f", cancellationToken: cancellationToken);

    /// <summary>Replaces the final section's default header with one paragraph. First and even variants remain unchanged.</summary>
    public void SetHeader(IEnumerable<DocumentText> runs, CancellationToken cancellationToken = default) =>
        SetStory("header-default", runs, cancellationToken);

    /// <summary>Replaces the final section's default footer with one paragraph. First and even variants remain unchanged.</summary>
    public void SetFooter(IEnumerable<DocumentText> runs, CancellationToken cancellationToken = default) =>
        SetStory("footer-default", runs, cancellationToken);

    private void SetStory(string key, IEnumerable<DocumentText> runs, CancellationToken cancellationToken)
    {
        Guard.NotNull(runs, nameof(runs));
        _ = Edit((m, c) =>
        {
            PageSettings section = FinalPage(m);
            var paragraph = new ParagraphBlock();
            AddRuns(paragraph.Runs, runs, c);
            if (paragraph.Runs.Any(r => r.Text.Contains('\f') || r.Text.Contains('\v')))
                throw new ArgumentException("Header and footer paragraphs cannot contain page or column breaks.", nameof(runs));
            section.Stories[key] = new List<DocumentBlock> { paragraph };
            return 1;
        }, cancellationToken);
    }

    private static PageSettings FinalPage(DocumentModel model)
    {
        PageSettings section = model.FinalSection ?? model.Blocks.LastOrDefault()?.Section ?? new PageSettings();
        model.FinalSection = section;
        for (int i = model.Blocks.Count - 1; i >= 0 && model.Blocks[i].Section == null; i--)
            model.Blocks[i].Section = section;
        return section;
    }

    /// <summary>Appends a rectangular fixed-width table. Supply one positive width in points per column, within the current text column.</summary>
    public void AddFixedTable(IEnumerable<IEnumerable<string>> rows, IEnumerable<double> columnWidths,
        bool firstRowIsHeader = false, CancellationToken cancellationToken = default)
    {
        Guard.NotNull(rows, nameof(rows));
        Guard.NotNull(columnWidths, nameof(columnWidths));
        _ = Edit((m, c) =>
        {
            PageSettings? section = m.FinalSection ?? m.Blocks.LastOrDefault()?.Section;
            var table = BuildSimpleTable(rows, section, firstRowIsHeader, c);
            foreach (double width in columnWidths)
            {
                c.CheckCancellation();
                if (!(width >= 0.05 && width <= 1584) || table.ColumnWidths.Count >= table.Rows[0].Count)
                    throw new ArgumentOutOfRangeException(nameof(columnWidths), "Supply one positive width of at least one twip per column.");
                table.ColumnWidths.Add(Math.Round(width * 20, MidpointRounding.AwayFromZero) / 20);
            }
            double total = table.ColumnWidths.Sum();
            PageSettings page = section ?? new PageSettings();
            if (total > Enumerable.Range(0, page.Columns).Min(page.ColumnWidth))
                throw new ArgumentException("Table exceeds the available text width.", nameof(columnWidths));
            foreach (List<TableCell> row in table.Rows)
            {
                if (row.Count != table.ColumnWidths.Count)
                    throw new ArgumentException("Every row must match the column width count.", nameof(rows));
                for (int i = 0; i < row.Count; i++) row[i].CellWidth = table.ColumnWidths[i];
            }
            table.Width = total;
            table.LayoutExplicit = true;
            ApplyDefaultTableStyle(m, table);
            m.Blocks.Add(table);
            return 1;
        }, cancellationToken, objectAware: true);
    }
}
