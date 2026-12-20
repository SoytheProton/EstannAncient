using BaseLib.Abstracts;
using EstannAncient.EstannAncientCode.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace EstannAncient.EstannAncientCode.Powers;

public class IroncladTwoPower : TemporaryStrengthPower, ICustomPower
{
    public override AbstractModel OriginModel => ModelDb.Relic<IroncladTwo>();
    protected override bool IsPositive => true;
}