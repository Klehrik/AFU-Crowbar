using Il2CppQuantum;

namespace Crowbar.Extensions;

public static class QuantumRunnerExtensions
{
    /// <summary>
    /// Returns the most recent verified <see cref="Frame"/> if it exists.
    /// </summary>
    public static Frame? GetVerifiedFrame(this QuantumRunner runner)
    {
        var game = runner.Game;
        if (game == null)
        {
            return null;
        }
        return game.Frames.Verified;
    }

    /// <summary>
    /// Returns the most recent predicted <see cref="Frame"/> if it exists.
    /// </summary>
    public static Frame? GetPredictedFrame(this QuantumRunner runner)
    {
        var game = runner.Game;
        if (game == null)
        {
            return null;
        }
        return game.Frames.Predicted;
    }

    /// <summary>
    /// Returns <see langword="true"/> if the most recent verified <see cref="Frame"/> exists.
    /// </summary>
    public static bool TryGetVerifiedFrame(this QuantumRunner runner, out Frame f)
    {
        var _f = runner.GetVerifiedFrame();
        if (_f == null)
        {
            f = default!;
            return false;
        }
        f = _f;
        return true;
    }

    /// <summary>
    /// Returns <see langword="true"/> if the most recent predicted <see cref="Frame"/> exists.
    /// </summary>
    public static bool TryGetPredictedFrame(this QuantumRunner runner, out Frame f)
    {
        var _f = runner.GetPredictedFrame();
        if (_f == null)
        {
            f = default!;
            return false;
        }
        f = _f;
        return true;
    }
}