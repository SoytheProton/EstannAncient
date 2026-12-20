using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using EstannAncient.EstannAncientCode.CrossModCompatability;
using EstannAncient.EstannAncientCode.Relics;
using EstannAncient.EstannAncientCode.Utils;
using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;

namespace EstannAncient.EstannAncientCode.Ancients;

public class EstannAncient : CustomAncientModel
{
    private static Dictionary<ModelId, (ModelId,ModelId?)> BaseCharacterRelics => new()
        {
            {
                ModelDb.Character<Ironclad>().Id,
                (ModelDb.Relic<IroncladOne>().Id, ModelDb.Relic<IroncladTwo>().Id)
            },
            {
                ModelDb.Character<Silent>().Id,
                (ModelDb.Relic<SilentOne>().Id, ModelDb.Relic<SilentTwo>().Id)
            },
            {
                ModelDb.Character<Regent>().Id,
                (ModelDb.Relic<RegentOne>().Id, ModelDb.Relic<RegentTwo>().Id)
            },
            {
                ModelDb.Character<Necrobinder>().Id,
                (ModelDb.Relic<NecrobinderOne>().Id, ModelDb.Relic<NecrobinderTwo>().Id)
            },
            {
                ModelDb.Character<Defect>().Id,
                (ModelDb.Relic<DefectOne>().Id, ModelDb.Relic<DefectTwo>().Id)
            }
        };

    // First value is Relic, 2nd is character.
    private static Dictionary<ModelId, ModelId>? _characterRelics;

    private static Dictionary<ModelId, ModelId> CharacterRelics
    {
        get
        {
            if (_characterRelics == null)
            {
                _characterRelics = new Dictionary<ModelId, ModelId>();
                foreach (var kv in BaseCharacterRelics)
                {
                    _characterRelics.Add(kv.Value.Item1, kv.Key);
                    _characterRelics.Add(kv.Value.Item2, kv.Key);
                }
                foreach (var kv in CustomEstannRelicsExtension.CustomEstannRelics)
                {
                    _characterRelics.Add(kv.Key, kv.Value);
                }
            }
            return _characterRelics;
        }
    }
    
    protected override OptionPools MakeOptionPools =>

        new(
            MakePool(
                AncientOption<PolishedPot>(), 
                AncientOption<SailorsKnot>(),
                AncientOption<PaperFans>()),
            MakeCharacterPool(),
            MakePool(
                AncientOption<AcupunctureNeedles>(),
                AncientOption<ObsidianDagger>(),
                AncientOption<SteelMold>()
            ));

    public override Color ButtonColor => new(0.05f, 0.05f, 0.15f, 0.8f);

    public override Color DialogueColor => new("161430");

    public override bool IsValidForAct(ActModel act)
    {
        return act.ActNumber() == 2;
    }

    private WeightedList<AncientOption> MakeCharacterPool()
    {
        var list = new WeightedList<AncientOption> { AncientOption<ShearingWhip>(), AncientOption<AuraCycle>() };

        if (Owner == null || IsCanonical)
        {
            foreach (var kv in CharacterRelics)
            {
                list.Add(new AncientOptionFromRelic(ModelDb.GetById<RelicModel>(kv.Key)));
            }
            list.Add(AncientOption<OffclassOne>());
            list.Add(AncientOption<OffclassTwo>());
        }
        else
        {
            var relics = CharacterRelics.Where(kv => kv.Value == Owner.Character.Id).Select(kv => ModelDb.GetById<RelicModel>(kv.Key)).ToList();
            if (relics.Count != 0)
            {
                foreach(var relic in relics)
                    list.Add(new AncientOptionFromRelic(relic));
            }
            else
            {
                list.Add(AncientOption<OffclassOne>());
                list.Add(AncientOption<OffclassTwo>());
            }
        }
        
        return list;
    }
}