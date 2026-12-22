// SPDX-License-Identifier: LicenseRef-MITNC-1.0
// Copyright (c) 2026 Huziyang520

using System;
using HarmonyLib;

namespace ProbablyStolen.Wheel
{
    [HarmonyPatch(typeof(EmporiumOption), "ApplyPixelPerfectCamera", new Type[] { typeof(bool) })]
    internal static class PixelPerfectCameraPatch
    {
        private static void Prefix(ref bool pixelPerfect)
        {
            pixelPerfect = false;
        }
    }

    [HarmonyPatch(typeof(EmporiumEntry), "Start")]
    internal static class PixelPerfectEntryPatch
    {
        private static void Postfix(EmporiumEntry __instance)
        {
            if (__instance.pixelPerfectCamera != null)
            {
                __instance.pixelPerfectCamera.enabled = false;
            }
        }
    }
}
