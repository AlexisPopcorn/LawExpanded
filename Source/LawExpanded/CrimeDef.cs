using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using Verse;
namespace LawExpanded
{
    public class CrimeDef : Def
    {
        public int sentenceMinDays=1;
        public int sentenceMaxDays=30;
        public float baseChance=0.01f;

        private Type workerClass = typeof(CrimeWorker);
        private CrimeWorker workerInt;
        public CrimeWorker Worker
        {
            get
            {
                if (workerInt == null)
                {
                    workerInt = (CrimeWorker)Activator.CreateInstance(workerClass);
                }
                return workerInt;
            }
        }
    }
}
