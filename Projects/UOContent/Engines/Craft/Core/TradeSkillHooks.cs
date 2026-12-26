using System;
using System.Collections.Generic;
using Server.Items;
using Server.Mobiles;

namespace Server.Engines.Craft;

public delegate BaseCreature.TeachResult? TradeTraining(BaseCreature trainer, SkillName skill, Mobile student,
    int payment, ref int price, bool apply);

public sealed record CraftMenuDetails(double MinimumSkill, double SuccessChance, bool NeedsRecipe, string PrimaryMaterial, string Note);

public sealed record CraftMenuEntry(string Label, Action Select, string Hint = null);
public sealed record CraftMenuSection(string Name, CraftMenuEntry[] Entries, Action Open = null);

public static class TradeSkillHooks
{
    public static Func<Mobile, SkillName, Item, bool, bool> ActionAllowed { get; set; }
    public static Func<Mobile, PowerScroll, bool> PowerScrollUsed { get; set; }
    public static Func<Mobile, BaseTool, bool> ToolUsed { get; set; }
    public static Func<Mobile, CraftSystem, BaseTool, RepairDeed, bool> RepairUsed { get; set; }
    public static Action<BaseWand, int> WandCreated { get; set; }
    public static Func<Mobile, SkillName, Type, BaseTool, bool, bool> RecipeAllowed { get; set; }
    public static Func<Mobile, CraftSystem, CraftItem, BaseTool, bool> RecipeSelected { get; set; }
    public static Func<Mobile, BaseTool, CraftMenuSection[]> CatalogueSections { get; set; }
    public static Func<Mobile, CraftItem, bool> CatalogueAllows { get; set; }
    public static Func<Mobile, CraftSystem, List<CraftGroup>> CatalogueGroups { get; set; }
    public static Func<Mobile, CraftSystem, CraftItem, BaseTool, Type, bool> CatalogueCraft { get; set; }
    public static Action<Mobile, CraftSystem, CraftItem, BaseTool, int>? CraftBulk { get; set; }
    public static Func<Mobile, CraftSystem, CraftItem, Type, CraftMenuDetails> CatalogueDetails { get; set; }
    public static Func<Mobile, CraftItem, Type, bool?> CatalogueMaterials { get; set; }
    public static Func<Mobile, CraftItem, CraftItem> CatalogueHistory { get; set; }
    public static Func<Mobile, CraftSystem, CraftItem, double?> MinimumChance { get; set; }
    public static Func<Mobile, bool> IndependentSkills { get; set; }
    public static Func<Mobile, SkillName, bool> TeachingAllowed { get; set; }
    public static TradeTraining Training { get; set; }
    public static Func<BaseCreature, Mobile, Gold, bool?> TrainingPayment { get; set; }
    public static Func<Mobile, CraftSystem, CraftItem, Type, BaseTool, int, object> BeginCraft { get; set; }
    public static Func<Mobile, CraftSystem, CraftItem, Type, BaseTool, int, object, bool> CompleteCraft { get; set; }
    public static Action<Mobile, BaseTool, Type> ToolUse { get; set; }
    public static Action<BaseTool, IPropertyList> ToolProperties { get; set; }
    public static Action<BaseTool> ToolSupplied { get; set; }
    public static Func<Type[]> AdditionalTinkerTools { get; set; }
    public static Func<Type, int?> ToolPrice { get; set; }
    public static void SpendUse(Mobile from, BaseTool tool, Type output)
    {
        if (ToolUse != null) { ToolUse(from, tool, output); }
        else { tool.UsesRemaining--; }
    }
    public static bool Check(Mobile from, SkillName skill, Item source, bool prompt = false) =>
        ActionAllowed?.Invoke(from, skill, source, prompt) != false;
    public static bool Independent(Mobile from) => IndependentSkills?.Invoke(from) == true;
    public static bool OffersRecipe(Mobile from, CraftItem recipe) => CatalogueAllows?.Invoke(from, recipe) != false;
    public static bool CheckRecipe(Mobile from, CraftSystem system, CraftItem recipe, BaseTool tool, bool prompt = false) =>
        RecipeSelected?.Invoke(from, system, recipe, tool) != false
        && RecipeAllowed?.Invoke(from, system.MainSkill, recipe.ItemType, tool, prompt) != false;
}
