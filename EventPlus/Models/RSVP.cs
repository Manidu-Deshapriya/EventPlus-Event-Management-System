using System;
using System.ComponentModel.DataAnnotations;

namespace EventPlus.Models
{
    public class RSVP
    {
        public string? Id { get; set; }
        
        [Required(ErrorMessage = "Please select an event.")]
        public string? EventId { get; set; }
        
        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters.")]
        public string? StudentName { get; set; }
        
        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string? StudentEmail { get; set; }
        
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string? Status { get; set; } = "Registered";
    }
}
