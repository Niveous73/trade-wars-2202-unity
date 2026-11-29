using System;

namespace TradeWars2202.Core
{
    public sealed class Ship
    {
        public const int k_DefaultHoldCapacity = 20;
        public const int k_DefaultCredits = 1000;
        public const int k_DefaultTurns = 40;
        public const int k_TurnsPerWarp = 1;

        private readonly int m_holdCapacity;
        private readonly int[] m_cargo;
        private int m_sectorId;
        private int m_credits;
        private int m_turns;

        public Ship(
            int sectorId,
            int credits = k_DefaultCredits,
            int turns = k_DefaultTurns,
            int holdCapacity = k_DefaultHoldCapacity,
            int fuelOre = 0,
            int organics = 0,
            int equipment = 0)
        {
            if (credits < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(credits));
            }

            if (turns < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(turns));
            }

            if (holdCapacity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(holdCapacity));
            }

            RequireNonNegative(fuelOre, nameof(fuelOre));
            RequireNonNegative(organics, nameof(organics));
            RequireNonNegative(equipment, nameof(equipment));

            var cargo = (long)fuelOre + organics + equipment;
            if (cargo > holdCapacity)
            {
                throw new ArgumentOutOfRangeException(nameof(holdCapacity));
            }

            m_sectorId = sectorId;
            m_credits = credits;
            m_turns = turns;
            m_holdCapacity = holdCapacity;
            m_cargo = new int[Commodities.Count];
            m_cargo[Commodities.Index(Commodity.FuelOre)] = fuelOre;
            m_cargo[Commodities.Index(Commodity.Organics)] = organics;
            m_cargo[Commodities.Index(Commodity.Equipment)] = equipment;
        }

        public int SectorId => m_sectorId;

        public int Credits => m_credits;

        public int Turns => m_turns;

        public int HoldCapacity => m_holdCapacity;

        public int EmptyHolds => m_holdCapacity - CargoTotal();

        public int Cargo(Commodity commodity)
        {
            return m_cargo[Commodities.Index(commodity)];
        }

        public GameResult MoveTo(SectorMap map, int destinationSectorId)
        {
            if (map == null)
            {
                throw new ArgumentNullException(nameof(map));
            }

            if (!map.HasWarp(m_sectorId, destinationSectorId))
            {
                return GameResult.Fail(TradeError.NoWarp);
            }

            if (m_turns < k_TurnsPerWarp)
            {
                return GameResult.Fail(TradeError.NotEnoughTurns);
            }

            m_sectorId = destinationSectorId;
            m_turns -= k_TurnsPerWarp;
            return GameResult.Success;
        }

        public GameResult Buy(Port port, Commodity commodity, int units)
        {
            if (units <= 0)
            {
                return GameResult.Fail(TradeError.InvalidQuantity);
            }

            if (port == null)
            {
                throw new ArgumentNullException(nameof(port));
            }

            if (port.SectorId != m_sectorId)
            {
                return GameResult.Fail(TradeError.NotInSector);
            }

            if (!port.Sells(commodity))
            {
                return GameResult.Fail(TradeError.PortDoesNotSell);
            }

            if (port.Stock(commodity) < units)
            {
                return GameResult.Fail(TradeError.NotEnoughStock);
            }

            if (EmptyHolds < units)
            {
                return GameResult.Fail(TradeError.NotEnoughHolds);
            }

            var unitPrice = port.UnitPrice(commodity);
            var cost = (long)unitPrice * units;
            if (cost > m_credits)
            {
                return GameResult.Fail(TradeError.NotEnoughCredits);
            }

            m_credits -= (int)cost;
            m_cargo[Commodities.Index(commodity)] += units;
            port.RemoveStock(commodity, units);
            return GameResult.Success;
        }

        public GameResult Sell(Port port, Commodity commodity, int units)
        {
            if (units <= 0)
            {
                return GameResult.Fail(TradeError.InvalidQuantity);
            }

            if (port == null)
            {
                throw new ArgumentNullException(nameof(port));
            }

            if (port.SectorId != m_sectorId)
            {
                return GameResult.Fail(TradeError.NotInSector);
            }

            if (!port.Buys(commodity))
            {
                return GameResult.Fail(TradeError.PortDoesNotBuy);
            }

            if (Cargo(commodity) < units)
            {
                return GameResult.Fail(TradeError.NotEnoughCargo);
            }

            if (port.Stock(commodity) > port.MaxStock - units)
            {
                return GameResult.Fail(TradeError.PortFull);
            }

            var unitPrice = port.UnitPrice(commodity);
            var payment = (long)unitPrice * units;
            m_credits += (int)payment;
            m_cargo[Commodities.Index(commodity)] -= units;
            port.AddStock(commodity, units);
            return GameResult.Success;
        }

        private int CargoTotal()
        {
            var total = 0;
            for (var i = 0; i < m_cargo.Length; i++)
            {
                total += m_cargo[i];
            }

            return total;
        }

        private static void RequireNonNegative(int value, string name)
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(name);
            }
        }
    }
}
