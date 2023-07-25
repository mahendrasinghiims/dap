using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;

namespace IMS.EOD
{
    public partial class FuelStatus : System.Web.UI.Page
    {
        string sql = "", sqlno, sqlrelchk;
        SqlDatabase db;
        DataTable srch;
        string _siteId = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Session["mRoleID"] != null)
                { BindFuelSalesGrid(); }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        protected void btnView_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtStartDate.Text) && !string.IsNullOrEmpty(txtEndDate.Text))
            {
                DateTime firstDayOfMonth = Convert.ToDateTime(txtStartDate.Text);
                DateTime lastDayOfMonth = Convert.ToDateTime(txtEndDate.Text);
                _siteId = Session["SId"].ToString();
                List<SalesDocVoucherModel> fuelResult = new CommonProvider().GetSalesCountOnDashboard(firstDayOfMonth, lastDayOfMonth, _siteId, ItemCategoryEnum.Fuel);
                gvStatus.DataSource = fuelResult;
                gvStatus.DataBind();
            }
        }
        private void BindFuelSalesGrid()
        {
            DateTime date = DateTime.Now.Date;
            var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            txtEndDate.Text = lastDayOfMonth.ToString("dd-MMM-yyyy");
            txtStartDate.Text = firstDayOfMonth.ToString("dd-MMM-yyyy");
            _siteId = Session["SId"].ToString();
            List<SalesDocVoucherModel> fuelResult = new CommonProvider().GetSalesCountOnDashboard(firstDayOfMonth, lastDayOfMonth, _siteId, ItemCategoryEnum.Fuel);
            gvStatus.DataSource = fuelResult;
            gvStatus.DataBind();
        }
    }
}