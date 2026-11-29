using System;

namespace TradeWars2202.Core
{
    public sealed class Port
    {
        private readonly int m_sectorId;
        private readonly PortClass m_class;
        private readonly int m_maxStock;
        private readonly int[] m_stock;

        public Port(
            int sectorId,
            PortClass portClass,
            int startingStock = CommodityPrices.k_DefaultStock,
            int maxStock = CommodityPrices.k_MaxStock)
        {
            if (maxStock <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxStock));
            }

            if (startingStock < 0 || startingStock > maxStock)
            {
                throw new ArgumentOutOfRangeException(nameof(startingStock));
            }

            PortClasses.Require(portClass);
            m_sectorId = sectorId;
            m_class = portClass;
            m_maxStock = maxStock;
            m_stock = new int[Commodities.Count];
            for (var i = 0; i < m_stock.Length; i++)
            {
                m_stock[i] = startingStock;
            }
        }

        public int SectorId => m_sectorId;

        public PortClass Class => m_class;

        public int MaxStock => m_maxStock;

        public int Stock(Commodity commodity)
        {
            return m_stock[Commodities.Index(commodity)];
        }

        public bool Buys(Commodity commodity)
        {
            return PortClasses.Buys(m_class, commodity);
        }

        public bool Sells(Commodity commodity)
        {
            return PortClasses.Sells(m_class, commodity);
        }

        public int UnitPrice(Commodity commodity)
        {
            return CommodityPrices.UnitPrice(commodity, Stock(commodity), m_maxStock);
        }

        internal void RemoveStock(Commodity commodity, int units)
        {
            var index = Commodities.Index(commodity);
            if (units < 0 || units > m_stock[index])
            {
                throw new ArgumentOutOfRangeException(nameof(units));
            }

            m_stock[index] -= units;
        }

        internal void AddStock(Commodity commodity, int units)
        {
            var index = Commodities.Index(commodity);
            if (units < 0 || m_stock[index] > m_maxStock - units)
            {
                throw new ArgumentOutOfRangeException(nameof(units));
            }

            m_stock[index] += units;
        }
    }
}
