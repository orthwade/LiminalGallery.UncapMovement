using BepInEx;
using HarmonyLib;

namespace owd.UncapMovement
{
    [BepInPlugin("com.owd.LiminalGallery.UncapMovement", "Uncap Movement", "0.1.0")]
    public class UncapMovement : BaseUnityPlugin
    {
        internal static UncapMovement Instance;

        private void Awake()
        {
            Instance = this;

            PluginLogger.Init(Config);

            Conf.Init(Config);
            PluginLogger.LogInfo("Uncap Movement loaded!");

            new Harmony("com.owd.LiminalGallery.UncapMovement").PatchAll();
        }
    }
}
