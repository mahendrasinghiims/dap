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
using System.IO;

namespace IMS.Inventory
{
    public partial class WetStockEntry : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql; IDataReader DataReader = null;//IDataReader
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["EODDt"] != null)
                    txtDate.Text = Session["EODDt"].ToString();
                else
                    txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                BindWetStock();
                BindEODfile();
                DisableEnable();
            }
        }
        private void DisableEnable()
        {
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetCStoreStatus '" + txtDate.Text + "','" + Session["SId"].ToString() + "'");
            if (dtCon.Rows[0][0].ToString() != "0")
            {
                if (Session["mRoleID"].ToString() != "8")
                {
                    form.Style["pointer-events"] = "none";
                }
            }
        }
        public void BindEODfile()
        {
            string saleType = "WetStock";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            saleType = "Tank Variance";
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            var finalList = result.Concat(result1);
            dlImg.DataSource = finalList;
            dlImg.DataBind();
        }
        protected void gvWetStock_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "TSSaleDelete")
            {
                int WetStockId = Convert.ToInt32(e.CommandArgument);
                string sql = "";
                sql = "Update tbl_WetStock SET Active=0 WHERE WetStockId=" + WetStockId;
                bool row = Query.ShowResult.DMLanguage(sql);
                if (row == true)
                {
                    BindWetStock();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                    //BindEmployeeDoc(txtSiteCodeByVendor.Text);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Not Found !');", true);
            }
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                sql = "";
                sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='WetStockEntry' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
                DataReader = db.ExecuteReader(CommandType.Text, sql);
                if (DataReader.Read())
                {
                    arr.Add(DataReader.GetValue(5).ToString().Trim());
                    arr.Add(DataReader.GetValue(6).ToString().Trim());
                    arr.Add(DataReader.GetValue(7).ToString().Trim());
                    arr.Add(DataReader.GetValue(8).ToString().Trim());
                    arr.Add(DataReader.GetValue(9).ToString().Trim());
                    arr.Add(DataReader.GetValue(10).ToString().Trim());
                    arr.Add(DataReader.GetValue(14).ToString().Trim());
                    arr.Add(DataReader.GetValue(15).ToString().Trim());

                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Approval authority details not filled. Contact Administrator.');", true);
                    return;
                }
                TextBox txtEntryDate = (TextBox)gvWetStock.HeaderRow.FindControl("txtEntryDate");
                TextBox txtDiesel = (TextBox)gvWetStock.HeaderRow.FindControl("txtDiesel");
                TextBox txtRegularGasoline = (TextBox)gvWetStock.HeaderRow.FindControl("txtRegularGasoline");
                TextBox txtVPowerDiesel = (TextBox)gvWetStock.HeaderRow.FindControl("txtVPowerDiesel");
                TextBox txtVPowerGasoline = (TextBox)gvWetStock.HeaderRow.FindControl("txtVPowerGasoline");
                TextBox txtMidGradeGasoline = (TextBox)gvWetStock.HeaderRow.FindControl("txtMidGradeGasoline");
                TextBox txtAccumulation = (TextBox)gvWetStock.HeaderRow.FindControl("txtAccumulation");
                TextBox txtConsecutive = (TextBox)gvWetStock.HeaderRow.FindControl("txtConsecutive");
                TextBox txtRemark = (TextBox)gvWetStock.HeaderRow.FindControl("txtRemark");
                string LossGain = "N";
                //if (Convert.ToDecimal(txtDiesel.Text) >= 500 || Convert.ToDecimal(txtRegularGasoline.Text) >= 500 || Convert.ToDecimal(txtVPowerDiesel.Text) >= 500 || Convert.ToDecimal(txtVPowerGasoline.Text) >= 500 || Convert.ToDecimal(txtMidGradeGasoline.Text) >= 500)
                if (Convert.ToDecimal(txtDiesel.Text) >= 200 || Convert.ToDecimal(txtRegularGasoline.Text) >= 200 || Convert.ToDecimal(txtVPowerDiesel.Text) >= 200 || Convert.ToDecimal(txtVPowerGasoline.Text) >= 200 || Convert.ToDecimal(txtMidGradeGasoline.Text) >= 200)
                {
                    LossGain = "Y";
                }
                Query.ShowResult.DMLanguage("INSERT INTO [tbl_WetStock](EntryDate,Diesel,RegularGasoline,VPowerDiesel,VPowerGasoline,MidGradeGasoline,CreatedDate,Active,LossGain,Consecutive,Accumulation,Remark,SiteCode,CreatedBy,App1,App2,Status) VALUES('" + txtEntryDate.Text + "','" + txtDiesel.Text + "','" + txtRegularGasoline.Text + "','" + txtVPowerDiesel.Text + "','" + txtVPowerGasoline.Text + "','" + txtMidGradeGasoline.Text + "','" + System.DateTime.Now.ToString("yyyy-MM-dd") + "','1','" + LossGain + "','" + txtConsecutive.Text + "','" + txtAccumulation.Text + "','" + txtRemark.Text + "','" + Session["SId"].ToString() + "','" + Session["EId"].ToString() + "','" + arr[0].ToString() + "','" + arr[1].ToString() + "',0)");
                DataTable srch = Query.ShowResult.FetchDataTable("EXEC usp_GetWetStockList 1,'" + Session["SId"].ToString() + "'");
                if (srch != null)
                {
                    gvWetStock.DataSource = srch;
                    gvWetStock.DataBind();
                    srch.Dispose(); srch.Clear(); srch = null;
                }
                foreach (GridViewRow item in gvWetStock.Rows)
                {
                    if ((item.Cells[7].Text) == "Y")
                    {
                        item.Cells[7].ForeColor = System.Drawing.Color.Red;
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void BindWetStock()
        {
            DataTable srch = Query.ShowResult.FetchDataTable("EXEC usp_GetWetStockList 1 ,'" + Session["SId"].ToString() + "'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {

                    gvWetStock.DataSource = srch;
                    gvWetStock.DataBind();
                    foreach (GridViewRow item in gvWetStock.Rows)
                    {
                        if ((item.Cells[7].Text) == "Y")
                        {
                            item.Cells[7].ForeColor = System.Drawing.Color.Red;

                        }
                    }
                }
                else
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("WetStockId");
                    dt.Columns.Add("TEntryDate");
                    dt.Columns.Add("Diesel");
                    dt.Columns.Add("RegularGasoline");
                    dt.Columns.Add("VPowerDiesel");
                    dt.Columns.Add("VPowerGasoline");
                    dt.Columns.Add("MidGradeGasoline");
                    dt.Columns.Add("LossGain");
                    dt.Columns.Add("Consecutive");
                    dt.Columns.Add("Accumulation");
                    dt.Columns.Add("Remark");
                    dt.Rows.Add("1", "", "", "", "", "", "", "", "", "", "");
                    gvWetStock.DataSource = dt;
                    gvWetStock.DataBind();
                }
            }
            else
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("WetStockId");
                dt.Columns.Add("TEntryDate");
                dt.Columns.Add("Diesel");
                dt.Columns.Add("RegularGasoline");
                dt.Columns.Add("VPowerDiesel");
                dt.Columns.Add("VPowerGasoline");
                dt.Columns.Add("MidGradeGasoline");
                dt.Columns.Add("LossGain");
                dt.Columns.Add("Consecutive");
                dt.Columns.Add("Accumulation");
                dt.Columns.Add("Remark");
                dt.Rows.Add("1", "", "", "", "", "", "", "", "", "", "");
                gvWetStock.DataSource = dt;
                gvWetStock.DataBind();
            }
        }
    }
}