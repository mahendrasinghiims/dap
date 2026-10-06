using System;
using System.Collections.Generic;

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

        public decimal TotalSales { get; set; }
        public decimal SalesGstCollected { get; set; }
        public decimal PdiGstCollectedReceived { get; set; }
        public decimal OtherGstReceived { get; set; }
        public decimal TotalGstReceived { get; set; }

        public decimal TotalInvoiceAmount { get; set; }
        public decimal InvoiceGstPaid { get; set; }
        public decimal PdiGstPaid { get; set; }
        public decimal OtherGstPaid { get; set; }
        public decimal TotalGstPaid { get; set; }

        public decimal TotalGstPayable { get; set; }
        public decimal Adjustment { get; set; }
        public decimal NetGstPayable { get; set; }

        public DateTime? GstPaidDate { get; set; }
        public string StrGstPaidDate { get; set; }

        public bool IsSubmitted { get; set; }
        public string InitiateBy { get; set; }
        public string Remarks { get; set; }
        public decimal InvoiceGstAdjusted { get; set; }
        public decimal PdiGstAdjusted { get; set; }
        public decimal OtherGstAdjusted { get; set; }

        public string StrFromDate { get; set; }
        public string StrToDate { get; set; }
        public int InvoiceCount { get; set; }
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

    public class GSTCollectedPaidInvoiceModel
    {
        public decimal ID { get; set; }
        public decimal GSTCollectedPaidID { get; set; }
        public decimal InvoiceID { get; set; }
        public string SiteId { get; set; }
        public string SiteName { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string StrInvoiceDate { get; set; }
        public string InvoiceNo { get; set; }
        public decimal InvoiceGSTAmount { get; set; }
        public decimal PaidGSTAmount { get; set; }
        public string CompanyName { get; set; }
        public string StrFromDate { get; set; }
        public string StrToDate { get; set; }
        public decimal Adjustment { get; set; }
    }

    public class GSTCollectedPaidSavedReportModel
    {
        public List<GSTCollectedPaidEntryModel> Entries { get; set; }
        public List<GSTCollectedPaidInvoiceModel> Invoices { get; set; }

        public GSTCollectedPaidSavedReportModel()
        {
            Entries = new List<GSTCollectedPaidEntryModel>();
            Invoices = new List<GSTCollectedPaidInvoiceModel>();
        }
    }
}
