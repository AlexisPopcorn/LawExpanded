using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using Verse;
using HarmonyLib;
using UnityEngine;

namespace LawExpanded
{
    [HarmonyPatch(typeof(SocialCardUtility), "DrawRelationsAndOpinions")]
    public class SocialCard_Patch
    {
        private static readonly Vector2 RoleChangeButtonSize = new Vector2(115f, 28f);
        public static bool Prefix(Rect rect, Pawn selPawnForSocialInfo)
        {
            if (selPawnForSocialInfo.Faction != Faction.OfPlayer)
            {
                return true;
            }
            Rect rect3 = new Rect(0f, 5f, rect.width, 40f);
            Widgets.BeginGroup(rect);
            Text.Font = GameFont.Small;
            GUI.color = Color.white;
            float y = rect.y + rect3.height + 30f;
            Rect rect2 = new Rect(rect.width - 150f, y, RoleChangeButtonSize.x, RoleChangeButtonSize.y);
            rect2.xMax = rect.width - 26f - 1f;// was rect.width - 26f - 4f
            if (Widgets.ButtonText(rect2, "Crime Record", drawBackground: true, doMouseoverSound: true, true))
            {
                CrimeRecordWindow w=new CrimeRecordWindow(pawn: selPawnForSocialInfo);
                Find.WindowStack.Add(w);
            }
            Widgets.EndGroup();
            GUI.color = Color.white;
            return true;
        }
    }
}
