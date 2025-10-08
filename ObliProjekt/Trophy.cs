using System.Xml.Linq;

namespace ObliProjekt
{
    public class Trophy
    {
        private string _competition;

        private int _year;

        public int Id { get; set; }

        public string Competition
        {
            get => _competition;
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Name cannot be null");
                }
                if (value.Length < 3)
                {
                    throw new ArgumentException("Name must be atleast 3 characters long");
                }
                _competition = value;
            }
        }

        public int Year
        {
            get => _year;
            set
            {
                if (value < 1970 || value > 2025)
                {
                    throw new ArgumentException("Value must be between 1969 and 2026");
                }
                _year = value;
            }
        }

        public Trophy()
        {
            Competition = "Unknown";
            Year = 1970;
        }

        public Trophy(string competition, int year)
        {
            Competition = competition;
            Year = year;
        }
        public override string ToString()
        {
            return $" Id: {Id}, Competition: {Competition}, Year: {Year}";
        }
    }
}
