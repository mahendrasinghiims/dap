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

        /// <summary>
        /// Get Fuel Commission Report
        /// </summary>
        /// <param name="procedureType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        List<FuelCommissionReportModel> GetFuelCommissionReport(StoredProcedureType procedureType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
    }
}
