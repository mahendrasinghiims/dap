using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Data_Access;
using System.IO;

namespace IMS.EOD
{
    public partial class SettledClaimReport : System.Web.UI.Page
    {
        private SqlDatabase db;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["mRoleID"] != null)
            {
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (!IsPostBack)
                {
                    Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");

                }
            }
            else { Response.Redirect("../default.aspx"); }
        }
        private void BindGridview()
        {
            string sql = "EXEC Usp_GetSettledInvoiceReport '" + txtFromDate.Text + "','" + txtTodate.Text + "','" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvReturnInventory.DataSource = dt;
                gvReturnInventory.DataBind();
            }
        }
        protected void btnInvAttach_Click(object sender, EventArgs e)
        {
            BindGridview();
        }

        protected void gvReturnInventory_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvReturnInventory.PageIndex = e.NewPageIndex;
            BindGridview();
        }

    }
}