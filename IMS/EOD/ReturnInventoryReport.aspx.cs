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
    public partial class ReturnInventoryReport : System.Web.UI.Page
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
            string sql = "EXEC Usp_GetReturnInventoryReport '" + txtFromDate.Text + "','" + txtTodate.Text + "','"+Session["SId"].ToString()+"'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvReturnInventory.DataSource = dt;
                gvReturnInventory.DataBind();
            }
            else
            {
                //gvReturnInventory.DataSource = dt;
                //gvReturnInventory.DataBind();
                dt.Dispose(); dt.Clear(); dt = null;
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

        protected void gvReturnInventory_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int Group = Convert.ToInt32(e.Row.Cells[14].Text);
                if (Group == 1)
                {
                    e.Row.BackColor = System.Drawing.Color.Red;
                }
                if (Group == 2)
                {
                    e.Row.BackColor = System.Drawing.Color.Green;
                }
                if (Group == 3)
                {
                    e.Row.BackColor = System.Drawing.Color.Pink;
                }
                if (Group == 0)
                {
                    e.Row.BackColor = System.Drawing.Color.DarkSlateGray;
                }
            }
        }
    }
}