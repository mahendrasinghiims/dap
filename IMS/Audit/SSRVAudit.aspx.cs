using Data_Access;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace IMS.Audit
{
    public partial class SSRVAudit : System.Web.UI.Page
    {
        string sql = "";
        SqlDatabase db;
        DataTable srch;
        DateTime _StartDate, _EndDate;
        private static DateTime _sessionEntryDate;
        private static string _StrSessionEntryDate;
        private static string _siteId = "";
        private int _MorningFuelSurvey = 0;
        private int _EveningFuelSurvey = 0;
        decimal ConsolidateId = 0M;
        CommonModel model = new CommonModel();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["mRoleID"]!=null && Session["mRoleID"].ToString() == "3")
            {
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (!IsPostBack)
                {
                    Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                    sql = "";
                    sql = "EXEC [dbo].[usp_GetAuditStatus] '"+ Session["SId"].ToString()+ "'";
                    DataSet ds = Query.ShowResult.FetchDataSet(sql);
                    BindBankPayOut(ds.Tables[1]);
                    BindCashPayOut(ds.Tables[0]);
                    BindPhysicalInventory(ds.Tables[2]);
                    BindInvoiceList(ds.Tables[3]);
                    BindOtherInventory(ds.Tables[4]);
                    BindMiscDocument(ds.Tables[5]);
                    Session["AuditType"] = "ssvr";
                    if(PreviousPage!=null && PreviousPage.IsCrossPagePostBack)
                    {

                    }
                }
            }
            else
            {
                Response.Redirect("../Common/Dashboard.aspx");
            }
        }
        void BindBankPayOut(DataTable dt)
        {
            if (dt.Rows.Count > 0)
            {
                gvCS2.DataSource = dt;
                gvCS2.DataBind();
            }
        }
        void BindCashPayOut(DataTable dt)
        {
            if (dt.Rows.Count > 0)
            {
                gvCS3.DataSource = dt;
                gvCS3.DataBind();
            }
        }
        void BindPhysicalInventory(DataTable dt)
        {
            if (dt.Rows.Count > 0)
            {
                gvPhysicalInventory.DataSource = dt;
                gvPhysicalInventory.DataBind();
            }
        }
        void BindInvoiceList(DataTable dt)
        {
            if (dt.Rows.Count > 0)
            {
                gvInvoiceList.DataSource = dt;
                gvInvoiceList.DataBind();
            }
        }
        void BindOtherInventory(DataTable dt)
        {
            if (dt.Rows.Count > 0)
            {
                gvOtherInventory.DataSource = dt;
                gvOtherInventory.DataBind();
            }
        }
        void BindMiscDocument(DataTable dt)
        {
            if (dt.Rows.Count > 0)
            {
                gvMiscDocument.DataSource = dt;
                gvMiscDocument.DataBind();
            }
        }
    }
}