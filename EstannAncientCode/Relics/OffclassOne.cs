using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace EstannAncient.EstannAncientCode.Relics;

[Pool(typeof(EventRelicPool))]
public class OffclassOne : EstannAncientRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];
    
    private CardType? _lastPlayedCardType;
    
    public override Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner.Creature))
            return Task.CompletedTask;

        _lastPlayedCardType = null;
        
        var cardPlays = CombatManager.Instance.History.CardPlaysFinished.Where(e =>
            e.HappenedThisTurn(Owner.Creature.CombatState) && e.CardPlay.Player == Owner).ToList();
        
        if(cardPlays.Count == 0)
            return Task.CompletedTask;
        
        _lastPlayedCardType = cardPlays.Last().CardPlay.Card.Type;
        return Task.CompletedTask;
    }

    public override bool TryModifyEnergyCostInCombat(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (_lastPlayedCardType == null || card.Owner != Owner || card.Type != _lastPlayedCardType)
            return false;

        modifiedCost = Math.Max(modifiedCost - DynamicVars.Energy.BaseValue, 0);
        return true;
    }

    public override Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (_lastPlayedCardType == null || cardPlay.Card.Owner != Owner || cardPlay.Card.Type != _lastPlayedCardType)
            return Task.CompletedTask;

        _lastPlayedCardType = null;
        return Task.CompletedTask;
    }
}