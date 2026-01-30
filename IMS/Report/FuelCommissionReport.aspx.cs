
#region [ Namepsaces ]

using IMSCommon;
using IMSCommon.Interfaces;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;

#endregion

namespace IMS.Report
{
    public partial class FuelCommissionReport : System.Web.UI.Page
    {
        static IReport report;
        protected void Page_Load(object sender, EventArgs e)
        {
            report = new ReportsProvider();
        }


        #region [Web Method - Get Fuel Commission Report]
        /// <summary>
        /// Get Fuel Commission Report
        /// </summary>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        [WebMethod]
        public static string GetFuelCommissionReport(string isMonthly, string siteCode, DateTime? fromDate = null, DateTime? toDate = null)
        {
            ReportTypeEnum reportType = isMonthly == "False" ? ReportTypeEnum.FCDailyReport : ReportTypeEnum.FCMonthlyReport;
            List<FuelCommissionReportModel> lstFuelCommissionReport = report.GetFuelCommissionReport(reportType, siteCode, fromDate, toDate);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstFuelCommissionReport);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion


        #region [Web Method - Get Payroll Companies For Dropdown]
        /// <summary>
        /// Get Company For Dropdown
        /// </summary>
        /// <param name="isMonthly"></param>
        /// <param name="siteCode"></param>
        /// <param name="companyName"></param>
        /// <param name="year"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        [WebMethod]
        public static string GetCompanyForDropdown()
        {
            List<SiteCompanyModel> result = report.GetSiteCompanyForDropdown();
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion

        #region [Get Site By CompanyName For Dropdown]
        /// <summary>
        /// Get Site By CompanyName For Dropdown
        /// </summary>
        /// <param name="companyName"></param>
        /// <returns></returns>
        [WebMethod]
        public static string GetSiteByCompanyNameForDropdown(string companyName = "")
        {
            List<SiteCommonModel> result = report.GetSiteByCompanyNameForDropdown(companyName);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion
    }
}