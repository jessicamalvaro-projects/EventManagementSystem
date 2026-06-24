using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class EventType
    {
        public int EventTypeId { get; set; }

        [Display(Name = "Event Type Name")]
        public string TypeName { get; set; } = string.Empty;

        public ICollection<Event>? Events { get; set; }
    }
}
