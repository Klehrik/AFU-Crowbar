using System.Text;
using HarmonyLib;
using Il2CppQuantum;
using Il2CppQuantum_Core;
using Crowbar.Utils;

namespace Crowbar.Features;

/// <summary>
/// Allows for creating custom DeterministicCommands.
/// </summary>
/// <remarks>
/// DeterministicCommands execute for all clients on the same verified frame number. <br></br>
/// Works by hijacking <see cref="Il2CppQuantum.SpecialActionCommand"/> and using unique IDs.
/// </remarks>
public class Command
{
    private static int idCounter = 20000;
    private static readonly Dictionary<string, Command> commands = new();
    private static readonly Dictionary<int, string> idToIdentifier = new Dictionary<int, string>();
    private static readonly Dictionary<string, int> identifierToId = new Dictionary<string, int>();
    private static Packet packet;

    /// <summary>
    /// The unique identifier for this command.
    /// </summary>
    public string Identifier { get; }

    /// <summary>
    /// Occurs when the command is executed.
    /// </summary>
    /// <remarks>
    /// This will run multiple times for the caller <br></br>
    /// (on every predicted frame and the final verified one); <br></br>
    /// check for <c>f.IsVerified</c> to have it only run once.
    /// </remarks>
    public event Action<Frame>? Executed;

    static Command()
    {
        // Sync command identifier<->ID mapping with the host's upon joining a room
        packet = new Packet(
            "Crowbar_Command",
            (player, data) =>
            {
                var sb = new StringBuilder("Incoming host command mappings:");
                foreach (var command in data)
                {
                    var identifier = command.Key;
                    var ID = int.Parse(command.Value);
                    sb.Append("\n" + ID + ": " + identifier);

                    // Increment `idCounter` if it is lower than `ID`
                    // to not return one possibly already in use
                    idCounter = Math.Max(idCounter, ID + 1);

                    // If there is a current mapping at `ID`,
                    // move it to a new one
                    if (idToIdentifier.ContainsKey(ID))
                    {
                        var existingIdentifier = idToIdentifier[ID];
                        if (existingIdentifier != identifier)
                        {
                            var newID = idCounter++;

                            // Do not set if it is in the incoming mapping,
                            // since it will be handled (or has been already)
                            if (!data.ContainsKey(existingIdentifier))
                            {
                                idToIdentifier[newID] = existingIdentifier;
                                identifierToId[existingIdentifier] = newID;
                            }
                        }
                    }

                    // Set new mapping
                    idToIdentifier[ID] = identifier;
                    identifierToId[identifier] = ID;
                }
                Core.Logger.Msg(sb);
            }
        );
    }

    /// <summary>
    /// Represents a custom DeterministicCommand.
    /// </summary>
    /// <param name="identifier">The identifier for the command. <br></br>Consider prepending your mod name or something.</param>
    public Command(string identifier)
    {
        if (commands.ContainsKey(identifier))
        {
            throw new ArgumentException($"Identifier '{identifier}' is already in use.");
        }

        Identifier = identifier;
        commands[Identifier] = this;

        var ID = idCounter++;
        idToIdentifier[ID] = identifier;
        identifierToId[identifier] = ID;
    }

    /// <summary>
    /// Executes the command for every client.
    /// </summary>
    /// <param name="logError"><see langword="true"/> to log an error message on a fail (usually when the local <c>Humanoid_View</c> does not exist yet); otherwise <see langword="false"/>.</param>
    /// <returns><see langword="true"/> if successful.</returns>
    public bool Send(bool logError = false)
    {
        var game = QuantumRunner.Default?.Game;
        if (game == null)
        {
            if (logError)
            {
                Core.Logger.Error($"Command '{Identifier}': 'QuantumRunner.Default.Game' is null");
            }
            return false;
        }
        var view = Misc.GetLocalHumanoidView();
        if (view == null)
        {
            if (logError)
            {
                Core.Logger.Error($"Command '{Identifier}': Cannot find local 'Humanoid_View'");
            }
            return false;
        }
        var cmd = new SpecialActionCommand
        {
            action = identifierToId[Identifier],
            player = view.playerEntityRef
        };
        game.SendCommand(cmd);
        return true;
    }

    [HarmonyPatch(typeof(SpecialActionCommand), nameof(SpecialActionCommand.Execute))]
    public static class SpecialActionCommandPatch
    {
        static bool Prefix(SpecialActionCommand __instance, Frame f)
        {
            // Intercept action IDs that are used here
            var ID = __instance.action;
            if (idToIdentifier.ContainsKey(ID))
            {
                var identifier = idToIdentifier[ID];
                if (commands.ContainsKey(identifier))
                {
                    // This will run multiple times for the caller
                    // (on every predicted frame and the final verified one);
                    // check for `f.IsVerified` to have it only run once
                    commands[identifier].Executed?.Invoke(f);
                    return false;
                }
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(PlayerJoinSystem), nameof(PlayerJoinSystem.OnPlayerAdded))]
    public static class PlayerJoinSystemPatch
    {
        static void Postfix(PlayerJoinSystem __instance)
        {
            if (Misc.IsHost())
            {
                // Send the host's command identifier<->ID mapping to all players
                var commandMapping = new Dictionary<string, string>();
                foreach (var command in identifierToId)
                {
                    commandMapping.Add(command.Key, command.Value.ToString());
                }
                packet.Send(commandMapping);
            }
        }
    }
}