
using Verse;

namespace ExplosiveJump;

/// <summary>Defines the explosive damage and landing behavior for a pawn flyer definition.</summary>
public class PawnFlyerExtension : DefModExtension
{
    public ThingDef pawnFlyerDef;

    public float radius = 1f;

    public DamageDef damageDef;

    public int damageAmount;

    public float armorPen;

    public bool isExplodeOnLanding = true;
}
