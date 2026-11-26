using System.Collections.Generic;

namespace Exposure.Core;

/// <summary>
/// Remembers what went into the last state sent to the page, so a push with the same inputs is skipped before the
/// state is built.
/// </summary>
public sealed class PushGate<T>
{
    private bool _hasLast;
    private T? _last;

    /// <summary>True when these inputs differ from the last ones, which are then remembered.</summary>
    public bool IsNew(T inputs)
    {
        if (_hasLast && EqualityComparer<T>.Default.Equals(inputs, _last)) return false;

        _hasLast = true;
        _last = inputs;

        return true;
    }

    /// <summary>The next push builds and sends again, whatever its inputs.</summary>
    public void Forget()
    {
        _hasLast = false;
        _last = default;
    }
}
