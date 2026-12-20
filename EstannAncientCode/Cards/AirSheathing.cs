using BaseLib.Utils;
using EstannAncient.EstannAncientCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace EstannAncient.EstannAncientCode.Cards;

[Pool(typeof(EventCardPool))]
public class AirSheathing() : EstannAncientCard(2,
    CardType.Skill, CardRarity.Ancient,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(13M, ValueProp.Move)
    ];

    public override bool GainsBlock => true;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Expel>(IsUpgraded), HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        if(!play.IsLastInSeries)
            return;
        var expel = CombatState.CreateCard<Expel>(Owner);
        if(IsUpgraded)
            CardCmd.Upgrade(expel);

        var hand = PileType.Hand.GetPile(Owner).Cards.ToList();

        var damage = 0M;
        foreach (var attack in hand.Where(c => c.Type == CardType.Attack))
        {
            var damage1 = 0M;
            if (attack.DynamicVars.ContainsKey("CalculatedDamage"))
                damage1 = attack.DynamicVars.CalculatedDamage.Calculate(null);
            else if (attack.DynamicVars.ContainsKey("Damage"))
                damage1 = attack.DynamicVars.Damage.BaseValue;
            else if (attack.DynamicVars.ContainsKey("OstyDamage"))
                damage1 = attack.DynamicVars.OstyDamage.BaseValue;
        
            var num = Hook.ModifyDamage(Owner.RunState, CombatState, null, Owner.Creature, damage1, ValueProp.Move, attack, null, ModifyDamageHookType.All, CardPreviewMode.None, out _);

            damage += num;
            await CardCmd.Exhaust(choiceContext, attack);
        }

        var damageVar = expel.DynamicVars.Damage;
        damageVar.BaseValue += damage;
        TransformIntoAfterPlay = expel;
    }
    
    protected override CardLocation GetResultLocationForCardPlay()
    {
        var locationForCardPlay = base.GetResultLocationForCardPlay();
        if (locationForCardPlay.pileType == PileType.Discard)
        {
            locationForCardPlay.pileType = PileType.Draw;
            locationForCardPlay.position = CardPilePosition.Random;
        }
        return locationForCardPlay;
    }
}