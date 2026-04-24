namespace SourceCode.Models.Authentication
{
        public class UserType
        {
            public Guid Id { get; set; }
            public string Type { get; set; }
            public DateTime RecStartDate { get; set; }
            public DateTime? RecEndDate { get; set; }
            public string? RecBy { get; set; }
        }
    
}

