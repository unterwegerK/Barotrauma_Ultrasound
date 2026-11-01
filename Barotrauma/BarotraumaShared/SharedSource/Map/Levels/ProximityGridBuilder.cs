using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace Barotrauma
{
    /// <summary>
    /// The builder for proximity grids supports the calculation of the correct grid size and location
    /// based on a given set of grid entries.
    /// </summary>
    /// <typeparam name = "GridCellEntry" > The generic type of the grid entries.</typeparam>
    public class ProximityGridBuilder<GridCellEntry>
    {
        private readonly List<GridSite<GridCellEntry>> entries = new List<GridSite<GridCellEntry>>();

        public void Add(GridCellEntry entry, float x, float y)
        {
            entries.Add(new GridSite<GridCellEntry>(entry, x, y));
        }

        public ProximityGrid<GridCellEntry> Build(Vector2 targetCellSize)
        {
            float minX = entries.Min(site => site.X);
            float maxX = entries.Max(site => site.X);
            float minY = entries.Min(site => site.Y);
            float maxY = entries.Max(site => site.Y);

            return new ProximityGrid<GridCellEntry>(targetCellSize, minX, minY, maxX - minX, maxY - minY, entries);
        }
    }
}