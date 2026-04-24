using System.ComponentModel.DataAnnotations;

namespace ProjectManagementAPI.Models
{
    public class tasks
    {
        [Key]
        public int Id { get; set; }
        public string ProjectId { get; set; }
        public string UserId { get; set; }
        public  string Task { get; set; }
        public  string TaskDescription { get; set; }
        public  DateTime startDate { get; set; }
        public  DateTime EndDate { get; set; }
        public  string AssignedTo  { get; set; }
        public  string Priority { get; set; }
        public  string Status { get; set; }
    }
}
