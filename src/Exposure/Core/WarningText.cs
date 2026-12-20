using System;

namespace Exposure.Core;

/// <summary>What a warning says to the player and what it writes to the log.</summary>
public static class WarningText
{
    public const string Source = "Exposure";

    public static string Title(int percent, bool isChinese) => Texts.Warning.Title.Say(isChinese, percent);

    /// <summary>Only a pause, or a pause that could not be made, has more to say than the title.</summary>
    public static string? Body(PauseOutcome outcome, bool isChinese) => outcome switch
    {
        PauseOutcome.Pauses => Texts.Warning.Paused.Pick(isChinese),
        PauseOutcome.NeedsTimeControl => Texts.Warning.NeedsTimeControl.Pick(isChinese),
        PauseOutcome.NeedsTimeControlOnExpeditions => Texts.Warning.NeedsTimeControlOnExpeditions.Pick(isChinese),
        PauseOutcome.NotDue or PauseOutcome.AlreadyPaused or PauseOutcome.TripEnding => null,
        _ => throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "a pause outcome with no text"),
    };

    public static string LogLine(int percent, double exposure, double maxExposure, PauseOutcome outcome) =>
        FormattableString.Invariant($"exposure reached {percent}% of the bar ({exposure:0.#} of {maxExposure:0.#}){LogPause(outcome)}");

    private static string LogPause(PauseOutcome outcome) => outcome switch
    {
        PauseOutcome.NotDue => "",
        PauseOutcome.Pauses => ", paused the game",
        PauseOutcome.AlreadyPaused => ", the game was already paused",
        PauseOutcome.TripEnding => ", not paused as the trip is ending",
        PauseOutcome.NeedsTimeControl => ", not paused: Time Control is not installed, and without it the game cannot be resumed on an expedition",
        PauseOutcome.NeedsTimeControlOnExpeditions => ", not paused: Time Control's TimeControlOnExpeditions is off, so it could not be resumed",
        _ => throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "a pause outcome with no log text"),
    };
}
