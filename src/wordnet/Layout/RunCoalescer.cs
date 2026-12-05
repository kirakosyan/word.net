using System;
using System.Collections.Generic;
using System.Text;
using WordNet.Model;

namespace WordNet.Layout;

internal static class RunCoalescer
{
    // Merge engines often split an otherwise identical word into many runs.
    // Coalesce linearly before shaping so run boundaries do not disable kerning.
    internal static List<TextRun> Combine(List<TextRun> runs, bool forRendering = false)
    {
        var result = new List<TextRun>();
        for (int i = 0; i < runs.Count; i++)
        {
            TextRun first = runs[i];
            if (first.Object != null || first.Image != null || first.Note != null || first.Box != null || first.Bookmark != null || first.FieldInstruction != null || first.Control != null
                || first.Revision != null || first.FormatRevision != null || first.Comment != null || i + 1 == runs.Count || !Same(first, runs[i + 1], forRendering))
            { result.Add(first); continue; }
            var text = new StringBuilder(first.Text);
            while (i + 1 < runs.Count && Same(first, runs[i + 1], forRendering)) text.Append(runs[++i].Text);
            result.Add(first.WithText(text.ToString()));
        }
        return result;
    }

    internal static bool Same(TextRun a, TextRun b, bool forRendering = false) => b.Object == null && b.Image == null && b.Note == null && b.Box == null && b.Bookmark == null && b.FieldInstruction == null && b.Control == null
        && b.Revision == null && b.FormatRevision == null && b.Comment == null
        && a.ControlDisplay == b.ControlDisplay && ReferenceEquals(a.ControlGlyph, b.ControlGlyph) && a.TypedControlId == b.TypedControlId && a.ExplicitFormat == b.ExplicitFormat
        && a.BidiLevel == b.BidiLevel
        && a.Bold == b.Bold && a.Italic == b.Italic && a.Code == b.Code && a.Link == b.Link && a.FontSize == b.FontSize && a.Color == b.Color
        && string.Equals(a.Appearance.FontFamily, b.Appearance.FontFamily, StringComparison.OrdinalIgnoreCase)
        && (forRendering || a.Appearance.ThemeFontAscii == b.Appearance.ThemeFontAscii && a.Appearance.ThemeFontHighAnsi == b.Appearance.ThemeFontHighAnsi
            && a.Appearance.ThemeColor == b.Appearance.ThemeColor && a.Appearance.ThemeTint == b.Appearance.ThemeTint && a.Appearance.ThemeShade == b.Appearance.ThemeShade)
        && a.Appearance.Background == b.Appearance.Background && a.Appearance.Underline == b.Appearance.Underline
        && a.Appearance.Hidden == b.Appearance.Hidden && a.Appearance.Strike == b.Appearance.Strike && a.Appearance.VerticalAlignment == b.Appearance.VerticalAlignment
        && a.Appearance.ReviewCompanions == b.Appearance.ReviewCompanions;
}
