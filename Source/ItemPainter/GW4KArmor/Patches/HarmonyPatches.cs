using GW4KArmor.Data;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using System.Collections.Generic;
using System.Linq;

namespace GW4KArmor.Patches
{
    internal static class HarmonyPatches
    {

        [HarmonyPatch(typeof(ApparelGraphicRecordGetter), nameof(ApparelGraphicRecordGetter.TryGetGraphicApparel))]
        public static class ApparelGraphicRecordGetter_TryGetGraphicApparel
        {
            public static void Postfix(Apparel apparel, bool __result, ref ApparelGraphicRecord rec)
            {
                if (!__result || Core.MaskShader == null)
                    return;

                var comp = apparel?.GetComp<Comp_TriColorMask>();

                if (comp == null)
                    return;

                var graphic = TriMaskGraphicPool
                    .GraphicFromComp<Graphic_TriColorMask>(comp);

                if (graphic != null)
                    rec.graphic = graphic;
            }
        }



        [HarmonyPatch(typeof(GraphicData), nameof(GraphicData.GraphicColoredFor))]
        public static class GraphicData_GraphicColoredFor
        {
            public static bool Prefix(Thing t, ref Graphic __result)
            {
                if (Core.MaskShader == null)
                    return true;

                if (!(t is ThingWithComps thingWithComps))
                    return true;

                var comp = thingWithComps.GetComp<Comp_TriColorMask>();

                if (comp == null)
                    return true;

                Graphic graphic;

                if (t is Apparel)
                    graphic = TriMaskGraphicPool
                        .GraphicFromComp<Graphic_TriColorMask>(comp);
                else
                    graphic = TriMaskGraphicPool
                        .GraphicFromComp<Graphic_TriColorMask_Single>(comp);

                if (graphic == null)
                    return true;

                __result = graphic;
                return false;
            }
        }



        [HarmonyPatch(typeof(ShaderUtility), nameof(ShaderUtility.SupportsMaskTex))]
        public static class ShaderUtility_SupportsMaskTex
        {
            public static void Postfix(Shader shader, ref bool __result)
            {
                if (Core.MaskShader != null && shader == Core.MaskShader)
                {
                    __result = true;
                }
            }
        }


        [HarmonyPatch(typeof(ThingIDMaker), nameof(ThingIDMaker.GiveIDTo))]
        public static class ThingIDPatch
        {
            [HarmonyPriority(800)]
            private static bool Prefix(Thing t)
            {
                if (active != 0)
                {
                    t.thingIDNumber = 69420;
                    return false;
                }
                return true;
            }

            private static int active;

            public readonly ref struct Scope
            {
                public Scope(bool uselessFlag = true)
                {
                    active++;
                }

                public void Dispose()
                {
                    var flag = active > 0;
                    if (flag) active--;
                }
            }
        }

        //Inject Painting-Tool Gizmo on items with PaintableThingExtension
        [HarmonyPatch(typeof(Pawn), nameof(Pawn.GetGizmos))]
        public static class Pawn_GetGizmosPatch
        {
            private static List<ThingWithComps> tempList = new List<ThingWithComps>();
            public static void Postfix(Pawn __instance, ref IEnumerable<Gizmo> __result)
            {
                tempList.Clear();
                if (__instance.equipment != null && __instance.apparel != null)
                {
                    tempList.AddRange(__instance.equipment.AllEquipmentListForReading);
                    tempList.AddRange(__instance.apparel.WornApparel);
                    var comps = tempList.Select(a => a.GetComp<Comp_TriColorMask>()).Where(c => c != null)?.ToList();
                    if (comps == null) return;
                    if (comps.Count < 1) return;
                    var firstComp = comps.First();
                    if (comps.Count == 1)
                    {
                        var gizmo = firstComp.PaintGizmo;
                        __result = __result.Append(gizmo);
                    }

                    if (comps.Count > 1)
                    {
                        var gizmo = firstComp.PaintGizmoMulti;
                        gizmo.pawn = __instance;
                        __result = __result.Append(gizmo);
                    }
                }
            }
        }

    }
}