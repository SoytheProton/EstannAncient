using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace EstannAncient.EstannAncientCode.Relics;

[Pool(typeof(EventRelicPool))]
public class IroncladOne : EstannAncientRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];

    public override Task AfterCardExhausted(
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool causedByEthereal)
    {
        if(card.Owner != Owner)
            return Task.CompletedTask;
        
        var drawPile = PileType.Draw.GetPile(Owner).Cards.ToList();
        if(drawPile.Count == 0)
            return Task.CompletedTask;
        
        Flash();
        var randomCard = Owner.RunState.Rng.CombatCardSelection.NextItem(drawPile);
        randomCard?.EnergyCost.AddUntilPlayed(-1);
        return Task.CompletedTask;
    }
}