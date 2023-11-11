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
    public partial class SkipSale : System.Web.UI.Page
    {
        private String sql;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["dt"] != null && Request.QueryString["sid"] != null)
                {
                    string param1Value = Request.QueryString["dt"];
                    string param2Value = Request.QueryString["sid"];
                    Session["DEODt"] = Convert.ToDateTime(param1Value).ToString("yyyy-MM-dd");
                    Session["SId"] = param2Value;
                    FillSkipSaleList(); 
                    bool shouldHideButton = true; // Replace with your condition

                    // Hide the button based on the condition
                    btnSubmit.Visible = !shouldHideButton;

                }

                if (Session["DEODt"] != null)
                {
                    Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                    FillSkipSaleList();
                }
                else
                {
                    Response.Redirect("../Default.aspx");
                }
                if (Session["DEODt"] != null)
                    txtEntryDate.Text = Session["DEODt"].ToString();
                else
                    txtEntryDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                BindEODfile();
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
        private void FillSkipSaleList()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_getSkipSaleList] '" + Session["SId"].ToString() + "','" + Convert.ToDateTime(Session["DEODt"].ToString()).ToString("yyyy-MM-dd") + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                
                txtSkipSale.Text = dt.Rows[0]["SkipSale"].ToString();
                txtBottleDeposit.Text = dt.Rows[0]["BottleDeposit"].ToString();
                txtDifference.Text = dt.Rows[0]["Difference"].ToString();
                txtTotal.Text = dt.Rows[0]["Total"].ToString();
                txtTotalRefund.Text = dt.Rows[0]["TotalRefund"].ToString();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtBottleDeposit.Text != "" || txtSkipSale.Text != "" || txtTotalRefund.Text != "")
                {
                    if (Session["EId"] != null)
                    {
                        sql = "";
                        sql = "EXEC [dbo].[usp_InsertSkipSale] '" + Session["SId"].ToString() + "'," + txtSkipSale.Text + "," + txtBottleDeposit.Text + "," + txtTotal.Text + "," + txtTotalRefund.Text + ",'" + txtDifference.Text + "','" + Convert.ToDateTime(txtEntryDate.Text).ToString("yyyy-MM-dd") + "','" + Session["EId"].ToString() + "'";
                        DataTable dt = Query.ShowResult.FetchDataTable(sql);
                        FillSkipSaleList();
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

        protected void txtSkipSale_TextChanged(object sender, EventArgs e)
        {
            if (txtBottleDeposit.Text != "" || txtSkipSale.Text != "")
            {
                txtTotal.Text = (Convert.ToDecimal(txtSkipSale.Text) + Convert.ToDecimal(txtBottleDeposit.Text)).ToString();
            }
            if (!string.IsNullOrEmpty(txtDifference.Text))
            {
                txtDifference.Text = (Convert.ToDecimal(txtTotalRefund.Text) - Convert.ToDecimal(txtTotal.Text)).ToString();
            }
        }
        protected void txtTotalRefund_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtDifference.Text))
            {
                txtDifference.Text = (Convert.ToDecimal(txtTotalRefund.Text) - Convert.ToDecimal(txtTotal.Text)).ToString();
            }
        }

        protected void txtBottleDeposit_TextChanged(object sender, EventArgs e)
        {
            if (txtBottleDeposit.Text != "" || txtSkipSale.Text != "")
            {
                txtTotal.Text = (Convert.ToDecimal(txtSkipSale.Text) + Convert.ToDecimal(txtBottleDeposit.Text)).ToString();
            }
            if (!string.IsNullOrEmpty(txtDifference.Text))
            {
                txtDifference.Text = (Convert.ToDecimal(txtTotalRefund.Text) - Convert.ToDecimal(txtTotal.Text)).ToString();
            }
        }
    }
}