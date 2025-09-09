using Verse;

namespace CustomResearchSpeed
{
    public class ResearchSpeedSettings : ModSettings
    {
        public float researchMultiplier = 2f;
        public string researchMultiplierBuffer = "2.0";
        public float researchCostMultiplier = 1f;
        public string researchCostMultiplierBuffer = "1.0";

        public override void ExposeData()
        {
            Scribe_Values.Look(ref researchMultiplier, "researchMultiplier", 2f);
            Scribe_Values.Look(ref researchMultiplierBuffer, "researchMultiplierBuffer", "2.0");
            Scribe_Values.Look(ref researchCostMultiplier, "researchCostMultiplier", 1f);
            Scribe_Values.Look(ref researchCostMultiplierBuffer, "researchCostMultiplierBuffer", "1.0");
        }
    }
}
