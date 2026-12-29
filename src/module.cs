// SPDX-License-Identifier: MIT
//
// This file is part of Extra Fixes and Patches, a mod for FF X/X-2 HD. © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the MIT License. See LICENSE.

namespace Fahrenheit.Mods.EFP;

public class EfpSettings : FhSettingProvider<EfpModule> {
    protected override IEnumerable<FhSetting> get() {
        // TODO: This is a hack.
        FhSetting[] patch_settings = FhGlobal.game_id is FhGameId.FFX
            ? [ FhBtlMusicCtrlModule.settings.get_settings(), PartyWideApModule.settings.get_settings() ]
            : [ FhBtlMusicCtrlModule.settings.get_settings() ];

        return [
            new FhSettingsCategory("fixes", [
                //patches.overdrive_cost.get_settings(),
                // Add your patches here like so: `patches.patch_name.get_settings()`
            ]),
            new FhSettingsCategory("patches", patch_settings),
        ];
    }
}

// Choose which category to put your patch in:
// - Fixes are EfpPatches that fix vanilla bugs, such as commands not properly dealing with arbitrary overdrive costs
// - Patches are EfpPatches that provide commonly desired changes, such as guaranteed AP for all party members

[FhLoad(FhGameId.FFX | FhGameId.FFX2 | FhGameId.FFX2LM)]
public class EfpModule : FhModule {
    public EfpModule() {
        _ = new EfpSettings();
    }

    public override bool init(FhModContext context, FileStream global_state) {
        return true;
    }
}
