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

namespace IMS.EOD
{
    public partial class FuelInvoiceEntry : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql; IDataReader DataReader = null;//IDataReader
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
                    DataTable dt = Query.ShowResult.FetchDataTable("SELECT ISNULL(MAX(CAST(FuelEntryNo AS INT)),0)+1 FuelEntryNo FROM tbl_FuelInvoiceEntry");
                    txtEntryNo.Text = dt.Rows[0][0].ToString();
                }
                if (Session["DEODt"] != null)
                    txtDate.Text = Session["DEODt"].ToString();
                else
                    txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                BindEODfile();
                FillFuelInvoice();
                BindFuelInvoice("");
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
        private void BindFuelInvoice(string flag)
        {
            DataTable srch = Query.ShowResult.FetchDataTable("EXEC usp_GetFuelInvoice '" + txtDate.Text + "','" + Session["SId"].ToString() + "','"+flag+"'");
            if (srch != null)
            {
                ddlFuelinvoice.DataSource = srch;
                ddlFuelinvoice.DataValueField = "EODFileID";
                ddlFuelinvoice.DataTextField = "PhysicalName";
                ddlFuelinvoice.DataBind();
            }

        }
        public void BindEODfile()
        {
            string saleType = "Delivery";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            string saleType1 = "Fuel";
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksByDate(saleType1, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            var newList = result.Concat(result1);
            dlImg.DataSource = newList;
            dlImg.DataBind();
            ddlFuelinvoice.DataSource = newList;
            ddlFuelinvoice.DataTextField = "";
            ddlFuelinvoice.DataValueField = "";
            ddlFuelinvoice.DataBind();
        }
        private void FillFuelInvoice()
        {
            try
            {
                DataTable dt = Query.ShowResult.FetchDataTable("EXEC usp_GetFuelInvoiceByEntryDate '" + txtDate.Text + "','" + Session["SId"].ToString() + "'");
                if (dt.Rows.Count > 0)
                {
                    gvFuelInvoiceItemList.DataSource = dt;
                    gvFuelInvoiceItemList.DataBind();
                    ViewState["Edit"] = "1";
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlFuelinvoice.SelectedIndex > -1)
                {
                    contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                    contran.Open();
                    SqlTransaction tran = contran.BeginTransaction("mytran");
                    db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                    sql = "";
                    sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='FuelInvoiceEntry' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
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
                    foreach (GridViewRow rw in gvInvoiceEntryList.Rows)
                    {
                        HiddenField hdfPk_ItemId = (HiddenField)rw.FindControl("hdfItemId");//itemId
                        Label txtTotalQty = (Label)rw.FindControl("lblTotallPrice");//itemId
                        Query.ShowResult.DMLanguage("EXEC Usp_InsertFuelInvoiceEntry " + hdfPk_ItemId.Value + ",'" + rw.Cells[1].Text + "','" + Convert.ToDecimal(rw.Cells[2].Text) + "','" + Convert.ToDecimal(rw.Cells[3].Text) + "','" + Convert.ToDecimal(rw.Cells[4].Text) + "','" + Convert.ToDecimal(txtTotalQty.Text) + "','" + txtEntryNo.Text + "','" + txtDate.Text + "','" + Session["SId"].ToString() + "','" + Session["EId"].ToString() + "','" + arr[0].ToString() + "','" + arr[1].ToString() + "','" + ddlFuelinvoice.SelectedValue + "'");
                    }
                    //foreach (GridViewRow rw in gvInvoiceEntryList.Rows)
                    //{
                    //    HiddenField hdfPk_ItemId = (HiddenField)rw.FindControl("hdfItemId");//itemId

                    //    Query.ShowResult.DMLanguage("EXEC Usp_InsertFuelInvoiceEntry " + hdfPk_ItemId.Value + ",'" + rw.Cells[1].Text + "','" + Convert.ToDecimal(rw.Cells[2].Text) + "','" + Convert.ToDecimal(rw.Cells[3].Text) + "','" + Convert.ToDecimal(rw.Cells[4].Text) + "','" + Convert.ToDecimal(rw.Cells[5].Text) + "','" + txtEntryNo.Text + "','" + txtDate.Text + "','" + Session["SId"].ToString() + "','" + Session["EId"].ToString() + "','" + arr[0].ToString() + "','" + arr[1].ToString() + "'");
                    //}
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Fuel Invoice Entry Successfully Added');", true);
                    return;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please select Fuel Invoice ');", true);
                    return;

                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        protected void txtPrice_Rate_TextChanged(object sender, EventArgs e)
        {
            txtAmount.Text = (Convert.ToDecimal(txtNetVolume.Text) * Convert.ToDecimal(txtPrice_Rate.Text)).ToString("0.00");
            txtSub_Total_Price.Text = (Convert.ToDecimal(txtPrice_Rate.Text) + Convert.ToDecimal(txtFreight_Rate.Text)).ToString("0.00000");
            txtSub_Total_PriceRate_Amount.Text = (Convert.ToDecimal(txtAmount.Text) + Convert.ToDecimal(txtFreight_Rate_Amount.Text)).ToString("0.00");
            txt_Sub_Total_Gst_Amount.Text = (Convert.ToDecimal(txtSub_Total_PriceRate_Amount.Text) + Convert.ToDecimal(txt_PROVINCIAL_FUEL_TAX_Amount.Text) + Convert.ToDecimal(txt_FEDERAL_EXCISE_TAX_Amount.Text) + Convert.ToDecimal(txt_CARBON_Tax_Amount.Text)).ToString("0.00");
            txtProduct_Total_Amount.Text = (Convert.ToDecimal(txt_Sub_Total_Gst_Amount.Text) + Convert.ToDecimal(txtGST_HST_Amount.Text)).ToString("0.00");
        }
        protected void txtFreight_Rate_TextChanged(object sender, EventArgs e)
        {
            txtFreight_Rate_Amount.Text = (Convert.ToDecimal(txtNetVolume.Text) * Convert.ToDecimal(txtFreight_Rate.Text)).ToString("0.00");
            txtSub_Total_Price.Text = (Convert.ToDecimal(txtPrice_Rate.Text) + Convert.ToDecimal(txtFreight_Rate.Text)).ToString("0.00000");
            txtSub_Total_PriceRate_Amount.Text = (Convert.ToDecimal(txtAmount.Text) + Convert.ToDecimal(txtFreight_Rate_Amount.Text)).ToString("0.00");
            txt_Sub_Total_Gst_Amount.Text = (Convert.ToDecimal(txtSub_Total_PriceRate_Amount.Text) + Convert.ToDecimal(txt_PROVINCIAL_FUEL_TAX_Amount.Text) + Convert.ToDecimal(txt_FEDERAL_EXCISE_TAX_Amount.Text) + Convert.ToDecimal(txt_CARBON_Tax_Amount.Text)).ToString("0.00");
            txtProduct_Total_Amount.Text = (Convert.ToDecimal(txt_Sub_Total_Gst_Amount.Text) + Convert.ToDecimal(txtGST_HST_Amount.Text)).ToString("0.00");
        }
        protected void txt_PROVINCIAL_FUEL_TAX_TextChanged(object sender, EventArgs e)
        {
            txt_PROVINCIAL_FUEL_TAX_Amount.Text = (Convert.ToDecimal(txtNetVolume.Text) * Convert.ToDecimal(txt_PROVINCIAL_FUEL_TAX.Text)).ToString("0.00");
            txt_Sub_Total_Gst_Amount.Text = (Convert.ToDecimal(txtSub_Total_PriceRate_Amount.Text) + Convert.ToDecimal(txt_PROVINCIAL_FUEL_TAX_Amount.Text) + Convert.ToDecimal(txt_FEDERAL_EXCISE_TAX_Amount.Text) + Convert.ToDecimal(txt_CARBON_Tax_Amount.Text)).ToString("0.00");
            txtProduct_Total_Amount.Text = (Convert.ToDecimal(txt_Sub_Total_Gst_Amount.Text) + Convert.ToDecimal(txtGST_HST_Amount.Text)).ToString("0.00");
        }
        protected void txt_FEDERAL_EXCISE_TAX_TextChanged(object sender, EventArgs e)
        {
            txt_FEDERAL_EXCISE_TAX_Amount.Text = (Convert.ToDecimal(txtNetVolume.Text) * Convert.ToDecimal(txt_FEDERAL_EXCISE_TAX.Text)).ToString("0.00");
            txt_Sub_Total_Gst_Amount.Text = (Convert.ToDecimal(txtSub_Total_PriceRate_Amount.Text) + Convert.ToDecimal(txt_PROVINCIAL_FUEL_TAX_Amount.Text) + Convert.ToDecimal(txt_FEDERAL_EXCISE_TAX_Amount.Text) + Convert.ToDecimal(txt_CARBON_Tax_Amount.Text)).ToString("0.00");
            txtProduct_Total_Amount.Text = (Convert.ToDecimal(txt_Sub_Total_Gst_Amount.Text) + Convert.ToDecimal(txtGST_HST_Amount.Text)).ToString("0.00");
        }
        protected void txt_CARBON_Tax_TextChanged(object sender, EventArgs e)
        {
            txt_CARBON_Tax_Amount.Text = (Convert.ToDecimal(txtNetVolume.Text) * Convert.ToDecimal(txt_CARBON_Tax.Text)).ToString("0.00");

            txt_Sub_Total_Gst_Amount.Text = (Convert.ToDecimal(txtSub_Total_PriceRate_Amount.Text) + Convert.ToDecimal(txt_PROVINCIAL_FUEL_TAX_Amount.Text) + Convert.ToDecimal(txt_FEDERAL_EXCISE_TAX_Amount.Text) + Convert.ToDecimal(txt_CARBON_Tax_Amount.Text)).ToString("0.00");
            txt_Sub_Total_Gst_Price.Text = (Convert.ToDecimal(txtSub_Total_Price.Text) + Convert.ToDecimal(txt_PROVINCIAL_FUEL_TAX.Text) + Convert.ToDecimal(txt_FEDERAL_EXCISE_TAX.Text) + Convert.ToDecimal(txt_CARBON_Tax.Text)).ToString("0.00000");
            txtProduct_Total_Amount.Text = (Convert.ToDecimal(txt_Sub_Total_Gst_Amount.Text) + Convert.ToDecimal(txtGST_HST_Amount.Text)).ToString("0.00");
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
                if (txtTotal_GST_HST.Text == "" || txtInvoice_Total.Text == "" || txtProduct_Total_Amount.Text == "")
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('please enter fuel invoice data !');", true);
                    return;
                }
                else
                {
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
                        dt.Rows.Add(ddlFuel.SelectedValue, lblPROVINCIALFUELTAX.Text, 0, 0, txt_PROVINCIAL_FUEL_TAX.Text, txt_PROVINCIAL_FUEL_TAX_Amount.Text, hf4.Value);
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
                        dt.Rows.Add(ddlFuel.SelectedValue, lblPROVINCIALFUELTAX.Text, 0, 0, txt_PROVINCIAL_FUEL_TAX.Text, txt_PROVINCIAL_FUEL_TAX_Amount.Text, hf4.Value);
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

                    if (gvInvoiceEntryList.Rows.Count > 0)
                    {
                        Label lblTotal = (Label)gvInvoiceEntryList.FooterRow.FindControl("lblTotal");
                        decimal TotalPrice = 0;
                        foreach (GridViewRow rw in gvInvoiceEntryList.Rows)
                        {
                            if (rw.Cells[1].Text == "Invoice Total")
                            {
                                //TextBox lblTotallPrice = (TextBox)rw.FindControl("lblTotallPrice");
                                Label lblTotallPrice = rw.FindControl("lblTotallPrice") as Label;
                                if (lblTotallPrice.Text != "")
                                {
                                    TotalPrice += Convert.ToDecimal(lblTotallPrice.Text);
                                }
                            }
                        }
                        lblTotal.Text = TotalPrice.ToString();
                    }
                    foreach (Control item in Page.Form.FindControl("ContentPlaceHolder1").Controls)
                    {
                        if (item is TextBox)
                        {
                            ((TextBox)item).Text = string.Empty;
                        }
                    }
                    if (Session["DEODt"] != null)
                        txtDate.Text = Session["DEODt"].ToString();
                    else
                        txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                    DataTable dtrow = Query.ShowResult.FetchDataTable("SELECT ISNULL(MAX(CAST(FuelEntryNo AS INT)),0)+1 FuelEntryNo FROM tbl_FuelInvoiceEntry");
                    txtEntryNo.Text = dtrow.Rows[0][0].ToString();

                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Fuel Invoice Entry Successfully Added');", true);
                    return;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (ViewState["Edit"] != null)
            { btnResemit.Visible = true; }
            else
            { btnSubmit.Visible = true; }

            FillTable();
        }
        protected void gvFuelInvoiceItemList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "select")
                {
                    string[] TransID = e.CommandArgument.ToString().Split(',');
                    BindFuelInvoice("All");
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
                DataTable dt = Query.ShowResult.FetchDataTable("EXEC usp_GetFuelInvoiceDetails '" + FuelEntryNo + "'," + PkItem + ",'" + Session["SId"].ToString() + "'");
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
                    ddlFuelinvoice.SelectedValue = dt.Rows[0][20].ToString();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        protected void btnResemit_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (GridViewRow rw in gvInvoiceEntryList.Rows)
                {
                    HiddenField hdfPk_ItemId = (HiddenField)rw.FindControl("hdfItemId");//itemId
                    Label txtTotalQty = (Label)rw.FindControl("lblTotallPrice");//itemId
                    if (rw.Cells[6].Text != "" && rw.Cells[6].Text != "&nbsp;")
                    {
                        Query.ShowResult.DMLanguage("EXEC Usp_UpdateFuelInvoiceEntry " + hdfPk_ItemId.Value + ",'" + rw.Cells[1].Text + "','" + Convert.ToDecimal(rw.Cells[2].Text) + "','" + Convert.ToDecimal(rw.Cells[3].Text) + "','" + Convert.ToDecimal(rw.Cells[4].Text) + "','" + Convert.ToDecimal(txtTotalQty.Text) + "','" + txtEntryNo.Text + "','" + txtDate.Text + "','" + Session["SId"].ToString() + "','" + Session["EId"].ToString() + "','" + Convert.ToInt32(rw.Cells[6].Text) + "'," + ddlFuelinvoice.SelectedValue + "");
                    }
                    else
                    {
                        Query.ShowResult.DMLanguage("EXEC Usp_UpdateFuelInvoiceEntry " + hdfPk_ItemId.Value + ",'" + rw.Cells[1].Text + "','" + Convert.ToDecimal(rw.Cells[2].Text) + "','" + Convert.ToDecimal(rw.Cells[3].Text) + "','" + Convert.ToDecimal(rw.Cells[4].Text) + "','" + Convert.ToDecimal(txtTotalQty.Text) + "','" + txtEntryNo.Text + "','" + txtDate.Text + "','" + Session["SId"].ToString() + "','" + Session["EId"].ToString() + "',0," + ddlFuelinvoice.SelectedValue + "");
                    }
                }
                FillFuelInvoice();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Fuel Invoice Entry Successfully Added');", true);
                return;
            }
            catch (Exception ex)
            {
            }
        }

        protected void txtNetVolume_TextChanged(object sender, EventArgs e)
        {
            txtPrice_Rate_TextChanged(null,null);
            txtFreight_Rate_TextChanged(null,null);
            txt_PROVINCIAL_FUEL_TAX_TextChanged(null,null);
            txt_FEDERAL_EXCISE_TAX_TextChanged(null,null);
            txt_CARBON_Tax_TextChanged(null,null);
            txtSub_Total_PriceRate_Amount.Text = (Convert.ToDecimal(txtAmount.Text) + Convert.ToDecimal(txtFreight_Rate_Amount.Text)).ToString("0.00");
            txt_Sub_Total_Gst_Amount.Text = (Convert.ToDecimal(txtSub_Total_PriceRate_Amount.Text) + Convert.ToDecimal(txt_PROVINCIAL_FUEL_TAX_Amount.Text) + Convert.ToDecimal(txt_FEDERAL_EXCISE_TAX_Amount.Text) + Convert.ToDecimal(txt_CARBON_Tax_Amount.Text)).ToString("0.00");
            txtProduct_Total_Amount.Text = (Convert.ToDecimal(txt_Sub_Total_Gst_Amount.Text) + Convert.ToDecimal(txtGST_HST_Amount.Text)).ToString("0.00");
        }
    }
}