using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace EstannAncient.EstannAncientCode.Relics;

[Pool(typeof(EventRelicPool))]
public class RegentOne : EstannAncientRelic
{
    private int _starEconomy;
    private bool _inCombat;
    
    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BoolVar("InCombat", _inCombat)];
    
    public override bool ShowCounter => InCombat;

    public override int DisplayAmount => StarEconomy;
    
    protected override bool IsAllowedInternal(IRunState runState) => runState.Players.Count == 1;
    
    protected override bool RelicAllowedToSpawn(Player owner) => IsAllowedInternal(owner.RunState);
    
    private bool InCombat
    {
        get => _inCombat;
        set
        {
            AssertMutable();
            _inCombat = value;
            ((BoolVar)DynamicVars["InCombat"]).BoolVal = value;
            InvokeDisplayAmountChanged();
        }
    }

    private int StarEconomy
    {
        get => _starEconomy;
        set
        {
            AssertMutable();
            _starEconomy = value;
            Status = _starEconomy > 0 ? RelicStatus.Active : RelicStatus.Normal;
            InvokeDisplayAmountChanged();
        }
    }

    public override Task AfterStarsGained(int amount, Player gainer)
    {
        if (gainer != Owner)
            return Task.CompletedTask;
        StarEconomy -= amount;
        return Task.CompletedTask;
    }

    public override Task AfterStarsSpent(int amount, Player spender)
    {
        if (spender != Owner)
            return Task.CompletedTask;
        StarEconomy += amount;
        return Task.CompletedTask;
    }

    public override async Task BeforeSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants
        )
    {
        if (!participants.Contains(Owner.Creature))
            return;

        var starEcom = StarEconomy;
        StarEconomy = 0;
        
        if(starEcom <= 0)
            return;
        
        Flash();
        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
        var card = (await CardSelectCmd.FromCombatPile(choiceContext, PileType.Discard.GetPile(Owner), Owner, prefs)).FirstOrDefault();
        if (card == null)
            return;
        await CardPileCmd.Add(card, PileType.Draw, CardPilePosition.Top);
    }

    public override Task BeforeCombatStart()
    {
        StarEconomy = 0;
        InCombat = true;
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        StarEconomy = 0;
        InCombat = false;
        return Task.CompletedTask;
    }
}