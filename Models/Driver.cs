namespace F1DriversApp.Models
{
    public class Driver
    {
        public string DriverId { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Nationality { get; set; }
        public string Birthday { get; set; }
        public int? Number { get; set; }
        public string ShortName { get; set; }
        public string Url { get; set; }
    }

    public class DriverResponse
    {
        public string Api { get; set; }
        public string Url { get; set; }
        public int Limit { get; set; }
        public int Offset { get; set; }
        public int Total { get; set; }
        public List<Driver> Drivers { get; set; }
    }
}
