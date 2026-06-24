using System;
using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class BookingViewModel
    {
        public int BookingId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; }

        public string EventName { get; set; } = string.Empty;
        public int EventTypeId { get; set; }              // <-- Required
        public string EventTypeName { get; set; } = "";   // Optional, for display

        public string VenueName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;

        public string? VenueImageUrl { get; set; }
        public bool IsAvailable { get; set; }             // <-- Required

        public string? ImageUrl => VenueImageUrl;
    }
}
