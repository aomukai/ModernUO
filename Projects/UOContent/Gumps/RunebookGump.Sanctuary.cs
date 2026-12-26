using System;
using Server.Multis;
using Server.Items;
using Server.Mobiles;
using Server.Prompts;

namespace Server.Gumps;

public partial class RunebookGump
{
    private const int RunesPerPage = 11;
    private const int RuneRowHeight = 32;
    private const int BackToIndexButton = 203;
    private const int TooltipText = 1042971; // ~1_NOTHING~
    private const string Ink = "#352314";

    private readonly int _detail = -1;
    private readonly RunebookEntry _beforeSpread;
    private readonly RunebookEntry _afterSpread;

    private enum RuneAction
    {
        Travel,
        Rename,
        Details,
        MoveUp,
        MoveDown
    }

    private static int RuneButton(int slot, RuneAction action) => 2 + slot * 6 + (int)action;

    private void AddSanctuaryLayout(ref DynamicGumpBuilder builder)
    {
        builder.AddPage();
        // ClassicUO stretches the original book art once across these bounds.
        builder.AddImageTiled(0, 0, 624, 436, 2200);

        if (_detail >= 0)
        {
            AddSanctuaryDetails(ref builder, _entries[_detail]);
            return;
        }

        if (_index > 0)
        {
            builder.AddButton(40, 28, 2205, 2205, PreviousIndexButton);
            builder.AddTooltip(TooltipText, "Previous pages");
        }
        if (_index + 1 < _indexCount)
        {
            builder.AddButton(562, 28, 2206, 2206, NextIndexButton);
            builder.AddTooltip(TooltipText, "Next pages");
        }

        var title = string.IsNullOrWhiteSpace(_book.Description) ? "Runebook" : _book.Description.FixHtml();
        builder.AddHtml(75, 28, 214, 20, title, Ink, fontStyle: 1);
        builder.AddButton(340, 26, 2472, 2473, 1);
        builder.AddHtml(371, 30, 86, 20, "Rename book", Ink);

        if (_indexCount > 1)
        {
            int totalPages = (_book.Entries.Count + RunesPerPage - 1) / RunesPerPage;
            int leftPage = _index * 2 + 1;
            var pageNumber = leftPage < totalPages
                ? $"Pages {leftPage}–{leftPage + 1} of {totalPages}"
                : $"Page {leftPage} of {totalPages}";
            builder.AddHtml(461, 30, 100, 20, pageNumber, Ink, align: TextAlignment.Right);
        }

        if (_entries.Length == 0)
        {
            builder.AddHtml(44, 70, 241, 24, "No runes in this book.", Ink);
        }

        for (int slot = 0; slot < _entries.Length; ++slot)
        {
            int x = 42 + slot / RunesPerPage * 294;
            int y = 49 + slot % RunesPerPage * RuneRowHeight;
            var name = GetName(_entries[slot].Description).FixHtml();

            builder.AddButton(x, y + 5, 2103, 2104, RuneButton(slot, RuneAction.Travel));
            builder.AddTooltip(TooltipText, "Travel");
            builder.AddHtml(x + 16, y, 180, RuneRowHeight, name, Ink);

            builder.AddButton(x + 198, y + 3, 2361, 2360, RuneButton(slot, RuneAction.Details));
            builder.AddTooltip(TooltipText, "Rune details");

            if (slot > 0 || _beforeSpread != null)
            {
                builder.AddButton(x + 218, y + 3, 251, 250, RuneButton(slot, RuneAction.MoveUp));
                builder.AddTooltip(TooltipText, "Move up");
            }
            if (slot + 1 < _entries.Length || _afterSpread != null)
            {
                builder.AddButton(x + 238, y + 3, 253, 252, RuneButton(slot, RuneAction.MoveDown));
                builder.AddTooltip(TooltipText, "Move down");
            }
        }

    }

    private void AddSanctuaryDetails(ref DynamicGumpBuilder builder, RunebookEntry entry)
    {
        builder.AddButton(40, 28, 2205, 2205, BackToIndexButton);
        builder.AddHtml(75, 30, 180, 20, "Back to runes", Ink);
        builder.AddHtml(44, 66, 239, 187, GetName(entry.Description).FixHtml(), Ink, fontStyle: 1);

        int xLong = 0, yLat = 0, xMins = 0, yMins = 0;
        bool xEast = false, ySouth = false;
        if (Sextant.Format(entry.Location, entry.Map, ref xLong, ref yLat, ref xMins, ref yMins, ref xEast, ref ySouth))
        {
            builder.AddHtml(338, 67, 242, 26, $"{yLat}° {yMins}'{(ySouth ? "S" : "N")}, {xLong}° {xMins}'{(xEast ? "E" : "W")}", Ink);
        }

        builder.AddButton(339, 102, 2103, 2104, RuneButton(_detail, RuneAction.Travel));
        builder.AddHtml(358, 98, 165, 20, "Travel", Ink);
        builder.AddButton(339, 126, 2437, 2438, RuneButton(_detail, RuneAction.Rename));
        builder.AddHtml(358, 125, 165, 20, "Rename Rune", Ink);
    }

    private void RespondToSanctuaryEntry(Mobile from, int slot, int index, RuneAction action)
    {
        if (_detail >= 0 && slot != _detail)
        {
            return;
        }

        var entry = _entries[slot];
        switch (action)
        {
            case RuneAction.Travel:
                ClassMapHooks.RunebookTravel?.Invoke(from, entry);
                break;
            case RuneAction.Details when _detail < 0:
                _book.SendGumpTo(from, _index, slot);
                break;
            case RuneAction.Rename when _detail == slot:
                if (CanEditRunes(from))
                {
                    from.SendMessage("Enter a new name for this rune (up to 60 characters):");
                    from.Prompt = new RuneRenamePrompt(this, entry, index, slot);
                }
                else
                {
                    _book.SendGumpTo(from, _index, slot);
                }
                break;
            case RuneAction.MoveUp when _detail < 0:
                MoveRune(from, index, -1, slot > 0 ? _entries[slot - 1] : _beforeSpread);
                break;
            case RuneAction.MoveDown when _detail < 0:
                MoveRune(from, index, 1, slot + 1 < _entries.Length ? _entries[slot + 1] : _afterSpread);
                break;
        }
    }

    private sealed class RuneRenamePrompt(RunebookGump gump, RunebookEntry entry, int index, int slot) : Prompt
    {
        private bool CanReturn(Mobile from) => gump._book is { Deleted: false } book && from.Alive
            && from.Map == book.Map && from.InRange(book.GetWorldLocation(), Core.ML ? 3 : 1)
            && from.CanSee(book) && book.CheckAccess(from) && DesignContext.Check(from);

        private bool SameEntry => index < gump._book.Entries.Count && gump._book.Entries[index] == entry;

        public override void OnResponse(Mobile from, string text)
        {
            if (!CanReturn(from) || !gump.CanEditRunes(from))
                return;

            var name = text?.Trim() ?? "";
            if (!SameEntry)
            {
                from.SendMessage("The runebook has changed. Select the rune again.");
            }
            else if (name.Length == 0 || name.Length > 60 || Array.Exists(name.ToCharArray(), char.IsControl))
            {
                from.SendMessage("Enter a rune name with 1 to 60 characters and no line breaks.");
            }
            else
            {
                entry.Description = name.FixHtml();
                gump._book.MarkDirty();
                gump._book.InvalidateProperties();
                from.SendMessage("The rune has been renamed.");
            }

            gump._book.SendGumpTo(from, gump._index, SameEntry ? slot : -1);
        }

        public override void OnCancel(Mobile from)
        {
            if (CanReturn(from))
                gump._book.SendGumpTo(from, gump._index, SameEntry ? slot : -1);
        }
    }

    private bool CanEditRunes(Mobile from)
    {
        if (!_book.IsLockedDown || from.AccessLevel >= AccessLevel.GameMaster)
        {
            return true;
        }

        from.SendLocalizedMessage(502413, null, 0x35); // That cannot be done while the book is locked down.
        return false;
    }

    private void MoveRune(Mobile from, int index, int offset, RunebookEntry expectedNeighbor)
    {
        int neighbor = index + offset;
        if (expectedNeighbor != null && neighbor >= 0 && neighbor < _book.Entries.Count
            && _book.Entries[neighbor] == expectedNeighbor && CanEditRunes(from))
        {
            _book.SwapRunes(index, neighbor);
            _book.SendGumpTo(from, neighbor / IndexSize);
            return;
        }

        _book.SendGumpTo(from, _index);
    }
}
