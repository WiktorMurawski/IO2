namespace IO2_TDD
{
    public class TripPlanner
    {
        public void SelectRoute(string src, string dst)
        {
            if (src == dst) throw new ArgumentException();
        }
    }
}
