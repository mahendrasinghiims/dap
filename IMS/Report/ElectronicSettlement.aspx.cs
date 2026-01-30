using IMSCommon;
using IMSCommon.Interfaces;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Report
{
    public partial class ElectronicSettlement : System.Web.UI.Page
    {
        static IReport report;
        protected void Page_Load(object sender, EventArgs e)
        {
            report = new ReportsProvider();
        }

        [WebMethod]
        public static string GetElectronicSettlementReport(string isMonthly, string siteCode, DateTime? fromDate = null, DateTime? toDate = null)
        {
            ReportTypeEnum reportType = isMonthly == "False" ? ReportTypeEnum.ElectronicSettlementDailyReport : ReportTypeEnum.ElectronicSettlementReport;
            List<TenderDetailParkModel> lstFuel = report.GetElectronicSettlementReport(reportType,siteCode, fromDate, toDate);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstFuel);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }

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