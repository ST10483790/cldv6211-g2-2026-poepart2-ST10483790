namespace EventEase.ViewModels
{
    public class BookingViewModel
    {
        

        public int BookingID { get; set; }
        public string VenueName { get; set; }
        public string EventName { get; set; }
        public DateTime StartDateTime{ get; set; }
        public DateTime EndDateTime { get; set; }
        public int EventTypeID { get; set; }
        public string EventType { get; set; }

    }
}