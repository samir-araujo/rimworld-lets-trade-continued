using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace LetsTradeContinued
{
    public enum Frequency { Never, Rare, Uncommon, Average, Common, VeryCommon, Abundant }

    public class TraderEntry
    {
        public readonly string DefName;
        public readonly string TitleKey;
        public readonly Frequency Default;

        public TraderEntry(string defName, string shortKey, Frequency defaultValue)
        {
            DefName = defName;
            TitleKey = shortKey + "Freq_Title";
            Default = defaultValue;
        }
    }

    public class LetsTradeSettings : ModSettings
    {
        // Only choices that differ from the default are stored.
        private Dictionary<string, Frequency> overrides = new Dictionary<string, Frequency>();

        public Frequency Get(TraderEntry entry)
        {
            return overrides.TryGetValue(entry.DefName, out Frequency value) ? value : entry.Default;
        }

        public void Set(TraderEntry entry, Frequency value)
        {
            if (value == entry.Default) overrides.Remove(entry.DefName);
            else overrides[entry.DefName] = value;
        }

        public void Reset()
        {
            overrides.Clear();
        }

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref overrides, "frequencies", LookMode.Value, LookMode.Value);
            if (overrides == null) overrides = new Dictionary<string, Frequency>();
        }
    }

    public class LetsTradeMod : Mod
    {
        private const float RowHeight = 30f;
        private const float GroupGap = 14f;

        private static readonly TraderEntry[][] Groups =
        {
            new[]
            {
                new TraderEntry("Caravan_Neolithic_BulkGoods", "BulkTrib", Frequency.VeryCommon),
                new TraderEntry("Caravan_Neolithic_WarMerchant", "WarTrib", Frequency.Average),
                new TraderEntry("Caravan_Neolithic_Slaver", "SlaveTrib", Frequency.Average),
                new TraderEntry("Caravan_Neolithic_ShamanMerchant", "ShamTrib", Frequency.Average),
                new TraderEntry("Caravan_Neolithic_Farming", "FarmTrib", Frequency.VeryCommon),
                new TraderEntry("Caravan_Neolithic_Mining", "MineTrib", Frequency.VeryCommon),
                new TraderEntry("Caravan_Neolithic_Textiles", "TextTrib", Frequency.Common),
                new TraderEntry("Caravan_Neolithic_Medical", "MediTrib", Frequency.Average),
                new TraderEntry("Caravan_Neolithic_Art", "ArtTrib", Frequency.Average),
                new TraderEntry("Caravan_Neolithic_Odd", "OddTrib", Frequency.Uncommon)
            },
            new[]
            {
                new TraderEntry("Caravan_Outlander_BulkGoods", "BulkOut", Frequency.VeryCommon),
                new TraderEntry("Caravan_Outlander_CombatSupplier", "CombOut", Frequency.Average),
                new TraderEntry("Caravan_Outlander_PirateMerchant", "PiraOut", Frequency.Average),
                new TraderEntry("Caravan_Outlander_Exotic", "ExoOut", Frequency.Average),
                new TraderEntry("Caravan_Outlander_Farming", "FarmOut", Frequency.VeryCommon),
                new TraderEntry("Caravan_Outlander_Mining", "MineOut", Frequency.VeryCommon),
                new TraderEntry("Caravan_Outlander_Textiles", "TextOut", Frequency.Common),
                new TraderEntry("Caravan_Outlander_Medical", "MediOut", Frequency.Average),
                new TraderEntry("Caravan_Outlander_Drugs", "DrugOut", Frequency.Average),
                new TraderEntry("Caravan_Outlander_Archeological", "ArchOut", Frequency.Uncommon)
            },
            new[]
            {
                new TraderEntry("Orbital_BulkGoods", "BulkOrb", Frequency.VeryCommon),
                new TraderEntry("Orbital_CombatSupplier", "CombOrb", Frequency.Average),
                new TraderEntry("Orbital_PirateMerchant", "PiraOrb", Frequency.Average),
                new TraderEntry("Orbital_Exotic", "ExoOrb", Frequency.Average),
                new TraderEntry("Orbital_Farming", "FarmOrb", Frequency.VeryCommon),
                new TraderEntry("Orbital_Textiles", "TextOrb", Frequency.Common),
                new TraderEntry("Orbital_Butcher", "ButchOrb", Frequency.Common),
                new TraderEntry("Orbital_Medical", "MediOrb", Frequency.Common),
                new TraderEntry("Orbital_Drug", "DrugOrb", Frequency.Average),
                new TraderEntry("Orbital_Factory", "FactOrb", Frequency.Common),
                new TraderEntry("Orbital_Mining", "MineOrb", Frequency.Average),
                new TraderEntry("Orbital_Archelogical", "ArchOrb", Frequency.Uncommon),
                new TraderEntry("Orbital_Livestock", "LiveOrb", Frequency.Common),
                new TraderEntry("Orbital_Restaurant", "RestOrb", Frequency.Uncommon),
                new TraderEntry("Orbital_Scrap", "ScrapOrb", Frequency.Average),
                new TraderEntry("Orbital_Cannibal", "CaniOrb", Frequency.Uncommon),
                new TraderEntry("Orbital_Rare", "RareOrb", Frequency.Rare)
            }
        };

        private static LetsTradeSettings settings;
        private Vector2 scroll;

        public LetsTradeMod(ModContentPack content) : base(content)
        {
            settings = GetSettings<LetsTradeSettings>();
            // Defs do not exist yet when mod classes are created.
            LongEventHandler.ExecuteWhenFinished(Apply);
        }

        public override string SettingsCategory()
        {
            return "Let's Trade! (Continued)";
        }

        public override void WriteSettings()
        {
            base.WriteSettings();
            Apply();
        }

        // Average is 1, the game's default commonality, so traders from DLCs and other mods keep their share.
        private static float Commonality(Frequency frequency)
        {
            switch (frequency)
            {
                case Frequency.Rare: return 0.2f;
                case Frequency.Uncommon: return 0.5f;
                case Frequency.Average: return 1f;
                case Frequency.Common: return 1.5f;
                case Frequency.VeryCommon: return 2f;
                case Frequency.Abundant: return 4f;
                default: return 0f;
            }
        }

        private static void Apply()
        {
            foreach (TraderEntry entry in Groups.SelectMany(g => g))
            {
                TraderKindDef def = DefDatabase<TraderKindDef>.GetNamedSilentFail(entry.DefName);
                if (def != null) def.commonality = Commonality(settings.Get(entry));
            }
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            if (Widgets.ButtonText(new Rect(inRect.x, inRect.y, 220f, RowHeight), "LetsTrade_Reset".Translate()))
                settings.Reset();

            Rect outer = new Rect(inRect.x, inRect.y + RowHeight + 10f, inRect.width, inRect.height - RowHeight - 10f);
            float height = Groups.Sum(g => g.Length * RowHeight + GroupGap);
            Rect inner = new Rect(0f, 0f, outer.width - 20f, height);

            Widgets.BeginScrollView(outer, ref scroll, inner);
            float y = 0f;
            foreach (TraderEntry[] group in Groups)
            {
                foreach (TraderEntry entry in group)
                {
                    DrawRow(new Rect(0f, y, inner.width, RowHeight), entry);
                    y += RowHeight;
                }
                Widgets.DrawLineHorizontal(0f, y + GroupGap / 2f, inner.width);
                y += GroupGap;
            }
            Widgets.EndScrollView();
        }

        private static void DrawRow(Rect row, TraderEntry entry)
        {
            Widgets.DrawHighlightIfMouseover(row);
            TooltipHandler.TipRegion(row, "Freq_Desc".Translate());
            Widgets.Label(new Rect(row.x + 4f, row.y + 4f, row.width - 190f, row.height - 4f), entry.TitleKey.Translate());

            Rect button = new Rect(row.xMax - 180f, row.y + 1f, 180f, row.height - 2f);
            if (!Widgets.ButtonText(button, Label(settings.Get(entry)))) return;

            List<FloatMenuOption> options = new List<FloatMenuOption>();
            foreach (Frequency value in Enum.GetValues(typeof(Frequency)))
            {
                Frequency choice = value;
                options.Add(new FloatMenuOption(Label(choice), () => settings.Set(entry, choice)));
            }
            Find.WindowStack.Add(new FloatMenu(options));
        }

        private static string Label(Frequency frequency)
        {
            return ("enum_" + frequency).Translate();
        }
    }
}
