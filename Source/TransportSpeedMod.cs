using HarmonyLib;
using Verse;

namespace Lilly.TransportSpeed
{
    public sealed class TransportSpeedMod : Mod
    {
        internal static TransportSpeedSettings Settings;

        public TransportSpeedMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<TransportSpeedSettings>();

            Harmony harmony = new Harmony("lilly.transport_speed");
            harmony.PatchAll();
        }

        public override string SettingsCategory()
        {
            return "Lilly 이동 속도 조절";
        }

        public override void DoSettingsWindowContents(UnityEngine.Rect inRect)
        {
            Settings.DoWindowContents(inRect);
        }
    }
}
