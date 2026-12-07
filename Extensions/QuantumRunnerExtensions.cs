using Il2CppQuantum;

namespace Crowbar.Extensions;

public static class QuantumRunnerExtensions
{
    /// <summary>
    /// Returns the most recent verified <c>Il2CppQuantum.Frame</c> if it exists.
    /// </summary>
    public static Frame? GetVerifiedFrame(this QuantumRunner runner)
    {
        var game = runner.Game;
        if (game == null)
        {
            return null;
        }
        return game.Frames?.Verified;
    }

    /// <summary>
    /// Returns the most recent predicted <c>Il2CppQuantum.Frame</c> if it exists.
    /// </summary>
    public static Frame? GetPredictedFrame(this QuantumRunner runner)
    {
        var game = runner.Game;
        if (game == null)
        {
            return null;
        }
        return game.Frames?.Predicted;
    }
}