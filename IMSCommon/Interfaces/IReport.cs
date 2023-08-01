using System;
using System.Collections.Generic;

namespace IMSCommon.Interfaces
{
    public interface IReport
    {
        List<CStoreReportModel> GetCStoreSaleReport(string siteCode, DateTime? fromDate = null, DateTime? toDate = null);
    }
}
