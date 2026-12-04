using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using WordNet.Internal;
using WordNet.Model;

namespace WordNet.Formats;

internal static partial class DocFormat
{
    // MS-DOC PlcffndRef / PlcfendRef index main-story characters. The paired
    // text PLC uses positions relative to the note story and ends in a guard CP.
    private static void ReadNotes(bool endnote, Dictionary<int, DocumentNote> notes, string text, byte[] word, byte[] table,
        List<TextPiece> pieces, List<PropertyRun> paragraphs, List<PropertyRun> characters, PropertyReader properties,
        Dictionary<int, ListItem[]> lists, ConversionContext context)
    {
        int story = endnote ? 5 : 1;
        int length = I32(word, 76 + 4 * story);
        int slot = endnote ? 46 : 2;
        if (U16(word, 152) <= slot + 1)
        {
            if (length == 0) return;
            throw new InvalidDataException("Doc.Notes: Missing note index.");
        }
        int refIndex = 154 + slot * 8;
        int refs = I32(word, refIndex), refBytes = I32(word, refIndex + 4);
        int ranges = I32(word, refIndex + 8), rangeBytes = I32(word, refIndex + 12);
        if (length == 0 && refBytes == 0 && rangeBytes == 0) return;
        Bounds(table, refs, refBytes);
        Bounds(table, ranges, rangeBytes);
        int count = (refBytes - 4) / 6;
        if (count <= 0 || (refBytes - 4) % 6 != 0 || rangeBytes != (count + 2L) * 4 ||
            length < 2 || I32(table, ranges) != 0 || I32(table, ranges + count * 4) != length - 1)
            throw new InvalidDataException("Doc.Notes: Inconsistent reference and text ranges.");
        int storyStart = 0;
        for (int part = 0; part < story; part++) storyStart = checked(storyStart + I32(word, 76 + part * 4));
        int previous = -1;
        for (int i = 0; i < count; i++)
        {
            context.CheckCancellation();
            context.ReserveBlocks();
            int cp = I32(table, refs + i * 4);
            int start = I32(table, ranges + i * 4), end = I32(table, ranges + (i + 1) * 4);
            if (cp <= previous || cp >= I32(word, 76) || notes.ContainsKey(cp) || start < 0 || end <= start ||
                end >= length || text[storyStart + end - 1] != '\r')
                throw new InvalidDataException("Doc.Notes: Invalid note or anchor position.");
            previous = cp;
            if (U16(table, refs + (count + 1) * 4 + i * 2) == 0)
                throw new NotSupportedException("Doc.NoteReference: Custom note symbols are unsupported.");
            if (text[cp] != '\u0002')
                throw new InvalidDataException("Doc.Notes: Missing automatic reference character.");
            bool marked = text[storyStart + start] == '\u0002';
            if (marked) start++;
            int baseCp = storyStart + start;
            string content = text.Substring(baseCp, end - start);
            var sections = new List<(int End, PageSettings Settings)> { (content.Length, new PageSettings()) };
            var note = new DocumentNote
            {
                Endnote = endnote,
                ExplicitReferenceMark = marked,
                Number = i + 1,
                PartId = i + 1,
                Id = (endnote ? "endnotes:" : "footnotes:") + (i + 1).ToString(CultureInfo.InvariantCulture)
            };
            note.Blocks.AddRange(ReadContent(content, baseCp, pieces, paragraphs, characters, properties, lists, sections, context).Blocks);
            notes.Add(cp, note);
        }
    }
}
