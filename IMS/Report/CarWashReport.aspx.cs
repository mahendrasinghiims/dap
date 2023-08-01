using IMSCommon;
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
    public partial class CarWashReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        [WebMethod]
        public static string GetCarWashReport( DateTime? fromDate = null,DateTime ? toDate = null)
        {
            List<CarWashModel> lstCarwash = new ReportsProvider().GetCarWashReport(fromDate, toDate);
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