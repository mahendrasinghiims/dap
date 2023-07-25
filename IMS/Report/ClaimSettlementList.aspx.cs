using Data_Access;
using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Report
{
    public partial class ClaimSettlementList : System.Web.UI.Page
    {
        private String sql;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                FillShortageList();
            }
        }
        private void FillShortageList()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetShortageInvoiceSettlementList] '" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                grdShortageItem.DataSource = dt;
                grdShortageItem.DataBind();
            }
            //HighlightDuplicate(this.grdShortageItem);
        }
    }
}