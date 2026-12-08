using System;
using System.Collections.Generic;

namespace IMSCommon.Interfaces
{
    public interface IReport
    {
        List<TenderDetailParkModel> GetFuelReport(string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);

        /// <summary>
        /// Get CStore Sale Report
        /// </summary>
        /// <param name="procedureType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        List<CStoreReportModel> GetCStoreSaleReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<GSTCollectedPaidReportModel> GetGSTCollectedPaidReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<PSTCollectedPaidReportModel> GetPSTCollectedPaidReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<CashPayoutModel> GetCashSettlementReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<EmployeePaymentReportModel> GetEmployeePaymentReport(ReportTypeEnum reportType, string siteCode = "", string empId = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<CarsWashModel> GetDetailedCarWashReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);

        /// <summary>
        /// Get Fuel Commission Report
        /// </summary>
        /// <param name="procedureType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        List<FuelCommissionReportModel> GetFuelCommissionReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);

        /// <summary>
        /// Get Fuel Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        List<TenderDetailParkModel> GetFuelReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);

        /// <summary>
        /// Car Wash Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        List<CarWashModel> GetCarWashReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);

        #region [Get Rent Report]
        /// <summary>
        /// Get Rent Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        List<RentReportModel> GetRentReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        #endregion

        #region [Get Electronic Settlement Report]
        /// <summary>
        /// Get Electronic Settlement Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        List<TenderDetailParkModel> GetElectronicSettlementReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        #endregion

        #region [Get Invoice Report]
        /// <summary>
        /// Get Invoice Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        List<InvoiceRportModel> GetInvoiceReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        #endregion

        #region [Get PST Report]
        /// <summary>
        /// Get PST Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        List<TenderDetailModel> GetPSTReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        #endregion


        /// <summary>
        /// Get GST Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        List<GSTReportModel> GetGSTReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        #region [Get Skip Sale Report]
        /// <summary>
        /// Get Skip Sale Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        List<SkipSaleReportModel> GetSkipSaleReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        #endregion
        #region [Get Uber Sale Report]
        /// <summary>
        /// Get Uber Sale Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        List<UberSaleReportModel> GetUberSaleReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        #endregion
        #region [Get Doordash Sale Report]
        /// <summary>
        /// Get Doordash Sale Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        List<DoordashSaleReportModel> GetDoordashSaleReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        #endregion
        #region [Get Sales Comparison Report]
        /// <summary>
        /// Get Sales Comparison Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        List<SalesComparisonReportModel> GetSalesComparisonReport(int month, int year, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        #endregion
        #region [Get Company Report]
        /// <summary>
        /// Get Company Report
        /// </summary>
        /// <param name="siteCode"></param>
        /// <param name="companyName"></param>
        /// <returns></returns>
        List<CompanyReportModel> GetCompanyReport(string siteCode, string companyName);

        #endregion
        #region [Get Departmentwise Sales Comparison Report]
        /// <summary>
        /// Get Departmentwise Sales Comparison Report
        /// </summary>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        List<DepartmentWiseSalesComparisonReportModel> GetDepartmentwiseSalesComparisonReport(string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);

        #endregion

        #region [Get GST Payable Report]
        /// <summary>
        /// Get GST Payable Report
        /// </summary>
        /// <param name="reportType"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        List<GSTPayableReportModel> GetGSTPayableReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        #endregion
        /// <summary>
        /// Get Timesheet Report
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <param name="empId"></param>
        /// <returns></returns>
        TimesheetReportModel GetTimesheetReport(int companyId, string siteCode,
                             int year, int month, string empId = "");
        TimesheetReportModel GetEmpTimesheetReport(int companyId, string siteCode,int year, int month, string empId = "");
        List<DepartmentSalesReportModel> GetDepartmentSalesReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<PayrollReportModel> GetPayrollReport(int payrollCompanyId, int year, int month, string CompId = "", string empId = "");
        List<PayrollCompanyModel> GetCompanyForDropdown();
        List<SiteCompanyModel> GetSiteCompanyForDropdown();
        List<SiteCommonModel> GetSiteByCompanyNameForDropdown(string companyName = "");
        List<EmployeeModelDropdown> GetEmployeeFromClockin(int companyId=0, string siteCode="");
        List<EmployeeModelDropdown> GetEmployeeFromClockinNew(string siteCode,int month,int year);
        List<SiteCommonModel> GetSiteByCompanyId(int companyId=0);
        List<PhoneCardGiftCardSaleReportModel> GetPhoneCardGiftCardSaleReport(int reportType, int categorId = 0, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        string GetSiteNameByCode(string code);
        List<EODFileModel> GetEodFileLinksByDateSurveyShift(string saleType, DateTime dt, string SiteId);
        TimesheetReportModel GetSiteHoursReport(string siteCode,
                                int year = 0, int month = 0, string empId = "");
        List<CashReceivingReportModel> GetCashReceivingReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<SmokeMarginReportModel> GetSmokeMarginReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<InventoryReportModel> GetInventoryReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null,int ItemCategoryId=0,int StockPointID=0,int subcategory=0,string company="0");
        List<USDReceiveReportModel> GetUSDReceiveReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<LoanAccountReportModel> GetLoanAccountReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<BankReceiveReportModel> GetBankReceiveReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<BankRecReportModel> GetBankCashReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null, int id = 0,string OpeningBalance = "0");
        List<PnlReport> GetSitePnLReport(string siteCode, DateTime fromDate, DateTime toDate);
        List<SiteCommonModel> GetSiteByEmployeeAttendance(int companyId = 0, int year = 0, int month = 0);
        List<CreditCardRecReportModel> GetPendingCreditCardRecReport(string CrCardNm, DateTime? fromDate = null, DateTime? toDate = null);
        List<CreditCardRecReportModel> GetCreditCardRecReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<BankRecReportModel> GetBankRecReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<BankRecReportModel> GetPendingBankRecReport(ReportTypeEnum reportType, string siteCode = "", DateTime? fromDate = null, DateTime? toDate = null);
        List<AccountModel> GetAccountDropdown(string siteCode);
        List<AccountModel> GetCreditCardDropdown(string siteCode);
        List<CreditCardReportModel> GetCredirCardReport(ReportTypeEnum reportType, string CrCardNm = "", DateTime? fromDate = null, DateTime? toDate = null, int id = 0, string OpeningBalance = "0");
    }
}
