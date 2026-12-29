using Rimatomics;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Text;
//using Rimatomics;
using Verse;

namespace _1001_FastPlutonium
{
    [DefOf]
    public static class PC1001DefOf
    {
        //Should this be PlutoniumRateUpgrade?
        public static ThingDef plutoniumRateUpgradeDef;
        static PC1001DefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(PC1001DefOf));
        }
    }
}
