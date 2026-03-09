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
        public void SelectRoute_SameCities_ShouldThrowException()
        {
            Assert.Throws<ArgumentException>(() => sut.SelectRoute("A", "A"));
        }

        [Fact]
        public void SelectRoute_NonExistingCity_ShouldThrowException()
        {
            Assert.Throws<ArgumentException>(() => sut.SelectRoute("A", "X"));
        }

        [Fact]
        public void SelectRoute_ExistingAndDifferentCities_ShouldPass()
        {
        }
    }
}