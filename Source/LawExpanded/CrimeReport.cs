using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using Verse;
namespace LawExpanded
{
    public class CrimeReport
    {
        
        public Pawn culprit;
        public Pawn victim;
        public List<CrimeDef> crimes = new List<CrimeDef>();
        public List<int> witnesses = new List<int>();
        public float amountStolen = 0;
        
        
        public CrimeReport(Pawn p,CrimeDef firstCrime, Pawn victim=null,float amountStolen=0)
        {
            culprit = p;
            crimes.Add(firstCrime);
            this.victim = victim;
            this.amountStolen = amountStolen;
            this.witnesses.AddRange(TheftUtility.PawnsWithLineOfSight(p, p.MapHeld));
            FinalizeCtor();
        }
        private void FinalizeCtor()
        {
            try
            {
                witnesses.Remove(victim.thingIDNumber);
            }
            catch (Exception)
            {
            }
            
        }
    }
}
