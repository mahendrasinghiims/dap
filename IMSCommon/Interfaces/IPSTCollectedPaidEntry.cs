using System;
using System.Collections.Generic;

namespace IMSCommon.Interfaces
{
    public interface IPSTCollectedPaidEntry
    {
        string SaveUpdateRecord(PSTCollectedPaidEntryModel model);
        decimal GetEntryId(string siteCode, DateTime fromDate, DateTime toDate);
        PSTCollectedPaidEntryModel GetEntryById(decimal id);
        PSTCollectedPaidEntryModel GetOverlappingSubmittedEntry(string siteCode, DateTime fromDate, DateTime toDate);
        PSTCollectedPaidSavedReportModel GetSavedReport(string companyName, string siteCode, DateTime fromDate, DateTime toDate);
        List<PSTCollectedPaidInvoiceModel> GetSavedInvoicesByEntryId(decimal pstCollectedPaidId);
    }
}
