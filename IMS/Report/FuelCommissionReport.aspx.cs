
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
            StoredProcedureType storedProcedureType = isMonthly == "False" ? StoredProcedureType.Daily : StoredProcedureType.Mothly;
            List<FuelCommissionReportModel> lstFuelCommissionReport = report.GetFuelCommissionReport(storedProcedureType, siteCode, fromDate, toDate);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstFuelCommissionReport);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion
    }
}