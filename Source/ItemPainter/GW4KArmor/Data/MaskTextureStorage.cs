using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace GW4KArmor.Data
{
    /// <summary>
    /// Loads and caches tri-color mask textures and discovers the
    /// available mask indices for a paintable graphic path.
    /// </summary>
    public class MaskTextureStorage : IDisposable
    {
        #region Fields and Properties

        /// <summary>
        /// Shared mask storage instances indexed by their texture path.
        /// </summary>
        private static readonly Dictionary<string, MaskTextureStorage>
            _cache = new Dictionary<string, MaskTextureStorage>();

        /// <summary>
        /// Loaded mask textures indexed by their texture identifiers.
        /// </summary>
        private readonly Dictionary<TextureID, Texture2D>
            _map = new Dictionary<TextureID, Texture2D>();

        /// <summary>
        /// Discovered mask indices cached independently for each texture
        /// path, body-type requirement and rotation requirement.
        /// </summary>
        private readonly Dictionary<
            (string TexPath, bool NeedsBodyType, bool NeedsRotation),
            IReadOnlyList<int>> _discoveredMasks =
                new Dictionary<
                    (string, bool, bool),
                    IReadOnlyList<int>>();

        /// <summary>
        /// Maximum number of mask variants examined during discovery.
        /// </summary>
        private const int MaxMaskCount = 100;

        /// <summary>
        /// Gets the base texture path associated with this storage.
        /// </summary>
        public string FormatString { get; }

        #endregion

        #region Initialization

        /// <summary>
        /// Initializes storage for the specified texture path.
        /// </summary>
        /// <param name="formatString">The base texture path.</param>
        private MaskTextureStorage(string formatString)
        {
            FormatString = formatString;
        }

        /// <summary>
        /// Gets an existing storage instance or creates a new one
        /// for the specified texture path.
        /// </summary>
        /// <param name="formatString">The base texture path.</param>
        /// <returns>The shared mask texture storage instance.</returns>
        public static MaskTextureStorage GetOrCreate(string formatString)
        {
            if (!_cache.TryGetValue(formatString, out var storage))
            {
                storage = new MaskTextureStorage(formatString);
                _cache.Add(formatString, storage);
            }

            return storage;
        }

        #endregion

        #region Texture Loading

        /// <summary>
        /// Gets a mask texture using the supplied texture identifier.
        /// Previously loaded textures are returned from the cache.
        /// </summary>
        /// <param name="id">
        /// The body type, mask index and rotation identifier.
        /// </param>
        /// <returns>The requested mask texture.</returns>
        public Texture2D GetTexture(in TextureID id)
        {
            if (_map.TryGetValue(id, out var texture))
                return texture;

            var path = id.MakeTexturePath(FormatString);

            texture = ContentFinder<Texture2D>.Get(path);

            _map.Add(id, texture);

            return texture;
        }

        #endregion

        #region Mask Discovery

        /// <summary>
        /// Discovers the available mask indices for the specified
        /// texture path and texture resolution requirements.
        /// </summary>
        /// <param name="texPath">The base texture path.</param>
        /// <param name="needsBodyType">
        /// Whether the texture requires a body-type suffix.
        /// </param>
        /// <param name="needsRotation">
        /// Whether the texture requires a directional suffix.
        /// </param>
        /// <returns>
        /// A read-only collection of available zero-based mask indices.
        /// </returns>
        public IReadOnlyList<int> GetAvailableMaskIndices(
            string texPath,
            bool needsBodyType,
            bool needsRotation)
        {
            var key = (texPath, needsBodyType, needsRotation);

            // Different texture resolution requirements must not
            // reuse an unrelated discovery result.
            if (_discoveredMasks.TryGetValue(key, out var cached))
                return cached;

            var discovered = new List<int>();

            for (int i = 0; i < MaxMaskCount; i++)
            {
                var textureID = new TextureID
                {
                    BodyType = needsBodyType
                        ? BodyTypeDefOf.Male
                        : null,

                    Index = i,

                    Rotation = needsRotation
                        ? Rot4.South.AsByte
                        : (byte)4
                };

                var path = textureID.MakeTexturePath(texPath);

                // Mask variants are expected to be sequential.
                // Preserve the original discovery behavior and
                // stop when the next mask is unavailable.
                if (ContentFinder<Texture2D>.Get(path, false) == null)
                    break;

                discovered.Add(i);
            }

            // Store a read-only result so callers cannot accidentally
            // modify shared mask discovery information.
            var result = discovered.AsReadOnly();

            _discoveredMasks.Add(key, result);

            return result;
        }

        #endregion

        #region Cleanup

        /// <summary>
        /// Clears cached texture references and mask discovery results.
        /// </summary>
        public void Dispose()
        {
            // ContentFinder returns game-managed texture assets.
            // Release our references without destroying shared assets.
            _map.Clear();
            _discoveredMasks.Clear();
        }

        #endregion
    }
}
