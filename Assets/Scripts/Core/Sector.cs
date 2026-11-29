using System;
using System.Collections.Generic;

namespace TradeWars2202.Core
{
    public sealed class Sector
    {
        private readonly int m_id;
        private readonly int[] m_warps;

        public Sector(int id, params int[] warps)
        {
            m_id = id;
            if (warps == null || warps.Length == 0)
            {
                m_warps = Array.Empty<int>();
                return;
            }

            m_warps = new int[warps.Length];
            Array.Copy(warps, m_warps, warps.Length);
        }

        public int Id => m_id;

        public IReadOnlyList<int> Warps => m_warps;
    }
}
