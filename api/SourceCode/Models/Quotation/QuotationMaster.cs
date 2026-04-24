using System;
using System.ComponentModel.DataAnnotations;

namespace SourceCode.Models.Quotation
{
    public class QuotationMaster
    {
        [Key]
        public Guid Id { get; set; }
        public string? QuotationId { get; set; }
        public string QuotationNo { get; set; }
        public int QuotationRevision { get; set; }
        public DateTime QuotationDate { get; set; }
        public string ProjectId { get; set; }
        public int ScheduleRevision { get; set; }
        public string? QuotationType { get; set; }
        public string To { get; set; }
        public string EmailAddress { get; set; }
        public string DeliveryTime { get; set; }
        public string DeliveryTerm { get; set; }
        public string PaymentTerm { get; set; }
        public string OfferValidity { get; set; }
        public string QuotationBy { get; set; }
        public bool ShowDoorListing { get; set; } = true;
        public bool UseEuroleverHeader { get; set; }
        public bool ShowEuroleverImage { get; set; }
        public bool HardwareScheduleStatus { get; set; }
        public bool QuotationApprovalStatus { get; set; } = false;
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovalDate { get; set; } = null;
        public bool VATIncludeStatus { get; set; }
        public double CurrencyConversionRate { get; set; } = 1;
        public DateTime RecStartDate { get; set; }
        public DateTime? RecEndDate { get; set; }
        public string? RecBy { get; set; }
        public string? OptionNumber { get; set; } = "0";
        public string? ReleaseStatus { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string? ReleasedBy { get; set; }
        public bool ShowNotInScopeDoorFlag { get; set; } = true;
        public bool ShowOtherScopeDoorFlag { get; set; } = true;
        public string Currency { get; set; }
        public double ConversionRate { get; set; } = 1;
        public bool IsSuperseded { get; set; } = false;
        public bool ArchitectQuotationFlag { get; set; } = true;
        public string? BaseQuotationNo { get; set; }
        public string? ContractorCompanyId { get; set; }
        public string? SuffixCode { get; set; }
        public bool NewRevisionFlag { get; set; } = false;
        public bool CopiedQuotation { get; set; } = false;
        public bool ShowVATFlag { get; set; } = true;
        public string? CcMail { get; set; }
        public string? BccMail { get; set; }
        public double? QuotationValue { get; set; }
        public int QuotationDoorCount { get; set; } = 0;
    }
}