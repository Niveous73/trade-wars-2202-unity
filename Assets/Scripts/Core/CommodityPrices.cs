using System;

namespace TradeWars2202.Core
{
    public static class CommodityPrices
    {
        public const int k_MaxStock = 1000;
        public const int k_DefaultStock = 500;

        public const int k_FuelOreMinPrice = 10;
        public const int k_FuelOreMaxPrice = 30;
        public const int k_OrganicsMinPrice = 20;
        public const int k_OrganicsMaxPrice = 40;
        public const int k_EquipmentMinPrice = 50;
        public const int k_EquipmentMaxPrice = 100;

        public static int UnitPrice(Commodity commodity, int stock, int maxStock)
        {
            if (maxStock <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxStock));
            }

            // Higher stock, lower unit price, whether the port is buying or selling.
            var minimum = Min(commodity);
            var span = Max(commodity) - minimum;
            var room = maxStock - stock;
            return minimum + (int)((long)span * room / maxStock);
        }

        private static int Min(Commodity commodity)
        {
            switch (commodity)
            {
                case Commodity.FuelOre:
                    return k_FuelOreMinPrice;
                case Commodity.Organics:
                    return k_OrganicsMinPrice;
                case Commodity.Equipment:
                    return k_EquipmentMinPrice;
                default:
                    throw new ArgumentOutOfRangeException(nameof(commodity));
            }
        }

        private static int Max(Commodity commodity)
        {
            switch (commodity)
            {
                case Commodity.FuelOre:
                    return k_FuelOreMaxPrice;
                case Commodity.Organics:
                    return k_OrganicsMaxPrice;
                case Commodity.Equipment:
                    return k_EquipmentMaxPrice;
                default:
                    throw new ArgumentOutOfRangeException(nameof(commodity));
            }
        }
    }
}
