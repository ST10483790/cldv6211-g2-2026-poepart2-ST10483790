using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEase.Models
{
    public class EventItem
    {
        [Key]
        public int EventID { get; set; }

        [Required]
        public string EventName { get; set; }

        public string Description { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public string ImageUrl { get; set; }

        public int? EventTypeID { get; set; }

        public EventType? EventType { get; set; }

        public ICollection<Booking>? Bookings { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }


    }
}