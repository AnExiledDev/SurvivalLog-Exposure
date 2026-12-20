using Exposure.Core;
using ExiledToolkit.Kit;
using Xunit;

namespace Exposure.Tests;

public class TextsTests
{
    [Fact]
    public void Every_line_has_both_languages_and_matching_slots()
    {
        Assert.Empty(TextsCheck.Problems(typeof(Texts)));
    }

    [Fact]
    public void Loot_line_counts_items_and_kinds_in_each_language()
    {
        Assert.Equal("Brought home: 2 items (1 kind), worth 120$", TripTallyText.LootLine(new TripLoot(1, 2, 120), isChinese: false));
        Assert.Equal("带回家：2 件物品（1 种），价值 120$", TripTallyText.LootLine(new TripLoot(1, 2, 120), isChinese: true));
    }

    [Fact]
    public void Exposure_share_uses_the_chinese_colon_in_chinese()
    {
        var tally = new TripTally();

        tally.Start();
        tally.Add(ExposureSource.Running, 3);

        Assert.Equal("跑步：3", TripTallyText.Body(tally, null, isChinese: true));
    }
}
