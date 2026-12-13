using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

namespace GW_Frame.Settings
{
    /// <summary>
    /// Base type for modular settings records that support change application, reset, and saving.
    /// </summary>
    public abstract class SettingsRecord : IExposable
    {
        /// <summary>Applies any pending setting changes to live game state.</summary>
        public abstract void CastChanges();
        /// <summary>Restores this settings record to its defaults.</summary>
        public abstract void Reset();
        /// <inheritdoc/>
        public abstract void ExposeData();
    }
}
