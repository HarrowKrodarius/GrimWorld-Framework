using Verse;

namespace GW40kHediffAura;

/// <summary>Defines the hediff granted to a pawn while configured apparel is equipped.</summary>
public class CompProperties_ApparelGiveHediff : CompProperties
{
	public HediffDef hediffDef;

	public CompProperties_ApparelGiveHediff()
	{
		base.compClass = typeof(Comp_ApparelGiveHediff);
	}
}
