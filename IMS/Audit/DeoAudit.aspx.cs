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
    public partial class DeoAudit : System.Web.UI.Page
    {
        string sql = "";
        SqlDatabase db;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["mRoleID"] != null)
            {
                if (Session["mRoleID"].ToString() == "3")
                {
                    db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                    if (!IsPostBack)
                    {
                        if (Session["SId"] != null)
                        {
                            Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                            sql = "";
                            sql = "EXEC [dbo].[usp_GetAuditStatusForDEO]'" + Session["SId"].ToString() + "'";
                            DataSet ds = Query.ShowResult.FetchDataSet(sql);
                            BindSales(ds.Tables[0]);
                            BindTenderSales(ds.Tables[1]);
                            BindOtherSales(ds.Tables[2]);
                            BindInvoices(ds.Tables[3]);
                            BindFuelInvoices(ds.Tables[4]);
                            BindSettlement(ds.Tables[5]);
                            BindReturnInvoices(ds.Tables[6]);
                            BindCreditInvoice(ds.Tables[7]);
                            BindOtherCreditinvoice(ds.Tables[8]);
                            Session["AuditType"] = "deo";
                        }
                    }
                }
                else
                {
                    Response.Redirect("../Common/Dashboard.aspx");
                }
            }
            else
            {
                Response.Redirect("../Default.aspx");
            }
        }
        void BindSales(DataTable dt)
        {
            if (dt.Rows.Count > 0)
            {
                gvCS3.DataSource = dt;
                gvCS3.DataBind();
            }
        }
        void BindTenderSales(DataTable dt)
        {
            if (dt.Rows.Count > 0)
            {
                gvTender.DataSource = dt;
                gvTender.DataBind();
            }
        }
        void BindOtherSales(DataTable dt)
        {
            if (dt.Rows.Count > 0)
            {
                gvOtherSales.DataSource = dt;
                gvOtherSales.DataBind();
            }
        }
        void BindSettlement(DataTable dt)
        {
            if (dt.Rows.Count > 0)
            {
                gvsattlement.DataSource = dt;
                gvsattlement.DataBind();
            }
        }
        void BindInvoices(DataTable dt)
        {
            if (dt.Rows.Count > 0)
            {
                gvInvoice.DataSource = dt;
                gvInvoice.DataBind();
            }
        }
        void BindFuelInvoices(DataTable dt)
        {
            if (dt.Rows.Count > 0)
            {
                gvFuelInvoice.DataSource = dt;
                gvFuelInvoice.DataBind();
            }
        }
        void BindReturnInvoices(DataTable dt)
        {
            if (dt.Rows.Count > 0)
            {
                gvReturnInvoice.DataSource = dt;
                gvReturnInvoice.DataBind();
            }
        }
        void BindCreditInvoice(DataTable dt)
        {
            if (dt.Rows.Count > 0)
            {
                gvCreditInvoice.DataSource = dt;
                gvCreditInvoice.DataBind();
            }
        }

        void BindOtherCreditinvoice(DataTable dt)
        {
            if (dt.Rows.Count > 0)
            {
                gvOtherCreditinvoice.DataSource = dt;
                gvOtherCreditinvoice.DataBind();
            }
        }
    }
}