using System.Collections.Generic;
using System.Linq;

namespace MRP.Models
{
    public class Media
    {
        public int Id { get; set; }

        public int CreatorUserId { get; set; }

        // basisdaten
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // movie,series, game
        public string MediaType { get; set; } = string.Empty;

        public int ReleaseYear { get; set; }
        public int AgeRestriction { get; set; }

        // verschiedene genres
        public List<string> Genres { get; set; } = new();

        // Ratings
        public List<Rating> Ratings { get; set; } = new();

        // Durchschnittsbewertung
        public double AverageScore
        {
            get
            {
                if (Ratings == null || Ratings.Count == 0)
                    return 0;

                return Ratings.Average(r => r.Stars);
            }
        }
    }
}
