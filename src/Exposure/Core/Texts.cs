using ExiledToolkit.Kit;

namespace Exposure.Core;

/// <summary>Every line the mod shows the player, in English and Simplified Chinese. A translation pack can replace any of them.</summary>
public static class Texts
{
    public static class Warning
    {
        /// <summary>{0} is the percent of the bar.</summary>
        public static readonly Phrase Title = new("Exposure at {0}%", "暴露值已达 {0}%");

        public static readonly Phrase Paused = new("Game paused. Press a speed button or the pause key to carry on.", "游戏已暂停。点击速度按钮或按暂停键继续。");

        public static readonly Phrase NeedsTimeControl = new("Not paused: pausing on expeditions needs Time Control.", "未暂停：探索时暂停需要安装 Time Control。");

        public static readonly Phrase NeedsTimeControlOnExpeditions = new("Not paused: turn on TimeControlOnExpeditions in Time Control.", "未暂停：请在 Time Control 中开启 TimeControlOnExpeditions。");
    }

    public static class Trip
    {
        public static readonly Phrase Title = new("Trip summary", "探索总结");

        public static readonly Phrase NoExposure = new("No exposure added on this trip.", "这次探索没有增加暴露值。");

        public static readonly Phrase NothingNew = new("Brought home: nothing new", "带回家：没有新物品");

        /// <summary>{0} is the items, {1} the kinds.</summary>
        public static readonly Phrase BroughtHome = new("Brought home: {0} ({1})", "带回家：{0}（{1}）");

        /// <summary>{0} is the items, {1} the kinds, {2} what they are worth.</summary>
        public static readonly Phrase BroughtHomeWorth = new("Brought home: {0} ({1}), worth {2}$", "带回家：{0}（{1}），价值 {2}$");

        public static readonly Counted Items = new(new("{0} item", "{0} 件物品"), new("{0} items", "{0} 件物品"));

        public static readonly Counted Kinds = new(new("{0} kind", "{0} 种"), new("{0} kinds", "{0} 种"));

        /// <summary>One line of where the exposure came from: {0} is the source, {1} the amount.</summary>
        public static readonly Phrase Share = new("{0}: {1}", "{0}：{1}");

        public static readonly Phrase Time = new("Time", "时间");

        public static readonly Phrase Running = new("Running", "跑步");

        public static readonly Phrase SearchLootDoors = new("Searching, looting and doors", "翻找、拾取和开门");

        public static readonly Phrase Events = new("Events", "事件");

        public static readonly Phrase Other = new("Other", "其他");
    }

    public static class Meter
    {
        /// <summary>{0} is the seconds left, rounded up to fives.</summary>
        public static readonly Phrase FullInSeconds = new("full in about {0} s", "约{0}秒后涨满");

        public static readonly Phrase FullInMinutes = new("full in about {0} min", "约{0}分钟后涨满");

        public static readonly Phrase FullInHours = new("full in about {0} h", "约{0}小时后涨满");
    }
}
