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

namespace IMS.EOD
{
    public partial class usdreceivedetail : System.Web.UI.Page
    {
        private String sql;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Request.QueryString["dt"] != null)
                {
                    txtEntryDate.Text = Request.QueryString["dt"].ToString();
                    FillUberSaleList();
                    btnSubmit.Visible = false;
                }
                else
                {
                    if (Session["EODDt"] != null)
                        txtEntryDate.Text = Session["EODDt"].ToString();
                    else if (Session["DEODt"] != null)
                        txtEntryDate.Text = Session["DEODt"].ToString();
                    else
                        txtEntryDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                    FillUberSaleList();
                }
            }
                    
        }
        public void BindEODfile()
        {
            string SurveyShift = "EOD Reconciliation";
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksByDateSurveyShift(SurveyShift, Convert.ToDateTime(txtEntryDate.Text), Session["SId"].ToString());


            string saleType = "Bulloach";
            List<EODFileModel> result2 = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtEntryDate.Text), Session["SId"].ToString());

            string SkipSale = "SkipSale";
            List<EODFileModel> result3 = new SalesDocProvider().GetEodFileLinksByDate(SkipSale, Convert.ToDateTime(txtEntryDate.Text), Session["SId"].ToString());

            List<EODFileModel> combinedResult = result1.Concat(result2).Concat(result3).ToList();

            dlImg.DataSource = combinedResult;
            dlImg.DataBind();
        }
        private void FillUberSaleList()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_getusdReceive] '" + Session["SId"].ToString() + "','" + Convert.ToDateTime(txtEntryDate.Text).ToString("yyyy-MM-dd") + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {

                txtusdreceive.Text = dt.Rows[0]["USDReceived"].ToString();
                txtusdDeposit.Text = dt.Rows[0]["usdDeposit"].ToString();
                txtBalance.Text = dt.Rows[0]["Balance"].ToString();
                txtEntryDate.Text = dt.Rows[0]["TransactionDocDate"].ToString();
                txtRemark.Text = dt.Rows[0]["Remark"].ToString();
                txtTotalBalance.Text = dt.Rows[0]["TotalBalance"].ToString();
                ddlusd.SelectedItem.Value= dt.Rows[0]["USDStatus"].ToString();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtusdDeposit.Text != "" || txtusdreceive.Text != "" || ddlusd.SelectedValue != "")
                {
                    if (Session["EId"] != null)
                    {
                        sql = "";
                        sql = "EXEC [dbo].[usp_Insert_Update_usd_receive] '" + Session["SId"].ToString() + "','" + txtusdreceive.Text + "','" + txtusdDeposit.Text + "','" + txtBalance.Text + "','" + txtRemark.Text + "','" + Convert.ToDateTime(txtEntryDate.Text).ToString("yyyy-MM-dd") + "','"+ddlusd.SelectedItem+"'";
                        DataTable dt = Query.ShowResult.FetchDataTable(sql);
                        FillUberSaleList();
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Record saved successfully!');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Your session expired please login again!');", true);
                    }

                }
                else
                { ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Please enter all details !');", true); }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        
        protected void txtusdDeposit_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtusdDeposit.Text))
            {
                txtBalance.Text = (Convert.ToDecimal(txtusdreceive.Text) - Convert.ToDecimal(txtusdDeposit.Text)).ToString();
            }
        }

        protected void txtusdreceive_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtusdDeposit.Text))
            {
                txtBalance.Text = (Convert.ToDecimal(txtusdreceive.Text) - Convert.ToDecimal(txtusdDeposit.Text)).ToString();
            }
        }
    }
}