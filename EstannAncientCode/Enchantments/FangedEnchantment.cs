using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace EstannAncient.EstannAncientCode.Enchantments;

public class FangedEnchantment : EstannAncientEnchantment
{
    public override bool HasExtraCardText => true;
    public override bool ShowAmount => true;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<PoisonPower>()];

    public override async Task OnPlay(PlayerChoiceContext context, CardPlay? cardPlay)
    {
        await PowerCmd.Apply<PoisonPower>(context, Card.Owner.Creature.CombatState.HittableEnemies, Amount, Card.Owner.Creature, Card);
    }
}