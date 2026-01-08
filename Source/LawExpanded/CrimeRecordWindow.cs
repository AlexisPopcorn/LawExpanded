using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using UnityEngine;
using Verse;
namespace LawExpanded
{
    public class CrimeRecordWindow : Window
    {
        public Pawn p;
        public override Vector2 InitialSize => new Vector2(500f, 350f);
        public CrimeRecordWindow(Pawn pawn)
        {
            p = pawn;
            forcePause = true;
            doCloseX = true;
            closeOnClickedOutside = true;
        }
        public override void DoWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            listing.Label("Crime Record");
            listing.GapLine();
            listing.Label("Crimes commited by " + p.Name+":");
            foreach (CrimeReport item in CrimeEvent_WorldComponent.AllCrimeReports)
            {
                if (item.culprit == p)
                {
                    string amount = "";
                    if (item.amountStolen > 0)
                    {
                        amount = "" + item.amountStolen + "$ stolen. ";
                    }
                    listing.Label("" + item.crimes.First().label + ". " + item.witnesses.Count() + " witnesses. " + amount);
                }
            }
            listing.End();
            Rect inRect2 = new Rect(0f, 40f, inRect.width, inRect.height - 40f - Window.CloseButSize.y);

        }
    }
}
