using MelonLoader;
using AirframeAPI.Registration;

[assembly: MelonGame("Videocult", "Airframe")]
[assembly: MelonInfo(typeof(Crowbar.Core), "Crowbar", "1.0.8", "Klehrik", null)]
[assembly: MelonColor(255, 58, 68, 102)]
[assembly: AirframeModTags(typeof(Crowbar.Core), ModTags.CanJoinVanilla)]

namespace Crowbar;

public class Core : MelonMod
{
    internal static MelonLogger.Instance Logger => Melon<Core>.Logger;
}