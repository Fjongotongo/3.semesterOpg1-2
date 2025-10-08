using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObliProjekt
{
    public class TrophiesRepository
    {
        private List<Trophy> _trophies = new List<Trophy>();

        private int _nextId = 1;
        public TrophiesRepository()
        {
            _trophies.Add(new Trophy("Champions League", 2020) { Id = _nextId++ });
            _trophies.Add(new Trophy("La Liga", 2019) { Id = _nextId++ });
            _trophies.Add(new Trophy("Premier League", 2011) { Id = _nextId++ });
            _trophies.Add(new Trophy("Serie A", 2010) { Id = _nextId++ });
            _trophies.Add(new Trophy("Bundesliga", 2009) { Id = _nextId++ });
        }

        public IEnumerable<Trophy> Get(int? minYear = null, int? maxYear = null, string? sortBy = null)
        {
            IEnumerable<Trophy> result = _trophies;

            if (minYear != null)
            {
                result = result.Where(t => t.Year == minYear);
            }
            if (maxYear != null)
            {
                result = result.Where(t => t.Year == maxYear);
            }

            if (sortBy != null)
            {
                sortBy = sortBy.ToLower();
                switch (sortBy)
                {
                    case "year":
                    case "yearasc":
                        result = result.OrderBy(t => t.Year);
                        break;
                    case "yeardesc":
                            result = result.OrderByDescending(t => t.Year);
                        break;
                    case "competition":
                    case "competitionasc":
                        result = result.OrderBy(t => t.Competition);
                        break;
                    case "competitiondesc":
                        result = result.OrderByDescending(t => t.Competition);
                        break;
                    default:
                        throw new ArgumentException("Invalid sortBy value. Must be 'year' or 'competition'.");
                }
            }
            return result;
        }

        public Trophy? GetById(int id)
        {
            return _trophies.FirstOrDefault(t => t.Id == id);
        }

        public Trophy Add(Trophy trophy)
        {
            trophy.Id = _nextId++;
            _trophies.Add(trophy);
            return trophy;
        }

        public Trophy? Remove(int id)
        {
            Trophy? trophy = GetById(id);
            if (trophy == null)
            {
                return null;
            }
            _trophies.Remove(trophy);
            return trophy;
        }

        public Trophy? Update(int id, Trophy values)
        {
            Trophy? trophy = GetById(id);
            if (trophy == null)
            {
                return null;
            }
            trophy.Competition = values.Competition;
            trophy.Year = values.Year;
            return trophy;
        }
    }
}
