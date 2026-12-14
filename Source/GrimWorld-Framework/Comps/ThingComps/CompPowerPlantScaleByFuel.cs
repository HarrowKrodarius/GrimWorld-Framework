using RimWorld;

namespace GW_Frame.Comps.ThingComps
{
	/// <summary>Scales power production for a power plant according to available refuelable fuel.</summary>
	public class CompPowerPlantScaleByFuel: CompPowerPlant
	{
		protected override float DesiredPowerOutput => -Props.PowerConsumption * refuelableComp.FuelPercentOfMax;
	}
}