
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace ExplosiveJump;

/// <summary>Pawn flyer that spawns configured explosive landing effects when its flight completes.</summary>
public class PawnFlyer_ExplosiveLanding : PawnFlyer
{
    public IntVec3 destinationCell = IntVec3.Invalid;

    public Map map;

    public Pawn instigator;

    public List<Thing> ignoreThing = new();

    public PawnFlyerExtension modExtension =>
        def.GetModExtension<PawnFlyerExtension>();

    public override void ExposeData()
    {
        base.ExposeData();

        Scribe_Values.Look(
            ref destinationCell,
            "gwExplosiveLandingDestination",
            IntVec3.Invalid
        );

        Scribe_References.Look(
            ref map,
            "gwExplosiveLandingMap"
        );

        Scribe_References.Look(
            ref instigator,
            "gwExplosiveLandingInstigator",
            saveDestroyedThings: true
        );

        Scribe_Collections.Look(
            ref ignoreThing,
            "gwExplosiveLandingIgnoredThings",
            true,
            LookMode.Reference
        );

        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            RestoreLandingContext();
        }
    }

    public override void SpawnSetup(
        Map map,
        bool respawningAfterLoad)
    {
        base.SpawnSetup(map, respawningAfterLoad);

        RestoreLandingContext(map);
    }

    private void RestoreLandingContext(Map knownMap = null)
    {
        map ??= knownMap ?? Map;
        instigator ??= FlyingPawn;

        if (!destinationCell.IsValid)
        {
            destinationCell = DestinationPos.ToIntVec3();
        }

        ignoreThing ??= new List<Thing>();

        if (instigator != null && !ignoreThing.Contains(instigator))
        {
            ignoreThing.Add(instigator);
        }
    }

    protected override void RespawnPawn()
    {
        RestoreLandingContext();

        base.RespawnPawn();

        var extension = modExtension;

        if (extension == null || !extension.isExplodeOnLanding)
            return;

        if (map == null ||
            !destinationCell.IsValid ||
            !destinationCell.InBounds(map) ||
            extension.damageDef == null)
        {
            Log.Warning(
                "[ExplosiveJump] Invalid landing context. " +
                "Landing explosion skipped."
            );

            return;
        }

        GenExplosion.DoExplosion(
            destinationCell,
            map,
            extension.radius,
            extension.damageDef,
            instigator,
            extension.damageAmount,
            extension.armorPen,
            null,
            null,
            null,
            null,
            null,
            0f,
            1,
            null,
            null,
            255,
            applyDamageToExplosionCellsNeighbors: false,
            null,
            0f,
            1,
            0f,
            damageFalloff: false,
            null,
            ignoreThing
        );
    }
}
