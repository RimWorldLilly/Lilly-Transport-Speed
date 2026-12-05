using System.Reflection;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace Lilly.TransportSpeed
{
    /// <summary>
    /// Gravship.TraveledPctStepPerTick returns the fraction of the journey
    /// completed per tick. Multiplying its result changes travel time without
    /// changing destination, distance, fuel, or launch calculations.
    /// </summary>
    [HarmonyPatch]
    internal static class Patch_Gravship_TravelSpeed
    {
        private static MethodBase TargetMethod()
        {
            PropertyInfo property = AccessTools.Property(typeof(Gravship), "TraveledPctStepPerTick");
            return property != null ? property.GetGetMethod(true) : null;
        }

        private static void Postfix(ref float __result)
        {
            TransportSpeedSettings settings = TransportSpeedMod.Settings;
            if (settings != null)
            {
                __result *= settings.GravshipMultiplier;
            }
        }
    }

    /// <summary>
    /// TravellingTransporters is the world object used for shuttle flights.
    /// Its private Shuttle property returns the actual shuttle Thing in the
    /// first transporter. Only Things carrying CompShuttle are modified, so
    /// ordinary drop pods keep their vanilla speed.
    /// </summary>
    [HarmonyPatch]
    internal static class Patch_TravellingTransporters_ShuttleSpeed
    {
        private static readonly PropertyInfo ShuttleProperty = AccessTools.Property(typeof(TravellingTransporters), "Shuttle");

        private static MethodBase TargetMethod()
        {
            PropertyInfo property = AccessTools.Property(typeof(TravellingTransporters), "TraveledPctStepPerTick");
            return property != null ? property.GetGetMethod(true) : null;
        }

        private static void Postfix(TravellingTransporters __instance, ref float __result)
        {
            TransportSpeedSettings settings = TransportSpeedMod.Settings;
            if (settings == null || ShuttleProperty == null)
            {
                return;
            }

            Thing shuttle = ShuttleProperty.GetValue(__instance, null) as Thing;
            if (shuttle == null || shuttle.TryGetComp<CompShuttle>() == null)
            {
                return;
            }

            __result *= settings.GetShuttleMultiplier(shuttle);
        }
    }
}
