// SPDX-License-Identifier: LicenseRef-MITNC-1.0
// Copyright (c) 2026 Huziyang520

using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProbablyStolen.Wheel
{
    public static class SpriteOverrides
    {
        private sealed class Entry
        {
            public Texture2D Texture;
            public Sprite Replacement;
            public Sprite Original;
            public string OwnerId;
        }

        private static readonly Dictionary<string, Entry> Entries = new Dictionary<string, Entry>();

        public static int Count => Entries.Count;

        public static int NoMipmapCount { get; private set; }

        public static int MipmapKeptCount { get; private set; }

        public static int MaxSourceMipmaps { get; private set; }

        public static float PortraitScale { get; private set; } = 1f;

        public static int Apply(LoadedMod mod)
        {
            if (mod == null)
            {
                throw new ArgumentNullException(nameof(mod));
            }

            NoMipmapCount = 0;
            MipmapKeptCount = 0;
            MaxSourceMipmaps = 0;
            int count = 0;
            List<string> keys = new List<string>(mod.Textures.Keys);
            foreach (string key in keys)
            {
                Texture2D texture = PrepareMipmaps(mod.Textures[key]);
                if (texture != mod.Textures[key])
                {
                    UnityEngine.Object.Destroy(mod.Textures[key]);
                    mod.Textures[key] = texture;
                }

                if (Register(key, texture, mod.Manifest.ID))
                {
                    count++;
                }
            }

            return count;
        }

        public static int Apply(LoadedMod mod, IEnumerable<string> keys)
        {
            if (mod == null)
            {
                throw new ArgumentNullException(nameof(mod));
            }
            if (keys == null)
            {
                throw new ArgumentNullException(nameof(keys));
            }

            int count = 0;
            NoMipmapCount = 0;
            MipmapKeptCount = 0;
            MaxSourceMipmaps = 0;
            foreach (string key in keys)
            {
                if (key == null || !mod.Textures.TryGetValue(key, out Texture2D texture))
                {
                    continue;
                }

                Texture2D prepared = PrepareMipmaps(texture);
                if (prepared != texture)
                {
                    UnityEngine.Object.Destroy(texture);
                    mod.Textures[key] = prepared;
                    texture = prepared;
                }

                if (Register(key, texture, mod.Manifest.ID))
                {
                    count++;
                }
            }

            return count;
        }

        private static Texture2D PrepareMipmaps(Texture2D source)
        {
            if (source == null || source.width <= 0 || source.height <= 0)
            {
                return source;
            }

            MaxSourceMipmaps = Math.Max(MaxSourceMipmaps, source.mipmapCount);

            if (WheelSettings.KeepMipmaps)
            {
                if (source.mipmapCount > 1)
                {
                    source.filterMode = FilterMode.Trilinear;
                    MipmapKeptCount++;
                    return source;
                }

                try
                {
                    Texture2D generated = new Texture2D(source.width, source.height, TextureFormat.RGBA32, true);
                    generated.name = source.name;
                    generated.SetPixels32(source.GetPixels32());
                    generated.filterMode = FilterMode.Trilinear;
                    generated.wrapMode = TextureWrapMode.Clamp;
                    generated.anisoLevel = 0;
                    generated.Apply(true, true);
                    MipmapKeptCount++;
                    return generated;
                }
                catch
                {
                    return source;
                }
            }

            try
            {
                Texture2D texture = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
                texture.name = source.name;
                texture.SetPixels32(source.GetPixels32());
                texture.filterMode = FilterMode.Bilinear;
                texture.wrapMode = TextureWrapMode.Clamp;
                texture.anisoLevel = 0;
                texture.Apply(false, true);
                NoMipmapCount++;
                return texture;
            }
            catch
            {
                return source;
            }
        }

        public static bool Register(string key, Texture2D texture)
        {
            return Register(key, texture, null);
        }

        private static bool Register(string key, Texture2D texture, string ownerId)
        {
            if (string.IsNullOrEmpty(key) || key.IndexOf('/') >= 0 || texture == null)
            {
                return false;
            }

            if (Entries.TryGetValue(key, out Entry existing))
            {
                if (existing.Texture == texture)
                {
                    return true;
                }
                DestroyReplacement(existing);
            }

            texture.filterMode = texture.mipmapCount > 1 ? FilterMode.Trilinear : FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.anisoLevel = 0;
            Entries[key] = new Entry { Texture = texture, OwnerId = ownerId };
            return true;
        }

        public static bool Unregister(string key)
        {
            if (string.IsNullOrEmpty(key) || !Entries.TryGetValue(key, out Entry entry))
            {
                return false;
            }

            DestroyReplacement(entry);
            Entries.Remove(key);
            return true;
        }

        public static bool IsOverridden(string key)
        {
            return !string.IsNullOrEmpty(key) && Entries.ContainsKey(key);
        }

        public static int Remove(string ownerId)
        {
            if (string.IsNullOrEmpty(ownerId))
            {
                return 0;
            }

            List<string> keys = new List<string>();
            foreach (KeyValuePair<string, Entry> pair in Entries)
            {
                if (pair.Value.OwnerId == ownerId)
                {
                    keys.Add(pair.Key);
                }
            }

            foreach (string key in keys)
            {
                Unregister(key);
            }

            return keys.Count;
        }

        public static void Clear()
        {
            foreach (Entry entry in Entries.Values)
            {
                DestroyReplacement(entry);
            }

            Entries.Clear();
        }

        internal static bool TryGetReplacement(string key, Sprite original, out Sprite replacement)
        {
            replacement = null;
            if (string.IsNullOrEmpty(key) || original == null || !Entries.TryGetValue(key, out Entry entry))
            {
                return false;
            }

            if (entry.Replacement == null)
            {
                entry.Original = original;
                entry.Replacement = CreateReplacement(key, entry.Texture, original);
            }

            replacement = entry.Replacement;
            return replacement != null;
        }

        private static Sprite CreateReplacement(string key, Texture2D texture, Sprite original)
        {
            Rect sourceRect = original.rect;
            float pivotX = sourceRect.width > 0f ? original.pivot.x / sourceRect.width : 0.5f;
            float pivotY = sourceRect.height > 0f ? original.pivot.y / sourceRect.height : 0.5f;
            float scale = sourceRect.width > 0f ? texture.width / sourceRect.width : 1f;
            Vector4 border = original.border * scale;
            float sizeScale = PortraitScale > 0f ? PortraitScale : 1f;
            pivotY /= sizeScale;
            Sprite sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(pivotX, pivotY),
                original.pixelsPerUnit * scale / sizeScale,
                0,
                SpriteMeshType.FullRect,
                border,
                false);
            sprite.name = key;
            return sprite;
        }

        public static void SetPortraitScale(float scale)
        {
            scale = Mathf.Clamp(scale, 0.25f, 3f);
            if (Mathf.Approximately(PortraitScale, scale))
            {
                return;
            }

            PortraitScale = scale;
            RefreshReplacements();
        }

        private static void RefreshReplacements()
        {
            Dictionary<Sprite, string> old = new Dictionary<Sprite, string>();
            foreach (KeyValuePair<string, Entry> pair in Entries)
            {
                if (pair.Value.Replacement != null)
                {
                    old[pair.Value.Replacement] = pair.Key;
                    DestroyReplacement(pair.Value);
                }
            }

            SpriteRenderer[] renderers = UnityEngine.Object.FindObjectsOfType<SpriteRenderer>(true);
            foreach (SpriteRenderer renderer in renderers)
            {
                Sprite current = renderer.sprite;
                if (current == null || !old.TryGetValue(current, out string key) || !Entries.TryGetValue(key, out Entry entry) || entry.Original == null)
                {
                    continue;
                }

                if (entry.Replacement == null)
                {
                    entry.Replacement = CreateReplacement(key, entry.Texture, entry.Original);
                }

                renderer.sprite = entry.Replacement;
            }
        }

        private static void DestroyReplacement(Entry entry)
        {
            if (entry.Replacement != null)
            {
                UnityEngine.Object.Destroy(entry.Replacement);
                entry.Replacement = null;
            }
        }
    }
}
