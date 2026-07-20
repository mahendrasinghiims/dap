using System;

namespace IMSCommon.Interfaces
{
    public interface IGSTCollectedPaidEntry
    {
        string SaveUpdateRecord(GSTCollectedPaidEntryModel model);
        decimal GetEntryId(string siteCode, DateTime fromDate, DateTime toDate);
        GSTCollectedPaidEntryModel GetEntryById(decimal id);
        GSTCollectedPaidEntryModel GetOverlappingSubmittedEntry(string siteCode, DateTime fromDate, DateTime toDate);
    }
}
