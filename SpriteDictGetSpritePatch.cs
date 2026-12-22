// SPDX-License-Identifier: LicenseRef-MITNC-1.0
// Copyright (c) 2026 Huziyang520

using HarmonyLib;
using UnityEngine;

namespace ProbablyStolen.Wheel
{
    [HarmonyPatch(typeof(SpriteDict), nameof(SpriteDict.GetSprite))]
    internal static class SpriteDictGetSpritePatch
    {
        private static void Postfix(string key, ref Sprite __result)
        {
            if (!SpriteOverrides.IsOverridden(key))
            {
                return;
            }

            SpriteDict dict = SpriteDict.Instance;
            if (dict == null || dict.spriteDictionary == null || !dict.spriteDictionary.ContainsKey(key))
            {
                return;
            }

            if (SpriteOverrides.TryGetReplacement(key, __result, out Sprite replacement))
            {
                __result = replacement;
            }
        }
    }
}
