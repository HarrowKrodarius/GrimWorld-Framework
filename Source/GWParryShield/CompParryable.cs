using RimWorld;
using Verse;

namespace GWParryShield;

/// <summary>
/// Marks an equipped weapon or apparel item as capable
/// of triggering GrimWorld parry effects.
/// </summary>
public class GW_CompParryable : ThingComp
{
    #region State and properties

    public float parryChance;

    /// <summary>
    /// Gets the configured parry component properties.
    /// </summary>
    public CompProperties_GW_Parryable Props =>
        (CompProperties_GW_Parryable)props;

    /// <summary>
    /// Gets the configured parry effect extension.
    /// </summary>
    public HediffExtension_GW_Parryable extension =>
        Props?.parryHediff
            ?.GetModExtension<HediffExtension_GW_Parryable>();

    /// <summary>
    /// Gets the effective parry chance, preserving the
    /// historical component-level override behavior.
    /// </summary>
    public float parryChanceGet
    {
        get
        {
            if (parryChance <= 0f)
                parryChance = Props.parryChance;

            return parryChance;
        }
    }

    /// <summary>
    /// Gets the pawn currently wearing or equipping
    /// the item containing this component.
    /// </summary>
    public Pawn currentWearer
    {
        get
        {
            if (parent is Apparel apparel)
                return apparel.Wearer;

            if (parent?.TryGetComp<CompEquippable>() != null)
            {
                return (parent.ParentHolder
                    as Pawn_EquipmentTracker)?.pawn;
            }

            return null;
        }
    }

    #endregion

    #region Parry activation

    /// <summary>
    /// Attempts to activate a parry window for the
    /// current wearer.
    /// </summary>
    public void DoParry()
    {
        TryActivateParry(out _);
    }

    /// <summary>
    /// Retrieves an existing usable parry window or
    /// creates a new one when activation is permitted.
    /// </summary>
    /// <param name="parryHediff">
    /// The active parry hediff when activation succeeds.
    /// </param>
    /// <returns>
    /// True when a valid and unconsumed parry window
    /// is available.
    /// </returns>
    internal bool TryActivateParry(out Hediff parryHediff)
    {
        parryHediff = null;

        Pawn wearer = currentWearer;

        if (wearer == null
            || wearer.Dead
            || wearer.health?.hediffSet == null
            || Props?.parryHediff == null
            || extension == null)
        {
            return false;
        }

        HediffSet hediffSet = wearer.health.hediffSet;

        // An existing cooldown prevents new activation.
        if (ParryGalore_DefOf.GW_ParryCooldown != null
            && hediffSet.HasHediff(
                ParryGalore_DefOf.GW_ParryCooldown))
        {
            return false;
        }

        // Reuse an existing valid window without resetting
        // its duration or configured cooldown.
        Hediff existing = hediffSet.GetFirstHediffOfDef(
            Props.parryHediff);

        if (existing != null)
        {
            HediffComp_GW_Parry existingComp =
                existing.TryGetComp<HediffComp_GW_Parry>();

            if (existingComp == null
                || existingComp.isTriggered
                || existing.TryGetComp<HediffComp_Disappears>() == null)
            {
                return false;
            }

            parryHediff = existing;

            return true;
        }

        // Do not open another window while a different
        // parry hediff is awaiting consumption or removal.
        foreach (Hediff activeHediff in hediffSet.hediffs)
        {
            if (activeHediff
                ?.TryGetComp<HediffComp_GW_Parry>() != null)
            {
                return false;
            }
        }

        Hediff created = HediffMaker.MakeHediff(
            Props.parryHediff,
            wearer);

        if (created == null)
            return false;

        HediffComp_Disappears disappears =
            created.TryGetComp<HediffComp_Disappears>();

        HediffComp_GW_Parry parryComp =
            created.TryGetComp<HediffComp_GW_Parry>();

        // Reject malformed definitions before adding
        // incomplete hediffs to the pawn.
        if (disappears == null || parryComp == null)
        {
            Log.WarningOnce(
                "[GWParryShield] Invalid parry hediff: "
                + Props.parryHediff.defName
                + ". Required hediff components are missing.",
                Gen.HashCombineInt(
                    Props.parryHediff.shortHash,
                    176421));

            return false;
        }

        disappears.ticksToDisappear = Props.parryWindow;
        parryComp.parryCooldown = Props.parryCooldown;

        wearer.health.AddHediff(created);

        // Confirm that the hediff was actually added.
        if (!hediffSet.hediffs.Contains(created))
            return false;

        parryHediff = created;

        return true;
    }

    #endregion
}

/// <summary>
/// Defines the configurable properties of a
/// GrimWorld parry-capable equipment item.
/// </summary>
public class CompProperties_GW_Parryable : CompProperties
{
    #region Configuration

    public HediffDef parryHediff;
    public float parryChance = 0.5f;
    public int parryWindow = 60;
    public int parryCooldown = 60;

    #endregion

    /// <summary>
    /// Initializes the associated parry component type.
    /// </summary>
    public CompProperties_GW_Parryable()
    {
        compClass = typeof(GW_CompParryable);
    }
}
