using System;
using System.IO;
using System.Linq;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using ExiledToolkit;
using ExiledToolkit.Game;
using Exposure.Adapters;
using Exposure.Core;
using HarmonyLib;

namespace Exposure;

[BepInPlugin(Guid, "Exposure", Version)]
[BepInDependency(ToolkitGuid, ToolkitVersion)]
public sealed class Plugin : BasePlugin
{
    private const string Guid = "com.dev.survivallog.exposure";
    private const string Version = "0.4.10";

    /// <summary>Exiled's Toolkit: its shared helpers, toasts and live settings all come from it.</summary>
    private const string ToolkitGuid = "com.dev.survivallog.exiledtoolkit";
    private const string ToolkitVersion = ">=0.33.0";

    // A setting with this tag can be set per world (Customizable Difficulty picks it for a new world). Every tagged
    // setting must be watched below, or the Toolkit leaves it out.
    private const string WorldRule = "ModManager.WorldRule";

    private const string Range = "From 1 to 100, or from 0.25 when AllowFasterThanGame is on.";
    private const string RangeZh = "范围 1 到 100，开启「AllowFasterThanGame」时最低为 0.25。";
    private const string OwnSlowdownNote = "0 uses LootSlowdown. " + Range;
    private const string OwnSlowdownNoteZh = "设为 0 时使用「LootSlowdown」。" + RangeZh;
    private const string CustomOnly = "Used with the Custom preset only.";
    private const string CustomOnlyZh = "仅在「Custom」预设下生效。";

    public override void Load()
    {
        KeepRenamedPreset();
        var preset = Config.Bind("Exposure", "Preset", nameof(ExposurePreset.Custom), new ConfigDescription(
            "Sets all the exposure settings at once. Custom uses the settings below as you set them. Default keeps the normal exposure. Relaxed halves the exposure from time and from searching and looting, and running adds none. Tourist cuts exposure to a fifth, and running adds none. Hardcore makes exposure from time and from searching and looting rise a third faster, and running adds exposure as normal. Any preset other than Custom replaces every other setting here and in Danger.\n" +
            "一次设好所有暴露值设置。「Custom」使用下方你自己的设置。「Default」保持正常的暴露值。「Relaxed」让随时间和翻找拾取增加的暴露值减半，跑步不增加暴露值。「Tourist」让暴露值只有正常的五分之一，跑步不增加暴露值。「Hardcore」让随时间和翻找拾取增加的暴露值快三分之一，跑步照常增加暴露值。选择「Custom」以外的预设时，会替换此处和「Danger」中的所有其他设置。",
            new AcceptableValueList<string>(ExposurePresets.Names.ToArray()), WorldRule));
        var timeSlowdown = Config.Bind("Exposure", "TimeSlowdown", ExposurePresets.GameExposure.TimeSlowdown, Rule(
            $"On an expedition, exposure from time spent out rises this many times slower. 1 is the game's rate. {Range}\n" +
            $"探索时，随时间上涨的暴露值会慢这么多倍。1 为正常速度。{RangeZh}"));
        var isRunningExposed = Config.Bind("Exposure", "RunningAddsExposure", ExposurePresets.GameExposure.IsRunningExposed, Rule(
            "When false, running on an expedition adds no exposure. When true, running adds exposure like it normally does.\n" +
            "设为 false 时，探索时跑步不会增加暴露值。设为 true 时，跑步照常增加暴露值。"));
        var lootSlowdown = Config.Bind("Exposure", "LootSlowdown", ExposurePresets.GameExposure.LootSlowdown, Rule(
            $"Exposure added at once by searching, picking up, breaking in, events and throwing Molotovs or Stun Grenades is divided by this, unless that kind has its own setting below. 1 is the game's amount. {Range}\n" +
            $"翻找、拾取、撬开、事件以及投掷燃烧瓶或震爆弹一次性增加的暴露值会除以这个数，除非该类在下方有单独设置。1 为正常的量。{RangeZh}"));
        var searchSlowdown = Config.Bind("Exposure", "SearchSlowdown", 0.0, Rule(
            $"Exposure added by searching and looking over furniture is divided by this. {OwnSlowdownNote}\n" +
            $"搜索、翻找和查看家具增加的暴露值会除以这个数。{OwnSlowdownNoteZh}"));
        var pickupSlowdown = Config.Bind("Exposure", "PickupSlowdown", 0.0, Rule(
            $"Exposure added by picking up and taking out supplies is divided by this. {OwnSlowdownNote}\n" +
            $"拾取和取出物资增加的暴露值会除以这个数。{OwnSlowdownNoteZh}"));
        var breakInSlowdown = Config.Bind("Exposure", "BreakInSlowdown", 0.0, Rule(
            $"Exposure added by prying and forcing doors and locks open, unlocking, tearing down and swiping cards is divided by this. {OwnSlowdownNote}\n" +
            $"撬开、强行开启、解锁、拆除和刷卡增加的暴露值会除以这个数。{OwnSlowdownNoteZh}"));
        var eventSlowdown = Config.Bind("Exposure", "EventSlowdown", 0.0, Rule(
            $"Exposure added by events and story rewards on an expedition is divided by this. {OwnSlowdownNote}\n" +
            $"探索时事件和剧情奖励增加的暴露值会除以这个数。{OwnSlowdownNoteZh}"));
        var isFasterAllowed = Config.Bind("Exposure", "AllowFasterThanGame", false, Rule(
            "When true, a slowdown below 1 makes exposure rise faster than normal, down to 0.25, which is four times as fast. When false, no setting makes exposure rise faster than normal. The Hardcore preset always allows it.\n" +
            "设为 true 时，低于 1 的数值会让暴露值比正常上涨更快，最低 0.25，即四倍速。设为 false 时，任何设置都不会让暴露值比正常上涨更快。「Hardcore」预设总是允许。"));
        var dangerStart = Config.Bind("Danger", "StartMultiplier", 1.0, Rule(
            $"How many times faster exposure rises on day 1, on top of the Exposure settings. 1 changes nothing, 2 is twice as fast, 0.5 is half as fast. From 0.1 to 10. {CustomOnly}\n" +
            $"第 1 天暴露值上涨的倍数，在「Exposure」设置之上再计算。1 不变，2 为两倍速，0.5 为一半。范围 0.1 到 10。{CustomOnlyZh}"));
        var dangerEnd = Config.Bind("Danger", "EndMultiplier", 1.0, Rule(
            $"How many times faster exposure rises once day RampDays is reached. Before that day, the multiplier climbs evenly from StartMultiplier on day 1. From 0.1 to 10. {CustomOnly}\n" +
            $"从第「RampDays」天起暴露值上涨的倍数。在那之前，倍数从第 1 天的「StartMultiplier」均匀变化到这个数。范围 0.1 到 10。{CustomOnlyZh}"));
        var rampDays = Config.Bind("Danger", "RampDays", 30, Rule(
            $"The day on which EndMultiplier is reached. 1 uses EndMultiplier from the first day. {CustomOnly}\n" +
            $"达到「EndMultiplier」的天数。设为 1 时从第一天起使用「EndMultiplier」。{CustomOnlyZh}"));
        var locations = Config.Bind("Danger", "Locations", "",
            "Extra multipliers for single locations, written as id=multiplier and separated by commas, for example 1002=1.5, 1005=2. Ids: 1000 Hardware Store, 1002 Abandoned School, 1003 Tech Company, 1004 Deserted Supermarket, 1005 Abandoned Hospital, 1006 Suburban Equipment Base. Applied on top of the day multiplier. From 0.1 to 10. " + CustomOnly + "\n" +
            "单个地点的额外倍数，格式为 编号=倍数，用英文逗号分隔，例如 1002=1.5, 1005=2。编号：1000「社区检修小屋」，1002「废弃学校」，1003「科技公司」，1004「残破超市」，1005「废弃医院」，1006「城郊装备基地」。在天数倍数之上再计算。范围 0.1 到 10。" + CustomOnlyZh);

        Log.LogInfo($"Exposure {Version} started");
        MeterPage.Start(Config, Write);

        var hooks = new PatchKit(new Harmony(Guid), Write);

        TripSummaryAndWarnings.Start(this, hooks, Write);
        ExposurePatch.Apply(hooks, Write);
        LiveSettings.Watch(() =>
        {
            var resolved = ExposurePresets.Resolve(new ExposureChoices(
                preset.Value,
                timeSlowdown.Value,
                isRunningExposed.Value,
                lootSlowdown.Value,
                searchSlowdown.Value,
                pickupSlowdown.Value,
                breakInSlowdown.Value,
                eventSlowdown.Value,
                isFasterAllowed.Value,
                dangerStart.Value,
                dangerEnd.Value,
                rampDays.Value,
                locations.Value));

            ExposurePatch.UseSettings(resolved.Settings);
            Log.LogInfo(Describe(resolved));

            if (resolved.IgnoredLocations.Count > 0) Log.LogWarning($"Danger Locations could not read {string.Join(", ", resolved.IgnoredLocations)}. Write each one as id=multiplier, such as 1002=1.5");
        }, preset, timeSlowdown, isRunningExposed, lootSlowdown, searchSlowdown, pickupSlowdown, breakInSlowdown, eventSlowdown, isFasterAllowed, dangerStart, dangerEnd, rampDays, locations);
    }

    /// <summary>
    /// The Default preset had another name before 0.4.3. The setting only accepts the current names, so a saved old name
    /// would quietly fall back to Custom. The saved line is rewritten before anything is bound.
    /// </summary>
    private void KeepRenamedPreset()
    {
        try
        {
            var path = Config.ConfigFilePath;
            var renamed = File.Exists(path) ? ConfigText.RenamedPreset(File.ReadAllText(path)) : null;

            if (renamed is null) return;

            File.WriteAllText(path, renamed);
            Config.Reload();
        }
        catch (Exception ex)
        {
            Log.LogWarning($"could not rename your saved preset to Default: {ex.Message}");

            return;
        }

        Log.LogInfo("your saved preset is now called Default, and it stays picked");
    }

    private static string Describe(ResolvedExposure resolved)
    {
        var settings = resolved.Settings;
        var danger = settings.Danger;

        return $"preset {resolved.Preset}: time /{settings.TimeSlowdown}, running {(settings.IsRunningExposed ? "on" : "off")}, loot /{settings.LootSlowdown}, " +
               $"search {Own(settings.SearchSlowdown)}, pickup {Own(settings.PickupSlowdown)}, break-in {Own(settings.BreakInSlowdown)}, event {Own(settings.EventSlowdown)}, " +
               $"faster than the game {(settings.IsFasterThanGameAllowed ? "allowed" : "off")}, " +
               $"danger x{danger.StartMultiplier} on day 1 to x{danger.EndMultiplier} on day {danger.RampDays}, {danger.Locations.Count} location(s)";
    }

    private static string Own(double? slowdown) => slowdown is { } own ? $"/{own}" : "as loot";

    private static ConfigDescription Rule(string description) => new(description, null, WorldRule);

    private void Write(string message)
    {
        if (HookFailure.Is(message)) Log.LogError(message);
        else Log.LogInfo(message);
    }
}
