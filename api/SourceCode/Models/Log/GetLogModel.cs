namespace SourceCode.Models.Log
{
    public class GetLogModel
    {
        public Guid Id { get; set; }
        public string LogMessage { get; set; }
        public string ProjectId { get; set; }
        public int ScheduleRevision {  get; set; }
        public string CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public string ProjectName { get; set; }
        public DateTime CreatedDate { get; set; }
        
    }
}
