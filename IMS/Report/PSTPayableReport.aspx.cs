using IMSCommon;
using IMSCommon.Interfaces;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;

namespace IMS.Report
{
    public partial class PSTPayableReport : System.Web.UI.Page
    {
        static IPSTPayable report;

        protected void Page_Load(object sender, EventArgs e)
        {
            report = new PSTPayableProvider();
        }

        [WebMethod]
        public static string GetPSTPayableReport(string company, string paramName, bool isMonthly)
        {
            if (report == null)
                report = new PSTPayableProvider();

            List<PSTPayableModel> result = report.GetPSTPayableReport(company, paramName, isMonthly);
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string jsonData = serializer.Serialize(result);
            HttpContext.Current.Response.ContentType = "application/json";
            return jsonData;
        }
    }
}
