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
    public partial class UnwantedFunctions : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["DEODt"] != null)
                {
                    Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                    if (Session["DEODt"] != null)
                        txtEntryDate.Text = Session["DEODt"].ToString();
                    else
                        txtEntryDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                    Filldata();
                }
                else if (Session["EODDt"] != null)
                {
                    Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                    if (Session["EODDt"] != null)
                        txtEntryDate.Text = Session["EODDt"].ToString();
                    else
                        txtEntryDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                    Filldata();
                }
                else
                {
                    Response.Redirect("../Default.aspx");
                }
                BindEODfile();
            }
        }
        public void BindEODfile()
        {
            string SurveyShift = "End Of Day Report";
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksByDateSurveyShift(SurveyShift, Convert.ToDateTime(txtEntryDate.Text), Session["SId"].ToString());
            dlImg.DataSource = result1;
            dlImg.DataBind();
        }
        private void Filldata()
        {
            string sql = "";
            sql = "EXEC [dbo].[usp_GetUnwantedFunction] '" + Convert.ToDateTime(txtEntryDate.Text).ToString("yyyy-MM-dd") + "','" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if(dt.Rows.Count>0)
            {
                txtUndoNoOfItems.Text = dt.Rows[0]["UndoNoOfItems"].ToString();
                txtUndoAmount.Text = dt.Rows[0]["UndoAmount"].ToString();
                txtvoidNoOfItems.Text = dt.Rows[0]["VoidNoOfItem"].ToString();
                txtVoidAmount.Text = dt.Rows[0]["VoidAmount"].ToString();
                txtClearNoOfItems.Text = dt.Rows[0]["ClearNoOfItem"].ToString();
                txtClearAmount.Text = dt.Rows[0]["ClearAmount"].ToString();
                txtNegativeNoOfItems.Text = dt.Rows[0]["NegativeNoOfItem"].ToString();
                txtNegativeAmount.Text = dt.Rows[0]["NegativeAmount"].ToString();
                txtDeleteNoOfItems.Text = dt.Rows[0]["DeleteNoOfitems"].ToString();
                txtDeletAmount.Text = dt.Rows[0]["DeleteAmount"].ToString();

                txtUndoRemark.Text = dt.Rows[0]["UndoRemark"].ToString();
                txtVoidRemark.Text = dt.Rows[0]["VoidRemark"].ToString();
                txtNegativeRemark.Text = dt.Rows[0]["NegativeRemark"].ToString();
                txtClearRemark.Text = dt.Rows[0]["ClearRemark"].ToString();
                txtDeleteRemark.Text = dt.Rows[0]["DeleteRemark"].ToString();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtUndoNoOfItems.Text != "" && txtUndoAmount.Text != "" && txtvoidNoOfItems.Text != "" && txtVoidAmount.Text != "" && txtNegativeNoOfItems.Text != "" && txtNegativeAmount.Text != "" && txtClearNoOfItems.Text != "" && txtClearAmount.Text != "" && txtDeleteNoOfItems.Text != "" && txtDeletAmount.Text != "")
                {
                    string sql = "";
                    sql = "EXEC [dbo].[usp_insertUnwantedFunction] '"+txtEntryDate.Text+"','" + Session["SId"].ToString() + "','Undo'," + txtUndoNoOfItems.Text + "," + txtUndoAmount.Text + ",'Void'," + txtvoidNoOfItems.Text + "," + txtVoidAmount.Text + ",'Clear','" + txtClearNoOfItems.Text + "','" + txtClearAmount.Text + "','Negative','" +txtNegativeNoOfItems.Text+ "','"+txtNegativeAmount.Text+ "','Delete','" + txtDeleteNoOfItems.Text + "','" + txtDeletAmount.Text + "','Remark','"+txtUndoRemark.Text+"','"+txtVoidRemark.Text+"','"+txtClearRemark.Text+"','"+txtNegativeRemark.Text+"','"+txtDeleteRemark.Text+"'";
                    DataTable dt = Query.ShowResult.FetchDataTable(sql);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Record saved successfully!');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('please fill all values!');", true);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}