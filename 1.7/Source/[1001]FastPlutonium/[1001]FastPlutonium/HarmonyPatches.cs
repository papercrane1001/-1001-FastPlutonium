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
            try
            {
                CompUpgradable? UG = __instance.GetComp<CompUpgradable>();
                if(UG != null)
                {
                    if (UG.HasUpgrade(PC1001DefOf.PlutoniumRateUpgrade))
                    {
                        __result = 0.0004f;
                    }
                }
            }
            catch
            {
                throw new Exception("Fault belongs to FastPlutonium mod, PlutoniumProcPatch class");
            }
        }
    }
    [HarmonyPatch(typeof(Building_PlutoniumProc), "TakeOutFuel", MethodType.Normal)]
    public static class PlutoniumProcWastePatch
    {
        [HarmonyPostfix]
        public static void Postfix(Building_PlutoniumProc __instance, ref Thing __result)
        {
            if (!__instance.Fermented)
            {
                return;
            }
            CompUpgradable? UG = __instance.GetComp<CompUpgradable>();
            if (UG != null)
            {
                if (UG.HasUpgrade(PC1001DefOf.PlutoniumRateUpgrade))
                {
                    //Thing thing3 = ThingMaker.MakeThing(DubDef.NuclearWaste, null);
                    //thing3.stackCount = __instance.rodcount;
                    //__instance.Reset(); //Reset is not public
                    if (__result.stackCount > 0)
                    {
                        __result.stackCount = __result.stackCount * 3;
                    }
                    //__result = thing3;
                }
            }
            
        }
    }
}
