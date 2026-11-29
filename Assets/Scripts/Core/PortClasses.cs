using System;

namespace TradeWars2202.Core
{
    public static class PortClasses
    {
        // Index is the class number. Bits, low to high, are fuel, organics, equipment.
        // A set bit means the port buys. A clear bit means the port sells.
        // 1 BBS, 2 BSB, 3 SBB, 4 SSB, 5 SBS, 6 BSS, 7 SSS, 8 BBB.
        private static readonly int[] s_buysMask =
        {
            0,
            0b0011,
            0b0101,
            0b0110,
            0b0100,
            0b0010,
            0b0001,
            0b0000,
            0b0111,
        };

        public static bool Buys(PortClass portClass, Commodity commodity)
        {
            var bit = Commodities.Index(commodity);
            return (Mask(portClass) & (1 << bit)) != 0;
        }

        public static bool Sells(PortClass portClass, Commodity commodity)
        {
            return !Buys(portClass, commodity);
        }

        public static string Code(PortClass portClass)
        {
            return Letter(Buys(portClass, Commodity.FuelOre))
                + Letter(Buys(portClass, Commodity.Organics))
                + Letter(Buys(portClass, Commodity.Equipment));
        }

        internal static void Require(PortClass portClass)
        {
            Mask(portClass);
        }

        private static int Mask(PortClass portClass)
        {
            var index = (int)portClass;
            if (index <= 0 || index >= s_buysMask.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(portClass));
            }

            return s_buysMask[index];
        }

        private static string Letter(bool buys)
        {
            return buys ? "B" : "S";
        }
    }
}
