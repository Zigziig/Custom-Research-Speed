using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace CustomResearchSpeed
{
    [StaticConstructorOnStartup]
    public static class CustomResearchSpeedPatch
    {
        static CustomResearchSpeedPatch()
        {
            var harmony = new Harmony("zigziig.rimworld.mod.customresearchspeed");
            MethodInfo target = AccessTools.Method(
                typeof(StatWorker),
                "GetValue",
                new[] { typeof(StatRequest), typeof(bool) }
            );

            harmony.Patch(
                original: target,
                postfix: new HarmonyMethod(typeof(CustomResearchSpeedPatch), nameof(Postfix_GetValue))
            );
        }

        public static void Postfix_GetValue(StatWorker __instance, ref float __result, StatRequest req, bool applyPostProcess)
        {
            var statField = AccessTools.Field(typeof(StatWorker), "stat");
            StatDef stat = (StatDef)statField.GetValue(__instance);

            if (stat == StatDefOf.ResearchSpeed && req.HasThing && req.Thing is Pawn)
            {
                __result *= CustomResearchSpeedMod.settings.researchMultiplier;
            }
        }
    }
    public static class ResearchCostUtil
    {
        private static float currentAppliedMultiplier = 1f;

        private static FieldInfo FindProgressField()
        {
            var t = typeof(ResearchManager);
            var f = AccessTools.Field(t, "progress") ?? AccessTools.Field(t, "progressInt");
            if (f != null) return f;

            foreach (var fi in t.GetFields(BindingFlags.Instance | BindingFlags.NonPublic))
            {
                var ft = fi.FieldType;
                if (ft.IsGenericType)
                {
                    var args = ft.GetGenericArguments();
                    if (args.Length == 2 && args[0] == typeof(ResearchProjectDef) && args[1] == typeof(float))
                        return fi;
                }
            }
            return null;
        }

        private static MethodInfo FindFinishProject()
        {
            // Try (ResearchProjectDef, bool, Pawn)
            var mi = AccessTools.Method(typeof(ResearchManager), "FinishProject",
                new[] { typeof(ResearchProjectDef), typeof(bool), typeof(Pawn) });
            if (mi != null) return mi;

            // Fall back to (ResearchProjectDef, bool)
            mi = AccessTools.Method(typeof(ResearchManager), "FinishProject",
                new[] { typeof(ResearchProjectDef), typeof(bool) });
            return mi;
        }

        public static void ApplyMultiplier(float newMultiplier)
        {
            if (Current.Game == null) return;
            if (newMultiplier <= 0f) newMultiplier = 0.01f;

            var rm = Find.ResearchManager;
            if (rm == null)
            {
                Log.Warning("[CustomResearchSpeed] ResearchManager not ready; try again in-game.");
                return;
            }

            // Snapshot what was finished BEFORE scaling
            var finishedBefore = DefDatabase<ResearchProjectDef>.AllDefsListForReading
                .Where(d => d.IsFinished).ToList();

            // Rescale base costs (relative)
            foreach (var def in DefDatabase<ResearchProjectDef>.AllDefsListForReading)
                def.baseCost = (def.baseCost / currentAppliedMultiplier) * newMultiplier;

            // Rescale any partial progress (Dictionary/DefMap/IDictionary)
            var progressField = FindProgressField();
            var progressObj = progressField?.GetValue(rm);

            if (progressObj is Dictionary<ResearchProjectDef, float> dict)
            {
                var keys = dict.Keys.ToList();
                foreach (var def in keys)
                    dict[def] = (dict[def] / currentAppliedMultiplier) * newMultiplier;
            }
            else if (progressObj is DefMap<ResearchProjectDef, float> defMap)
            {
                foreach (var def in DefDatabase<ResearchProjectDef>.AllDefsListForReading)
                    defMap[def] = (defMap[def] / currentAppliedMultiplier) * newMultiplier;
            }
            else if (progressObj is System.Collections.IDictionary idict)
            {
                var keys = new List<object>();
                foreach (var k in idict.Keys) keys.Add(k);
                foreach (var k in keys)
                {
                    var val = (float)idict[k];
                    idict[k] = (val / currentAppliedMultiplier) * newMultiplier;
                }
            }

            // Re-finish those that were finished before (API-safe)
            var finishMI = FindFinishProject();
            if (finishMI != null)
            {
                foreach (var def in finishedBefore)
                {
                    if (!def.IsFinished)
                    {
                        var parms = finishMI.GetParameters();
                        if (parms.Length == 3)        // FinishProject(ResearchProjectDef, bool doDialog, Pawn researcher)
                            finishMI.Invoke(rm, new object[] { def, false, null });
                        else if (parms.Length == 2)   // FinishProject(ResearchProjectDef, bool doDialog)
                            finishMI.Invoke(rm, new object[] { def, false });
                    }
                }
            }
            else
            {
                // No fallback: if FinishProject couldn't be found, just log it.
                Log.Warning("[CustomResearchSpeed] Could not locate ResearchManager.FinishProject via reflection.");
            }

            currentAppliedMultiplier = newMultiplier;

            // Nudge systems that rely on research (optional, harmless)
            rm.ReapplyAllMods();
        }
        public static void EnsureAppliedFromSettings(float desired)
        {
            // If already applied, skip; else apply.
            if (System.Math.Abs(desired - currentAppliedMultiplier) > 0.0001f)
                ApplyMultiplier(desired);
        }
    }
}