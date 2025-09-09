using Verse;

namespace CustomResearchSpeed
{
    public class CustomResearchSpeed_GameComponent : GameComponent
    {
        public CustomResearchSpeed_GameComponent(Game game) { }

        public override void FinalizeInit()
        {
            ResearchCostUtil.EnsureAppliedFromSettings(CustomResearchSpeedMod.settings?.researchCostMultiplier ?? 1f);
        }

        public override void LoadedGame()
        {
            ResearchCostUtil.EnsureAppliedFromSettings(CustomResearchSpeedMod.settings?.researchCostMultiplier ?? 1f);
        }

        public override void StartedNewGame()
        {
            ResearchCostUtil.EnsureAppliedFromSettings(CustomResearchSpeedMod.settings?.researchCostMultiplier ?? 1f);
        }
    }
}
