using System;
using System.Collections.Generic;

namespace IMSCommon
{
    public class PSTCollectedPaidEntryModel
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
        public decimal SalesPstCollected { get; set; }
        public decimal PdiPstCollectedReceived { get; set; }
        public decimal OtherPstReceived { get; set; }
        public decimal TotalPstReceived { get; set; }

        public decimal TotalInvoiceAmount { get; set; }
        public decimal InvoicePstPaid { get; set; }
        public decimal PdiPstPaid { get; set; }
        public decimal OtherPstPaid { get; set; }
        public decimal TotalPstPaid { get; set; }

        public decimal TotalPstPayable { get; set; }
        public decimal Adjustment { get; set; }
        public decimal NetPstPayable { get; set; }

        public DateTime? PstPaidDate { get; set; }
        public string StrPstPaidDate { get; set; }

        public bool IsSubmitted { get; set; }
        public string InitiateBy { get; set; }
        public string Remarks { get; set; }
        public decimal InvoicePstAdjusted { get; set; }
        public decimal PdiPstAdjusted { get; set; }
        public decimal OtherPstAdjusted { get; set; }

        public string StrFromDate { get; set; }
        public string StrToDate { get; set; }
        public int InvoiceCount { get; set; }
    }

    public class PSTCollectedPaidPeriodStatusModel
    {
        public decimal ID { get; set; }
        public bool IsSubmitted { get; set; }
        public bool HasOverlap { get; set; }
        public string SavedFromDate { get; set; }
        public string SavedToDate { get; set; }
        public decimal Adjustment { get; set; }
    }

    public class PSTCollectedPaidInvoiceModel
    {
        public decimal ID { get; set; }
        public decimal PSTCollectedPaidID { get; set; }
        public decimal InvoiceID { get; set; }
        public string SiteId { get; set; }
        public string SiteName { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string StrInvoiceDate { get; set; }
        public string InvoiceNo { get; set; }
        public decimal InvoicePSTAmount { get; set; }
        public decimal PaidPSTAmount { get; set; }
        public string CompanyName { get; set; }
        public string StrFromDate { get; set; }
        public string StrToDate { get; set; }
        public decimal Adjustment { get; set; }
    }

    public class PSTCollectedPaidSavedReportModel
    {
        public List<PSTCollectedPaidEntryModel> Entries { get; set; }
        public List<PSTCollectedPaidInvoiceModel> Invoices { get; set; }

        public PSTCollectedPaidSavedReportModel()
        {
            Entries = new List<PSTCollectedPaidEntryModel>();
            Invoices = new List<PSTCollectedPaidInvoiceModel>();
        }
    }
}
