using HarmonyLib;
using Il2CppQuantum;
using Il2Cpp;
using Il2CppHUD;

namespace ShrimpleSpeedometerFix;

[HarmonyPatch(typeof(DashBoard))]
public static class Dashboard__patches
{

    [HarmonyPostfix]
    [HarmonyPatch(nameof(DashBoard.UpdateTick))]
    public static void UpdateTick(DashBoard __instance)
    {
        if (QuantumRunner.DefaultGame.Frames.Predicted.TryGet(__instance.bikeEntity, out PhysicsBody3D bikeBody))
        {
            float unitSpeed = bikeBody.Velocity.XZ.Magnitude.AsFloat;

            float convertedSpeed;
            if (__instance.milesPerHour)
                convertedSpeed = DashBoard.UnitsPerSecondToMPH(unitSpeed);
            else
                convertedSpeed = DashBoard.UnitsPerSecondToKHM(unitSpeed);

            __instance.speedNumberDisplay.DisplayNumber = (int)convertedSpeed;


        }
    }
}
