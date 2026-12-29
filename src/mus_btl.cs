// SPDX-License-Identifier: MIT
//
// This file is part of Extensions, Fixes and Patches, a mod for FF X/X-2 HD. © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the MIT License. See LICENSE.

namespace Fahrenheit.Mods.EFP;

internal sealed class FhBtlMusicCtrlSettings {
    public readonly FhSettingToggle play_btl     = new("play_btl",     true);
    public readonly FhSettingToggle play_fanfare = new("play_fanfare", true);

    // TODO: This is a hack. Modules should be able to meaningfully derive from EfpPatch.
    public FhSetting get_settings() {
        return new FhSettingsCategory("btl_music", [
            play_btl,
            play_fanfare,
        ]);
    }
}

/// <summary>
///     Optionally suppresses battle music and fanfare from playing.
/// </summary>
[FhLoad(FhGameId.FFX | FhGameId.FFX2 | FhGameId.FFX2LM)]
public unsafe sealed class FhBtlMusicCtrlModule : FhModule {

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate uint d_AtelGetPlayStatusFanfare();
    private static FhCallHandle<d_AtelGetPlayStatusFanfare> AtelGetPlayStatusFanfare
        => new( new FhCallLocation(0x46C280, 0x326970) );

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate uint d_FUN_00862470_0071CA80(uint* out_u4);
    private static FhCallHandle<d_FUN_00862470_0071CA80> FUN_00862470_0071CA80
        => new( new FhCallLocation(0x462470, 0x31CA80) );

    // This is a bit of a hack.
    internal static readonly FhBtlMusicCtrlSettings settings = new();

    public override bool init(FhModContext mod_context, FileStream global_state_file) {
        return FUN_00862470_0071CA80   .hook(this, h_862470)
            && AtelGetPlayStatusFanfare.hook(this, h_fanfare);
    }

    [UnmanagedCallConv(CallConvs = new Type[] { typeof(CallConvCdecl) })]
    private uint h_862470(uint* out_u4) {
        FhUtil.set_at(
            FhUtil.select(0xF26BDD, 0xD93A32, 0xD93A32),
            settings.play_btl.get() ? 1U : 0U
        );

        return FUN_00862470_0071CA80.chain_from(h_862470).fnptr!(out_u4);
    }

    [UnmanagedCallConv(CallConvs = new Type[] { typeof(CallConvCdecl) })]
    private uint h_fanfare() {
        return settings.play_fanfare.get()
            ? 1U
            : 0U;
    }

}
