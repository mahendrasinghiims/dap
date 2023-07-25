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

namespace IMS.Audit
{
    public partial class AuditShortageInvoice : System.Web.UI.Page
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
            sql = "EXEC [dbo].[usp_GetShortageList] '" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                grdShortageItem.DataSource = dt;
                grdShortageItem.DataBind();
            }
        }
        protected void grdShortageItem_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "select")
                {
                    string[] InvoiceDetailId = e.CommandArgument.ToString().Split(new char[] { ',' });
                    int InvoiceDetailsId = Convert.ToInt32(InvoiceDetailId[0]);
                    sql = "";
                    sql = "EXEC [dbo].[usp_GetShortageInvoiceDetails] '" + InvoiceDetailsId + "','" + Session["SId"].ToString() + "'";
                    DataTable dt = Query.ShowResult.FetchDataTable(sql);
                    if (dt.Rows.Count > 0)
                    {
                        txtinvoiveNo.Text = dt.Rows[0]["InvoiceNo"].ToString();
                        txtOrderedQty.Text = dt.Rows[0]["Qty"].ToString();
                        txtReceivedQty.Text = dt.Rows[0]["RecievedQty"].ToString();
                        txtShortQty.Text = (Convert.ToDecimal(txtOrderedQty.Text) - Convert.ToDecimal(txtReceivedQty.Text)).ToString();
                        pk_InvoiceDetailID.Value = InvoiceDetailId[0];
                        PK_InvoiceId.Value = InvoiceDetailId[1];
                        //txtinvoiveNo.Text = dt.Rows[0]["InvoiceNo"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void txtGST_TextChanged(object sender, EventArgs e)
        {
            txtTotalAmt.Text = ((Convert.ToDecimal(txtShortQty.Text) * Convert.ToDecimal(txtItemRate.Text)) + Convert.ToDecimal(txtGST.Text)).ToString();
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                sql = "";
                sql = "EXEC [dbo].[usp_InsertInvoiceShortageTwo] " + pk_InvoiceDetailID.Value + "," + PK_InvoiceId.Value + "," + txtShortQty.Text + "," + txtItemRate.Text + "," + txtGST.Text + "," + txtTotalAmt.Text + ",'" + txtClaimNo.Text + "','" + txtClaimDate.Text + "'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt.Rows.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Record saved successfully!');", true);
                    return;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}