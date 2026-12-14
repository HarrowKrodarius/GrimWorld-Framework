using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace GW_Frame
{
    /// <summary>
    /// Provides a saveable dictionary implementation that exposes RimWorld collection and key/value look modes.
    /// </summary>
    /// <typeparam name="T">The dictionary key type.</typeparam>
    /// <typeparam name="D">The dictionary value type.</typeparam>
    public class ScribeDictionary<T, D> : IDictionary<T, D>, IExposable
    {
        /// <summary>Defines how RimWorld writes dictionary keys.</summary>
        public LookMode keyLookMode = LookMode.Value;
        /// <summary>Stores the dictionary entries used by this wrapper.</summary>
        public Dictionary<T, D> savedDict;
        /// <summary>Defines how RimWorld writes dictionary values.</summary>
        public LookMode valueLookMode = LookMode.Value;

        /// <summary>Creates an empty dictionary using value look modes for keys and values.</summary>
        public ScribeDictionary()
        {
            savedDict = new Dictionary<T, D>();
        }

        /// <summary>Creates an empty dictionary with the specified key and value look modes.</summary>
        /// <param name="keyLookMode">The look mode used to serialize keys.</param>
        /// <param name="valueLookMode">The look mode used to serialize values.</param>
        public ScribeDictionary(LookMode keyLookMode, LookMode valueLookMode)
        {
            savedDict = new Dictionary<T, D>();
            this.keyLookMode = keyLookMode;
            this.valueLookMode = valueLookMode;
        }

        /// <summary>Creates a wrapper around an existing dictionary and serialization modes.</summary>
        /// <param name="savedDict">The dictionary entries to expose.</param>
        /// <param name="keyLookMode">The look mode used to serialize keys.</param>
        /// <param name="valueLookMode">The look mode used to serialize values.</param>
        public ScribeDictionary(Dictionary<T, D> savedDict, LookMode keyLookMode, LookMode valueLookMode)
        {
            this.savedDict = savedDict;
            this.keyLookMode = keyLookMode;
            this.valueLookMode = valueLookMode;
        }

        /// <summary>Gets the number of entries in the dictionary.</summary>
        public int Count => savedDict.Count;
        /// <summary>Gets a value indicating that the dictionary is not read-only.</summary>
        public bool IsReadOnly => false;

        public IEnumerator<KeyValuePair<T, D>> GetEnumerator()
        {
            return savedDict.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void Add(KeyValuePair<T, D> item)
        {
            savedDict.Add(item.Key, item.Value);
        }

        public void Clear()
        {
            savedDict.Clear();
        }

        public bool Contains(KeyValuePair<T, D> item)
        {
            return savedDict.Contains(item);
        }

        public void CopyTo(KeyValuePair<T, D>[] array, int arrayIndex)
        {
            savedDict.ToArray().CopyTo(array, arrayIndex);
        }

        public bool Remove(KeyValuePair<T, D> item)
        {
            return savedDict.Remove(item.Key);
        }

        public bool ContainsKey(T key)
        {
            return savedDict.ContainsKey(key);
        }

        public void Add(T key, D value)
        {
            savedDict.Add(key, value);
        }

        public bool Remove(T key)
        {
            return savedDict.Remove(key);
        }

        public bool TryGetValue(T key, out D value)
        {
            return savedDict.TryGetValue(key, out value);
        }

        public D this[T key]
        {
            get => savedDict[key];
            set => savedDict[key] = value;
        }

        public ICollection<T> Keys => savedDict.Keys;
        public ICollection<D> Values => savedDict.Values;

        /// <inheritdoc/>
        public void ExposeData()
        {
            Scribe_Values.Look(ref keyLookMode, "keyLookMode");
            Scribe_Values.Look(ref valueLookMode, "valueLookMode");
            Scribe_Collections.Look(ref savedDict, "savedDict", keyLookMode, valueLookMode);
        }
    }
}
