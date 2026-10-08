extern alias Server;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Xna.Framework;
using Xunit;

namespace WindowsTest
{
    public class ProximityGridEntryTests
    {
        //Entry-tests:
        //[Done] Entries on edges always belong to lower cell (x and y)
        //[Done] Entries on most-left and most-upper edges, which would belong to cells outside the grid
        //[Done] Multiple entries in cell
        //[Done] Empty cell

        /// <summary>
        /// Tests three entries. The first is located in the lower-right corner of the cell centered at (500.5,400.5).
        /// The second is located on the lower edge of the cell and the third is located on the right-hand edge of the cell.
        /// All three entries should not be returned when querying the center of the cell with a distance of 0.5.
        /// They are returned, however, when querying at the center of the cells located at (501.5,401.5), (501.5,400.5),
        /// and (500.5,401.5), respectively.
        /// Hence, entries on edges always belong to the more right and more lower cell.
        /// </summary>
        [Fact]
        public void TestEntriesOnEdges()
        {
            Server::Barotrauma.ProximityGridBuilder<int> proximityGridBuilder = CreateProximityGridBuilder(1000, 1000);

            proximityGridBuilder.Add(0, 501.0f, 401.0f);
            proximityGridBuilder.Add(1, 500.5f, 401.0f);
            proximityGridBuilder.Add(2, 501.0f, 400.5f);

            Server::Barotrauma.ProximityGrid<int> grid = proximityGridBuilder.Build(Vector2.One);

            grid.GetNearEntries(500.5f, 400.5f, 0.499f).Order().Should().BeEmpty();
            grid.GetNearEntries(501.5f, 401.5f, 0.499f).Order().Should().BeEquivalentTo(new[] {0});
            grid.GetNearEntries(500.5f, 401.5f, 0.499f).Order().Should().BeEquivalentTo(new[] {1});
            grid.GetNearEntries(501.5f, 400.5f, 0.499f).Order().Should().BeEquivalentTo(new[] {2});
        }

        /// <summary>
        /// Tests three entries. The first is located in the lower-right corner of the cell centered at (-499.5,-599.5).
        /// The second is located on the lower edge of the cell and the third is located on the right-hand edge of the cell.
        /// All three entries should not be returned when querying the center of the cell with a distance of 0.5.
        /// They are returned, however, when querying at the center of the cells located at (-498.5,-598.5), (-499.5,-598.5),
        /// and (-498.5,-599.5), respectively.
        /// Hence, entries on edges always belong to the more right and more lower cell.
        /// </summary>
        [Fact]
        public void TestEntriesOnEdgesWithNegativeCoordinates()
        {
            Server::Barotrauma.ProximityGridBuilder<int> proximityGridBuilder = CreateProximityGridBuilder(1000, 1000, -1000, -1000);

            proximityGridBuilder.Add(0, 501.0f - 1000, 401.0f - 1000);
            proximityGridBuilder.Add(1, 500.5f - 1000, 401.0f - 1000);
            proximityGridBuilder.Add(2, 501.0f - 1000, 400.5f - 1000);

            Server::Barotrauma.ProximityGrid<int> grid = proximityGridBuilder.Build(Vector2.One);

            grid.GetNearEntries(500.5f - 1000, 400.5f - 1000, 0.499f).Order().Should().BeEmpty();
            grid.GetNearEntries(501.5f - 1000, 401.5f - 1000, 0.499f).Order().Should().BeEquivalentTo(new[] { 0 });
            grid.GetNearEntries(500.5f - 1000, 401.5f - 1000, 0.499f).Order().Should().BeEquivalentTo(new[] { 1 });
            grid.GetNearEntries(501.5f - 1000, 400.5f - 1000, 0.499f).Order().Should().BeEquivalentTo(new[] { 2 });
        }

        /// <summary>
        /// Tests three entries. The first is located in the lower-right corner of the cell centered at (-499.5,-599.5).
        /// The second is located on the lower edge of the cell and the third is located on the right-hand edge of the cell.
        /// All three entries should not be returned when querying the center of the cell with a distance of 0.5.
        /// They are returned, however, when querying at the center of the cells located at (-498.5,-598.5), (-499.5,-598.5),
        /// and (-498.5,-599.5), respectively.
        /// Hence, entries on edges always belong to the more right and more lower cell.
        /// </summary>
        [Fact]
        public void TestEntriesOnEdgesWithNegativeNonIntegerCoordinates()
        {
            Server::Barotrauma.ProximityGridBuilder<int> proximityGridBuilder = CreateProximityGridBuilder(1000, 1000, -1000.5f, -1000.5f);

            proximityGridBuilder.Add(0, 501.0f - 1000.5f, 401.0f - 1000.5f);
            proximityGridBuilder.Add(1, 500.5f - 1000.5f, 401.0f - 1000.5f);
            proximityGridBuilder.Add(2, 501.0f - 1000.5f, 400.5f - 1000.5f);

            Server::Barotrauma.ProximityGrid<int> grid = proximityGridBuilder.Build(Vector2.One);

            grid.GetNearEntries(500.5f - 1000.5f, 400.5f - 1000.5f, 0.499f).Order().Should().BeEmpty();
            grid.GetNearEntries(501.5f - 1000.5f, 401.5f - 1000.5f, 0.499f).Order().Should().BeEquivalentTo(new[] { 0 });
            grid.GetNearEntries(500.5f - 1000.5f, 401.5f - 1000.5f, 0.499f).Order().Should().BeEquivalentTo(new[] { 1 });
            grid.GetNearEntries(501.5f - 1000.5f, 400.5f - 1000.5f, 0.499f).Order().Should().BeEquivalentTo(new[] { 2 });
        }

        /// <summary>
        /// Tests entries on all corners of the grid as well as entries on all four boundaries. This test 
        /// verifies that these entries are found when querying inside the grid with a distance that overlaps 
        /// the boundaries as well as querying outside of the grid.
        /// </summary>
        [Fact]
        public void TestEntriesOnBoundaries()
        {
            Server::Barotrauma.ProximityGridBuilder<int> proximityGridBuilder = CreateProximityGridBuilder(1000, 1000);

            proximityGridBuilder.Add(1, 100.5f, 0.0f);
            proximityGridBuilder.Add(2, 0.0f, 200.5f);
            proximityGridBuilder.Add(3, 100.5f, 1000.0f);
            proximityGridBuilder.Add(4, 1000.0f, 200.5f);

            Server::Barotrauma.ProximityGrid<int> grid = proximityGridBuilder.Build(Vector2.One);

            //Querying corners inside the grid
            grid.GetNearEntries(0.5f, 0.5f, 0.501f).Order().Should().BeEquivalentTo(new[] { -10000 });
            grid.GetNearEntries(999.5f, 0.5f, 0.501f).Order().Should().BeEquivalentTo(new[] { -10001 });
            grid.GetNearEntries(0.5f, 999.5f, 0.501f).Order().Should().BeEquivalentTo(new[] { -10002 });
            grid.GetNearEntries(999.5f, 999.5f, 0.501f).Order().Should().BeEquivalentTo(new[] { -10003 });

            //Querying edges inside the grid
            grid.GetNearEntries(100.0f, 0.5f, 0.501f).Order().Should().BeEquivalentTo(new[] { 1 });
            grid.GetNearEntries(0.1f, 200.5f, 0.1001f).Order().Should().BeEquivalentTo(new[] { 2 });
            grid.GetNearEntries(100.5f, 999.5f, 0.501f).Order().Should().BeEquivalentTo(new[] { 3 });
            grid.GetNearEntries(999.9f, 200.5f, 0.101f).Order().Should().BeEquivalentTo(new[] { 4 });

            //Querying corners outside the grid
            grid.GetNearEntries(-0.5f, -0.5f, 0.501f).Order().Should().BeEquivalentTo(new[] { -10000 });
            grid.GetNearEntries(1000.5f, -0.5f, 0.501f).Order().Should().BeEquivalentTo(new[] { -10001 });
            grid.GetNearEntries(-0.5f, 1000.5f, 0.501f).Order().Should().BeEquivalentTo(new[] { -10002 });
            grid.GetNearEntries(1000.5f, 1000.5f, 0.501f).Order().Should().BeEquivalentTo(new[] { -10003 });

            //Querying edges outside the grid
            grid.GetNearEntries(100.0f, -0.5f, 0.501f).Order().Should().BeEquivalentTo(new[] { 1 });
            grid.GetNearEntries(-0.1f, 200.5f, 0.1001f).Order().Should().BeEquivalentTo(new[] { 2 });
            grid.GetNearEntries(100.5f, 1000.5f, 0.501f).Order().Should().BeEquivalentTo(new[] { 3 });
            grid.GetNearEntries(1000.9f, 200.5f, 0.101f).Order().Should().BeEquivalentTo(new[] { 4 });
        }


        /// <summary>
        /// Tests nine entries in the grid cell centered at (499.5;399.5). The query is performed slightly
        /// off-center at (499.35,399.45) and should return all entries, because they all reside in the affected 
        /// cell.
        /// </summary>
        [Fact]
        public void TestMultipleEntriesInCell()
        {
            Server::Barotrauma.ProximityGridBuilder<int> proximityGridBuilder = CreateProximityGridBuilder(1000, 1000);

            proximityGridBuilder.Add(0, 499.25f, 399.25f);
            proximityGridBuilder.Add(1, 499.5f, 399.25f);
            proximityGridBuilder.Add(2, 499.75f, 399.25f);
            proximityGridBuilder.Add(3, 499.25f, 399.5f);
            proximityGridBuilder.Add(4, 499.5f, 399.5f);
            proximityGridBuilder.Add(5, 499.75f, 399.5f);
            proximityGridBuilder.Add(6, 499.25f, 399.75f);
            proximityGridBuilder.Add(7, 499.5f, 399.75f);
            proximityGridBuilder.Add(8, 499.75f, 399.75f);

            Server::Barotrauma.ProximityGrid<int> grid = proximityGridBuilder.Build(Vector2.One);

            List<int> nearEntries = grid.GetNearEntries(499.35f, 399.45f, 0.2f).Order().ToList();

            nearEntries.Should().BeEquivalentTo(new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8 });
        }

        /// <summary>
        /// Checks that querying within an empty cell does not cause problems.
        /// </summary>
        [Fact]
        public void TestEmptyCell()
        {
            Server::Barotrauma.ProximityGridBuilder<int> proximityGridBuilder = CreateProximityGridBuilder(1000, 1000);

            Server::Barotrauma.ProximityGrid<int> grid = proximityGridBuilder.Build(Vector2.One);

            List<int> nearEntries = grid.GetNearEntries(499.35f, 399.45f, 0.2f).Order().ToList();

            nearEntries.Should().BeEmpty();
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
    }
}
