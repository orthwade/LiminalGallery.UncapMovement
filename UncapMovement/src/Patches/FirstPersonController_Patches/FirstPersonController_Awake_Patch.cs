using HarmonyLib;
using UnityEngine;

namespace owd.UncapMovement.Patches
{
    [HarmonyPatch(typeof(UnityStandardAssets.Characters.FirstPerson.FirstPersonController), "Start")]
    internal static class FirstPersonController_AwakePatch
    {
        [HarmonyPostfix]
        private static void Start_Postfix()
        {
            // Set FixedUpdate interval to deltaTime (uncap)
            float original = Time.fixedDeltaTime;
            float refreshRateFloat = Conf.RefreshRate();
            Time.fixedDeltaTime = 1f / refreshRateFloat; // for example, 180 FPS
            UnityEngine.Debug.Log($"[UncapMovement] FixedDeltaTime changed from {original} to {Time.fixedDeltaTime}");
        }
    }
}
