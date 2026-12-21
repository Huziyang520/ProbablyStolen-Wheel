// SPDX-License-Identifier: LicenseRef-MITNC-1.0
// Copyright (c) 2026 Huziyang520

namespace ProbablyStolen.Wheel
{
    /// <summary>前置库入口；具体通用能力后续在此注册。</summary>
    public sealed class ModEntry : IMod
    {
        private ModLog log;

        public void Init(ModManifest manifest)
        {
            log = new ModLog(manifest);
        }

        public void OnEnable()
        {
            log.Log("Probably Stolen Wheel loaded.");
        }

        public void OnDisable()
        {
        }
    }
}
