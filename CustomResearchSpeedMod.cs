using UnityEngine;
using Verse;

namespace CustomResearchSpeed
{
    public class CustomResearchSpeedMod : Mod
    {
        public static ResearchSpeedSettings settings;
        private float lastAppliedCostMult = 1f;

        public CustomResearchSpeedMod(ModContentPack content) : base(content)
        {
            settings = GetSettings<ResearchSpeedSettings>();
            lastAppliedCostMult = 1f; // assume vanilla on fresh load
        }

        public override string SettingsCategory() => "Custom Research Speed";

        public override void DoSettingsWindowContents(Rect inRect)
        {
            var listing = new Listing_Standard();
            listing.Begin(inRect);

            listing.Label($"Global Research Cost Multiplier: {settings.researchCostMultiplier:F3}");
            listing.TextFieldNumeric(
                ref settings.researchCostMultiplier,
                ref settings.researchCostMultiplierBuffer,
                0.01f,
                float.MaxValue
            );

            listing.Label($"Pawn Research Speed Multiplier: {settings.researchMultiplier:F3}");
            listing.TextFieldNumeric(
                ref settings.researchMultiplier,
                ref settings.researchMultiplierBuffer,
                0.01f,
                float.MaxValue
            );

            listing.End();
        }

        public override void WriteSettings()
        {
            // Always persist settings
            base.WriteSettings();

            // Only apply immediately if a game is running
            if (Current.ProgramState == ProgramState.Playing && Current.Game != null)
            {
                ResearchCostUtil.ApplyMultiplier(settings.researchCostMultiplier);
            }
        }
    }
}
