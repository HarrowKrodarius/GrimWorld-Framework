using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace GW_Frame.Settings
{
    /// <summary>Defines a tab displayed by the GrimWorld mod settings window.</summary>
    public class SettingsTabDef : Def
    {
        public Type settingsTabClass;
        public Type settingsRecordClass;
    }
}
