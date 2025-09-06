using MelonLoader;
using BTD_Mod_Helper;
using Ignarok;

[assembly: MelonInfo(typeof(Ignarok.Ignarok), ModHelperData.Name, ModHelperData.Version, ModHelperData.RepoOwner)]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]

namespace Ignarok;

public class Ignarok : BloonsTD6Mod
{
    public override void OnApplicationStart()
    {
        ModHelper.Msg<Ignarok>("Ignarok loaded!");
    }
}