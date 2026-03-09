using System.Collections.Generic;
using System.Net.Security;

namespace IO2_TDD.UnitTests
{
    public class TripPlannerTests
    {
        private TripPlanner sut;

        public TripPlannerTests() 
        {
            sut = new TripPlanner();
        }

        [Fact]
        public void PlanTrip_SameCities_ShouldThrowException()
        {
            Assert.Throws<ArgumentException>(() => sut.PlanTrip("A", "A"));
        }

        [Fact]
        public void PlanTrip_NonExistingCity_ShouldThrowException()
        {
            Assert.Throws<ArgumentException>(() => sut.PlanTrip("A", "X"));
        }

        [Fact]
        public void PlanTrip_ExistingAndDifferentCities_ShouldPass()
        {
        }

        [Fact]
        public void PlanTrip_RouteFromAtoB_ShouldBeEqualToRouteFromBtoA()
        {
            Assert.Equal(sut.PlanTrip("A", "B"), sut.PlanTrip("B", "A"));
        }

        [Fact]
        public void PlanTrip_RouteFromAtoB_ShouldBeEqual10()
        {
            int expected = 10;

            Assert.Equal(sut.PlanTrip("A", "B"), expected);
        }

        [Fact]
        public void CalculateTripCost_NegativeDistance_ShouldThrowException()
        {
            int dist = -1;

            Assert.Throws<ArgumentException>(() => sut.CalculateTripCost(dist));
        }

        [Theory]
        [InlineData(10, 20.0)]
        [InlineData(50, 100.0)]
        [InlineData(100, 200.0)]
        public void CalculateTripCost_ValidDistance_ReturnsCorrectCost(int dist, double expected)
        {
            Assert.Equal(sut.CalculateTripCost(dist), expected);
        }

        [Theory]
        [InlineData(10, 10.0, 10.0)]
        [InlineData(50, 150.0, 100.0)]
        [InlineData(100, 150.0, 150.0)]
        public void CalculateTripCost_ValidDistanceWithLimit_ReturnsCorrectCost(int dist, double limit, double expected)
        {
            sut.SetLimit(limit);

            Assert.Equal(sut.CalculateTripCost(dist), expected);
        }

        [Fact]
        public void SetLimit_NegativeLimit_ShouldThrowException()
        {
            double limit = -1.0;

            Assert.Throws<ArgumentException>(() => sut.SetLimit(limit));
        }
    }
}