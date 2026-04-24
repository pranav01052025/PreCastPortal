using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.ActivityLogs
{
    public class ActivityLog
    {
        [Key]
        public Guid Id { get; set; }
        public string? EntityId { get; set; }
        public string? EntityType { get; set; }
        public string? Activity { get; set; }
        public DateTime? CreatedOn { get; set; }
    }
}
