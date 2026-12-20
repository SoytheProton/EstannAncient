using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace EstannAncient.EstannAncientCode.Relics;

[Pool(typeof(EventRelicPool))]
public class DefectTwo : EstannAncientRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Ancient;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2), new PowerVar<StrengthPower>(2M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Dazed>(), HoverTipFactory.FromPower<StrengthPower>(), HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];

    public override async Task BeforeHandDraw(
        Player player,
        PlayerChoiceContext choiceContext,
        ICombatState combatState)
    {
        if (player != Owner || Owner.PlayerCombatState?.TurnNumber != 1)
            return;
        Flash();
        var drawCards = new List<CardModel>();
        for (var index = 0; index < DynamicVars.Cards.IntValue; ++index)
            drawCards.Add(combatState.CreateCard<Dazed>(Owner));
        var discardCards = new List<CardModel>();
        for (var index = 0; index < DynamicVars.Cards.IntValue; ++index)
            discardCards.Add(combatState.CreateCard<Dazed>(Owner));
        CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardsToCombat(drawCards, PileType.Draw, Owner, CardPilePosition.Random));
        CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardsToCombat(discardCards, PileType.Discard, Owner, CardPilePosition.Random));
        await Cmd.Wait(3f);
    }
    
    public override async Task AfterCardDrawn(
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool fromHandDraw)
    {
        if (card.Owner != Owner || card.Type != CardType.Status || CombatManager.Instance.History.Entries.OfType<CardDrawnEntry>().Count((Func<CardDrawnEntry, bool>) (e => e.HappenedThisTurn(Owner.Creature.CombatState) && e.Actor == Owner.Creature && e.Card.Type == CardType.Status)) > 1)
            return;
        Flash();
        await CardCmd.Exhaust(choiceContext, card);
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, DynamicVars.Strength.BaseValue, Owner.Creature, null);
    }
}