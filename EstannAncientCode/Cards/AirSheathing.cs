using BaseLib.Utils;
using EstannAncient.EstannAncientCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace EstannAncient.EstannAncientCode.Cards;

[Pool(typeof(EventCardPool))]
public class AirSheathing() : EstannAncientCard(0,
    CardType.Skill, CardRarity.Ancient,
    TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Expel>(IsUpgraded), HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if(!play.IsLastInSeries)
            return;
        var card = CombatState.CreateCard<Expel>(Owner);
        if(IsUpgraded)
            CardCmd.Upgrade(card);
        var power = await PowerCmd.Apply<AirSheathingPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
        power.SetSelectedCard(card);
        TransformIntoAfterPlay = card;
    }
    
    protected override CardLocation GetResultLocationForCardPlay()
    {
        var locationForCardPlay = base.GetResultLocationForCardPlay();
        if (locationForCardPlay.pileType == PileType.Discard)
            locationForCardPlay.pileType = PileType.Hand;
        return locationForCardPlay;
    }
}