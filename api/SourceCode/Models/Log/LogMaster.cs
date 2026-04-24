using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.Log
{
    public class LogMaster
    {
        [Key]
        public Guid Id { get; set; }
        public string LogMessage { get; set; }
        public string ProjectId { get; set; }
        public int ScheduleRevision { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? RecEndDate { get; set; }
    }
}
