using IMSCommon;
using IMSCommon.Interfaces;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class GSTPayable : System.Web.UI.Page
    {

        static IReport report;
        static IGSTPayable gSTPayable;
        protected void Page_Load(object sender, EventArgs e)
        {
            report = new ReportsProvider();
            gSTPayable = new GSTPayableProvider();
        }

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
            // using sitecode as companyname
            ReportTypeEnum reportType = isMonthly == "False" ? ReportTypeEnum.GSTPayableQuaterlyReport : ReportTypeEnum.GSTPayableMonthlyReport;
            List<GSTPayableReportModel> lstGSTReport = report.GetGSTPayableReport(reportType, siteCode, fromDate, toDate);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstGSTReport);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion

        #region [Web Method - Get Payroll Company]
        /// <summary>
        /// Get Payroll Company
        /// </summary>
        /// <returns></returns>
        [WebMethod]
        public static string GetPayrollCompany()
        {
            List<CommonModel> lstPayrollCompany = new CommonProvider().GetPayrollCompany();
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstPayrollCompany);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion

        [WebMethod]
        public static string SaveUpdateGSTPayable(GSTPayableModel model)
        {
            string result = gSTPayable.SaveUpdateRecord(model);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
       
        [WebMethod]
        public static string GETGSTPayableID( string companyName, int month=0, string quarter = "")
        {
            decimal result = gSTPayable.GetGSTPayableID(companyName, month,quarter);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        [WebMethod]
        public static string GetGSTPayableListById(decimal id)
        {
            GSTPayableModel result = gSTPayable.GetGSTPayableListById(id);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        [WebMethod]
        public static string GetGSTPayableForGrid()
        {
            List<GSTPayableModel> lstGSTReport = gSTPayable.GetGSTPayableForGrid();
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstGSTReport);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
    }
}