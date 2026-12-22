// SPDX-License-Identifier: LicenseRef-MITNC-1.0
// Copyright (c) 2026 Huziyang520

using EPOOutline;
using UnityEngine;

namespace ProbablyStolen.Wheel
{
    public sealed class CustomerOutlineSuppressor : MonoBehaviour
    {
        private Outlinable outline;

        private void Awake()
        {
            outline = GetComponent<Outlinable>();
        }

        private void LateUpdate()
        {
            if (WheelSettings.DisableCustomerOutline && outline != null && outline.enabled)
            {
                outline.enabled = false;
            }
        }

        public static void Ensure(GameObject target)
        {
            if (target != null && target.GetComponent<CustomerOutlineSuppressor>() == null)
            {
                target.AddComponent<CustomerOutlineSuppressor>();
            }
        }

        public static void ApplyToAll(bool disable)
        {
            if (!disable)
            {
                return;
            }

            foreach (StoreClientMono client in UnityEngine.Object.FindObjectsOfType<StoreClientMono>(true))
            {
                Ensure(client.gameObject);
            }

            foreach (GenericClientMono client in UnityEngine.Object.FindObjectsOfType<GenericClientMono>(true))
            {
                Ensure(client.gameObject);
            }
        }

        public static void RemoveAll()
        {
            foreach (CustomerOutlineSuppressor suppressor in UnityEngine.Object.FindObjectsOfType<CustomerOutlineSuppressor>(true))
            {
                UnityEngine.Object.Destroy(suppressor);
            }
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(StoreClientMono), "Start")]
    internal static class StoreClientOutlinePatch
    {
        private static void Postfix(StoreClientMono __instance)
        {
            if (WheelSettings.DisableCustomerOutline)
            {
                CustomerOutlineSuppressor.Ensure(__instance.gameObject);
            }
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(GenericClientMono), "Start")]
    internal static class GenericClientOutlinePatch
    {
        private static void Postfix(GenericClientMono __instance)
        {
            if (WheelSettings.DisableCustomerOutline)
            {
                CustomerOutlineSuppressor.Ensure(__instance.gameObject);
            }
        }
    }
}
