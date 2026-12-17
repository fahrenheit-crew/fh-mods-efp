// SPDX-License-Identifier: MIT
//
// This file is part of Extensions, Fixes and Patches, a mod for FF X/X-2 HD. © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the MIT License. See LICENSE.

namespace Fahrenheit.Mods.EFP;

/// <summary>
///     Provides AP to the entire party.
/// </summary>
public sealed class PartyWideApSettings {
    public readonly FhSettingToggle enable       = new("enable",       true);
    public readonly FhSettingToggle bypass_no_ap = new("bypass_no_ap", false);

    public readonly FhSettingToggle[] character_toggles = [
        new("tidus",   true),
        new("yuna",    true),
        new("auron",   true),
        new("kimahri", true),
        new("wakka",   true),
        new("lulu",    true),
        new("rikku",   true),
        new("seymour", true),
    ];

    public FhSetting get_settings() {
        return new FhSettingsCategory("party_wide_ap", [
            enable,
            bypass_no_ap,
            new FhSettingsCategory("characters", character_toggles),
        ]);
    }
}

[FhLoad(FhGameId.FFX)]
public unsafe sealed class PartyWideApModule : FhModule {
    internal static readonly PartyWideApSettings settings = new();

    public override bool init(FhModContext mod_context, FileStream global_state_file) {
        return FFX.FhCall.MsApUp.hook(this, h_MsApUp);
    }

    public static string[] restricted_encounters = [
        "bsil07_50", // Proficiency Tutorial (Tidus & Wakka)
        "bsil07_51", // Element Tutorial
        "bsil04_00", // Kimahri
        "slik02_01", // Sinspawn Echuilles
        "klyt00_50", // Sinspawn Geneaux
        "lchb02_00", // Worker Machina
        "lchb03_00", // Worker Machina
        "lchb04_00", // Worker Machina
        "cdsp02_00", // Oblitzerator
        "lchb08_00", // Sahagins
        "lchb07_00", // Vouivre (Auron)
        "lchb07_01", // Garuda
        "mihn00_50", // Piercing Tutorial
        "mihn00_60", // Belgemine's Ifrit
        "kino03_10", // Sinspawn Gui 2
        "genk00_40", // Belgemine's Ixion
        "genk09_00", // Extractor
        "genk16_50", // Steal Tutorial
        "hiku15_00", // Evrae
        "bvyt09_10", // Isaaru's Ifrit
        "bvyt09_11", // Isaaru's Valefor
        "bvyt09_12", // Isaaru's Bahamut
        "lmyt01_00", // Belgemine's Valefor
        "lmyt01_01", // Belgemine's Ifrit
        "lmyt01_02", // Belgemine's Ixion
        "lmyt01_03", // Belgemine's Shiva
        "lmyt01_04", // Belgemine's Bahamut
        "lmyt01_05", // Belgemine's Yojimbo
        "lmyt01_06", // Belgemine's Anima
        "lmyt01_07", // Belgemine's Magus Sisters
        "nagi00_40", // Belgemine's Shiva
        "mtgz01_10", // Biran & Yenke
    ];

    /// <summary>
    ///     Allows all party members to receive AP, regardless of participation.
    ///     Characters will not receive AP if they are Dead, Petrified, or Ejected.
    /// </summary>
    uint h_MsApUp(int ply_id, Chr* ply, int ap_to_gain, uint param_4) {
        int ap;
        uint limited_ap;
        uint gil_mult;
        AutoAbilityEffectsMap a_abi;

        string encounter = Marshal.PtrToStringAnsi((nint)(&Globals.Battle.btl->field_name))!;

        if (!settings.enable.get()
         || ply_id < 8 && !settings.character_toggles[ply_id].get()
         || restricted_encounters.Contains(encounter)
        ) {
            return FFX.FhCall.MsApUp.chain_from(h_MsApUp).fnptr!(ply_id, ply, ap_to_gain, param_4);
        }

        // If not in party, return early
        if (!Globals.save_data->ply_saves[ply_id].join
         || !Globals.save_data->ply_saves[ply_id].joined
        ) {
            return param_4;
        }

        a_abi = ply->ram.auto_ability_effects;
        ap    = a_abi.has_no_ap && !settings.bypass_no_ap.get() ? 0 : ap_to_gain;

        // Assume normal behaviour for Gillionaire
        if (ply->in_battle == 1 && ply->stat_death == 0) {
            gil_mult = 2;
            if (a_abi.has_gillionaire) {
                gil_mult = param_4;
            }
            param_4 = gil_mult;
        }

        if (ply_id < 8) {
            Globals.Battle.reward_data->in_battle[ply_id] = true;
            Globals.Battle.reward_data->shared_ap[ply_id] = true;
        }

        if (a_abi.has_triple_ap) {
            ap *= 3;
        }
        else if (a_abi.has_double_ap) {
            ap *= 2;
        }

        limited_ap = uint.Clamp((uint)(Globals.Battle.reward_data->get_ap_temp[ply_id] + ap), 0, 999999999);
        Globals.Battle.reward_data->get_ap_temp[ply_id] = limited_ap;
        return param_4;
    }
}