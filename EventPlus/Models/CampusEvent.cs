using System;
using System.Text.Json.Serialization;

namespace EventPlus.Models
{
    public class CampusEvent
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("date")]
        public DateTime Date { get; set; } = DateTime.Now;

        [JsonPropertyName("location")]
        public string? Location { get; set; }

        [JsonPropertyName("category")]
        public string? Category { get; set; }

        [JsonPropertyName("imageUrl")]
        public string? ImageUrl { get; set; }

        [JsonPropertyName("organizer")]
        public string? Organizer { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = "Upcoming";
    }
}
