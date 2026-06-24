using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class BookingFilterViewModel
    {
        // Search filters
        public string? SearchTerm { get; set; } // BookingId or EventName
        public int? EventTypeId { get; set; }

        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        public bool OnlyAvailableVenues { get; set; }

        // Dropdowns
        public SelectList? EventTypeList { get; set; }
        public SelectList? VenueList { get; set; }

        // Result list
        public List<Booking> Results { get; set; } = new List<Booking>();

        // Optional extras
        public List<EventType>? EventTypes { get; set; }
        public SelectList? EventTypeSelectList { get; set; }
    }
}
