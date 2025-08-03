using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Data_Access;
using System.Collections.Generic;

namespace IMS.EOD
{
    public partial class LottoVarianceReport : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;//IDataReader
        bool _flag = false;
        static decimal PhysicalInventoryID = 0M;
        static private int _CategoryId = 0;
        private string companyId, siteId, _EmployeeId = string.Empty;

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            FillGrid();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    FillGrid();
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        private void FillGrid()
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetLottoVarianceReport '" + Session["SId"].ToString() + "','" + txtDateFrom.Text + "','" + txtToDate.Text + "'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt.Rows.Count > 0)
                {
                    gvFrontendTobaccoInventory.DataSource = dt;
                    gvFrontendTobaccoInventory.DataBind();
                }

            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}