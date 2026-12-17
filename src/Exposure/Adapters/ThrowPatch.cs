using System;
using ExiledToolkit.Game;
using Exposure.Core;
using GameCore.HotUpdate;
using GameCore.HotUpdate.Battle.Logic;

namespace Exposure.Adapters;

/// <summary>
/// Throwing a Molotov or a Stun Grenade on an expedition adds a set amount of exposure (GlobalSetting
/// Explore_ThrowExposure_Molotov and _StunGrenade). ExploreManager.AddThrowExposure adds it to the bar with the same
/// steps as AddExposure but without calling it, so here the throw goes through AddExposure instead and is slowed like
/// any other one-off add. It counts as other exposure, so LootSlowdown slows it. Before a throw that would fill the
/// bar, WouldThrowHitLimit asks the player to confirm. It reads the amount from GetThrowExposure, which nothing else
/// calls, so that amount is changed to the slowed one and the question matches what the throw will really add.
/// </summary>
internal static class ThrowPatch
{
    private const string Failure = "slowing the exposure from a throw, the game's amount is used";

    private static PatchKit? _hooks;

    public static void Apply(PatchKit hooks)
    {
        _hooks = hooks;

        hooks.Patch(typeof(ThrowPatch), typeof(ExploreManager), nameof(ExploreManager.AddThrowExposure), prefix: nameof(BeforeThrow),
            done: "hooked ExploreManager.AddThrowExposure", consequence: "throwing a Molotov or Stun Grenade adds the game's exposure");

        hooks.Patch(typeof(ThrowPatch), typeof(ExploreManager), "GetThrowExposure", postfix: nameof(AfterGetThrowExposure),
            done: "hooked ExploreManager.GetThrowExposure", consequence: "the question before a throw that fills the bar uses the game's exposure");
    }

    /// <summary>
    /// The game's amount is read from the setting, as AddThrowExposure does. GetThrowExposure would give the slowed
    /// amount, and AddExposure would then slow it a second time.
    /// </summary>
    private static bool BeforeThrow(ExploreManager __instance, bool isStunGrenade)
    {
        int value;

        try
        {
            value = isStunGrenade ? GameKey.GlobalSetting_Explore_ThrowExposure_StunGrenade : GameKey.GlobalSetting_Explore_ThrowExposure_Molotov;
        }
        catch (Exception ex)
        {
            _hooks?.Fail(Failure, ex);

            return true;
        }

        if (value <= 0) return true;

        try
        {
            SourcePatch.AddAs(ExposureSource.Other, () => __instance.AddExposure(value));
        }
        catch (Exception ex)
        {
            // AddExposure may have added already, so the game's add is skipped to never add twice.
            _hooks?.Fail(Failure, ex);
        }

        return false;
    }

    private static void AfterGetThrowExposure(ref int __result)
    {
        try
        {
            __result = ExposureFeed.PreviewOneOff(ExposureSource.Other, __result);
        }
        catch (Exception ex)
        {
            _hooks?.Fail(Failure, ex);
        }
    }
}
