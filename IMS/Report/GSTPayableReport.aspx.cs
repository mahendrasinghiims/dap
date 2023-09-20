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
    public partial class GSTPayableReport : System.Web.UI.Page
    {
        static IReport report;
        protected void Page_Load(object sender, EventArgs e) { report = new ReportsProvider(); }

        #region [Web Method - Get GST Payable Report]
        /// <summary>
        /// Get GST Payable Report
        /// </summary>
        /// <param name="isMonthly"></param>
        /// <param name="siteCode"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        [WebMethod]
        public static string GetGSTPayableReport(string isMonthly, string siteCode, DateTime? fromDate = null, DateTime? toDate = null)
        {
            ReportTypeEnum reportType = isMonthly == "False" ? ReportTypeEnum.GSTPayableQuaterlyReport : ReportTypeEnum.GSTPayableMonthlyReport;
            List<GSTPayableReportModel> lstGSTReport = report.GetGSTPayableReport(reportType, siteCode, fromDate, toDate);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstGSTReport);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion
    }
}