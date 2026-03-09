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
        public void SelectRoute_SameCities_ShouldThrowExceptions()
        {
            Assert.Throws<ArgumentException>(() => sut.SelectRoute("A", "B"));
        }
    }
}