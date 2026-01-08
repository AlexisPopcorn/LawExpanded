using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using Verse;
namespace LawExpanded
{
    public static class Logg
    {
        public static void M(string a)
        {
            if (!LawSettings.debug)
            {
                return;
            }
            Log.Message("" + a);

        }
    }
}
