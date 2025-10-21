using System;

namespace HttpServerDemo.Models
{
    internal class Rating
    {
        public int Id { get; set; }
        public int MediaId { get; set; }
        public string Username { get; set; } = "";
        public int Score { get; set; } 
        public string Comment { get; set; } = "";
    }
}
