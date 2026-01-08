using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using HarmonyLib;
using RimWorld;
using Verse;
namespace LawExpanded
{

    public class LawExpanded : Mod
    {
        public static LawSettings settings;
        private int selectedTabIndex = 0;
        private readonly string[] tabNames = { "General", "Crimes" };
        public static List<CrimeDef> allCrimesList = new List<CrimeDef>();
        public LawExpanded(ModContentPack content) : base(content)
        {
            settings = GetSettings<LawSettings>();
            new Harmony("LawExpanded").PatchAll();
            allCrimesList = DefDatabase<CrimeDef>.AllDefsListForReading.ToList();
        }
        public override string SettingsCategory()
        {
            return Content.Name;
        }
        public override void DoSettingsWindowContents(Rect inRect)
        {
            // Draw tabs manually
            Rect tabRect = new Rect(inRect.x, inRect.y, inRect.width, 30);
            DrawTabs(tabRect);

            // Draw the content for the selected tab
            Rect contentRect = new Rect(inRect.x, inRect.y + 25, inRect.width-10, inRect.height - 5);//was 35
            switch (selectedTabIndex)
            {
                case 0:
                    settings.DoGeneralSettings(contentRect);
                    break;
                case 1:
                    settings.DoCrimeSettings(contentRect);
                    break;

            }

        }
        private void DrawTabs(Rect rect)
        {
            float tabWidth = rect.width / tabNames.Length;

            for (int i = 0; i < tabNames.Length; i++)
            {
                Rect tabButtonRect = new Rect(rect.x + i * tabWidth, rect.y, tabWidth, rect.height);

                if (Widgets.ButtonText(tabButtonRect, tabNames[i], true, false, true))
                {
                    selectedTabIndex = i;
                }
            }
        }
    }

}
