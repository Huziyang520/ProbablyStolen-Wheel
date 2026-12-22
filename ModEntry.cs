// SPDX-License-Identifier: LicenseRef-MITNC-1.0
// Copyright (c) 2026 Huziyang520

namespace ProbablyStolen.Wheel
{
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
            SpriteOverrides.Clear();
        }
    }
}
