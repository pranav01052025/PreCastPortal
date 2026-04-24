using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.Settings
{
    public class SettingsMaster
    {
        [Key]
        public Guid Id { get; set; }
        public string Quotation_Thankyou_Note { get; set; }
        public string Quotation_Cancel_Instructions { get; set; }
        public string Quotation_DeliveryTime { get; set; }
        public string Quotation_DeliveryTerm { get; set; }
        public string Quotation_PaymentTerm { get; set; }
        public string Quotation_OfferValidity { get; set; }
        public string EuroLever_Image_Path { get; set; }
        public string SilverShore_Logo_Path { get; set; }
        public string Not_Approved_WaterMarkText { get; set; }
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? RecBy { get; set; }

    }
}
