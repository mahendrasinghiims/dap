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
    public partial class DoordashSale : System.Web.UI.Page
    {
        private String sql;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                FillDoordashSaleList();
                if (Session["DEODt"] != null)
                    txtEntryDate.Text = Session["DEODt"].ToString();
                else
                    txtEntryDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                BindEODfile();
            }
        }
        public void BindEODfile()
        {
            string SurveyShift = "SkipSale";
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksByDate(SurveyShift, Convert.ToDateTime(txtEntryDate.Text), Session["SId"].ToString());


            string saleType = "Bulloach";
            List<EODFileModel> result2 = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtEntryDate.Text), Session["SId"].ToString());
            List<EODFileModel> combinedResult = result1.Concat(result2).ToList();

            dlImg.DataSource = combinedResult;
            dlImg.DataBind();
        }
        private void FillDoordashSaleList()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_getDoordashSaleList] '" + Session["SId"].ToString() + "','"+ Convert.ToDateTime(Session["DEODt"].ToString()).ToString("yyyy-MM-dd") + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                //grdDoordashSalelist.DataSource = dt;
                //grdDoordashSalelist.DataBind();
                txtDoordashSaleportal.Text = dt.Rows[0]["DoordashSaleFromPortal"].ToString();
                txtDoordashSaleReco.Text = dt.Rows[0]["DoordashSalefromReconcillation"].ToString();
                txtDifference.Text = dt.Rows[0]["DoordashSaleDiff"].ToString();
                txtDoordashSettlement.Text = dt.Rows[0]["DoordashSettlement"].ToString();
                txtDiffInsettlement.Text = dt.Rows[0]["DiffSettlement"].ToString();
            }
        }

        protected void grdDoordashSalelist_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdDoordashSalelist.PageIndex = e.NewPageIndex;
            FillDoordashSaleList();
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtDoordashSaleReco.Text != "" || txtDoordashSaleportal.Text != "" || txtDoordashSettlement.Text != "")
                {

                    sql = "";
                    sql = "EXEC [dbo].[usp_InsertDoordashSale] '" + Session["SId"].ToString() + "'," + txtDoordashSaleReco.Text + "," + txtDoordashSaleportal.Text + "," + txtDifference.Text + "," + txtDoordashSettlement.Text + ",'" + txtDiffInsettlement.Text + "','" + Session["DEODt"].ToString() + "'";
                    DataTable dt = Query.ShowResult.FetchDataTable(sql);
                    FillDoordashSaleList();
                    //clear();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Record saved successfully!');", true);

                }
                else
                { ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Please enter all details !');", true); }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void txtDoordashSaleReco_TextChanged(object sender, EventArgs e)
        {
            txtDifference.Text = (Convert.ToDecimal(txtDoordashSaleportal.Text) - Convert.ToDecimal(txtDoordashSaleReco.Text)).ToString();
        }

        protected void txtDoordashSaleportal_TextChanged(object sender, EventArgs e)
        {
            txtDifference.Text = (Convert.ToDecimal(txtDoordashSaleportal.Text) - Convert.ToDecimal(txtDoordashSaleReco.Text)).ToString();
        }
        protected void txtDoordashSettlement_TextChanged(object sender, EventArgs e)
        {
            txtDiffInsettlement.Text = ((Convert.ToDouble(txtDoordashSaleportal.Text)) * .25 - Convert.ToDouble(txtDoordashSettlement.Text)).ToString();
        }
        private void clear()
        {
            txtDoordashSaleportal.Text = "0";
            txtDoordashSaleReco.Text = "0";
            txtDifference.Text = "0";
            txtDoordashSettlement.Text = "0";
            txtDiffInsettlement.Text = "0";
        }
    }
}
