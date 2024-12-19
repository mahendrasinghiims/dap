using Data_Access;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using PayrollDataAccess;

namespace IMS.Common
{
    public partial class PaperWorkStatus : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //BindPaperStatus();
            }
        }
        void BindPaperStatus()
        {
            string sql = "";
            sql = "EXEC [dbo].[usp_GetAuditPaperStatusList] '" + Session["SId"].ToString() + "','"+txtfromdate.Text+"','"+txttodate.Text+"'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvPaperStatus.DataSource = dt;
                gvPaperStatus.DataBind();
            }
        }
        protected void lnkSelect(object sender, System.Web.UI.WebControls.CommandEventArgs e)
        {
            DateTime TransactionDate = Convert.ToDateTime(e.CommandArgument.ToString());
            BindEntryStatus(TransactionDate);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ModalView", "<script>$('#myModal').modal('show');</script>", false);
        }
        void BindEntryStatus(DateTime TransactionDate)
        {
            string sql = "";
            sql = "EXEC [dbo].[usp_GetEntryStatus] '" + TransactionDate.ToString("yyyy-MM-dd") + "','" + Session["SId"].ToString() + "'";
            DataSet ds = Query.ShowResult.FetchDataSet(sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvEntryStatus.DataSource = ds.Tables[0];
                gvEntryStatus.DataBind();

            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                gvDeoEntryStatus.DataSource = ds.Tables[1];
                gvDeoEntryStatus.DataBind();

            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindPaperStatus();
        }
    }
}