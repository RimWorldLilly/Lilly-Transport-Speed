using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using RimWorld;

namespace Lilly.TransportSpeed
{
    public sealed class TransportSpeedSettings : ModSettings
    {
        private const float MinimumMultiplier = 0.1f;
        private const float MaximumMultiplier = 100f;

        public float GravshipMultiplier = 1f;
        public float DefaultShuttleMultiplier = 1f;
        private Dictionary<string, float> shuttleMultipliers = new Dictionary<string, float>();

        private List<string> tmpShuttleKeys = new List<string>();
        private List<float> tmpShuttleValues = new List<float>();
        private Vector2 scrollPosition;

        public float GetShuttleMultiplier(Thing shuttle)
        {
            if (shuttle == null || shuttle.def == null)
            {
                return ClampMultiplier(DefaultShuttleMultiplier);
            }

            float value;
            if (shuttleMultipliers.TryGetValue(shuttle.def.defName, out value))
            {
                return ClampMultiplier(value);
            }

            return ClampMultiplier(DefaultShuttleMultiplier);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref GravshipMultiplier, "gravshipMultiplier", 1f, false);
            Scribe_Values.Look(ref DefaultShuttleMultiplier, "defaultShuttleMultiplier", 1f, false);
            Scribe_Collections.Look<string, float>(
                ref shuttleMultipliers,
                "shuttleMultipliers",
                LookMode.Value,
                LookMode.Value,
                ref tmpShuttleKeys,
                ref tmpShuttleValues,
                true,
                false,
                false);

            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (shuttleMultipliers == null)
                {
                    shuttleMultipliers = new Dictionary<string, float>();
                }

                GravshipMultiplier = ClampMultiplier(GravshipMultiplier);
                DefaultShuttleMultiplier = ClampMultiplier(DefaultShuttleMultiplier);

                List<string> keys = shuttleMultipliers.Keys.ToList();
                foreach (string key in keys)
                {
                    shuttleMultipliers[key] = ClampMultiplier(shuttleMultipliers[key]);
                }
            }
        }

        public void DoWindowContents(Rect inRect)
        {
            List<ThingDef> shuttleDefs = DefDatabase<ThingDef>.AllDefsListForReading
                .Where(def => def.comps != null && def.comps.Any(comp => comp is CompProperties_Shuttle))
                .OrderBy(def => def.label)
                .ThenBy(def => def.defName)
                .ToList();

            float contentHeight = 220f + shuttleDefs.Count * 48f;
            Rect viewRect = new Rect(0f, 0f, inRect.width - 18f, contentHeight);
            Widgets.BeginScrollView(inRect, ref scrollPosition, viewRect);

            float y = 0f;
            Widgets.Label(new Rect(0f, y, viewRect.width, 26f), "이동 속도 배율: 1.0x는 기본 속도, 2.0x는 2배 빠름, 0.5x는 절반 속도입니다.");
            y += 34f;

            DrawMultiplierRow(viewRect.width, ref y, "중력 부양선", ref GravshipMultiplier);
            DrawMultiplierRow(viewRect.width, ref y, "기본 셔틀 배율 (개별 설정이 없는 셔틀)", ref DefaultShuttleMultiplier);

            y += 8f;
            Widgets.Label(new Rect(0f, y, viewRect.width, 26f), "셔틀 종류별 배율");
            y += 30f;
            Widgets.Label(new Rect(0f, y, viewRect.width, 24f), "아래 목록은 CompShuttle이 지정된 현재 활성 모드의 ThingDef를 자동 검색합니다.");
            y += 30f;

            foreach (ThingDef shuttleDef in shuttleDefs)
            {
                float value;
                if (!shuttleMultipliers.TryGetValue(shuttleDef.defName, out value))
                {
                    value = DefaultShuttleMultiplier;
                }

                DrawMultiplierRow(viewRect.width, ref y, shuttleDef.LabelCap.ToString() + " (" + shuttleDef.defName + ")", ref value);
                value = ClampMultiplier(value);

                // A value matching the fallback does not need a stored override.
                if (Mathf.Abs(value - DefaultShuttleMultiplier) < 0.05f)
                {
                    shuttleMultipliers.Remove(shuttleDef.defName);
                }
                else
                {
                    shuttleMultipliers[shuttleDef.defName] = value;
                }
            }

            y += 8f;
            if (Widgets.ButtonText(new Rect(0f, y, 180f, 30f), "모든 배율 기본값으로 초기화"))
            {
                GravshipMultiplier = 1f;
                DefaultShuttleMultiplier = 1f;
                shuttleMultipliers.Clear();
            }

            Widgets.EndScrollView();
        }

        private static void DrawMultiplierRow(float width, ref float y, string label, ref float value)
        {
            Rect labelRect = new Rect(0f, y, width * 0.52f, 28f);
            Rect sliderRect = new Rect(width * 0.54f, y + 3f, width * 0.34f, 22f);
            Rect valueRect = new Rect(width * 0.89f, y, width * 0.11f, 28f);

            Widgets.Label(labelRect, label);
            value = Widgets.HorizontalSlider(
                sliderRect,
                ClampMultiplier(value),
                MinimumMultiplier,
                MaximumMultiplier,
                false,
                null,
                "0.1x",
                "100x",
                0.1f);
            Widgets.Label(valueRect, value.ToString("0.0") + "x");
            y += 42f;
        }

        private static float ClampMultiplier(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                return 1f;
            }

            return Mathf.Clamp(value, MinimumMultiplier, MaximumMultiplier);
        }
    }
}
