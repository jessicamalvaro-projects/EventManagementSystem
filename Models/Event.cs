using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEase.Models
{
    public class Event
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EventId { get; set; }

        [Required(ErrorMessage = "Event name is required.")]
        [Display(Name = "Event Name")]
        public string EventName { get; set; } = string.Empty;

        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Event date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Event Date")]
        public DateTime EventDate { get; set; }

        [Required(ErrorMessage = "Venue is required.")]
        [ForeignKey("VenueId")]
        [Display(Name = "Venue")]
        public int VenueId { get; set; }

        [Display(Name = "Event Image")]
        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "Event type is required.")]
        [ForeignKey("EventType")]
        public int EventTypeId { get; set; }


        // Navigation properties
        [ForeignKey("VenueId")]
        public Venue? Venue { get; set; }

        [ForeignKey("EventTypeId")]
        public EventType? EventType { get; set; }

        public virtual ICollection<Booking>? Bookings { get; set; } = new List<Booking>();
    }
}
