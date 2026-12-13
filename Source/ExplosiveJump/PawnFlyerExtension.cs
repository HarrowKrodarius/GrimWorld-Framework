
using Verse;

namespace ExplosiveJump;

public class PawnFlyerExtension : DefModExtension
{
    public ThingDef pawnFlyerDef;

    public float radius = 1f;

    public DamageDef damageDef;

    public int damageAmount;

    public float armorPen;

    public bool isExplodeOnLanding = true;
}
