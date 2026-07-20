using System;

namespace IMSCommon
{
    public class GSTCollectedPaidEntryModel
    {
        public decimal ID { get; set; }
        public string CompanyName { get; set; }
        public string SiteCode { get; set; }
        public string SiteName { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int MonthNo { get; set; }
        public string MonthName { get; set; }
        public bool IsMonthly { get; set; }

        public decimal SalesGstCollected { get; set; }
        public decimal PdiGstCollectedReceived { get; set; }
        public decimal OtherGstReceived { get; set; }
        public decimal TotalGstReceived { get; set; }

        public decimal InvoiceGstPaid { get; set; }
        public decimal PdiGstPaid { get; set; }
        public decimal OtherGstPaid { get; set; }
        public decimal TotalGstPaid { get; set; }

        public decimal TotalGstPayable { get; set; }
        public decimal Adjustment { get; set; }
        public decimal NetGstPayable { get; set; }

        public bool IsSubmitted { get; set; }
        public string InitiateBy { get; set; }
        public string Remarks { get; set; }
    }

    public class GSTCollectedPaidPeriodStatusModel
    {
        public decimal ID { get; set; }
        public bool IsSubmitted { get; set; }
        public bool HasOverlap { get; set; }
        public string SavedFromDate { get; set; }
        public string SavedToDate { get; set; }
        public decimal Adjustment { get; set; }
    }
}
