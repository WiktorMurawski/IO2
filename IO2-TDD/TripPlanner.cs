namespace IO2_TDD
{
    public class TripPlanner
    {
        private HashSet<string> _cities = new HashSet<string>();

        private void InitializeCities()
        {
            _cities.Add("A");
            _cities.Add("B");
            _cities.Add("C");
        }

        public TripPlanner()
        {
            InitializeCities();
        }

        public void SelectRoute(string src, string dst)
        {
            if (src == dst) throw new ArgumentException();
            if (!_cities.Contains(src) || !_cities.Contains(dst)) throw new ArgumentException();
        }
    }
}
