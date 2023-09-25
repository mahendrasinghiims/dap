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
        static IGSTPayable report;
        protected void Page_Load(object sender, EventArgs e) { report = new GSTPayableProvider(); }

        #region [Web Method - Get GST Payable Report]
        /// <summary>
        /// Get GST Payable Report
        /// </summary>
        /// <param name="company"></param>
        /// <param name="isMonthly"></param>
        /// <returns></returns>
        [WebMethod]
        public static string GetGSTPayableReport(string company, string paramName, bool isMonthly)
        {
            List<GSTPayableModel> lstGSTReport = report.GetGSTPayableReport(company, paramName, isMonthly);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstGSTReport);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
        #endregion
    }
}