using BaseLib.Abstracts;
using EstannAncient.EstannAncientCode.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace EstannAncient.EstannAncientCode.Powers;

public class GungnirImmomagePower : TemporaryStrengthPower, ICustomPower
{
    public override AbstractModel OriginModel => ModelDb.Card<GungnirImmomage>();
    protected override bool IsPositive => false;
}