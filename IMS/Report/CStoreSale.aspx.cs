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
    public partial class CStoreSale : System.Web.UI.Page
    {


        #region [Class Global Variable To Get Site Code]
        /// <summary>
        /// Class Global Variable To Get Site Code
        /// </summary>
        private string _SiteCode
        {
            get
            {
                return Session["SId"] == null ? string.Empty : Session["SId"].ToString();
            }
        }
        #endregion

        private static string staticSiteCode = string.Empty;

        static IReport report;
        protected void Page_Load(object sender, EventArgs e)
        {
            staticSiteCode = _SiteCode;
            report = new ReportsProvider();
        }


        [WebMethod]
        public static string GetCStoreSaleReport(DateTime? fromDate = null, DateTime? toDate = null)
        {
            List<CStoreReportModel> lstCarwash = report.GetCStoreSaleReport(staticSiteCode, fromDate, toDate);
            // Serialize the data into JSON format
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(lstCarwash);

            // Set the response content type to JSON
            HttpContext.Current.Response.ContentType = "application/json";

            // Write the JSON data to the response
            return jsonData;

        }
    }
}