using HarmonyLib;
using Rimatomics;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Verse;

namespace _1001_FastPlutonium
{
    [StaticConstructorOnStartup]
    public static class PC1001Patcher
    {
        static PC1001Patcher()
        {
            var harmony = new Harmony("papercrane1001.FastPlutonium");
            Assembly asm = Assembly.GetExecutingAssembly();
            harmony.PatchAll(asm);
        }
    }

    [HarmonyPatch(typeof(Building_PlutoniumProc), "ProgressPerTickAtCurrentTemp", MethodType.Getter)]
    public static class PlutoniumProcPatch
    {
        [HarmonyPostfix]
        public static void Postfix(Building_PlutoniumProc __instance, ref float __result)
        {
            //Rimatomics.Building_Obelisk
            //if (this.UG.HasUpgrade(DubDef.BeamSplitter))
            //public CompUpgradable UG;
            //UG = GetComp<CompUpgradable>();
            try
            {
                CompUpgradable? UG = __instance.GetComp<CompUpgradable>();
                if(UG != null)
                {
                    //Log.Message("Point1");
                    if (UG.HasUpgrade(PC1001DefOf.PlutoniumRateUpgrade))
                    {
                        //Log.Message("Point2");
                        //Log.Message(__result.ToString());
                        __result = 0.0004f;
                        //Log.Message(__result.ToString());
                    }
                }
                
            }
            catch
            {
                throw new Exception("Fault belongs to FastPlutonium mod, PlutoniumProcPatch class");
            }
        }
    }
}
