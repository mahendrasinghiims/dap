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
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Audit
{
    public partial class AuditFuelInvoiceEntry : System.Web.UI.Page
    {
        String sql;
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        static decimal FuelEntryNo = 0M;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                DataTable srch = Query.ShowResult.FetchDataTable("EXEC Usp_GetFuelList");
                if (srch != null)
                {
                    ddlFuel.DataSource = srch;
                    ddlFuel.DataValueField = "Pk_ItemId";
                    ddlFuel.DataTextField = "Item";
                    ddlFuel.DataBind();
                    //txtEntryNo.Text = DateTime.Now.ToString("yyMMddHHmmssff");
                }
                if (Session["DEODt"] != null)
                    txtDate.Text = Session["DEODt"].ToString();
                else
                {
                    if (Request.QueryString["Date"] != null)
                    {
                        txtDate.Text = Request.QueryString["Date"].ToString();
                    }
                    else
                        txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                }
                FuelEntryNo = Convert.ToDecimal(Request.QueryString["vid"].ToString());
                BindEODfile();
                FillFuelInvoice();
                GetCurrentStatusOfTransaction();
                FillConversation();
            }
        }
        private void FillFuelInvoice()
        {
            try
            {
                DataTable dt = Query.ShowResult.FetchDataTable("EXEC usp_GetFuelInvoiceList " + FuelEntryNo + ",'" + Session["SId"].ToString() + "'");
                if (dt.Rows.Count > 0)
                {
                    gvFuelInvoiceItemList.DataSource = dt;
                    gvFuelInvoiceItemList.DataBind();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public void BindEODfile()
        {
            string saleType = "Delivery";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            dlImg.DataSource = result;
            dlImg.DataBind();
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (GridViewRow rw in gvInvoiceEntryList.Rows)
                {
                    HiddenField hdfPk_ItemId = (HiddenField)rw.FindControl("hdfItemId");//itemId

                    Query.ShowResult.DMLanguage("EXEC Usp_UpdateFuelInvoiceEntry " + hdfPk_ItemId.Value + ",'" + rw.Cells[1].Text + "','" + Convert.ToDecimal(rw.Cells[2].Text) + "','" + Convert.ToDecimal(rw.Cells[3].Text) + "','" + Convert.ToDecimal(rw.Cells[4].Text) + "','" + Convert.ToDecimal(rw.Cells[5].Text) + "','" + txtEntryNo.Text + "','" + txtDate.Text + "','" + Session["SId"].ToString() + "','" + Session["EId"].ToString() + "'");
                }
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Fuel Invoice Entry Successfully Added');", true);
                return;
            }
            catch (Exception)
            {

                throw;
            }
        }
        protected void txtPrice_Rate_TextChanged(object sender, EventArgs e)
        {
            txtAmount.Text = (Convert.ToDecimal(txtNetVolume.Text) * Convert.ToDecimal(txtPrice_Rate.Text)).ToString("0.00");
        }
        protected void txtFreight_Rate_TextChanged(object sender, EventArgs e)
        {
            txtFreight_Rate_Amount.Text = (Convert.ToDecimal(txtNetVolume.Text) * Convert.ToDecimal(txtFreight_Rate.Text)).ToString("0.00");
            txtSub_Total_Price.Text = (Convert.ToDecimal(txtPrice_Rate.Text) + Convert.ToDecimal(txtFreight_Rate.Text)).ToString("0.00000");
            txtSub_Total_PriceRate_Amount.Text = (Convert.ToDecimal(txtAmount.Text) + Convert.ToDecimal(txtFreight_Rate_Amount.Text)).ToString("0.00");
        }
        protected void txt_PROVINCIAL_FUEL_TAX_TextChanged(object sender, EventArgs e)
        {
            txt_PROVINCIAL_FUEL_TAX_Amount.Text = (Convert.ToDecimal(txtNetVolume.Text) * Convert.ToDecimal(txt_PROVINCIAL_FUEL_TAX.Text)).ToString("0.00");
        }
        protected void txt_FEDERAL_EXCISE_TAX_TextChanged(object sender, EventArgs e)
        {
            txt_FEDERAL_EXCISE_TAX_Amount.Text = (Convert.ToDecimal(txtNetVolume.Text) * Convert.ToDecimal(txt_FEDERAL_EXCISE_TAX.Text)).ToString("0.00");
        }
        protected void txt_CARBON_Tax_TextChanged(object sender, EventArgs e)
        {
            txt_CARBON_Tax_Amount.Text = (Convert.ToDecimal(txtNetVolume.Text) * Convert.ToDecimal(txt_CARBON_Tax.Text)).ToString("0.00");

            txt_Sub_Total_Gst_Amount.Text = (Convert.ToDecimal(txtSub_Total_PriceRate_Amount.Text) + Convert.ToDecimal(txt_PROVINCIAL_FUEL_TAX_Amount.Text) + Convert.ToDecimal(txt_FEDERAL_EXCISE_TAX_Amount.Text) + Convert.ToDecimal(txt_CARBON_Tax_Amount.Text)).ToString("0.00");
            txt_Sub_Total_Gst_Price.Text = (Convert.ToDecimal(txtSub_Total_Price.Text) + Convert.ToDecimal(txt_PROVINCIAL_FUEL_TAX.Text) + Convert.ToDecimal(txt_FEDERAL_EXCISE_TAX.Text) + Convert.ToDecimal(txt_CARBON_Tax.Text)).ToString("0.00000");
        }
        protected void txtGST_HST_TextChanged(object sender, EventArgs e)
        {
            txtGST_HST_Amount.Text = (Convert.ToDecimal(txtNetVolume.Text) * Convert.ToDecimal(txtGST_HST_Price.Text)).ToString("0.00");
            txtProduct_Total_Price.Text = (Convert.ToDecimal(txt_Sub_Total_Gst_Price.Text) + Convert.ToDecimal(txtGST_HST_Price.Text)).ToString("0.00000");
            txtProduct_Total_Amount.Text = (Convert.ToDecimal(txt_Sub_Total_Gst_Amount.Text) + Convert.ToDecimal(txtGST_HST_Amount.Text)).ToString("0.00");
        }
        private void FillTable()
        {
            try
            {
                txtEntryNo.Text = DateTime.Now.ToString("yyMMddHHmmssff");
                DataTable dt = new DataTable();
                if (ViewState["dt"] == null)
                {
                    dt.Columns.Add("PkItem");
                    dt.Columns.Add("ItemDesc");
                    dt.Columns.Add("GrossVolume");
                    dt.Columns.Add("NetVolume");
                    dt.Columns.Add("Price");
                    dt.Columns.Add("Amount");
                    dt.Columns.Add("FuelInvoiceID");
                    dt.Rows.Add(ddlFuel.SelectedValue, ddlFuel.SelectedItem, txtFuelGrossVolume.Text, txtNetVolume.Text, txtPrice_Rate.Text, txtAmount.Text, hf1.Value);
                    dt.Rows.Add(ddlFuel.SelectedValue, lblFreight.Text, 0, 0, txtFreight_Rate.Text, txtFreight_Rate_Amount.Text, hf2.Value);
                    dt.Rows.Add(ddlFuel.SelectedValue, lblSubTotalPrice.Text, 0, 0, txtSub_Total_Price.Text, txtSub_Total_PriceRate_Amount.Text, hf3.Value);
                    dt.Rows.Add(ddlFuel.SelectedValue, lblPROVINCIALFUELTAX.Text, 0, 0, txtProduct_Total_Price.Text, txt_PROVINCIAL_FUEL_TAX_Amount.Text, hf4.Value);
                    dt.Rows.Add(ddlFuel.SelectedValue, lblFEDERALEXCISETAX.Text, 0, 0, txt_FEDERAL_EXCISE_TAX.Text, txt_FEDERAL_EXCISE_TAX_Amount.Text, hf5.Value);
                    dt.Rows.Add(ddlFuel.SelectedValue, lblCARBONTAX_LEVY.Text, 0, 0, txt_CARBON_Tax.Text, txt_CARBON_Tax_Amount.Text, hf6.Value);
                    dt.Rows.Add(ddlFuel.SelectedValue, lblSubTotalGST.Text, 0, 0, txt_Sub_Total_Gst_Price.Text, txt_Sub_Total_Gst_Amount.Text, hf7.Value);
                    dt.Rows.Add(ddlFuel.SelectedValue, lblGST_HST.Text, 0, 0, txtGST_HST_Price.Text, txtGST_HST_Amount.Text, hf8.Value);
                    dt.Rows.Add(ddlFuel.SelectedValue, lblProductTotal.Text, 0, 0, txtProduct_Total_Price.Text, txtProduct_Total_Amount.Text, hf9.Value);
                    dt.Rows.Add(ddlFuel.SelectedValue, lblTotalGST_HST.Text, 0, 0, 0, txtTotal_GST_HST.Text, hf10.Value);
                    dt.Rows.Add(ddlFuel.SelectedValue, lblInvoiceTotal.Text, 0, 0, 0, txtInvoice_Total.Text, hf11.Value);
                    ViewState["dt"] = dt;
                }
                else
                {
                    dt = (DataTable)ViewState["dt"];
                    dt.Rows.Add(ddlFuel.SelectedValue, ddlFuel.SelectedItem, txtFuelGrossVolume.Text, txtNetVolume.Text, txtPrice_Rate.Text, txtAmount.Text, hf1.Value);
                    dt.Rows.Add(ddlFuel.SelectedValue, lblFreight.Text, 0, 0, txtFreight_Rate.Text, txtFreight_Rate_Amount.Text, hf2.Value);
                    dt.Rows.Add(ddlFuel.SelectedValue, lblSubTotalPrice.Text, 0, 0, txtSub_Total_Price.Text, txtSub_Total_PriceRate_Amount.Text, hf3.Value);
                    dt.Rows.Add(ddlFuel.SelectedValue, lblPROVINCIALFUELTAX.Text, 0, 0, txtProduct_Total_Price.Text, txt_PROVINCIAL_FUEL_TAX_Amount.Text, hf4.Value);
                    dt.Rows.Add(ddlFuel.SelectedValue, lblFEDERALEXCISETAX.Text, 0, 0, txt_FEDERAL_EXCISE_TAX.Text, txt_FEDERAL_EXCISE_TAX_Amount.Text, hf5.Value);
                    dt.Rows.Add(ddlFuel.SelectedValue, lblCARBONTAX_LEVY.Text, 0, 0, txt_CARBON_Tax.Text, txt_CARBON_Tax_Amount.Text, hf6.Value);
                    dt.Rows.Add(ddlFuel.SelectedValue, lblSubTotalGST.Text, 0, 0, txt_Sub_Total_Gst_Price.Text, txt_Sub_Total_Gst_Amount.Text, hf7.Value);
                    dt.Rows.Add(ddlFuel.SelectedValue, lblGST_HST.Text, 0, 0, txtGST_HST_Price.Text, txtGST_HST_Amount.Text, hf8.Value);
                    dt.Rows.Add(ddlFuel.SelectedValue, lblProductTotal.Text, 0, 0, txtProduct_Total_Price.Text, txtProduct_Total_Amount.Text, hf9.Value);
                    dt.Rows.Add(ddlFuel.SelectedValue, lblTotalGST_HST.Text, 0, 0, 0, txtTotal_GST_HST.Text, hf10.Value);
                    dt.Rows.Add(ddlFuel.SelectedValue, lblInvoiceTotal.Text, 0, 0, 0, txtInvoice_Total.Text, hf11.Value);
                    ViewState["dt"] = dt;
                }
                gvInvoiceEntryList.DataSource = dt;
                gvInvoiceEntryList.DataBind();

                foreach (Control item in Page.Form.FindControl("ContentPlaceHolder1").Controls)
                {
                    if (item is TextBox)
                    {
                        ((TextBox)item).Text = string.Empty;
                    }
                }
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Fuel Invoice Entry Successfully Added');", true);
                return;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            btnSubmit.Visible = true;
            FillTable();
        }
        protected void btnApproved_Click(object sender, EventArgs e)
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                if (Session["mRoleID"].ToString() == "3") // For Auditor Role
                {
                    sql = "update tbl_FuelInvoiceEntry set IsReturn=0,App1Comment='" + txtApp1.Text + "', Status=3,IsApproved=1,App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  FuelEntryNo=" + FuelEntryNo;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update tbl_FuelInvoiceEntry set IsReturn=0,App2Comment='" + txtApp2.Text + "', Status=3,IsApproved=1,App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  FuelEntryNo=" + FuelEntryNo;
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "FISE", Session["EID"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Fuel Invoice Entry is approved.');", true);
                btnApproved.Visible = false;
                btnReturn.Visible = false;

            }
            catch (Exception ex)
            {

                tran.Rollback();
                contran.Close();
            }
        }

        protected void btnReturn_Click(object sender, EventArgs e)
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                if (Session["mRoleID"].ToString() == "3") // For Auditor Role
                {
                    sql = "update tbl_FuelInvoiceEntry set IsReturn=1,App1Comment='" + txtApp1.Text.Trim() + "',App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  FuelEntryNo='" + FuelEntryNo + "'";
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update tbl_FuelInvoiceEntry set IsReturn=1,App2Comment='" + txtApp2.Text.Trim() + "',App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  FuelEntryNo='" + FuelEntryNo + "'";
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "FISE", Session["EID"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Fuel Invoice Entry is returned back to initiator.');", true);
                btnApproved.Visible = false;
                btnReturn.Visible = false;

            }
            catch
            {
                tran.Rollback();
                contran.Close();
            }


        }

        protected void btnForwardToManagement_Click(object sender, EventArgs e)
        {
            //if (ddlForwardTo.SelectedIndex > 0 && txtInit.Text != "")
            //{
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                sql = "update tbl_FuelInvoiceEntry set IsReturn=0,App1Comment='" + txtApp1.Text + "', Status=2 where  FuelEntryNo=" + FuelEntryNo;
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(2, "FISE", Session["EID"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Fuel Invoice Entry is forward to next level.');", true);
                btnApproved.Visible = false;
                btnReturn.Visible = false;

            }
            catch (Exception ex)
            {

                tran.Rollback();
                contran.Close();
            }
            //}
            //else
            //{
            //    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please select forward to and enter remark');", true);
            //}
        }
        private void InsertConversation(int Status, string FlowType, string ForwardedBy)
        {
            try
            {
                sql = "";
                sql = "SELECT ForwardedTo FROM Tbl_AuditFlow WHERE FlowType='" + FlowType + "' AND ForwardedBy='" + ForwardedBy + "' and AuditStatus=" + Status;
                DataTable dtFlow = Query.ShowResult.FetchDataTable(sql);
                if (dtFlow.Rows.Count > 0)
                {
                    string Remark = "";
                    if (txtInit.Enabled == true)
                    { Remark = txtInit.Text; }
                    else if (txtApp1.Enabled == true)
                    {
                        Remark = txtApp1.Text;
                    }
                    else if (txtApp2.Enabled == true)
                    { Remark = txtApp2.Text; }
                    sql = "";
                    //string str = "EXEC [dbo].[usp_GetCurrentStatusBankDrops]  " + _CashPayoutId + ",'" + dtFlow.Rows[0][0].ToString() + "' " + Convert.ToInt32(Session["EId"]) + "";
                    sql = "EXEC [dbo].[usp_InsertConversation] " + FuelEntryNo + ",'" + Session["EId"].ToString() + "','" + dtFlow.Rows[0][0].ToString() + "','" + Remark + "','FISE'";
                    bool val = Query.ShowResult.DMLanguage(sql);

                }


            }
            catch (Exception ex)
            {

                throw;
            }
        }
        private void FillConversation()
        {
            try
            {
                sql = "";
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='FISE' AND TransactionID=" + FuelEntryNo;
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt.Rows.Count > 0)
                {
                    gvConversation.DataSource = dt;
                    gvConversation.DataBind();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        private void EnableDisable()
        {
            try
            {
                btnAdd.Visible = false;
                btnSubmit.Visible = false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void GetCurrentStatusOfTransaction()
        {
            try
            {
                sql = "";
                sql = "SELECT TOP(1) Status,CreatedBy,App1,App2 FROM tbl_FuelInvoiceEntry WHERE FuelEntryNo=" + FuelEntryNo + "";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt != null)
                {
                    if (dt.Rows[0]["Status"].ToString() == "0" || dt.Rows[0]["Status"].ToString() == "4") // 0 initial status.
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["App1"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnReturn.Visible = true;
                            btnForwardToManagement.Visible = true;
                            btnResemit.Visible = false;
                            txtInit.Enabled = false;
                            txtApp1.Enabled = true;
                            txtApp2.Enabled = false;
                            EnableDisable();
                            //btnAddCashToManagement.Visible = false;
                            //btnAddEmployee.Visible = false;
                            //ddlThirdPartyEmp.Enabled = false;
                            //txtPaidtoEmployee.Enabled = false;

                            //txtCashPaidToManagement.Enabled = false;
                            //ddlToManagement.Enabled = false;
                            //txtGiftCerti.Enabled = false;
                            //txtCashLottoPayoutTill.Enabled = false;
                            //txtCashShort.Enabled = false;
                            // txtPayBy.Enabled = false;

                        }
                    }
                    else if (dt.Rows[0]["Status"].ToString() == "2") // 2 Forward To Management status.
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["App2"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnReturn.Visible = true;
                            btnResemit.Visible = false;
                            txtInit.Enabled = false;
                            txtApp1.Enabled = false;
                            txtApp2.Enabled = true;
                            btnForwardToManagement.Visible = false;
                            //btnReturnAuditor.Visible = true;
                            //btnAddCashToManagement.Visible = false;
                            //btnAddEmployee.Visible = false;
                            //txtCashPaidToManagement.Enabled = false;
                            //ddlToManagement.Enabled = false;
                            //txtGiftCerti.Enabled = false;
                            //txtCashLottoPayoutTill.Enabled = false;
                            //txtCashShort.Enabled = false;
                            //txtPayBy.Enabled = false;
                            EnableDisable();
                        }
                    }
                    else if (dt.Rows[0]["Status"].ToString() == "1")
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["CreatedBy"].ToString())
                        {
                            btnReturn.Visible = false;
                            btnApproved.Visible = false;
                            btnResemit.Visible = true;
                            btnForwardToManagement.Visible = false;
                            txtInit.Enabled = true;
                            txtApp1.Enabled = false;
                            txtApp2.Enabled = false;
                            //btnAddCashToManagement.Visible = true;
                            //btnAddEmployee.Visible = true;
                            //txtCashPaidToManagement.Enabled = true;
                            //ddlToManagement.Enabled = true;
                            //txtGiftCerti.Enabled = true;
                            //txtCashLottoPayoutTill.Enabled = true;
                            //txtCashShort.Enabled = true;
                            //txtPayBy.Enabled = true;
                        }
                        else
                        {
                            btnApproved.Visible = false;
                            btnReturn.Visible = false;
                            btnForwardToManagement.Visible = false;
                            btnResemit.Visible = false;
                            txtInit.Enabled = false;
                            txtApp1.Enabled = false;
                            txtApp2.Enabled = false;
                            EnableDisable();
                        }
                    }
                    else
                    {
                        btnApproved.Visible = false;
                        btnReturn.Visible = false;
                        btnResemit.Visible = false;
                        btnForwardToManagement.Visible = false;
                        txtInit.Enabled = false;
                        txtApp1.Enabled = false;
                        txtApp2.Enabled = false;
                        EnableDisable();
                        //btnAddCashToManagement.Visible = false;
                        //btnAddEmployee.Visible = false;
                        //txtCashPaidToManagement.Enabled = false;
                        //ddlToManagement.Enabled = false;
                        //txtGiftCerti.Enabled = false;
                        //txtCashLottoPayoutTill.Enabled = false;
                        //txtCashShort.Enabled = false;
                        //txtPayBy.Enabled = false;

                    }

                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void UpdateStatus()
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                sql = "update tbl_FuelInvoiceEntry set IsReturn=0 ,Status=4 where  FuelEntryNo=" + FuelEntryNo;
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Fuel Invoice Entry is forward to next level.');", true);
                btnApproved.Visible = false;
                btnReturn.Visible = false;
                btnResemit.Visible = false;
                btnForwardToManagement.Visible = false;
            }
            catch (Exception ex)
            {

                tran.Rollback();
                contran.Close();
            }
        }
        protected void btnReturnAuditor_Click(object sender, EventArgs e)
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            { // management return to auditor

                if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update tbl_FuelInvoiceEntry set IsReturn=0,App2Comment='" + txtApp2.Text.Trim() + "',App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=4 where  FuelEntryNo='" + FuelEntryNo + "'";
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(3, "FISE", Session["EID"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Fuel Invoice Entry is returned back to initiator.');", true);
                btnApproved.Visible = false;
                btnReturn.Visible = false;
                btnForwardToManagement.Visible = false;
            }
            catch
            {
                tran.Rollback();
                contran.Close();
            }
        }
        protected void gvFuelInvoiceItemList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "select")
                {
                    string[] TransID = e.CommandArgument.ToString().Split(',');
                    getFuelInvoiceDetails(Convert.ToInt32(TransID[1]), TransID[0]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void getFuelInvoiceDetails(int PkItem, string FuelEntryNo)
        {
            try
            {
                DataTable dt = Query.ShowResult.FetchDataTable("EXEC usp_GetFuelInvoiceDetails '" + FuelEntryNo + "'," + PkItem + ",'" + Session["Sid"].ToString() + "'");
                if (dt.Rows.Count > 0)
                {
                    hf1.Value = dt.Rows[0][0].ToString();
                    ddlFuel.SelectedValue = dt.Rows[0][1].ToString();
                    txtFuelGrossVolume.Text = dt.Rows[0][3].ToString();
                    txtNetVolume.Text = dt.Rows[0][4].ToString();
                    txtPrice_Rate.Text = dt.Rows[0][5].ToString();
                    txtAmount.Text = dt.Rows[0][6].ToString();

                    hf2.Value = dt.Rows[1][0].ToString();
                    txtFreight_Rate.Text = dt.Rows[1][5].ToString();
                    txtFreight_Rate_Amount.Text = dt.Rows[1][6].ToString();

                    hf3.Value = dt.Rows[2][0].ToString();
                    txtSub_Total_Price.Text = dt.Rows[2][5].ToString();
                    txtSub_Total_PriceRate_Amount.Text = dt.Rows[2][6].ToString();

                    hf4.Value = dt.Rows[3][0].ToString();
                    txt_PROVINCIAL_FUEL_TAX.Text = dt.Rows[3][5].ToString();
                    txt_PROVINCIAL_FUEL_TAX_Amount.Text = dt.Rows[3][6].ToString();

                    hf5.Value = dt.Rows[4][0].ToString();
                    txt_FEDERAL_EXCISE_TAX.Text = dt.Rows[4][5].ToString();
                    txt_FEDERAL_EXCISE_TAX_Amount.Text = dt.Rows[4][6].ToString();

                    hf6.Value = dt.Rows[5][0].ToString();
                    txt_CARBON_Tax.Text = dt.Rows[5][5].ToString();
                    txt_CARBON_Tax_Amount.Text = dt.Rows[5][6].ToString();

                    hf7.Value = dt.Rows[6][0].ToString();
                    txt_Sub_Total_Gst_Price.Text = dt.Rows[6][5].ToString();
                    txt_Sub_Total_Gst_Amount.Text = dt.Rows[6][6].ToString();

                    hf8.Value = dt.Rows[7][0].ToString();
                    txtGST_HST_Price.Text = dt.Rows[7][5].ToString();
                    txtGST_HST_Amount.Text = dt.Rows[7][6].ToString();

                    hf9.Value = dt.Rows[8][0].ToString();
                    txtProduct_Total_Price.Text = dt.Rows[8][5].ToString();
                    txtProduct_Total_Amount.Text = dt.Rows[8][6].ToString();

                    hf10.Value = dt.Rows[9][0].ToString();
                    txtTotal_GST_HST.Text = dt.Rows[9][6].ToString();

                    hf11.Value = dt.Rows[10][0].ToString();
                    txtInvoice_Total.Text = dt.Rows[10][6].ToString();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        protected void btnResemit_Click(object sender, EventArgs e)
        {
            UpdateStatus();
            InsertConversation(1, "FISE", Session["EID"].ToString()); //Forward to Audit
        }
    }
}