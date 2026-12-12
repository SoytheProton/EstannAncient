using EstannAncient.EstannAncientCode.Cards;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.ValueProps;

namespace EstannAncient.EstannAncientCode.Powers;

public class AirSheathingPower : EstannAncientPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    
    protected override object InitInternalData() => new Data();
    
    public void SetSelectedCard(Expel card)
    {
        GetInternalData<Data>().SelectedCard = card;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (GetInternalData<Data>().SelectedCard == null || cardPlay.Player != Owner.Player ||
            cardPlay.Card.Type != CardType.Attack)
            return;
        var card = cardPlay.Card;
        var damage1 = 0M;
        if (card.DynamicVars.ContainsKey("CalculatedDamage"))
            damage1 = card.DynamicVars.CalculatedDamage.Calculate(null);
        else if (card.DynamicVars.ContainsKey("Damage"))
            damage1 = card.DynamicVars.Damage.BaseValue;
        else if (card.DynamicVars.ContainsKey("OstyDamage"))
            damage1 = card.DynamicVars.OstyDamage.BaseValue;
        
        var num = Hook.ModifyDamage(Owner.Player.RunState, Owner.CombatState, null, Owner, damage1, ValueProp.Move, card, null, ModifyDamageHookType.All, CardPreviewMode.None, out _);

        var expel = GetInternalData<Data>().SelectedCard;
        
        var damage2 = expel.DynamicVars.Damage;
        damage2.BaseValue += num;
        await CardCmd.Exhaust(choiceContext, card);
    }
    
      public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
      {
        if (!participants.Contains(Owner))
          return;
        await PowerCmd.Remove(this);
      }

    private class Data
    {
        public Expel? SelectedCard;
    }
}