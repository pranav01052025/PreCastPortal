namespace SourceCode.Models.Notification
{
    public class NotificationModel
    {
        public string Message { get; set; }
        public string NotificationType { get; set; }
        public string? DoorGroupModule { get; set; }
        public string? ProjectModule { get; set; }
        public string? HardwaresetModule { get; set; }
        public string? DoorId { get; set; }
        public string? SenderId { get; set; }
        public string? ReceiverId { get; set; }
        public int ParentNotificationId { get; set; } = 0;
        public List<string>? ReceiverMail { get; set; }
    }
}
