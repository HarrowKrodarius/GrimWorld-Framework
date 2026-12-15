using RimWorld;
using Verse;

namespace GWParryShield;

/// <summary>
/// Applies pose-break effects until the owning pawn
/// receives damage from another pawn.
/// </summary>
public class HediffComp_GW_Posebreak : HediffComp
{
    #region State

    public bool isTakenDamage;

    /// <inheritdoc/>
    public override bool CompShouldRemove => isTakenDamage;

    #endregion

    #region Serialization

    /// <inheritdoc/>
    public override void CompExposeData()
    {
        base.CompExposeData();

        Scribe_Values.Look(
            ref isTakenDamage,
            "isTakenDamage",
            false);
    }

    #endregion

    #region Damage notifications

    /// <inheritdoc/>
    public override void Notify_PawnPostApplyDamage(
        DamageInfo dinfo,
        float totalDamageDealt)
    {
        base.Notify_PawnPostApplyDamage(
            dinfo,
            totalDamageDealt);

        if (dinfo.Instigator is Pawn)
            isTakenDamage = true;
    }

    #endregion
}

/// <summary>
/// Tracks the active parry window, its consumed state,
/// and the cooldown applied when the window expires.
/// </summary>
public class HediffComp_GW_Parry : HediffComp
{
    #region State

    public bool isTriggered = false;
    public int parryCooldown = 0;

    public HediffExtension_GW_Parryable modExtension =>
        parent.def.GetModExtension<HediffExtension_GW_Parryable>();

    /// <inheritdoc/>
    public override bool CompShouldRemove => isTriggered;

    #endregion

    #region Serialization

    /// <inheritdoc/>
    public override void CompExposeData()
    {
        base.CompExposeData();

        Scribe_Values.Look(
            ref isTriggered,
            "isTriggered",
            false);

        Scribe_Values.Look(
            ref parryCooldown,
            "parryCooldown",
            0);
    }

    #endregion

    #region Lifecycle

    /// <inheritdoc/>
    public override void CompPostTick(
        ref float severityAdjustment)
    {
        base.CompPostTick(ref severityAdjustment);
    }

    /// <inheritdoc/>
    public override void CompPostPostRemoved()
    {
        base.CompPostPostRemoved();

        if (Pawn == null
            || Pawn.Dead
            || Pawn.health == null
            || ParryGalore_DefOf.GW_ParryCooldown == null)
        {
            return;
        }

        giveHediff(
            Pawn,
            ParryGalore_DefOf.GW_ParryCooldown,
            parryCooldown,
            1f);
    }

    #endregion

    #region Hediff application

    /// <summary>
    /// Creates and applies a configured hediff to the
    /// requested target pawn.
    /// </summary>
    /// <param name="target">The receiving pawn.</param>
    /// <param name="hediffDef">The hediff to apply.</param>
    /// <param name="duration">The duration in ticks.</param>
    /// <param name="severity">The initial severity.</param>
    public void giveHediff(
        Pawn target,
        HediffDef hediffDef,
        int duration,
        float severity)
    {
        if (target == null
            || target.Dead
            || target.health == null
            || hediffDef == null)
        {
            return;
        }

        Hediff hediff = ParryUtility.CreateHediff(
            target,
            hediffDef,
            duration,
            severity);

        if (hediff != null)
            target.health.AddHediff(hediff);
    }

    #endregion
}
