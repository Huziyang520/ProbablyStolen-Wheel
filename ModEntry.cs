// SPDX-License-Identifier: LicenseRef-MITNC-1.0
// Copyright (c) 2026 Huziyang520

namespace ProbablyStolen.Wheel
{
    public sealed class ModEntry : IMod
    {
        private ModLog log;
        private ConfigEntry<bool> outlineEntry;
        private ConfigEntry<int> scaleEntry;

        public void Init(ModManifest manifest)
        {
            log = new ModLog(manifest);
            ModConfig config = ModConfig.For(manifest.ID);
            scaleEntry = config.Define(
                "portrait_scale_percent",
                100,
                "立绘",
                () => "立绘基准尺寸 (%)",
                50,
                200,
                () => "100% 为原版大小，应用后立即生效。",
                false);
            outlineEntry = config.Define(
                "disable_customer_outline",
                true,
                "立绘",
                () => "关闭顾客描边",
                () => "关闭角色轮廓上的游戏描边；应用后立即生效。",
                false);
            SpriteOverrides.SetPortraitScale(scaleEntry.Value / 100f);
            WheelSettings.DisableCustomerOutline = outlineEntry.Value;
            scaleEntry.OnChanged += value => SpriteOverrides.SetPortraitScale(value / 100f);
            outlineEntry.OnChanged += value =>
            {
                WheelSettings.DisableCustomerOutline = value;
                CustomerOutlineSuppressor.ApplyToAll(value);
            };
        }

        public void OnEnable()
        {
            log.Log("Probably Stolen Wheel loaded.");
        }

        public void OnDisable()
        {
            SpriteOverrides.Clear();
            WheelSettings.DisableCustomerOutline = false;
            CustomerOutlineSuppressor.RemoveAll();
        }
    }
}
