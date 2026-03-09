namespace IO2_TDD
{
    public class RoutePricing
    {
        public double RatePerKm = 2.0;
        public double? CostLimit = null;
    }

    public class TripPlanner
    {
        private HashSet<string> _cities = new HashSet<string>();
        private Dictionary<(string, string), int> _dists = new Dictionary<(string,string), int>();
        private RoutePricing _pricing = new RoutePricing();

        private void InitializeCities()
        {
            _cities.Add("A");
            _cities.Add("B");
            _cities.Add("C");

            _dists.Add(("A", "B"), 10);
            _dists.Add(("A", "C"), 25);
            _dists.Add(("B", "C"), 40);
        }

        public TripPlanner()
        {
            InitializeCities();
        }

        public int PlanTrip(string src, string dst)
        {
            if (src == dst) throw new ArgumentException();
            if (!_cities.Contains(src) || !_cities.Contains(dst)) throw new ArgumentException();

            if (!_dists.ContainsKey((src, dst)) && !_dists.ContainsKey((dst, src))) throw new ArgumentException();

            return _dists.ContainsKey((src, dst)) ? _dists[(src, dst)] : _dists[(dst, src)];
        }

        public double CalculateTripCost(int distance)
        {
            if (distance < 0) throw new ArgumentException();

            double cost = distance * _pricing.RatePerKm;
            if(_pricing.CostLimit is not null)
            {
                cost = double.Min(cost, (double)_pricing.CostLimit);
            }

            return cost;
        }

        public void SetLimit(double limit)
        {
            if (limit < 0) throw new ArgumentException();

            _pricing.CostLimit = limit;
        }
    }
}
