using System;

namespace TradeWars2202.Core
{
    internal static class Commodities
    {
        internal const int Count = 3;

        internal static int Index(Commodity commodity)
        {
            var index = (int)commodity;
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(nameof(commodity));
            }

            return index;
        }
    }
}
