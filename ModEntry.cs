// SPDX-License-Identifier: LicenseRef-MITNC-1.0
// Copyright (c) 2026 Huziyang520

namespace ProbablyStolen.Wheel
{
    public sealed class ModEntry : IMod
    {
        private ModLog log;
        private ConfigEntry<bool> outlineEntry;
        private ConfigEntry<int> scaleEntry;
        private ConfigEntry<bool> mipmapEntry;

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
            mipmapEntry = config.Define(
                "keep_mipmaps",
                true,
                "立绘",
                () => "保留贴图 Mipmap",
                () => "为高分辨率立绘保留 Mipmap 链，减少缩小采样造成的轮廓锯齿；修改后需重启游戏。",
                true);
            SpriteOverrides.SetPortraitScale(scaleEntry.Value / 100f);
            WheelSettings.DisableCustomerOutline = outlineEntry.Value;
            WheelSettings.KeepMipmaps = mipmapEntry.Value;
            scaleEntry.OnChanged += value => SpriteOverrides.SetPortraitScale(value / 100f);
            outlineEntry.OnChanged += value =>
            {
                WheelSettings.DisableCustomerOutline = value;
                CustomerOutlineSuppressor.ApplyToAll(value);
            };
        }

        public void OnEnable()
        {
            log.Log("Probably Stolen Wheel loaded. keep mipmaps: " + WheelSettings.KeepMipmaps + ".");
        }

        public void OnDisable()
        {
            SpriteOverrides.Clear();
            WheelSettings.DisableCustomerOutline = false;
            CustomerOutlineSuppressor.RemoveAll();
        }
    }
}
