using System;
using System.Collections.Generic;
using System.Globalization;
using ExiledToolkit.Kit;

namespace Exposure.Core;

/// <summary>
/// The trip summary and its log line. The notice shows at most six lines, so it
/// puts what came home first and folds searching, looting and doors into one line; the log keeps every source.
/// </summary>
public static class TripTallyText
{
    /// <summary>Exposure below this shows as 0, so it gets no line.</summary>
    private const double SmallestShown = 0.05;

    /// <summary>The notice keeps line breaks in its body.</summary>
    private const char LineBreak = (char)10;

    public static string Title(bool isChinese) => Texts.Trip.Title.Pick(isChinese);

    /// <param name="loot">What came home, or null when it could not be read; then the loot line is left out.</param>
    public static string Body(TripTally tally, TripLoot? loot, bool isChinese)
    {
        var exposureLines = ExposureLines(tally, isChinese);
        var lines = new List<string>();

        if (loot != null) lines.Add(LootLine(loot, isChinese));

        if (exposureLines.Count > 0) lines.AddRange(exposureLines);
        else lines.Add(Texts.Trip.NoExposure.Pick(isChinese));

        return string.Join(LineBreak, lines);
    }

    public static string LootLine(TripLoot loot, bool isChinese)
    {
        if (loot.Count <= 0) return Texts.Trip.NothingNew.Pick(isChinese);

        var items = Texts.Trip.Items.Say(isChinese, (int)loot.Count);
        var kinds = Texts.Trip.Kinds.Say(isChinese, (int)loot.Kinds);

        return loot.Value > 0
            ? Texts.Trip.BroughtHomeWorth.Say(isChinese, items, kinds, Whole(loot.Value))
            : Texts.Trip.BroughtHome.Say(isChinese, items, kinds);
    }

    public static string LogLine(TripTally tally, TripLoot? loot)
    {
        var sources = new List<string>();

        foreach (ExposureSource source in Enum.GetValues(typeof(ExposureSource)))
        {
            sources.Add($"{source.ToString().ToLowerInvariant()} {Amount(tally.Of(source))}");
        }

        var lootPart = loot == null
            ? "loot brought home could not be read"
            : $"brought home {Whole(loot.Count)} items ({Whole(loot.Kinds)} kinds) worth {Whole(loot.Value)}$";

        return $"trip summary: exposure {string.Join(", ", sources)}, total {Amount(tally.Total())}; {lootPart}";
    }

    /// <summary>Whole points from 10 up, one decimal below, so a small source does not read as 0.</summary>
    public static string Amount(double amount) =>
        amount.ToString(amount >= 10 ? "0" : "0.#", CultureInfo.InvariantCulture);

    private static List<string> ExposureLines(TripTally tally, bool isChinese)
    {
        var shares = new (double Amount, Phrase Label)[]
        {
            (tally.Of(ExposureSource.Time), Texts.Trip.Time),
            (tally.Of(ExposureSource.Running), Texts.Trip.Running),
            (tally.Of(ExposureSource.Search) + tally.Of(ExposureSource.Loot) + tally.Of(ExposureSource.Door), Texts.Trip.SearchLootDoors),
            (tally.Of(ExposureSource.Event), Texts.Trip.Events),
            (tally.Of(ExposureSource.Other), Texts.Trip.Other),
        };
        var lines = new List<string>();

        foreach (var (amount, label) in shares)
        {
            if (amount >= SmallestShown) lines.Add(Texts.Trip.Share.Say(isChinese, label, Amount(amount)));
        }

        return lines;
    }

    private static string Whole(long value) => value.ToString(CultureInfo.InvariantCulture);
}
