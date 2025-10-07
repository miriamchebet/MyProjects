using EMS.Models.ViewModels;

namespace EMS.Models.Estate
{
    public class Notification
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime SentOn { get; set; }
        public NotificationType Type { get; set; } // Alert, Finance, Event
        public int? HouseUnitId { get; set; } // null = sent to all
    }
}
