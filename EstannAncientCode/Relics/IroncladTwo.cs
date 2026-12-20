using BaseLib.Utils;
using EstannAncient.EstannAncientCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace EstannAncient.EstannAncientCode.Relics;

[Pool(typeof(EventRelicPool))]
public class IroncladTwo : EstannAncientRelic
{
    private int _turnsPassed;
    
    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<StrengthPower>(3)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];

    public override bool ShowCounter => TurnsPassed != 0;

    public override int DisplayAmount => (int) DynamicVars.Strength.BaseValue - TurnsPassed;
    
    private int TurnsPassed
    {
        get => _turnsPassed;
        set
        {
            AssertMutable();
            _turnsPassed = value;
            InvokeDisplayAmountChanged();
        }
    }
    
    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner.Creature) || TurnsPassed >= DynamicVars.Strength.BaseValue)
            return;
        Flash();
        await PowerCmd.Apply<IroncladTwoPower>(new ThrowingPlayerChoiceContext(), Owner.Creature, DynamicVars.Strength.BaseValue - TurnsPassed, Owner.Creature, null);
        TurnsPassed++;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        TurnsPassed = 0;
        return Task.CompletedTask;
    }
}