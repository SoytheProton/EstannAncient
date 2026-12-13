using BaseLib.Utils;
using EstannAncient.EstannAncientCode.Enchantments;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace EstannAncient.EstannAncientCode.Relics;

[Pool(typeof(EventRelicPool))]
public class SilentOne : EstannAncientRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Ancient;

    public override bool HasUponPickupEffect => true;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new StringVar("EnchantmentName", ModelDb.Enchantment<FangedEnchantment>().Title.GetFormattedText()), new CardsVar(3), new PowerVar<PoisonPower>(2M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [..HoverTipFactory.FromEnchantment<FangedEnchantment>(2)];

    public override async Task AfterObtained()
    {
        var enchantment = ModelDb.Enchantment<FangedEnchantment>();
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 0, DynamicVars.Cards.IntValue);
        foreach (var card in await CardSelectCmd.FromDeckForEnchantment(Owner, enchantment, DynamicVars.Poison.IntValue, prefs))
        {
            CardCmd.Enchant<FangedEnchantment>(card, DynamicVars.Poison.BaseValue);
            CardCmd.Preview(card);
        }
    }
    
    protected override bool RelicAllowedToSpawn(Player owner)
    {
        return PileType.Deck.GetPile(owner).Cards.Any(ModelDb.Enchantment<FangedEnchantment>().CanEnchant);
    }
}