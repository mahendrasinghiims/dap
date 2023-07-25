using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;

namespace IMS.EOD
{
    public partial class BankDropsStatus : System.Web.UI.Page
    {
        string sql = "", sqlno, sqlrelchk;
        SqlDatabase db;
        DataTable srch;
        private static string _siteId = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["EId"] != null)
                {
                    BindBankDropGrid();
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }

        public void BindBankDropGrid()
        {
            DateTime date = DateTime.Now.Date;
            var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            _siteId = Session["SId"].ToString();
            List<BankDropModel> result = new BankDropProvider().GetBankDropDetailsForBankDropStatus(firstDayOfMonth, lastDayOfMonth, _siteId);
            gvStatus.DataSource = result;
            gvStatus.DataBind();
        }
    }
}