using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEase.Models
{
    public class Booking
    {
        [Key]
        public int BookingID { get; set; }

        [ForeignKey("Venue")]
        public int VenueID { get; set; }

        public Venue? Venue { get; set; }

        [ForeignKey("EventItem")]
        public int EventID { get; set; }

        public EventItem? EventItem { get; set; }

        [Required]
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
    }
}