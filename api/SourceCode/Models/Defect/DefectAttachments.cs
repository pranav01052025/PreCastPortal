namespace SourceCode.Models.Defect
{
    public class DefectAttachment
    {
        public Guid Id { get; set; }
        public Guid DefectId { get; set; }

        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string FileType { get; set; }
        public long FileSize { get; set; }

        public string RecBy { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }

        public Defect Defect { get; set; }
    }
}


