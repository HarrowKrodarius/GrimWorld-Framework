using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

namespace GW_Frame.Settings
{
    /// <summary>Base record for a GrimWorld settings tab and its associated settings records.</summary>
    public class SettingsTabRecord : TabRecord
    {
        public readonly SettingsTabDef def;

        public SettingsTabRecord(SettingsTabDef def, string label, Action clickedAction, Func<bool> selected)
            : base(label, clickedAction, selected)
        {
            this.def = def;
        }
        public virtual void OnGUI(Rect rect)
        {

        }
    }
}
