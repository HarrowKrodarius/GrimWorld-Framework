using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using Verse;

namespace GWParryShield;

/// <summary>
/// Provides the shared GrimWorld parry definition references.
/// </summary>
[DefOf]
internal static class ParryGalore_DefOf
{
    public static HediffDef GW_ParryCooldown = null;

    static ParryGalore_DefOf()
    {
        DefOfHelper.EnsureInitializedInCtor(
            typeof(ParryGalore_DefOf));
    }
}

/// <summary>
/// Registers GrimWorld parry Harmony patches.
/// </summary>
[StaticConstructorOnStartup]
public class StarPatch
{
    static StarPatch()
    {
        new Harmony("FarmerJoe.GWVersionParryGalore")
            .PatchAll(typeof(StarPatch).Assembly);
    }
}

/// <summary>
/// Handles reflection of vanilla bullets after their
/// original impact has been processed.
/// </summary>
[HarmonyPatch(typeof(Bullet), "Impact")]
public class Bullet_ImpactPatch
{
    #region Reflected projectile tracking

    /// <summary>
    /// Identifies projectiles created by GrimWorld reflection.
    /// </summary>
    private sealed class ReflectedProjectileMarker
    {
    }

    private static readonly ConditionalWeakTable<
        Projectile,
        ReflectedProjectileMarker> reflectedProjectiles = new();

    #endregion

    #region Impact interception

    /// <summary>
    /// Attempts to reflect an eligible projectile without
    /// reversing or absorbing its original impact damage.
    /// </summary>
    /// <param name="hitThing">The impacted thing.</param>
    /// <param name="__instance">The impacting bullet.</param>
    private static void Postfix(
        Thing hitThing,
        Bullet __instance)
    {
        if (__instance == null
            || ParryUtility.IsProcessingSecondaryDamage
            || reflectedProjectiles.TryGetValue(
                __instance,
                out _))
        {
            return;
        }

        if (hitThing is not Pawn pawn
            || pawn.Dead
            || !pawn.Spawned
            || pawn.Map == null)
        {
            return;
        }

        Thing launcher = __instance.Launcher;

        if (launcher == null
            || launcher == pawn
            || launcher.Destroyed
            || !launcher.Spawned
            || launcher.Map != pawn.Map
            || launcher is Pawn { Dead: true })
        {
            return;
        }

        if (!pawn.Position.InBounds(pawn.Map)
            || !launcher.Position.InBounds(pawn.Map))
        {
            return;
        }

        Hediff parryHediff =
            ParryUtility.GetParryHediff(pawn);

        if (parryHediff == null)
            return;

        HediffExtension_GW_Parryable extension =
            parryHediff.def
                .GetModExtension<HediffExtension_GW_Parryable>();

        if (extension == null
            || !extension.isReflectProjectile)
        {
            return;
        }

        if (!extension.blacklistedProjectileDef.NullOrEmpty()
            && extension.blacklistedProjectileDef.Contains(
                __instance.def))
        {
            return;
        }

        if (!(Rand.Value <= extension.reflectProjectileChance))
            return;

        if (__instance.def?.thingClass == null
            || !typeof(Projectile).IsAssignableFrom(
                __instance.def.thingClass))
        {
            return;
        }

        Projectile reflected =
            ThingMaker.MakeThing(__instance.def) as Projectile;

        if (reflected == null)
            return;

        if (!ParryUtility.TryConsumeParry(parryHediff))
        {
            reflected.Destroy();
            return;
        }

        // Register the marker before launching so this
        // projectile cannot produce another reflection.
        reflectedProjectiles.Add(
            reflected,
            new ReflectedProjectileMarker());

        GenSpawn.Spawn(
            reflected,
            pawn.Position,
            pawn.Map);

        reflected.Launch(
            pawn,
            launcher,
            launcher,
            ProjectileHitFlags.IntendedTarget);

        ParryUtility.ApplyExtraEffects(
            extension,
            pawn,
            launcher as Pawn);
    }

    #endregion
}

/// <summary>
/// Handles GrimWorld melee parries while preserving
/// existing vanilla and external damage absorption.
/// </summary>
[HarmonyPatch(typeof(Pawn), "PreApplyDamage")]
public class Pawn_PreApplyDamage_Parry
{
    #region Damage interception

    /// <summary>
    /// Evaluates incoming melee damage and applies the
    /// configured effects of a successful parry.
    /// </summary>
    /// <param name="dinfo">The incoming damage information.</param>
    /// <param name="absorbed">
    /// Whether an existing damage interceptor absorbed the attack.
    /// </param>
    /// <param name="__instance">The defending pawn.</param>
    [HarmonyPriority(Priority.Last)]
    private static void Postfix(
        ref DamageInfo dinfo,
        ref bool absorbed,
        Pawn __instance)
    {
        if (absorbed
            || ParryUtility.IsProcessingSecondaryDamage
            || __instance == null
            || __instance.Dead
            || !__instance.Spawned
            || __instance.Map == null
            || !__instance.RaceProps.Humanlike)
        {
            return;
        }

        if (dinfo.Def == null
            || dinfo.Def.isRanged
            || dinfo.Amount <= 0f)
        {
            return;
        }

        if (dinfo.Instigator is not Pawn attacker
            || attacker == __instance
            || attacker.Dead
            || !attacker.Spawned
            || attacker.Map != __instance.Map)
        {
            return;
        }

        if (!attacker.Position.AdjacentTo8Way(
            __instance.Position))
        {
            return;
        }

        GW_CompParryable parryComp =
            FindParryComponent(
                __instance,
                out Apparel parryApparel);

        if (parryComp == null)
            return;

        HediffExtension_GW_Parryable extension =
            parryComp.extension;

        if (extension == null)
            return;

        // Reject blacklisted attacks before opening a
        // parry window or creating a cooldown.
        if (!extension.blacklistedDamageDefs.NullOrEmpty()
            && extension.blacklistedDamageDefs.Contains(
                dinfo.Def))
        {
            return;
        }

        // Preserve the configured component-level chance.
        if (!(Rand.Value <= parryComp.parryChanceGet))
            return;

        if (!parryComp.TryActivateParry(
            out Hediff parryHediff))
        {
            return;
        }

        if (!ParryUtility.TryConsumeParry(parryHediff))
            return;

        float originalAmount = dinfo.Amount;

        // Preserve the historical nullification and
        // damage reduction calculations.
        if (extension.isNullifyDamage
            && Rand.Value <= extension.nullifyDamageChance)
        {
            dinfo.SetAmount(0f);
        }

        if (extension.isDamageShieldHp
            && parryApparel != null)
        {
            ParryUtility.ApplySecondaryDamage(
                parryApparel,
                new DamageInfo(
                    DamageDefOf.Blunt,
                    extension.damageToShieldAmount,
                    instigator: attacker));
        }

        if (extension.isReduceDamageTakenWhenParry)
        {
            dinfo.SetAmount(
                dinfo.Amount
                * (1f - extension.damageReduction));
        }

        if (extension.isStunTarget
            && !attacker.Dead
            && attacker.Spawned)
        {
            attacker.stances?.stunner?.StunFor(
                extension.stunDuration,
                __instance);
        }

        // Reflected damage is separate from configured
        // additional damage and must not trigger recursion.
        if (extension.isReflectDamage
            && Rand.Value <= extension.reflectDamageChance)
        {
            ParryUtility.ApplySecondaryDamage(
                attacker,
                new DamageInfo(
                    dinfo.Def,
                    originalAmount
                        * extension.reflectDamageMultiplier,
                    dinfo.ArmorPenetrationInt,
                    dinfo.Angle,
                    __instance));
        }

        // Additional damage, debuffs, buffs, knockback,
        // sounds, and effects are handled centrally.
        ParryUtility.ApplyExtraEffects(
            extension,
            __instance,
            attacker);

        if (!__instance.Dead
            && __instance.Spawned
            && __instance.Map != null)
        {
            MoteMaker.ThrowText(
                __instance.DrawPos,
                __instance.Map,
                "Parry!");
        }
    }

    #endregion

    #region Equipment selection

    /// <summary>
    /// Finds the first parry-capable apparel item or,
    /// when none exists, the pawn's primary weapon.
    /// </summary>
    /// <param name="pawn">The defending pawn.</param>
    /// <param name="parryApparel">
    /// The selected apparel item, if applicable.
    /// </param>
    /// <returns>
    /// The selected parry component, or null.
    /// </returns>
    private static GW_CompParryable FindParryComponent(
        Pawn pawn,
        out Apparel parryApparel)
    {
        parryApparel = null;

        var wornApparel = pawn.apparel?.WornApparel;

        if (wornApparel != null)
        {
            foreach (Apparel apparel in wornApparel)
            {
                GW_CompParryable component =
                    apparel?.TryGetComp<GW_CompParryable>();

                if (component == null)
                    continue;

                parryApparel = apparel;

                return component;
            }
        }

        return pawn.equipment?.Primary
            ?.TryGetComp<GW_CompParryable>();
    }

    #endregion
}
