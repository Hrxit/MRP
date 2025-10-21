using System;
using System.Collections.Generic;

namespace HttpServerDemo.Models
{
    internal class MediaEntry
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string MediaType { get; set; } = "";
        public int ReleaseYear { get; set; }
        public List<string> Genres { get; set; } = new List<string>();
        public int AgeRestriction { get; set; }
        public string CreatorUsername { get; set; } = "";
    }
}
