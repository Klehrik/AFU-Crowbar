# [Crowbar](https://thunderstore.io/c/airframe-ultra/p/Klehrik/Crowbar/)
Small miscellaneous library for Airframe Ultra modding.

## Setup
- Download `Crowbar.dll` (and optionally `Crowbar.xml` for documentation) and place them in the `Mods` folder.
- In Visual Studio, add it as a Shared Project Reference.  
  <img width="286" height="104" alt="image" src="https://github.com/user-attachments/assets/5d545698-4ba6-4662-b0f4-fb5f2fc025c5" />  
  <img width="445" height="107" alt="image" src="https://github.com/user-attachments/assets/90a49bd0-b435-43cc-9b83-d553b3ceb4d6" />

## Documentation
### `Crowbar.Features`
#### ActionMenu
```cs
var option = new ActionMenu.Option("hello world");  // Default option label (optional)
option.Selected += () =>
{
    LoggerInstance.Msg("Hello world!");
};

// This event occurs when options are being collected for the menu
ActionMenu.Collection += () =>
{
    // Add option with default label
    ActionMenu.AddOption(option);

    // Add option with specified text
    ActionMenu.AddOption(option, "foo");

    // Add grayed out (unselectable) option with default label
    ActionMenu.AddOption(option, false);

    // Add grayed out (unselectable) option with specified text
    ActionMenu.AddOption(option, "bar", false);
}
```

#### Command
```cs
var cmd = new Command("myMod_myCommand");   // The unique identifier for the command;
                                            // consider prepending your mod name or something

// This function will run when the command is sent
// It executes for all players, including the caller
cmd.Executed += (Il2CppQuantum.Frame f) =>
{
    LoggerInstance.Msg("AAAAHHHRGH!");

    // For the caller specifically, this will run
    // multiple times (on every predicted frame + the final verified one)
    // If you don't want this, add a check for `f.IsVerified`
    if (!f.IsVerified) return;
    LoggerInstance.Msg("This line prints once");
};

// Execute the command for all players
// Returns `true` if successful
cmd.Send();
```

#### Packet
```cs
var packet = new Packet(
    // The unique identifier for the packet; consider prepending your mod name or something
    "myMod_myPacket",

    // This function will run when the packet is received
    // It executes for all clients excluding the sender
    (Il2CppPhoton.Realtime.Player player, Dictionary<string, string> data) =>
    {
        LoggerInstance.Msg($"{data["abc"]}, {data["def"]}");
    }
);

// Send the packet to all other clients
// Returns `true` if successful
packet.Send(
    new Dictionary<string, string>
    {
        ["abc"] = "123",
        ["def"] = "456",
    }
);
```

---

### `Crowbar.Utils`
#### Misc
```cs
// Returns the Humanoid_View belonging to the local player.
public static Humanoid_View GetLocalHumanoidView()

// Returns `true` if this client is the room host.
// Always `true` outside of an online room.
public static bool IsHost()

// Prints a list of components belonging to a Quantum entity.
public static void PrintComponentList(EntityRef r)
```

---

### `Crowbar.Extensions`
#### MelonPreferencesExtensions
```cs
// Creates a new entry with the given identifier, or overwrites the existing one.
public static MelonPreferences_Entry<T> OverwriteEntry<T>(this MelonPreferences_Category category, string identifier, T value)
```

#### QuantumRunnerExtensions
```cs
// Returns the most recent verified `Il2CppQuantum.Frame` if it exists.
public static Frame? GetVerifiedFrame(this QuantumRunner runner)

// Returns the most recent predicted `Il2CppQuantum.Frame` if it exists.
public static Frame? GetPredictedFrame(this QuantumRunner runner)

// Returns `true` if the most recent verified `Il2CppQuantum.Frame` exists.
public static bool TryGetVerifiedFrame(this QuantumRunner runner, out Frame f)

// Returns `true` if the most recent predicted `Il2CppQuantum.Frame` exists.
public static bool TryGetPredictedFrame(this QuantumRunner runner, out Frame f)
```