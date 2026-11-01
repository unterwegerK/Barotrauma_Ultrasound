using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;


namespace Barotrauma
{
    /// <summary>
    /// This class implements a subdivision of a spatial area into a rectangular grid to which entries of a certain
    /// type can be added. This grid improves performance when looking for entries in an area around one point.
    /// </summary>
    /// <typeparam name="GridCellEntry">The generic type of the grid entries.</typeparam>
    public class ProximityGrid<GridCellEntry>
    {
        private readonly int subdivisionFactorX;
        private readonly int subdivisionFactorY;

        private readonly int numberOfGridCellsX;
        private readonly int numberOfGridCellsY;
        private readonly List<GridCellEntry>[] gridCells;
        private readonly float offsetX;
        private readonly float offsetY;
        private readonly float siteAreaWidth;
        private readonly float siteAreaHeight;

        internal struct GridCellIndex
        {
            public GridCellIndex(int x, int y)
            {
                X = x;
                Y = y;
            }

            public int X { get; }
            public int Y { get; }
        }


        internal ProximityGrid(Vector2 targetCellSize, float offsetX, float offsetY, float siteAreaWidth, float siteAreaHeight, IEnumerable<GridSite<GridCellEntry>> gridSites)
        {
            //Calculate subdivision factors
            subdivisionFactorX = (int)Math.Max(1.0, Math.Round(siteAreaWidth / targetCellSize.X));
            subdivisionFactorY = (int)Math.Max(1.0, Math.Round(siteAreaHeight / targetCellSize.Y));

            this.offsetX = offsetX;
            this.offsetY = offsetY;

            this.siteAreaWidth = siteAreaWidth;
            this.siteAreaHeight = siteAreaHeight;

            numberOfGridCellsX = subdivisionFactorX + 1;
            numberOfGridCellsY = subdivisionFactorY + 1;

            gridCells = new List<GridCellEntry>[(subdivisionFactorX + 1) * (subdivisionFactorY + 1)];

            foreach(GridSite<GridCellEntry> gridSite in gridSites)
            {
                int linearIndex = GetLinearGridCellIndex(GetGridCellIndex(gridSite.X, gridSite.Y));
                if (gridCells[linearIndex] == null)
                {
                    gridCells[linearIndex] = new List<GridCellEntry>();
                }
                gridCells[linearIndex].Add(gridSite.Entry);
            }
        }

        internal IEnumerable<GridCellEntry> GetNearEntries(float x, float y, float maxEnsuredDistance)
        {
            foreach (GridCellIndex gridCellIndex in GetNeighbouringGridCells(x, y, maxEnsuredDistance))
            {
                List<GridCellEntry> entries = gridCells[GetLinearGridCellIndex(gridCellIndex)];

                if (entries != null)
                {
                    foreach (GridCellEntry entry in entries)
                    {
                        yield return entry;
                    }
                }
            }
        }

        internal void Add(GridCellEntry gridCellEntry, int x, int y)
        {

            int gridCellIndex = GetLinearGridCellIndex(GetGridCellIndex(x, y));

            if (gridCells[gridCellIndex] == null)
            {
                gridCells[gridCellIndex] = new List<GridCellEntry>();
            }

            gridCells[gridCellIndex].Add(gridCellEntry);
        }

        private int GetGridCellIndexX(double x) {
            return (int)((x - offsetX) / siteAreaWidth * subdivisionFactorX);
        }

        private int GetGridCellIndexY(double y)
        {
            return (int)((y - offsetY) / siteAreaHeight * subdivisionFactorY);
        }
        private GridCellIndex GetGridCellIndex(double x, double y)
        {
            return new GridCellIndex(GetGridCellIndexX(x), GetGridCellIndexY(y));
        }

        private int GetLinearGridCellIndex(GridCellIndex gridCellIndex)
        {
            return (int)(gridCellIndex.X + gridCellIndex.Y * numberOfGridCellsX);
        }

        private IEnumerable<GridCellIndex> GetNeighbouringGridCells(float x, float y, float maxEnsuredDistance)
        {
            int minIndexX = Math.Max(0, GetGridCellIndexX(x - maxEnsuredDistance));
            int maxIndexX = Math.Min(numberOfGridCellsX - 1, GetGridCellIndexX(x + maxEnsuredDistance));
            int minIndexY = Math.Max(0, GetGridCellIndexY(y - maxEnsuredDistance));
            int maxIndexY = Math.Min(numberOfGridCellsY - 1, GetGridCellIndexY(y + maxEnsuredDistance));

            for(int indexX = minIndexX; indexX <= maxIndexX; indexX++)
            {
                for(int indexY = minIndexY; indexY <= maxIndexY; indexY++)
                {
                    yield return new GridCellIndex(indexX, indexY);
                }
            }
        }
    }

    /// <summary>
    /// This class encapsulates a generic entry for the proximity grid together
    /// with its location within the spatial area.
    /// </summary>
    /// <typeparam name="GridCellEntry"></typeparam>
    internal struct GridSite<GridCellEntry>
    {
        internal GridSite(GridCellEntry entry, float x, float y)
        {
            Entry = entry;
            X = x;
            Y = y;
        }

        public GridCellEntry Entry { get; }
        public float X { get; }
        public float Y { get; }
    }
}