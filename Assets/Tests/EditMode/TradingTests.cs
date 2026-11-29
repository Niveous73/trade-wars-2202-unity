using NUnit.Framework;
using TradeWars2202.Core;

namespace TradeWars2202.Core.Tests.EditMode
{
    public class TradingTests
    {
        [Test]
        public void QuotedPrice_AtDefaultStock_IsMidBand()
        {
            var port = new Port(1, PortClass.Sss);

            Assert.That(port.Stock(Commodity.FuelOre), Is.EqualTo(500));
            Assert.That(port.UnitPrice(Commodity.FuelOre), Is.EqualTo(20));
            Assert.That(port.UnitPrice(Commodity.Organics), Is.EqualTo(30));
            Assert.That(port.UnitPrice(Commodity.Equipment), Is.EqualTo(75));
        }

        [Test]
        public void PortClasses_MatchClassicTradeWars2002()
        {
            AssertClass(PortClass.Bbs, "BBS", true, true, false);
            AssertClass(PortClass.Bsb, "BSB", true, false, true);
            AssertClass(PortClass.Sbb, "SBB", false, true, true);
            AssertClass(PortClass.Ssb, "SSB", false, false, true);
            AssertClass(PortClass.Sbs, "SBS", false, true, false);
            AssertClass(PortClass.Bss, "BSS", true, false, false);
            AssertClass(PortClass.Sss, "SSS", false, false, false);
            AssertClass(PortClass.Bbb, "BBB", true, true, true);
        }

        [Test]
        public void Move_AlongWarp_ChangesSectorAndSpendsOneTurn()
        {
            var map = LinkedPair();
            var ship = new Ship(1);

            var result = ship.MoveTo(map, 2);

            Assert.That(result.Succeeded, Is.True);
            AssertShip(ship, 2, 1000, 39, 0, 0, 0);
        }

        [Test]
        public void Move_WithoutWarp_Fails()
        {
            var map = LinkedPair();
            var ship = new Ship(1);

            var result = ship.MoveTo(map, 3);

            AssertFailed(result, TradeError.NoWarp);
            AssertShip(ship, 1, 1000, 40, 0, 0, 0);
        }

        [Test]
        public void Move_AgainstOneWayWarp_Fails()
        {
            var map = new SectorMap(new Sector(1, 2), new Sector(2));
            var ship = new Ship(2);

            var result = ship.MoveTo(map, 1);

            AssertFailed(result, TradeError.NoWarp);
            AssertShip(ship, 2, 1000, 40, 0, 0, 0);
        }

        [Test]
        public void Move_WithoutTurns_Fails()
        {
            var map = LinkedPair();
            var ship = new Ship(1, turns: 0);

            var result = ship.MoveTo(map, 2);

            AssertFailed(result, TradeError.NotEnoughTurns);
            AssertShip(ship, 1, 1000, 0, 0, 0, 0);
        }

        [Test]
        public void Buy_SpendsCreditsLowersStockAndRaisesPrice()
        {
            var port = new Port(1, PortClass.Bbs);
            var ship = new Ship(1, credits: 7500, turns: 0, holdCapacity: 100);

            var result = ship.Buy(port, Commodity.Equipment, 100);

            Assert.That(result.Succeeded, Is.True);
            AssertShip(ship, 1, 0, 0, 0, 0, 100);
            Assert.That(ship.EmptyHolds, Is.EqualTo(0));
            AssertStock(port, 500, 500, 400);
            Assert.That(port.UnitPrice(Commodity.Equipment), Is.EqualTo(80));
        }

        [Test]
        public void Buy_WithoutEnoughCredits_Fails()
        {
            var port = new Port(1, PortClass.Bbs);
            var ship = new Ship(1, credits: 7499, holdCapacity: 100);

            var result = ship.Buy(port, Commodity.Equipment, 100);

            AssertFailed(result, TradeError.NotEnoughCredits);
            AssertShip(ship, 1, 7499, 40, 0, 0, 0);
            AssertStock(port, 500, 500, 500);
            Assert.That(port.UnitPrice(Commodity.Equipment), Is.EqualTo(75));
        }

        [Test]
        public void Buy_WithoutEnoughHolds_Fails()
        {
            var port = new Port(1, PortClass.Bbs);
            var ship = new Ship(1, credits: 100000, holdCapacity: 99);

            var result = ship.Buy(port, Commodity.Equipment, 100);

            AssertFailed(result, TradeError.NotEnoughHolds);
            AssertShip(ship, 1, 100000, 40, 0, 0, 0);
            AssertStock(port, 500, 500, 500);
        }

        [Test]
        public void Buy_WhenPortDoesNotSell_Fails()
        {
            var port = new Port(1, PortClass.Bbs);
            var ship = new Ship(1, credits: 100000, holdCapacity: 100);

            var result = ship.Buy(port, Commodity.FuelOre, 1);

            AssertFailed(result, TradeError.PortDoesNotSell);
            AssertShip(ship, 1, 100000, 40, 0, 0, 0);
            AssertStock(port, 500, 500, 500);
        }

        [Test]
        public void Buy_WhenPortLacksStock_Fails()
        {
            var port = new Port(1, PortClass.Bbs, 0);
            var ship = new Ship(1, credits: 100000, holdCapacity: 100);

            var result = ship.Buy(port, Commodity.Equipment, 1);

            AssertFailed(result, TradeError.NotEnoughStock);
            AssertShip(ship, 1, 100000, 40, 0, 0, 0);
            AssertStock(port, 0, 0, 0);
        }

        [Test]
        public void Buy_FromAnotherSector_Fails()
        {
            var port = new Port(2, PortClass.Bbs);
            var ship = new Ship(1, credits: 100000, holdCapacity: 100);

            var result = ship.Buy(port, Commodity.Equipment, 1);

            AssertFailed(result, TradeError.NotInSector);
            AssertShip(ship, 1, 100000, 40, 0, 0, 0);
            AssertStock(port, 500, 500, 500);
        }

        [Test]
        public void Sell_PaysCreditsRaisesStockAndLowersPrice()
        {
            var port = new Port(1, PortClass.Bbs);
            var ship = new Ship(1, holdCapacity: 100, fuelOre: 100);

            var result = ship.Sell(port, Commodity.FuelOre, 100);

            Assert.That(result.Succeeded, Is.True);
            AssertShip(ship, 1, 3000, 40, 0, 0, 0);
            Assert.That(ship.EmptyHolds, Is.EqualTo(100));
            AssertStock(port, 600, 500, 500);
            Assert.That(port.UnitPrice(Commodity.FuelOre), Is.EqualTo(18));
        }

        [Test]
        public void Sell_WithoutCargo_Fails()
        {
            var port = new Port(1, PortClass.Bbs);
            var ship = new Ship(1);

            var result = ship.Sell(port, Commodity.FuelOre, 1);

            AssertFailed(result, TradeError.NotEnoughCargo);
            AssertShip(ship, 1, 1000, 40, 0, 0, 0);
            AssertStock(port, 500, 500, 500);
        }

        [Test]
        public void Sell_WhenPortDoesNotBuy_Fails()
        {
            var port = new Port(1, PortClass.Bbs);
            var ship = new Ship(1, holdCapacity: 20, equipment: 1);

            var result = ship.Sell(port, Commodity.Equipment, 1);

            AssertFailed(result, TradeError.PortDoesNotBuy);
            AssertShip(ship, 1, 1000, 40, 0, 0, 1);
            AssertStock(port, 500, 500, 500);
        }

        [Test]
        public void Sell_WhenPortIsFull_Fails()
        {
            var port = new Port(1, PortClass.Bbs, CommodityPrices.k_MaxStock);
            var ship = new Ship(1, holdCapacity: 20, fuelOre: 1);

            var result = ship.Sell(port, Commodity.FuelOre, 1);

            AssertFailed(result, TradeError.PortFull);
            AssertShip(ship, 1, 1000, 40, 1, 0, 0);
            AssertStock(port, 1000, 1000, 1000);
        }

        [Test]
        public void Trade_RejectsNonPositiveQuantity()
        {
            var port = new Port(1, PortClass.Bbs);
            var buyer = new Ship(1, credits: 100000, holdCapacity: 100);
            var seller = new Ship(1, holdCapacity: 20, fuelOre: 5);

            AssertFailed(buyer.Buy(port, Commodity.Equipment, 0), TradeError.InvalidQuantity);
            AssertFailed(buyer.Buy(port, Commodity.Equipment, -1), TradeError.InvalidQuantity);
            AssertFailed(seller.Sell(port, Commodity.FuelOre, 0), TradeError.InvalidQuantity);
            AssertShip(buyer, 1, 100000, 40, 0, 0, 0);
            AssertShip(seller, 1, 1000, 40, 5, 0, 0);
            AssertStock(port, 500, 500, 500);
        }

        static SectorMap LinkedPair()
        {
            return new SectorMap(new Sector(1, 2), new Sector(2, 1));
        }

        static void AssertClass(
            PortClass portClass,
            string code,
            bool buysFuel,
            bool buysOrganics,
            bool buysEquipment)
        {
            Assert.That(PortClasses.Code(portClass), Is.EqualTo(code));
            Assert.That(PortClasses.Buys(portClass, Commodity.FuelOre), Is.EqualTo(buysFuel));
            Assert.That(PortClasses.Buys(portClass, Commodity.Organics), Is.EqualTo(buysOrganics));
            Assert.That(PortClasses.Buys(portClass, Commodity.Equipment), Is.EqualTo(buysEquipment));
            Assert.That(PortClasses.Sells(portClass, Commodity.FuelOre), Is.EqualTo(!buysFuel));
            Assert.That(PortClasses.Sells(portClass, Commodity.Organics), Is.EqualTo(!buysOrganics));
            Assert.That(PortClasses.Sells(portClass, Commodity.Equipment), Is.EqualTo(!buysEquipment));
        }

        static void AssertFailed(GameResult result, TradeError error)
        {
            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Error, Is.EqualTo(error));
        }

        static void AssertShip(
            Ship ship,
            int sectorId,
            int credits,
            int turns,
            int fuelOre,
            int organics,
            int equipment)
        {
            Assert.That(ship.SectorId, Is.EqualTo(sectorId));
            Assert.That(ship.Credits, Is.EqualTo(credits));
            Assert.That(ship.Turns, Is.EqualTo(turns));
            Assert.That(ship.Cargo(Commodity.FuelOre), Is.EqualTo(fuelOre));
            Assert.That(ship.Cargo(Commodity.Organics), Is.EqualTo(organics));
            Assert.That(ship.Cargo(Commodity.Equipment), Is.EqualTo(equipment));
        }

        static void AssertStock(Port port, int fuelOre, int organics, int equipment)
        {
            Assert.That(port.Stock(Commodity.FuelOre), Is.EqualTo(fuelOre));
            Assert.That(port.Stock(Commodity.Organics), Is.EqualTo(organics));
            Assert.That(port.Stock(Commodity.Equipment), Is.EqualTo(equipment));
        }
    }
}
