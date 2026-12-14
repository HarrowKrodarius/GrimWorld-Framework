using Verse;

namespace GW_Frame.Comps.ThingComps
{
	/// <summary>Defines whether a thing is required to remain indoors and the associated alert.</summary>
	public class CompProperties_MustBeIndoors : CompProperties
	{
		public bool alertIfOutdoors = true;
		
		public CompProperties_MustBeIndoors()
		{
			compClass = typeof(CompMustBeIndoors);
		}
	}
	
	/// <summary>Provides indoor-location enforcement and alert support for dependent thing comps.</summary>
	public class CompMustBeIndoors: ThingComp
	{
		protected CompProperties_MustBeIndoors Props => (CompProperties_MustBeIndoors) props;

		public bool ShouldAlertNow => !IsIndoors() && Props.alertIfOutdoors;
		
		public bool IsIndoors()
		{
			return IsIndoors(out _);
		}
		
		public bool IsIndoors(out Room room)
		{
			room = parent.GetRoom();
			return room is { ProperRoom: true, OutdoorsForWork: false };
		}
	}
}