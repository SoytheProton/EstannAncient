using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace EstannAncient.EstannAncientCode.Relics;

[Pool(typeof(EventRelicPool))]
public class OffclassTwo : EstannAncientRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(3, ValueProp.Unpowered), new CardsVar(1)];
    
    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner || (!cardPlay.Card.Tags.Contains(CardTag.Strike) && !cardPlay.Card.Tags.Contains(CardTag.Defend)))
            return;
        
        Flash();
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
        
        var target = Owner.RunState.Rng.CombatTargets.NextItem(Owner.Creature.CombatState?.HittableEnemies);
        if (target == null)
            return;
        await CreatureCmd.Damage(choiceContext, target, DynamicVars.Damage, Owner.Creature);
    }
}