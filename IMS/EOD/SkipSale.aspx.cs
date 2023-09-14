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
            List<EODFileModel> combinedResult = result1.Concat(result2).ToList();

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
                //grdSkipSalelist.DataSource = dt;
                //grdSkipSalelist.DataBind();
                txtSkipSaleportal.Text = dt.Rows[0]["SkipSaleFromPortal"].ToString();
                txtSkipSaleReco.Text = dt.Rows[0]["SkipSalefromReconcillation"].ToString();
                txtDifference.Text = dt.Rows[0]["SkipSaleDiff"].ToString();
                txtSkipSettlement.Text = dt.Rows[0]["SkipSettlement"].ToString();
                txtDiffInsettlement.Text = dt.Rows[0]["DiffSettlement"].ToString();
            }
        }

        protected void grdSkipSalelist_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdSkipSalelist.PageIndex = e.NewPageIndex;
            FillSkipSaleList();
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtSkipSaleReco.Text != "" || txtSkipSaleportal.Text != "" || txtSkipSettlement.Text != "")
                {

                    sql = "";
                    sql = "EXEC [dbo].[usp_InsertSkipSale] '" + Session["SId"].ToString() + "'," + txtSkipSaleReco.Text + "," + txtSkipSaleportal.Text + "," + txtDifference.Text + "," + txtSkipSettlement.Text + ",'" + txtDiffInsettlement.Text + "','" + Session["DEODt"].ToString() + "','"+ Session["EId"].ToString() + "'";
                    DataTable dt = Query.ShowResult.FetchDataTable(sql);
                    FillSkipSaleList();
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

        protected void txtSkipSaleReco_TextChanged(object sender, EventArgs e)
        {
            txtDifference.Text = (Convert.ToDecimal(txtSkipSaleportal.Text) - Convert.ToDecimal(txtSkipSaleReco.Text)).ToString();
        }

        protected void txtSkipSaleportal_TextChanged(object sender, EventArgs e)
        {
            txtDifference.Text = (Convert.ToDecimal(txtSkipSaleportal.Text) - Convert.ToDecimal(txtSkipSaleReco.Text)).ToString();
        }
        protected void txtSkipSettlement_TextChanged(object sender, EventArgs e)
        {
            txtDiffInsettlement.Text = ((Convert.ToDouble(txtSkipSaleportal.Text)) * .25 - Convert.ToDouble(txtSkipSettlement.Text)).ToString();
        }
        private void clear()
        {
            txtSkipSaleportal.Text = "0";
            txtSkipSaleReco.Text = "0";
            txtDifference.Text = "0";
            txtSkipSettlement.Text = "0";
            txtDiffInsettlement.Text = "0";
        }
    }
}