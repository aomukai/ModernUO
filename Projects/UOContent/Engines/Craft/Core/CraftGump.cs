using System;
using System.Collections.Generic;
using System.Linq;
using Server.Gumps;
using Server.Items;
using Server.Mobiles;
using Server.Network;

namespace Server.Engines.Craft;

public class CraftGump : DynamicGump
{
    public enum CraftPage
    {
        None,
        PickResource,
        PickResource2
    }

    private const int LabelHue = 0x480;
    private const int LabelColor = 0x7FFF;
    private const int FontColor = 0xFFFFFF;
    private readonly CraftSystem _craftSystem;
    private readonly Mobile _from;

    private readonly CraftPage _page;
    private readonly BaseTool _tool;
    private readonly TextDefinition _notice;
    private readonly Dictionary<CraftItem, bool> _recipeMatches = new();
    private readonly CraftMenuSection[] _sections;
    private int _section = -1;
    private const int SectionButton = 100000;
    private const int EntryButton = 200000;
    private const int SearchRowButton = 300000;
    private const int SearchDetailButton = 400000;
    private bool _filterBySkill;
    private bool _filterByMaterials;

    public override bool Singleton => true;
    private bool UsesNativeEquipmentOptions => !TradeSkillHooks.Independent(_from);
    private bool HasRecipeRows => _sections.Length == 0 || Groups.Count > 0;
    private bool OffersRecipe(CraftItem item) => TradeSkillHooks.OffersRecipe(_from, item);
    private List<CraftGroup> Groups =>
        TradeSkillHooks.CatalogueGroups?.Invoke(_from, _craftSystem) ?? _craftSystem.CraftGroups;
    private bool OffersSecondaryResources => _craftSystem.CraftSubRes2.Init && (UsesNativeEquipmentOptions
        || Groups.Any(group => group.CraftItems.Any(item => item.UseSubRes2 && OffersRecipe(item))));

    public CraftGump(
        Mobile from, CraftSystem craftSystem, BaseTool tool, TextDefinition notice, CraftPage page = CraftPage.None
    ) : base(40, 40)
    {
        _from = from;
        _craftSystem = craftSystem;
        _tool = tool;
        _page = page;
        _notice = notice;
        _sections = TradeSkillHooks.CatalogueSections?.Invoke(from, tool) ?? [];
    }

    protected override void BuildLayout(ref DynamicGumpBuilder builder)
    {
        var context = _craftSystem.GetContext(_from);
        _filterBySkill = !UsesNativeEquipmentOptions && context?.FilterBySkill == true;
        _filterByMaterials = !UsesNativeEquipmentOptions && context?.FilterByMaterials == true;
        _recipeMatches.Clear();

        builder.AddPage();

        builder.AddBackground(0, 0, 530, 467, 5054);
        builder.AddImageTiled(10, 10, 510, 22, 2624);
        builder.AddImageTiled(10, 292, 150, 45, 2624);
        builder.AddImageTiled(165, 292, 355, 45, 2624);
        builder.AddImageTiled(10, 342, 510, 115, 2624);
        builder.AddImageTiled(10, 37, 200, 250, 2624);
        builder.AddImageTiled(215, 37, 305, 250, 2624);
        builder.AddAlphaRegion(10, 10, 510, 447);

        if (_craftSystem.GumpTitle.Number > 0)
        {
            builder.AddHtmlLocalized(10, 12, 510, 20, _craftSystem.GumpTitle.Number, LabelColor);
        }
        else
        {
            builder.AddHtml(10, 12, 510, 20, _craftSystem.GumpTitle.String);
        }

        builder.AddHtmlLocalized(10, 37, 200, 22, 1044010, LabelColor);  // <CENTER>CATEGORIES</CENTER>
        builder.AddHtmlLocalized(215, 37, 305, 22, 1044011, LabelColor); // <CENTER>SELECTIONS</CENTER>
        builder.AddHtmlLocalized(10, 302, 150, 25, 1044012, LabelColor); // <CENTER>NOTICES</CENTER>

        builder.AddButton(15, 402, 4017, 4019, 0);
        builder.AddHtmlLocalized(50, 405, 150, 18, 1011441, LabelColor); // EXIT

        // Search recipes by name
        builder.AddLabel(15, 435, LabelHue, "Search recipes:");
        builder.AddTextEntry(125, 432, 220, 20, LabelHue, 0, context?.SearchQuery ?? "");
        builder.AddButton(355, 431, 4005, 4007, GetButtonID(6, 11));
        builder.AddLabel(390, 434, LabelHue, "SEARCH");

        if (HasRecipeRows)
        {
            builder.AddButton(270, 402, 4005, 4007, GetButtonID(6, 2));
            builder.AddHtmlLocalized(305, 405, 150, 18, 1044013, LabelColor); // MAKE LAST
        }

        if (!UsesNativeEquipmentOptions && HasRecipeRows)
        {
            AddFilter(ref builder, 362, 9, "Have skill", _filterBySkill);
            AddFilter(ref builder, 382, 10, "Have materials", _filterByMaterials);
        }

        // Mark option
        if (_craftSystem.MarkOption && UsesNativeEquipmentOptions)
        {
            builder.AddButton(270, 362, 4005, 4007, GetButtonID(6, 6));
            builder.AddHtmlLocalized(
                305,
                365,
                150,
                18,
                1044017 + (int)(context?.MarkOption ?? CraftMarkOption.MarkItem), // MARK ITEM
                LabelColor
            );
        }
        // ****************************************

        // Resmelt option
        if (_craftSystem.Resmelt)
        {
            builder.AddButton(15, 342, 4005, 4007, GetButtonID(6, 1));
            builder.AddHtmlLocalized(50, 345, 150, 18, 1044259, LabelColor); // SMELT ITEM
        }
        // ****************************************

        // Repair option
        if (_craftSystem.Repair)
        {
            builder.AddButton(270, 342, 4005, 4007, GetButtonID(6, 5));
            builder.AddHtmlLocalized(305, 345, 150, 18, 1044260, LabelColor); // REPAIR ITEM
        }
        // ****************************************

        // Enhance option
        if (_craftSystem.CanEnhance && UsesNativeEquipmentOptions)
        {
            builder.AddButton(270, 382, 4005, 4007, GetButtonID(6, 8));
            builder.AddHtmlLocalized(305, 385, 150, 18, 1061001, LabelColor); // ENHANCE ITEM
        }
        // ****************************************

        _notice.AddHtmlText(ref builder, 170, 295, 350, 40, numberColor: LabelColor, stringColor: FontColor);
        if (_filterBySkill && _notice == null)
        {
            builder.AddLabel(170, 302, LabelHue, "+ Can train this skill");
        }

        // If the system has more than one resource
        if (_craftSystem.CraftSubRes.Init)
        {
            var nameString = _craftSystem.CraftSubRes.Name.String;
            var nameNumber = _craftSystem.CraftSubRes.Name.Number;

            var resIndex = context?.LastResourceIndex ?? -1;

            var resourceType = _craftSystem.CraftSubRes.ResType;

            if (resIndex > -1)
            {
                var subResource = _craftSystem.CraftSubRes.GetAt(resIndex);

                nameString = subResource.Name.String;
                nameNumber = subResource.Name.Number;
                resourceType = subResource.ItemType;
            }

            var resourceCount = 0;

            if (_from.Backpack != null)
            {
                foreach (var item in _from.Backpack.FindItems())
                {
                    if (resourceType.IsInstanceOfType(item))
                    {
                        resourceCount += item.Amount;
                    }
                }
            }

            builder.AddButton(15, 362, 4005, 4007, GetButtonID(6, 0));

            if (nameNumber > 0)
            {
                builder.AddHtmlLocalized(50, 365, 250, 18, nameNumber, $"{resourceCount}", LabelColor);
            }
            else
            {
                builder.AddLabel(50, 365, LabelHue, $"{nameString} ({resourceCount} Available)");
            }
        }
        // ****************************************

        // For dragon scales
        if (OffersSecondaryResources)
        {
            var nameString = _craftSystem.CraftSubRes2.Name.String;
            var nameNumber = _craftSystem.CraftSubRes2.Name.Number;

            var resIndex = context?.LastResourceIndex2 ?? -1;

            var resourceType = _craftSystem.CraftSubRes2.ResType;

            if (resIndex > -1)
            {
                var subResource = _craftSystem.CraftSubRes2.GetAt(resIndex);

                nameString = subResource.Name.String;
                nameNumber = subResource.Name.Number;
                resourceType = subResource.ItemType;
            }

            var resourceCount = 0;

            if (_from.Backpack != null)
            {
                foreach (var item in _from.Backpack.FindItems())
                {
                    if (resourceType.IsInstanceOfType(item))
                    {
                        resourceCount += item.Amount;
                    }
                }
            }

            builder.AddButton(15, 382, 4005, 4007, GetButtonID(6, 7));

            if (nameNumber > 0)
            {
                builder.AddHtmlLocalized(50, 385, 250, 18, nameNumber, $"{resourceCount}", LabelColor);
            }
            else
            {
                builder.AddLabel(50, 385, LabelHue, $"{nameString} ({resourceCount} Available)");
            }
        }
        // ****************************************

        CreateGroupList(ref builder);

        if (_page == CraftPage.PickResource)
        {
            CreateResList(ref builder, false, _from);
        }
        else if (_page == CraftPage.PickResource2)
        {
            CreateResList(ref builder, true, _from);
        }
        else if (_page == CraftPage.None && context != null && !string.IsNullOrEmpty(context.SearchQuery))
        {
            CreateSearchList(ref builder, context.SearchQuery);
        }
        else if (_section >= 0 || Groups.Count == 0 && _sections.Length > 0 && _sections[0].Entries.Length > 0)
        {
            if (_section < 0) _section = 0;
            var entries = _sections[_section].Entries;
            for (int i = 0; i < entries.Length; i++)
            {
                builder.AddButton(220, 60 + i * 20, 4005, 4007, EntryButton + i);
                if (entries[i].Hint != null) builder.AddTooltip(1042971, entries[i].Hint);
                builder.AddLabel(255, 63 + i * 20, LabelHue, entries[i].Label);
                if (entries[i].Hint != null) builder.AddTooltip(1042971, entries[i].Hint);
            }
        }
        else if (context != null)
        {
            var groups = Groups;
            int group = context.LastGroupIndex;
            if (!UsesNativeEquipmentOptions && group != 501
                && (group < 0 || group >= groups.Count || !groups[group].CraftItems.Any(ShowsRecipe)))
            {
                group = context.LastGroupIndex = groups.FindIndex(entry => entry.CraftItems.Any(ShowsRecipe));
            }

            if (group >= 0 && (group < groups.Count || group == 501))
            {
                CreateItemList(ref builder, group);
            }
            else if (_filterBySkill || _filterByMaterials)
            {
                builder.AddLabel(230, 63, LabelHue, "No recipes match your filters.");
            }
        }
    }

    private static void AddFilter(ref DynamicGumpBuilder builder, int y, int index, string label, bool active)
    {
        int graphic = active ? 0xD3 : 0xD2;
        builder.AddButton(275, y, graphic, graphic, GetButtonID(6, index));
        builder.AddLabel(305, y, LabelHue, label);
    }

    private bool ShowsRecipe(CraftItem item)
    {
        if (!OffersRecipe(item))
        {
            return false;
        }
        if (!_filterBySkill && !_filterByMaterials)
        {
            return true;
        }

        if (_recipeMatches.TryGetValue(item, out bool matches))
        {
            return matches;
        }

        Type selected = SelectedResource(_from, _craftSystem, item);
        matches = (!_filterBySkill || HasSkill(item, selected))
            && (!_filterByMaterials || (TradeSkillHooks.CatalogueMaterials?.Invoke(_from, item, selected)
                ?? item.HasMaterials(_from, _craftSystem, selected)));
        _recipeMatches.Add(item, matches);
        return matches;
    }

    private bool HasSkill(CraftItem item, Type selected)
    {
        var details = TradeSkillHooks.CatalogueDetails?.Invoke(_from, _craftSystem, item, selected);
        return details != null
            ? !details.NeedsRecipe && details.SuccessChance > 0
            : (item.Recipe == null || _from is PlayerMobile player && player.HasRecipe(item.Recipe))
                && item.MeetsMaterialSkill(_from, _craftSystem, selected)
                && item.GetSuccessChance(_from, selected, _craftSystem, false, out _) > 0;
    }

    private int RecipeNameX(ref DynamicGumpBuilder builder, CraftItem item, int y)
    {
        if (_filterBySkill && item.Skills.Any(requirement => requirement.SkillToMake == _craftSystem.MainSkill
            && _from.Skills[requirement.SkillToMake] is { Lock: SkillLock.Up } skill
            && skill.Base < skill.Cap && skill.Value >= requirement.MinSkill && skill.Value < requirement.MaxSkill))
        {
            builder.AddLabel(255, y, 0x47E, "+");
            return 268;
        }
        return 255;
    }

    internal static void RefreshFilters(Mobile from, CraftSystem system, BaseTool tool)
    {
        if (from.FindGump<CraftGump>() is { _page: CraftPage.None } menu && menu._craftSystem == system
            && menu._tool == tool && (menu._filterBySkill || menu._filterByMaterials))
        {
            from.SendGump(new CraftGump(from, system, tool, menu._notice));
        }
    }

    public void CreateResList(ref DynamicGumpBuilder builder, bool opt, Mobile from)
    {
        var res = opt ? _craftSystem.CraftSubRes2 : _craftSystem.CraftSubRes;

        for (var i = 0; i < res.Count; ++i)
        {
            var index = i % 10;

            var subResource = res[i];

            if (index == 0)
            {
                if (i > 0)
                {
                    builder.AddButton(485, 260, 4005, 4007, 0, GumpButtonType.Page, i / 10 + 1);
                }

                builder.AddPage(i / 10 + 1);

                if (i > 0)
                {
                    builder.AddButton(455, 260, 4014, 4015, 0, GumpButtonType.Page, i / 10);
                }

                var context = _craftSystem.GetContext(_from);

                builder.AddButton(220, 260, 4005, 4007, GetButtonID(6, 4));
                builder.AddHtmlLocalized(
                    255,
                    263,
                    200,
                    18,
                    context?.DoNotColor != true ? 1061591 : 1061590,
                    LabelColor
                );
            }

            var resourceCount = 0;

            if (from.Backpack != null)
            {
                var type = subResource.ItemType;
                foreach (var item in from.Backpack.FindItems())
                {
                    if (type.IsInstanceOfType(item))
                    {
                        resourceCount += item.Amount;
                    }
                }
            }

            builder.AddButton(220, 60 + index * 20, 4005, 4007, GetButtonID(5, i));

            if (subResource.Name.Number > 0)
            {
                builder.AddHtmlLocalized(
                    255,
                    63 + index * 20,
                    250,
                    18,
                    subResource.Name.Number,
                    $"{resourceCount}",
                    LabelColor
                );
            }
            else
            {
                builder.AddLabel(255, 63 + index * 20, LabelHue, $"{subResource.Name.String} ({resourceCount})");
            }
        }
    }

    public void CreateMakeLastList(ref DynamicGumpBuilder builder)
    {
        var context = _craftSystem.GetContext(_from);

        if (context == null)
        {
            return;
        }

        var items = context.Items;

        if (items.Any(ShowsRecipe))
        {
            var visible = 0;
            for (var i = 0; i < items.Count; ++i)
            {
                var craftItem = items[i];
                if (!ShowsRecipe(craftItem))
                {
                    continue;
                }

                var slot = visible++;
                var index = slot % 10;

                if (index == 0)
                {
                    if (slot > 0)
                    {
                        builder.AddButton(370, 260, 4005, 4007, 0, GumpButtonType.Page, slot / 10 + 1);
                        builder.AddHtmlLocalized(405, 263, 100, 18, 1044045, LabelColor); // NEXT PAGE
                    }

                    builder.AddPage(slot / 10 + 1);

                    if (slot > 0)
                    {
                        builder.AddButton(220, 260, 4014, 4015, 0, GumpButtonType.Page, slot / 10);
                        builder.AddHtmlLocalized(255, 263, 100, 18, 1044044, LabelColor); // PREV PAGE
                    }
                }

                builder.AddButton(220, 60 + index * 20, 4005, 4007, GetButtonID(3, i));
                int nameX = RecipeNameX(ref builder, craftItem, 63 + index * 20);

                if (craftItem.NameNumber > 0)
                {
                    builder.AddHtmlLocalized(nameX, 63 + index * 20, 475 - nameX, 18, craftItem.NameNumber, LabelColor);
                }
                else
                {
                    builder.AddLabel(nameX, 63 + index * 20, LabelHue, craftItem.NameString);
                }

                builder.AddButton(480, 60 + index * 20, 4011, 4012, GetButtonID(4, i));
            }
        }
        else
        {
            if (_filterBySkill || _filterByMaterials)
            {
                builder.AddLabel(230, 63, LabelHue, "No recent recipes match your filters.");
            }
            else
            {
                builder.AddHtmlLocalized(230, 62, 200, 22, 1044165, LabelColor); // You haven't made anything yet.
            }
        }
    }

    public void CreateItemList(ref DynamicGumpBuilder builder, int selectedGroup)
    {
        if (selectedGroup == 501) // 501 : Last 10
        {
            CreateMakeLastList(ref builder);
            return;
        }

        var craftGroup = Groups[selectedGroup];
        var craftItemCol = craftGroup.CraftItems;

        var visible = 0;
        for (var i = 0; i < craftItemCol.Count; ++i)
        {
            var craftItem = craftItemCol[i];
            if (!ShowsRecipe(craftItem))
            {
                continue;
            }

            var slot = visible++;
            var index = slot % 10;

            if (index == 0)
            {
                if (slot > 0)
                {
                    builder.AddButton(370, 260, 4005, 4007, 0, GumpButtonType.Page, slot / 10 + 1);
                    builder.AddHtmlLocalized(405, 263, 100, 18, 1044045, LabelColor); // NEXT PAGE
                }

                builder.AddPage(slot / 10 + 1);

                if (slot > 0)
                {
                    builder.AddButton(220, 260, 4014, 4015, 0, GumpButtonType.Page, slot / 10);
                    builder.AddHtmlLocalized(255, 263, 100, 18, 1044044, LabelColor); // PREV PAGE
                }
            }

            builder.AddButton(220, 60 + index * 20, 4005, 4007, GetButtonID(1, i));
            int nameX = RecipeNameX(ref builder, craftItem, 63 + index * 20);

            if (craftItem.NameNumber > 0)
            {
                builder.AddHtmlLocalized(nameX, 63 + index * 20, 475 - nameX, 18, craftItem.NameNumber, LabelColor);
            }
            else
            {
                builder.AddLabel(nameX, 63 + index * 20, LabelHue, craftItem.NameString);
            }

            builder.AddButton(480, 60 + index * 20, 4011, 4012, GetButtonID(2, i));
        }
    }

    private void CreateSearchList(ref DynamicGumpBuilder builder, string query)
    {
        var rows = SearchRows(query);

        if (rows.Count == 0)
        {
            builder.AddLabel(230, 63, LabelHue, $"No recipes match \"{query}\".");

            return;
        }

        var visible = 0;

        foreach (var (recipe, entry) in rows)
        {
            var slot = visible++;
            var index = slot % 10;

            if (index == 0)
            {
                if (slot > 0)
                {
                    builder.AddButton(370, 260, 4005, 4007, 0, GumpButtonType.Page, slot / 10 + 1);
                    builder.AddHtmlLocalized(405, 263, 100, 18, 1044045, LabelColor); // NEXT PAGE
                }

                builder.AddPage(slot / 10 + 1);

                if (slot > 0)
                {
                    builder.AddButton(220, 260, 4014, 4015, 0, GumpButtonType.Page, slot / 10);
                    builder.AddHtmlLocalized(255, 263, 100, 18, 1044044, LabelColor); // PREV PAGE
                }
            }

            if (recipe != null)
            {
                builder.AddButton(220, 60 + index * 20, 4005, 4007, SearchRowButton + slot);

                int nameX = RecipeNameX(ref builder, recipe, 63 + index * 20);

                if (recipe.NameNumber > 0)
                {
                    builder.AddHtmlLocalized(nameX, 63 + index * 20, 475 - nameX, 18, recipe.NameNumber, LabelColor);
                }
                else
                {
                    builder.AddLabel(nameX, 63 + index * 20, LabelHue, recipe.NameString);
                }

                builder.AddButton(480, 60 + index * 20, 4011, 4012, SearchDetailButton + slot);
            }
            else
            {
                builder.AddButton(220, 60 + index * 20, 4005, 4007, SearchRowButton + slot);
                builder.AddLabel(255, 63 + index * 20, LabelHue, entry.Label);

                if (entry.Hint != null)
                {
                    builder.AddTooltip(1042971, entry.Hint);
                }
            }
        }
    }

    private List<(CraftItem Recipe, CraftMenuEntry Entry)> SearchRows(string query)
    {
        var rows = new List<(CraftItem Recipe, CraftMenuEntry Entry)>();

        foreach (var group in Groups)
        {
            foreach (var item in group.CraftItems)
            {
                if (ShowsRecipe(item) && MatchesRecipeName(item, query))
                {
                    rows.Add((item, null));
                }
            }
        }

        foreach (var section in _sections)
        {
            foreach (var entry in section.Entries)
            {
                if (entry.Label.Contains(query, StringComparison.OrdinalIgnoreCase))
                {
                    rows.Add((null, entry));
                }
            }
        }

        return rows;
    }

    private static bool MatchesRecipeName(CraftItem item, string query)
    {
        var name = item.NameNumber > 0 ? Localization.GetText(item.NameNumber) : item.NameString;

        return name.Contains(query, StringComparison.OrdinalIgnoreCase);
    }

    public void CreateGroupList(ref DynamicGumpBuilder builder)
    {
        var craftGroupCol = Groups;

        var y = 60;
        if (HasRecipeRows)
        {
            builder.AddButton(15, y, 4005, 4007, GetButtonID(6, 3));
            builder.AddHtmlLocalized(50, y + 3, 150, 18, 1044014, LabelColor); // LAST TEN
            y += 20;
        }
        var visible = Enumerable.Range(0, craftGroupCol.Count)
            .Where(i => craftGroupCol[i].CraftItems.Any(ShowsRecipe)).ToArray();
        int rows = UsesNativeEquipmentOptions ? Math.Max(1, visible.Length) : (280 - y) / 20 - _sections.Length;
        int selected = _craftSystem.GetContext(_from)?.LastGroupIndex ?? -1;
        int start = Math.Max(0, Array.IndexOf(visible, selected)) / rows * rows;
        if (start > 0)
            builder.AddButton(146, 60, 4014, 4015, GetButtonID(0, visible[start - rows]));
        if (start + rows < visible.Length)
            builder.AddButton(175, 60, 4005, 4007, GetButtonID(0, visible[start + rows]));

        foreach (int i in visible.Skip(start).Take(rows))
        {
            var craftGroup = craftGroupCol[i];
            builder.AddButton(15, y, 4005, 4007, GetButtonID(0, i));

            if (craftGroup.NameNumber > 0)
            {
                builder.AddHtmlLocalized(50, y + 3, 150, 18, craftGroup.NameNumber, LabelColor);
            }
            else
            {
                builder.AddLabel(50, y + 3, LabelHue, craftGroup.NameString);
            }

            y += 20;
        }
        // Anchor workshop categories so filtering or paging the recipes never moves them.
        if (HasRecipeRows) y = 280 - _sections.Length * 20;
        for (int i = 0; i < _sections.Length; i++)
        {
            builder.AddButton(15, y, 4005, 4007, SectionButton + i);
            builder.AddLabel(50, y + 3, LabelHue, _sections[i].Name);
            y += 20;
        }
    }

    public override void SendTo(NetState ns)
    {
        _from.CloseGump<CraftGumpItem>();

        base.SendTo(ns);
    }

    public static int GetButtonID(int type, int index) => 1 + type + index * 7;

    internal static Type SelectedResource(Mobile from, CraftSystem system, CraftItem item)
    {
        var context = system.GetContext(from);
        var resources = item.UseSubRes2 ? system.CraftSubRes2 : system.CraftSubRes;
        int index = item.UseSubRes2 ? context?.LastResourceIndex2 ?? -1 : context?.LastResourceIndex ?? -1;
        return index >= 0 && index < resources.Count ? resources.GetAt(index).ItemType : null;
    }

    public void CraftItem(CraftItem item) => MakeItem(_from, _craftSystem, _tool, item);

    internal static void MakeItem(Mobile from, CraftSystem system, BaseTool tool, CraftItem item)
    {
        if (!TradeSkillHooks.OffersRecipe(from, item))
        {
            return;
        }

        Type resource = SelectedResource(from, system, item);
        if (TradeSkillHooks.CatalogueCraft?.Invoke(from, system, item, tool, resource) == true)
        {
            return;
        }

        var num = system.CanCraft(from, tool, item.ItemType);
        if (num > 0)
        {
            from.SendGump(new CraftGump(from, system, tool, num));
        }
        else
        {
            system.CreateItem(from, item.ItemType, resource, tool, item);
        }
    }

    public override void OnResponse(NetState sender, in RelayInfo info)
    {
        if (info.ButtonID <= 0)
        {
            return; // Canceled
        }

        if (info.ButtonID >= SearchRowButton)
        {
            var query = _craftSystem.GetContext(_from)?.SearchQuery;

            if (!string.IsNullOrEmpty(query))
            {
                bool details = info.ButtonID >= SearchDetailButton;
                int slot = info.ButtonID - (details ? SearchDetailButton : SearchRowButton);

                var rows = SearchRows(query);

                if (slot >= 0 && slot < rows.Count)
                {
                    var (recipe, entry) = rows[slot];

                    if (details)
                    {
                        if (recipe != null && OffersRecipe(recipe))
                        {
                            _from.SendGump(new CraftGumpItem(_from, _craftSystem, recipe, _tool));
                        }
                    }
                    else if (recipe != null)
                    {
                        CraftItem(recipe);
                    }
                    else
                    {
                        entry.Select();
                    }
                }
            }

            return;
        }
        if (info.ButtonID >= EntryButton)
        {
            int entry = info.ButtonID - EntryButton;
            if (_section >= 0 && entry < _sections[_section].Entries.Length)
                _sections[_section].Entries[entry].Select();
            return;
        }
        if (info.ButtonID >= SectionButton)
        {
            int section = info.ButtonID - SectionButton;
            if (section < _sections.Length)
            {
                _craftSystem.GetContext(_from)?.SearchQuery = null;
                if (_sections[section].Open is { } open) open();
                else
                {
                    var menu = new CraftGump(_from, _craftSystem, _tool, null);
                    menu._section = Array.FindIndex(menu._sections, candidate => candidate.Name == _sections[section].Name);
                    _from.SendGump(menu);
                }
            }
            return;
        }

        var buttonID = info.ButtonID - 1;
        var type = buttonID % 7;
        var index = buttonID / 7;

        var groups = Groups;
        var context = _craftSystem.GetContext(_from);

        switch (type)
        {
            case 0: // Show group
                {
                    if (context == null)
                    {
                        break;
                    }

                    if (index >= 0 && index < groups.Count && groups[index].CraftItems.Any(OffersRecipe))
                    {
                        context.LastGroupIndex = index;
                        context.SearchQuery = null;
                        _from.SendGump(new CraftGump(_from, _craftSystem, _tool, null));
                    }

                    break;
                }
            case 1: // Create item
                {
                    if (context == null)
                    {
                        break;
                    }

                    var groupIndex = context.LastGroupIndex;

                    if (groupIndex >= 0 && groupIndex < groups.Count)
                    {
                        var group = groups[groupIndex];

                        if (index >= 0 && index < group.CraftItems.Count)
                        {
                            CraftItem(group.CraftItems[index]);
                        }
                    }

                    break;
                }
            case 2: // Item details
                {
                    if (context == null)
                    {
                        break;
                    }

                    var groupIndex = context.LastGroupIndex;

                    if (groupIndex >= 0 && groupIndex < groups.Count)
                    {
                        var group = groups[groupIndex];

                        if (index >= 0 && index < group.CraftItems.Count && OffersRecipe(group.CraftItems[index]))
                        {
                            _from.SendGump(new CraftGumpItem(_from, _craftSystem, group.CraftItems[index], _tool));
                        }
                    }

                    break;
                }
            case 3: // Create item (last 10)
                {
                    if (context == null)
                    {
                        break;
                    }

                    var lastTen = context.Items;

                    if (index >= 0 && index < lastTen.Count)
                    {
                        CraftItem(lastTen[index]);
                    }

                    break;
                }
            case 4: // Item details (last 10)
                {
                    if (context == null)
                    {
                        break;
                    }

                    var lastTen = context.Items;

                    if (index >= 0 && index < lastTen.Count && OffersRecipe(lastTen[index]))
                    {
                        _from.SendGump(new CraftGumpItem(_from, _craftSystem, lastTen[index], _tool));
                    }

                    break;
                }
            case 5: // Resource selected
                {
                    if (_page == CraftPage.PickResource && index >= 0 && index < _craftSystem.CraftSubRes.Count)
                    {
                        var res = _craftSystem.CraftSubRes.GetAt(index);

                        if (_from.Skills[_craftSystem.MainSkill].Base < res.RequiredSkill)
                        {
                            _from.SendGump(new CraftGump(_from, _craftSystem, _tool, res.Message));
                        }
                        else
                        {
                            if (context != null)
                            {
                                context.LastResourceIndex = index;
                            }

                            _from.SendGump(new CraftGump(_from, _craftSystem, _tool, null));
                        }
                    }
                    else if (_page == CraftPage.PickResource2 && index >= 0 && index < _craftSystem.CraftSubRes2.Count)
                    {
                        var res = _craftSystem.CraftSubRes2.GetAt(index);

                        if (_from.Skills[_craftSystem.MainSkill].Base < res.RequiredSkill)
                        {
                            _from.SendGump(new CraftGump(_from, _craftSystem, _tool, res.Message));
                        }
                        else
                        {
                            if (context != null)
                            {
                                context.LastResourceIndex2 = index;
                            }

                            _from.SendGump(new CraftGump(_from, _craftSystem, _tool, null));
                        }
                    }

                    break;
                }
            case 6: // Misc. buttons
                {
                    switch (index)
                    {
                        case 0: // Resource selection
                            {
                                if (_craftSystem.CraftSubRes.Init)
                                {
                                    _from.SendGump(new CraftGump(_from, _craftSystem, _tool, null, CraftPage.PickResource));
                                }

                                break;
                            }
                        case 1: // Smelt item
                            {
                                if (_craftSystem.Resmelt)
                                {
                                    Resmelt.Do(_from, _craftSystem, _tool);
                                }

                                break;
                            }
                        case 2: // Make last
                            {
                                if (context == null)
                                {
                                    break;
                                }

                                var item = context.Items.FirstOrDefault(OffersRecipe);

                                if (item != null)
                                {
                                    CraftItem(item);
                                }
                                else
                                {
                                    _from.SendGump(
                                        new CraftGump(
                                            _from,
                                            _craftSystem,
                                            _tool,
                                            1044165, // You haven't made anything yet.
                                            _page
                                        )
                                    );
                                }

                                break;
                            }
                        case 3: // Last 10
                            {
                                if (context == null)
                                {
                                    break;
                                }

                                context.LastGroupIndex = 501;
                                context.SearchQuery = null;
                                _from.SendGump(new CraftGump(_from, _craftSystem, _tool, null));

                                break;
                            }
                        case 4: // Toggle use resource hue
                            {
                                if (context == null)
                                {
                                    break;
                                }

                                context.DoNotColor = !context.DoNotColor;
                                _from.SendGump(new CraftGump(_from, _craftSystem, _tool, null, _page));

                                break;
                            }
                        case 5: // Repair item
                            {
                                if (_craftSystem.Repair)
                                {
                                    Repair.Do(_from, _craftSystem, _tool);
                                }

                                break;
                            }
                        case 6: // Toggle mark option
                            {
                                if (context == null || !_craftSystem.MarkOption || !UsesNativeEquipmentOptions)
                                {
                                    break;
                                }

                                context.MarkOption = context.MarkOption switch
                                {
                                    CraftMarkOption.MarkItem      => CraftMarkOption.DoNotMark,
                                    CraftMarkOption.DoNotMark     => CraftMarkOption.PromptForMark,
                                    CraftMarkOption.PromptForMark => CraftMarkOption.MarkItem,
                                    _                             => context.MarkOption
                                };

                                _from.SendGump(new CraftGump(_from, _craftSystem, _tool, null, _page));

                                break;
                            }
                        case 7: // Resource selection 2
                            {
                                if (OffersSecondaryResources)
                                {
                                    _from.SendGump(
                                        new CraftGump(_from, _craftSystem, _tool, null, CraftPage.PickResource2)
                                    );
                                }

                                break;
                            }
                        case 8: // Enhance item
                            {
                                if (_craftSystem.CanEnhance && UsesNativeEquipmentOptions)
                                {
                                    Enhance.BeginTarget(_from, _craftSystem, _tool);
                                }

                                break;
                            }
                        case 9:
                        case 10:
                            {
                                if (context == null || UsesNativeEquipmentOptions)
                                {
                                    break;
                                }

                                if (index == 9)
                                {
                                    context.FilterBySkill = !context.FilterBySkill;
                                }
                                else
                                {
                                    context.FilterByMaterials = !context.FilterByMaterials;
                                }
                                _from.SendGump(new CraftGump(_from, _craftSystem, _tool, null));
                                break;
                            }
                        case 11: // Search recipes by name
                            {
                                if (context == null)
                                {
                                    break;
                                }

                                var query = info.GetTextEntry(0)?.Trim();

                                context.SearchQuery = string.IsNullOrEmpty(query) ? null : query;

                                _from.SendGump(new CraftGump(_from, _craftSystem, _tool, null));

                                break;
                            }
                    }

                    break;
                }
        }
    }
}
