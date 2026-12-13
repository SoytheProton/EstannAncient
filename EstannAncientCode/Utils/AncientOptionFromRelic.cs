using BaseLib.Utils;
using MegaCrit.Sts2.Core.Models;

namespace EstannAncient.EstannAncientCode.Utils;

// this purely exists because baselib does not give a way to create an AncientOption from a non-type
public class AncientOptionFromRelic(RelicModel relic, int weight = 1) : AncientOption(weight)
{
    public Func<RelicModel, RelicModel>? ModelPrep { get; init; }
    
    public Func<RelicModel, IEnumerable<RelicModel>>? Variants { get; init; }
    
    public override IEnumerable<RelicModel> AllVariants => Variants != null ? Variants(relic) : [relic.ToMutable()];

    public override RelicModel ModelForOption
    {
        get
        {
            if (relic.ToMutable() is not { } mutable)
                throw new InvalidOperationException($"RelicModel ToMutable for {relic.GetType()} did not produce instance of {typeof(RelicModel)}");
            return ModelPrep?.Invoke(mutable) ?? mutable;
        }
    }
}