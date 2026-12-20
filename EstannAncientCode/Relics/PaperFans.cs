using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace EstannAncient.EstannAncientCode.Relics;

[Pool(typeof(EventRelicPool))]
public class PaperFans : EstannAncientRelic
{
    private bool _hasFreePurchase;
    private int _triggeredOnFloor;
    
    public override RelicRarity Rarity =>
        RelicRarity.Ancient;

    private bool HasFreePurchase
    {
        get => _hasFreePurchase;
        set
        {
            AssertMutable();
            _hasFreePurchase = value;
            Status = _hasFreePurchase ? RelicStatus.Normal : RelicStatus.Active;
        }
    }

    [SavedProperty]
    private int TriggeredOnFloor
    {
        get => _triggeredOnFloor;
        set
        {
            AssertMutable();
            _triggeredOnFloor = value;
        }
    }

    public override bool HasUponPickupEffect => true;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new ("Purchase", 1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [];

    protected override bool RelicAllowedToSpawn(Player owner)
    {
        return owner.RunState.GameMode != GameMode.Blitz;
    }

    // map code courtesy of The Brute because I was not gonna bother figuring out how to do this myself.
    // update: i had to bother figuring out how to do it myself. still a decent bit copied though.
    public override Task AfterObtained()
    {
        var runState = Owner.RunState;
        if (runState.Map == null)
            return Task.CompletedTask;

        var count = runState.Players.Count(p => p.GetRelic<PaperFans>() != null);
        runState.Map = new NameSixMap(count, runState.Map);
        TriggeredOnFloor = runState.CurrentActIndex;
        NMapScreen.Instance?.SetMap(runState.Map, runState.Rng.Seed, false);
        Flash();
        return Task.CompletedTask;
    }
    
    public override ActMap ModifyGeneratedMapLate(IRunState runState, ActMap map, int actIndex)
    {
        if (TriggeredOnFloor == runState.CurrentActIndex)
            return map;
        
        var relicCount = runState.Players.Count(player => player.GetRelic<PaperFans>() != null);
        if (relicCount <= 0)
            return map;
        
        Flash();
        TriggeredOnFloor = runState.CurrentActIndex;
        return new NameSixMap(relicCount, map);
    }
    
    public override decimal ModifyMerchantPrice(
        Player player,
        MerchantEntry entry,
        decimal originalPrice)
    {
        return player != Owner || !HasFreePurchase ? originalPrice : 0;
    }
    
    public override Task AfterItemPurchased(
        Player player,
        MerchantEntry itemPurchased,
        int goldSpent)
    {
        if (player != Owner || !HasFreePurchase)
            return Task.CompletedTask;
        Flash();
        HasFreePurchase = false;
        return Task.CompletedTask;
    }
    
    public override Task BeforeRoomEntered(AbstractRoom room)
    {
        if (room is not MerchantRoom)
        {
            HasFreePurchase = false;
            return Task.CompletedTask;
        }
        Flash();
        HasFreePurchase = true;
        return Task.CompletedTask;
    }
}

internal class NameSixMap : ActMap
{
    private readonly MapPoint? _secondBoss;

    public NameSixMap(int count, ActMap original)
    {
        var oldRows = original.GetRowCount();
        var columnCount = original.GetColumnCount();
        Grid = new MapPoint?[columnCount, oldRows + count];

        for (var row = 1; row < oldRows; row++)
        {
            for (var column = 0; column < columnCount; column++)
            {
                var point = original.GetPoint(column, row);

                if (point == null)
                {
                    continue;
                }

                Grid[column, row] = point;
            }
        }

        StartingMapPoint = original.StartingMapPoint;

        BossMapPoint = original.BossMapPoint;
        BossMapPoint.coord.row += count;

        _secondBoss = original.SecondBossMapPoint;
        if (_secondBoss != null)
        {
            _secondBoss.coord.row += count;
        }

        var restSites = BossMapPoint.parents.ToList();

        foreach (var restSite in restSites)
        {
            Grid[restSite.coord.col, restSite.coord.row] = null;
            restSite.coord.row += count;
            Grid[restSite.coord.col, restSite.coord.row] = restSite;
            
            var parents = restSite.parents.ToList();
            foreach (var parent in parents)
            {
                parent.RemoveChildPoint(restSite);

                var previous = parent;

                for (var i = 0; i < count; i++)
                {
                    var shop = new MapPoint(parent.coord.col, parent.coord.row + i + 1)
                    {
                        PointType = MapPointType.Shop,
                        CanBeModified = false
                    };

                    Grid[shop.coord.col, shop.coord.row] = shop;

                    previous.AddChildPoint(shop);

                    previous = shop;
                }

                previous.AddChildPoint(restSite);
            }
        }
    }

    public override MapPoint? SecondBossMapPoint => _secondBoss;
    public override MapPoint BossMapPoint { get; }
    public override MapPoint StartingMapPoint { get; }
    protected override MapPoint?[,] Grid { get; }
}