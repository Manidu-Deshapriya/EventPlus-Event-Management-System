using System;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace EventPlus.Models
{
    public class EventFeedback
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [Required(ErrorMessage = "Please select an event.")]
        [JsonPropertyName("eventId")]
        public string? EventId { get; set; }

        [JsonPropertyName("rating")]
        public int Rating { get; set; }

        [JsonPropertyName("comment")]
        public string? Comment { get; set; }

        [Required(ErrorMessage = "Email address is required to verify your attendance.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [JsonPropertyName("email")]
        public string? StudentEmail { get; set; }

        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}
