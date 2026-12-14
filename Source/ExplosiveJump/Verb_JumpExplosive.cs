
using RimWorld;
using RimWorld.Utility;
using UnityEngine;
using Verse;

namespace ExplosiveJump;

/// <summary>Jump verb that targets a landing location and triggers explosive landing effects.</summary>
public class Verb_JumpExplosive : Verb
{
    private float cachedEffectiveRange = -1f;

    public override float EffectiveRange
    {
        get
        {
            if (cachedEffectiveRange < 0f)
            {
                cachedEffectiveRange = verbProps.range;
            }

            return cachedEffectiveRange;
        }
    }

    public override bool MultiSelect => true;

    public PawnFlyerExtension modExtension =>
        EquipmentSource?.def.GetModExtension<PawnFlyerExtension>();

    protected override bool TryCastShot()
    {
        var extension = modExtension;

        if (extension == null || extension.pawnFlyerDef == null)
            return false;

        return DoJump(
            CasterPawn,
            currentTarget,
            ReloadableCompSource,
            verbProps,
            null,
            default,
            extension.pawnFlyerDef
        );
    }

    public override void OrderForceTarget(LocalTargetInfo target)
    {
        JumpUtility.OrderJump(
            CasterPawn,
            target,
            this,
            EffectiveRange
        );
    }

    public override bool ValidateTarget(
        LocalTargetInfo target,
        bool showMessages = true)
    {
        if (caster == null)
            return false;

        if (!CanHitTarget(target) ||
            !JumpUtility.ValidJumpTarget(
                caster,
                caster.Map,
                target.Cell))
        {
            return false;
        }

        return ReloadableUtility.CanUseConsideringQueuedJobs(
            CasterPawn,
            EquipmentSource
        );
    }

    public override bool CanHitTargetFrom(
        IntVec3 root,
        LocalTargetInfo targ)
    {
        return JumpUtility.CanHitTargetFrom(
            CasterPawn,
            root,
            targ,
            EffectiveRange
        );
    }

    public override void OnGUI(LocalTargetInfo target)
    {
        if (caster != null &&
            CanHitTarget(target) &&
            JumpUtility.ValidJumpTarget(
                caster,
                caster.Map,
                target.Cell))
        {
            base.OnGUI(target);
        }
        else
        {
            GenUI.DrawMouseAttachment(TexCommand.CannotShoot);
        }
    }

    public override void DrawHighlight(LocalTargetInfo target)
    {
        if (caster == null || !caster.Spawned)
            return;

        if (target.IsValid &&
            JumpUtility.ValidJumpTarget(
                caster,
                caster.Map,
                target.Cell))
        {
            GenDraw.DrawTargetHighlightWithLayer(
                target.CenterVector3,
                AltitudeLayer.MetaOverlays
            );
        }

        GenDraw.DrawRadiusRing(
            caster.Position,
            EffectiveRange,
            Color.white,
            c => GenSight.LineOfSight(
                     caster.Position,
                     c,
                     caster.Map
                 ) &&
                 JumpUtility.ValidJumpTarget(
                     caster,
                     caster.Map,
                     c
                 )
        );
    }

    public static bool DoJump(
        Pawn pawn,
        LocalTargetInfo currentTarget,
        CompApparelReloadable comp,
        VerbProperties verbProps,
        Ability triggeringAbility = null,
        LocalTargetInfo target = default,
        ThingDef pawnFlyerOverride = null)
    {
        if (pawn == null || pawn.Map == null)
            return false;

        if (comp != null && !comp.CanBeUsed(out _))
            return false;

        ThingDef flyerDef =
            pawnFlyerOverride ?? ThingDefOf.PawnFlyer;

        if (flyerDef.thingClass == null ||
            !typeof(PawnFlyer_ExplosiveLanding)
                .IsAssignableFrom(flyerDef.thingClass))
        {
            Log.Error(
                "[ExplosiveJump] Invalid explosive pawn flyer definition."
            );

            return false;
        }

        IntVec3 position = pawn.Position;
        IntVec3 cell = currentTarget.Cell;
        Map map = pawn.Map;

        bool wasSelected = Find.Selector.IsSelected(pawn);

        var flyer = PawnFlyer.MakeFlyer(
            flyerDef,
            pawn,
            cell,
            verbProps.flightEffecterDef,
            verbProps.soundLanding,
            verbProps.flyWithCarriedThing,
            null,
            triggeringAbility,
            target
        ) as PawnFlyer_ExplosiveLanding;

        if (flyer == null)
            return false;

        comp?.UsedOnce();

        flyer.destinationCell = cell;
        flyer.map = map;
        flyer.instigator = pawn;
        flyer.ignoreThing.Add(pawn);

        FleckMaker.ThrowDustPuff(
            position.ToVector3Shifted() +
            Gen.RandomHorizontalVector(0.5f),
            map,
            2f
        );

        GenSpawn.Spawn(flyer, cell, map);

        if (wasSelected)
        {
            Find.Selector.Select(
                pawn,
                playSound: false,
                forceDesignatorDeselect: false
            );
        }

        return true;
    }
}
