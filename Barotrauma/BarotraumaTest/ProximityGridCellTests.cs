extern alias Server; 

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Barotrauma;
using FluentAssertions;
using Microsoft.Xna.Framework;
using Xunit;

namespace WindowsTest
{
    public class ProximityGridCellTests
    {
        //Cell-tests:
        //[Done] Only one cell returned
        //[Done] Only directly neighboring cells
        //[Done] Also indirectly neighboring cells
        //[Done] Anisotropic cell sizes
        //[Done] Cells outside of grid
        //[Done] Large offset to test numeric inaccuracies

        /// <summary>
        /// Tests a grid with size 1000.0x1000.0 and requests in the center (center position: 1.5;1.5) of one cell with a 
        /// distance of almost half a cell width.
        /// Expected result: Only entries from this cell should be returned.
        /// </summary>
        [Fact]
        public void TestEntriesFromOneCell()
        {
            Server::Barotrauma.ProximityGridBuilder<int> proximityGridBuilder = CreateProximityGridBuilder(1000, 1000);

            //Entries to be found
            proximityGridBuilder.Add(0, 1.25f, 1.5f);
            proximityGridBuilder.Add(1, 1.5f, 1.25f);
            proximityGridBuilder.Add(2, 1.75f, 1.5f);
            proximityGridBuilder.Add(3, 1.5f, 1.75f);

            //Entries not to be found
            proximityGridBuilder.Add(4, 0.5f, 0.5f);
            proximityGridBuilder.Add(5, 1.5f, 0.5f);
            proximityGridBuilder.Add(6, 2.5f, 0.5f);
            proximityGridBuilder.Add(7, 0.5f, 1.5f);
            proximityGridBuilder.Add(8, 2.5f, 1.5f);
            proximityGridBuilder.Add(9, 0.5f, 2.5f);
            proximityGridBuilder.Add(10, 1.5f, 2.5f);
            proximityGridBuilder.Add(11, 2.5f, 2.5f);

            Server::Barotrauma.ProximityGrid<int> grid = proximityGridBuilder.Build(Vector2.One);

            List<int> nearEntries = grid.GetNearEntries(1.5f, 1.5f, 0.4f).Order().ToList();

            nearEntries.Should().Equal(new[] { 0, 1, 2, 3 });
        }

        /// <summary>
        /// Tests a grid with size 1000.0x1000.0 and requests in the center of one cell (20.0;30.0) with a distance of one cell width.
        /// Expected result: Entries from the surrounding nine cells should be returned.
        /// </summary>
        [Fact]
        public void TestEntriesFromDirectNeighbours()
        {
            Server::Barotrauma.ProximityGridBuilder<int> proximityGridBuilder = CreateProximityGridBuilder(1000, 1000);

            //Add entries to be found
            AddEntriesOneUnitAway(proximityGridBuilder);

            //Add entries not to be found
            AddEntriesTwoUnitsAway(proximityGridBuilder);

            Server::Barotrauma.ProximityGrid<int> grid = proximityGridBuilder.Build(Vector2.One);

            List<int> nearEntries = grid.GetNearEntries(20.5f, 30.5f, 1.0f).Order().ToList();

            nearEntries.Should().BeEquivalentTo(new[] { 0, 1, 2, 3, 4, 5, 6, 7 });
        }

        /// <summary>
        /// Tests a grid with size 1000.0x1000.0 and requests in the center of one cell (20.0;30.0) with a distance of two cells width.
        /// Expected result: Entries from the surrounding nine cells should be returned.
        /// </summary>
        [Fact]
        public void TestEntriesFromNextButOneNeighbours()
        {
            Server::Barotrauma.ProximityGridBuilder<int> proximityGridBuilder = CreateProximityGridBuilder(1000, 1000);

            //Add entries to be found
            AddEntriesOneUnitAway(proximityGridBuilder);
            AddEntriesTwoUnitsAway(proximityGridBuilder);

            //Add entries not to be found
            AddEntriesThreeUnitsAway(proximityGridBuilder);

            Server::Barotrauma.ProximityGrid<int> grid = proximityGridBuilder.Build(Vector2.One);

            List<int> nearEntries = grid.GetNearEntries(20.5f, 30.5f, 2.0f).Order().ToList();

            nearEntries.Should().BeEquivalentTo(new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 });
        }

        /// <summary>
        /// Tests a grid with size 1000.0x10000.0 and requests in the center of a cell (20.0;30.0) with a distance of two cells width.
        /// Expected result: Entries from the surrounding nine cells should be returned as well as the entries from the cell 
        /// three units above and three units below the center cell, due to the strechted cells.
        /// </summary>
        [Fact]
        public void TestEntriesFromNextButOneNeighbourForAnisotropicCellsVerticallyStretched()
        {
            Server::Barotrauma.ProximityGridBuilder<int> proximityGridBuilder = CreateProximityGridBuilder(1000, 10000);

            //Add entries to be found
            AddEntriesOneUnitAway(proximityGridBuilder);
            AddEntriesTwoUnitsAway(proximityGridBuilder);

            //Add entries not to be found
            AddEntriesThreeUnitsAway(proximityGridBuilder);

            Server::Barotrauma.ProximityGrid<int> grid = proximityGridBuilder.Build(new Vector2(1, 10));

            List<int> nearEntries = grid.GetNearEntries(20.5f, 30.5f, 2.0f).Order().ToList();

            nearEntries.Should().BeEquivalentTo(new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 17, 22 });
        }

        /// <summary>
        /// Tests a grid with size 1000.0x10000.0 and requests in the center of a cell (20.0;30.0) with a distance of two cells width.
        /// Expected result: Entries from the surrounding nine cells should be returned as well as the entries from the cell 
        /// three units left and three units right to the center cell, due to the strechted cells.
        /// </summary>
        [Fact]
        public void TestEntriesFromNextButOneNeighbourForAnisotropicCellsHorizontallyStretched()
        {
            Server::Barotrauma.ProximityGridBuilder<int> proximityGridBuilder = CreateProximityGridBuilder(10000, 1000);

            //Add entries to be found
            AddEntriesOneUnitAway(proximityGridBuilder);
            AddEntriesTwoUnitsAway(proximityGridBuilder);

            //Add entries not to be found
            AddEntriesThreeUnitsAway(proximityGridBuilder);

            Server::Barotrauma.ProximityGrid<int> grid = proximityGridBuilder.Build(new Vector2(10, 1));

            List<int> nearEntries = grid.GetNearEntries(20.5f, 30.5f, 2.0f).Order().ToList();

            nearEntries.Should().BeEquivalentTo(new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 19, 20 });
        }

        /// <summary>
        /// Tests a grid with size 1000.0x1000.0 with cell size (2, 1) and queries at (20.5;30.5) with a distance of one 
        /// unit.
        /// Expected result: Entries from the surrounding nine cells should be returned. Additionally, due to the 
        /// strechted cells the cell two units to the left is also retrieved.
        /// </summary>
        [Fact]
        public void TestEntriesDueToAnisotropicSubdivisionFactorStrechtedInXDirection()
        {
            Server::Barotrauma.ProximityGridBuilder<int> proximityGridBuilder = CreateProximityGridBuilder(1000, 1000);

            //Add entries to be found
            AddEntriesOneUnitAway(proximityGridBuilder);

            //Add entries to be found partially
            AddEntriesTwoUnitsAway(proximityGridBuilder);

            //Add entries not to be found
            AddEntriesThreeUnitsAway(proximityGridBuilder);

            Server::Barotrauma.ProximityGrid<int> grid = proximityGridBuilder.Build(new Vector2(2, 1));

            List<int> nearEntries = grid.GetNearEntries(20.5f, 30.5f, 1.1f).Order().ToList();

            nearEntries.Should().BeEquivalentTo(new[] { 0, 1, 2, 3, 4, 5, 6, 7, 11 });
        }

        /// <summary>
        /// Tests a grid with size 1000.0x1000.0 with cell size (1, 2) and queries at (20.5;30.5) with a distance of one 
        /// unit.
        /// Expected result: Entries from the surrounding nine cells should be returned. Additionally, due to the 
        /// strechted cells the cell two units to the left is also retrieved.
        /// </summary>
        [Fact]
        public void TestEntriesDueToAnisotropicSubdivisionFactorStrechtedInYDirection()
        {
            Server::Barotrauma.ProximityGridBuilder<int> proximityGridBuilder = CreateProximityGridBuilder(1000, 1000);

            //Add entries to be found
            AddEntriesOneUnitAway(proximityGridBuilder);

            //Add entries to be found partially
            AddEntriesTwoUnitsAway(proximityGridBuilder);

            //Add entries not to be found
            AddEntriesThreeUnitsAway(proximityGridBuilder);

            Server::Barotrauma.ProximityGrid<int> grid = proximityGridBuilder.Build(new Vector2(1, 2));

            List<int> nearEntries = grid.GetNearEntries(20.5f, 30.5f, 1.1f).Order().ToList();

            nearEntries.Should().BeEquivalentTo(new[] { 0, 1, 2, 3, 4, 5, 6, 7, 9 });
        }

        /// <summary>
        /// Tests a grid with size 100.0x100.0 and queries within the grid such that the entries on the grid's corners are
        /// retrieved.
        /// </summary>
        [Fact]
        public void TestQueryingOutsideBoundaries()
        {
            Server::Barotrauma.ProximityGridBuilder<int> proximityGridBuilder = CreateProximityGridBuilder(100, 100);

            Server::Barotrauma.ProximityGrid<int> grid = proximityGridBuilder.Build(Vector2.One);

            grid.GetNearEntries(0.5f, 0.5f, 200.0f).Should().BeEquivalentTo(new[] { -10000, -10001, -10002, -10003 });
            grid.GetNearEntries(99.5f, 0.5f, 200.0f).Should().BeEquivalentTo(new[] { -10000, -10001, -10002, -10003 });
            grid.GetNearEntries(0.5f, 99.5f, 200.0f).Should().BeEquivalentTo(new[] { -10000, -10001, -10002, -10003 });
            grid.GetNearEntries(99.5f, 99.5f, 200.0f).Should().BeEquivalentTo(new[] { -10000, -10001, -10002, -10003 });
        }

        /// <summary>
        /// Tests a grid with size 1000.0x10000.0 and requests in the center of a cell (20.0;30.0) with a distance of two cells width.
        /// Expected result: Entries from the surrounding nine cells should be returned as well as the entries from the cell 
        /// three units left and three units right the center cell, due to the strechted cells.
        /// </summary>
        [Fact]
        public void TestEntriesFromNextButOneNeighbourForAnisotropicCellsHorizontallyStretchedWithHugeOffset()
        {
            float offsetX = 1e5f;
            float offsetY = 1e6f;

            Server::Barotrauma.ProximityGridBuilder<int> proximityGridBuilder = CreateProximityGridBuilder(10000, 1000, offsetX, offsetY);

            //Add entries to be found
            AddEntriesOneUnitAway(proximityGridBuilder, offsetX, offsetY);
            AddEntriesTwoUnitsAway(proximityGridBuilder, offsetX, offsetY);

            //Add entries not to be found
            AddEntriesThreeUnitsAway(proximityGridBuilder, offsetX, offsetY);

            Server::Barotrauma.ProximityGrid<int> grid = proximityGridBuilder.Build(new Vector2(10, 1));

            List<int> nearEntries = grid.GetNearEntries(offsetX + 20.5f, offsetY + 30.5f, 2.0f).Order().ToList();

            nearEntries.Should().BeEquivalentTo(new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 19, 20 });
        }


        private Server::Barotrauma.ProximityGridBuilder<int> CreateProximityGridBuilder(float width, float height, float offsetX = 0, float offsetY = 0)
        {
            Server::Barotrauma.ProximityGridBuilder<int> proximityGridBuilder = new Server::Barotrauma.ProximityGridBuilder<int>();

            proximityGridBuilder.Add(-10000, offsetX, offsetY);
            proximityGridBuilder.Add(-10001, offsetX + width, offsetY);
            proximityGridBuilder.Add(-10002, offsetX, offsetY + height);
            proximityGridBuilder.Add(-10003, offsetX + width, offsetY + height);

            return proximityGridBuilder;
        }

        private static void AddEntriesOneUnitAway(Server::Barotrauma.ProximityGridBuilder<int> proximityGridBuilder, float offsetX = 0f, float offsetY = 0f)
        {
            //Entries in surrounding cells to be found
            proximityGridBuilder.Add(0, offsetX + 19.5f, offsetY + 29.5f);
            proximityGridBuilder.Add(1, offsetX + 20.5f, offsetY + 29.5f);
            proximityGridBuilder.Add(2, offsetX + 21.5f, offsetY + 29.5f);
            proximityGridBuilder.Add(3, offsetX + 19.5f, offsetY + 30.5f);
            proximityGridBuilder.Add(4, offsetX + 21.5f, offsetY + 30.5f);
            proximityGridBuilder.Add(5, offsetX + 19.5f, offsetY + 31.5f);
            proximityGridBuilder.Add(6, offsetX + 20.5f, offsetY + 31.5f);
            proximityGridBuilder.Add(7, offsetX + 21.5f, offsetY + 31.5f);
        }

        private static void AddEntriesTwoUnitsAway(Server::Barotrauma.ProximityGridBuilder<int> proximityGridBuilder, float offsetX = 0f, float offsetY = 0f)
        {
            //Entries in cells one further away should also be found
            proximityGridBuilder.Add(8, offsetX + 18.5f, offsetY + 28.5f);
            proximityGridBuilder.Add(9, offsetX + 20.5f, offsetY + 28.5f);
            proximityGridBuilder.Add(10, offsetX + 22.5f, offsetY + 28.5f);
            proximityGridBuilder.Add(11, offsetX + 18.5f, offsetY + 30.5f);
            proximityGridBuilder.Add(12, offsetX + 22.5f, offsetY + 30.5f);
            proximityGridBuilder.Add(13, offsetX + 18.5f, offsetY + 32.5f);
            proximityGridBuilder.Add(14, offsetX + 20.5f, offsetY + 32.5f);
            proximityGridBuilder.Add(15, offsetX + 22.5f, offsetY + 32.5f);
        }

        private static void AddEntriesThreeUnitsAway(Server::Barotrauma.ProximityGridBuilder<int> proximityGridBuilder, float offsetX = 0f, float offsetY = 0f)
        {
            //Entries in cells two further away should not be found
            proximityGridBuilder.Add(16, offsetX + 17.5f, offsetY + 27.5f);
            proximityGridBuilder.Add(17, offsetX + 20.5f, offsetY + 27.5f);
            proximityGridBuilder.Add(18, offsetX + 23.5f, offsetY + 27.5f);
            proximityGridBuilder.Add(19, offsetX + 17.5f, offsetY + 30.5f);
            proximityGridBuilder.Add(20, offsetX + 23.5f, offsetY + 30.5f);
            proximityGridBuilder.Add(21, offsetX + 17.5f, offsetY + 33.5f);
            proximityGridBuilder.Add(22, offsetX + 20.5f, offsetY + 33.5f);
            proximityGridBuilder.Add(23, offsetX + 23.5f, offsetY + 33.5f);
        }
    }
}
