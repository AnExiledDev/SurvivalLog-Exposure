using System;
using ExiledToolkit.Kit;
using UnityEngine;

namespace Exposure.Adapters;

/// <summary>Twice a second, on real time so a paused game still gets its summary, checks whether a waiting trip summary is due.</summary>
public sealed class TripSummaryTicker : MonoBehaviour
{
    private const double CheckSeconds = 0.5;

    private double _nextCheckAt;

    public TripSummaryTicker(IntPtr pointer) : base(pointer)
    {
    }

    private void Update()
    {
        var now = Clock.Now;

        if (now < _nextCheckAt) return;

        _nextCheckAt = now + CheckSeconds;
        TripSummary.Check(now);
    }
}
