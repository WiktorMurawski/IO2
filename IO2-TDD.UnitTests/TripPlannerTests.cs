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
    }
}