using System;
using System.Collections.Generic;

namespace IMSCommon.Interfaces
{
    public interface IReport
    {
        List<CarWashModel> GetCarWashReport(string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<TenderDetailParkModel> GetFuelReport(string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<CStoreReportModel> GetCStoreSaleReport(string siteCode="", DateTime? fromDate = null, DateTime? toDate = null);
        List<CashPayoutModel> GetCashSettlementReport(string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<CashPayoutModel> GetEmployeePaymentReport(string siteCode = "", string empId = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<CarsWashModel> GetDetailedCarWashReport(string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<FuelCommissionReportModel> GetFuelCommissionReport(string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
    }
}
