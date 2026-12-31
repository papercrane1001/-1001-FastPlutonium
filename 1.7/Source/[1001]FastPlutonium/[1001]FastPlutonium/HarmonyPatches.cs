using HarmonyLib;
using Rimatomics;
using System;
using System.Collections.Generic;
using System.Text;
using Verse;

namespace _1001_FastPlutonium
{
    [HarmonyPatch(typeof(Building_PlutoniumProc), "ProgressPerTickAtCurrentTemp", MethodType.Getter)]
    public static class PlutoniumProcPatch
    {
        public static void Postfix(Building_PlutoniumProc instance, ref float __result)
        {
            //Rimatomics.Building_Obelisk
            //if (this.UG.HasUpgrade(DubDef.BeamSplitter))
            //public CompUpgradable UG;
            //UG = GetComp<CompUpgradable>();
            try
            {
                var UG = instance.GetComp<CompUpgradable>();
                Log.Message("Point1");
                if (UG.HasUpgrade(PC1001DefOf.plutoniumRateUpgradeDef))
                {
                    Log.Message("Point2");
                    Log.Message(__result.ToString());
                    __result = 0.0004f;
                    Log.Message(__result.ToString());
                }
            }
            catch
            {
                throw new Exception("Fault belongs to FastPlutonium mod, PlutoniumProcPatch class");
            }
        }
    }
}
