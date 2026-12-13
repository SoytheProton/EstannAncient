using BaseLib.Utils;
using EstannAncient.EstannAncientCode.Enchantments;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace EstannAncient.EstannAncientCode.Relics;

[Pool(typeof(EventRelicPool))]
public class NameEight : EstannAncientRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Ancient;

    public override bool HasUponPickupEffect => true;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new StringVar("EnchantmentName", ModelDb.Enchantment<EightEnchantment>().Title.GetFormattedText())];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<EightEnchantment>();

    public override async Task AfterObtained()
    {
        var enchantment = ModelDb.Enchantment<EightEnchantment>();
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 1);
        foreach (var card in await CardSelectCmd.FromDeckForEnchantment(Owner, enchantment, 2, prefs))
        {
            CardCmd.Enchant<EightEnchantment>(card, 1M);
            CardCmd.Preview(card);
        }
    }
    
    protected override bool RelicAllowedToSpawn(Player owner)
    {
        return PileType.Deck.GetPile(owner).Cards.Any(ModelDb.Enchantment<EightEnchantment>().CanEnchant);
    }
}