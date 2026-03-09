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

        [Fact]
        public void CalculateTripCost_Distance10_ShouldBeEqual20()
        {
            int dist = 10;
            double expectedCost = 20.0;

            Assert.Equal(sut.CalculateTripCost(dist), expectedCost);
        }

        [Fact]
        public void CalculateTripCost_Distance50_ShouldBeEqual100()
        {
            int dist = 50;
            double expectedCost = 100.0;

            Assert.Equal(sut.CalculateTripCost(dist), expectedCost);
        }

        [Fact]
        public void CalculateTripCost_Distance100_ShouldBeEqual200()
        {
            int dist = 100;
            double expectedCost = 200.0;

            Assert.Equal(sut.CalculateTripCost(dist), expectedCost);
        }

        [Fact]
        public void CalculateTripCost_Distance10Limit10_ShouldBeEqual10()
        {
            int dist = 10;
            double expectedCost = 10.0;
            sut.SetLimit(expectedCost);

            Assert.Equal(sut.CalculateTripCost(dist), expectedCost);
        }

        [Fact]
        public void CalculateTripCost_Distance50Limit10_ShouldBeEqual10()
        {
            int dist = 50;
            double expectedCost = 10.0;
            sut.SetLimit(expectedCost);

            Assert.Equal(sut.CalculateTripCost(dist), expectedCost);
        }

        [Fact]
        public void SetLimit_NegativeLimit_ShouldThrowException()
        {
            double limit = -1.0;

            Assert.Throws<ArgumentException>(() => sut.SetLimit(limit));
        }
    }
}