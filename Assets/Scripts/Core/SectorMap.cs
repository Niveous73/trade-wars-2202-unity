using System;
using System.Collections.Generic;

namespace TradeWars2202.Core
{
    public sealed class SectorMap
    {
        private readonly Dictionary<int, Sector> m_sectors;

        public SectorMap(params Sector[] sectors)
        {
            if (sectors == null)
            {
                throw new ArgumentNullException(nameof(sectors));
            }

            m_sectors = new Dictionary<int, Sector>(sectors.Length);
            for (var i = 0; i < sectors.Length; i++)
            {
                var sector = sectors[i];
                if (sector == null)
                {
                    throw new ArgumentNullException(nameof(sectors));
                }

                if (m_sectors.ContainsKey(sector.Id))
                {
                    throw new ArgumentException(
                        "Sector " + sector.Id + " is already in the map.",
                        nameof(sectors));
                }

                m_sectors.Add(sector.Id, sector);
            }
        }

        public bool HasWarp(int fromSectorId, int toSectorId)
        {
            Sector sector;
            if (!m_sectors.TryGetValue(fromSectorId, out sector))
            {
                return false;
            }

            var warps = sector.Warps;
            for (var i = 0; i < warps.Count; i++)
            {
                if (warps[i] == toSectorId)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
