using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using Data_Access;
using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using PayrollDataAccess;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class DeoConsolidate : System.Web.UI.Page
    {
        decimal cStoreSale = 0M, cigarettes = 0M, btlDepositSkipDish = 0M, skipDishes = 0M, phoneCardSaleAndActFees = 0M, tobaccoSale = 0M, onlineLottoSale = 0M, scratchandwin = 0M, milkSale = 0M, wwfSale = 0M,
                    giftCardSale = 0M, otherSale = 0M, giftCardGiftCertificates = 0M, totalPOS = 0M, coupons = 0M, totalFuelSale = 0M, totalFuelVolume = 0M, totalFuelVolumePDI = 0M, totalNonCash = 0M,
                    giftCardPDI = 0M, rentableSalesGMRent = 0M, cigaretteGMRent = 0M, totalGST = 0M, fuelCommission = 0M, settlement = 0M, eFTNotification = 0M, otherCharges = 0M, otherCredits = 0M,
                    skpiCstoreGSTRefund = 0M, gSTFuelCommission = 0M, totalFuelSalePDI = 0M, diffPOS = 0M, totalDailyRent = 0M, totalDailyCharges = 0M, totalDailyCredits = 0M, totalSettlements = 0M, diffEFTNotification = 0M, diffSettlements = 0M, TotalCStoreSale = 0M;
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        static ArrayList arr = new ArrayList();
        String sql, field; DataSet ds; IDataReader DataReader = null;
        bool _flag = false;
        static string _SiteId = string.Empty;
        string salesDocDate = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Session["mRoleID"] != null)
                {
                    if (Request.QueryString["VId"] == null)
                    {
                        string str = "T" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
                        txtDocNo.Text = new TenderProvider().GenerateDocumentNoBySiteId(str);
                        if (Session["DEODt"] != null)
                            txtDate.Text = Session["DEODt"].ToString();
                        else
                            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                        if (!string.IsNullOrEmpty(txtDate.Text))
                        {
                            SalesDocVoucherModel result = new TenderProvider().GetTotalFuelSale(txtDate.Text, txtDocNo.Text);
                            if (result != null)
                            {
                                //txtTotalFuelSale.Text = result.TotalAmount.ToString();
                                //txtTotalFuelVolume.Text = new TenderProvider().GetTotalFuelVolume(result.SalesDocId).ToString();
                            }
                            ViewState["_parkTenderDetailId"] = new TenderProvider().GetTenderIdByDate(Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
                            decimal.TryParse(ViewState["_parkTenderDetailId"].ToString(), out decimal tenderId);
                            if (tenderId > 0M)
                            {
                                BindMerchandisandFuelSaleAmount();
                                GetSalesData();
                                GetTenderDetails();
                                //btnCalculate.Text = "Update";
                            }
                            else
                            {
                                BindMerchandisandFuelSaleAmount();
                                GetSalesData();
                            }
                            FillAttendanceStatus();
                            BindPendingInvoices();
                            BindMonthlyInvoices();
                            BindCreditInvoices();
                            BindReturnInvoices();
                            BindFuelInvoices();
                            BindOtherInvoices();
                            BindDeoEntryData();
                        }

                    }
                    else
                    {
                        //Pk_SalesDocId = Convert.ToDecimal(Request.QueryString["VId"]);
                        //if (Pk_SalesDocId > 0M)
                        //{
                        //    BindSalesDocVoucherDetais();
                        //}
                    }
                }
                else { Response.Redirect("../default.aspx"); }
                DisableEnable();

            }
        }
        void GetSalesData()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetSalesData] '" + txtDate.Text + "','" + Session["SId"].ToString() + "'";
            DataSet ds = db.ExecuteDataSet(CommandType.Text, sql);
            if (ds.Tables[0].Rows.Count > 0)
            {

                //txtOnlineLottoSale.Text = ds.Tables[0].Rows[0]["Milk"].ToString();
                txtCigarettes.Text = GetDbDecimalValue(ds.Tables[0].Rows[0]["ECigarette"]);
                txtTobaccoSale.Text = GetDbDecimalValue(ds.Tables[0].Rows[0]["Tobacco"]);
                txtOnlineLottoSale.Text = GetDbDecimalValue(ds.Tables[0].Rows[0]["TotalSold"]);
                txtScratchandWin.Text = GetDbDecimalValue(ds.Tables[0].Rows[0]["ScratchWinQty"]);
                //txtWWF.Text = GetDbDecimalValue(ds.Tables[0].Rows[0]["WWF"]);
                txtPhoneCardSaleAndActFees.Text = GetDbDecimalValue(ds.Tables[0].Rows[0]["PhoneCard"]);
                //txtActivationFee.Text = ds.Tables[0].Rows[0]["ActivationFee"].ToString();
                //txtCarWash.Text= ds.Tables[0].Rows[0]["CarWash"].ToString();
            }
        }
        void BindOtherInvoices()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetDEOOtherInvoiceList] '" + txtDate.Text + "','" + Session["SId"].ToString() + "'";
            DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvOtherinvoice.DataSource = dt;
                gvOtherinvoice.DataBind();

            }
        }

        void BindPendingInvoices()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetDEOInvoiceListForCon] '" + txtDate.Text + "','" + Session["SId"].ToString() + "'";
            DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                grdPendingInvoices.DataSource = dt;
                grdPendingInvoices.DataBind();

            }
        }
        void BindCreditInvoices()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetDEOCreditInvoiceList] '" + txtDate.Text + "','" + Session["SId"].ToString() + "'";
            DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvCreditReturn.DataSource = dt;
                gvCreditReturn.DataBind();

            }
        }
        void BindReturnInvoices()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetDEOCreditReturnInvoiceList] '" + txtDate.Text + "','" + Session["SId"].ToString() + "'";
            DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvReturnInvoice.DataSource = dt;
                gvReturnInvoice.DataBind();

            }
        }
        void BindFuelInvoices()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetFuelInvoiceListForConsolidate] '" + txtDate.Text + "','" + Session["SId"].ToString() + "'";
            DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvFuelInvoice.DataSource = dt;
                gvFuelInvoice.DataBind();

            }
        }
        void BindMonthlyInvoices()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetDEOMonthlyInvoiceList] '" + txtDate.Text + "','" + Session["SId"].ToString() + "'";
            DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvMonthly.DataSource = dt;
                gvMonthly.DataBind();

            }
        }
        public void FillAttendanceStatus()
        {
            try
            {
                sql = "EXEC usp_GetAttendanceStatus '" + Session["EId"].ToString() + "','" + txtDate.Text + "','" + Session["SId"].ToString() + "'";
                DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
                if (dt.Rows.Count > 0)
                {
                    gvCS4.DataSource = dt;
                    gvCS4.DataBind();
                }
                foreach (GridViewRow rwgv in gvCS4.Rows)
                {
                    HtmlGenericControl dvattendance = (HtmlGenericControl)rwgv.FindControl("dvattendance");
                    HtmlGenericControl dvattendancew = (HtmlGenericControl)rwgv.FindControl("dvattendancew");
                    HiddenField hfEmpId = (HiddenField)rwgv.FindControl("hfEmpId");
                    if (!string.IsNullOrEmpty(hfEmpId.Value))
                    {
                        dvattendance.Style["display"] = "inline-block";
                    }
                    else
                    { dvattendancew.Style["display"] = "inline-block"; }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        public void BindMerchandisandFuelSaleAmount()
        {
            salesDocDate = txtDate.Text.ToString();
            ConsolidateModel model = new ConsolidateProvider().GetFuelandMerchandiseAMtForDeo(salesDocDate, Session["SId"].ToString());
            if (model != null)
            {
                txtCStoreSale.Text = model.MerchandiseAmount.ToString("0.00");
                //txtFuel.Text = model.FuelSaleAmount.ToString("0.00");
                //txtCStoreSale.Text = model.MerchandiseAmount.ToString("0.00");
                //hdnTenderId.Value = model.ConsolidateFileId.ToString();
            }
        }
        void BindDeoEntryData()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetDeoEntryStatus] '" + Session["SId"].ToString() + "','" + txtDate.Text + "'";
            DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvSaleEntry.DataSource = dt;
                gvSaleEntry.DataBind();

            }
        }
        private void DisableEnable()
        {
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetCStoreStatus '" + txtDate.Text + "','" + Session["SId"].ToString() + "'");
            if (dtCon.Rows.Count > 0 && dtCon.Rows[0][0].ToString() != "0")
            {
                if (Session["mRoleID"].ToString() != "8")
                {
                    form.Style["pointer-events"] = "none";
                }
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtDate.Text.Trim() != "")
                {
                    bool invoiceStatus = false;
                    foreach (GridViewRow row in grdPendingInvoices.Rows)
                    {
                        string status = row.Cells[3].Text;
                        if (status.Contains("Pending"))
                        { invoiceStatus = true; }
                    }
                    foreach (GridViewRow row in gvMonthly.Rows)
                    {
                        string status = row.Cells[4].Text;
                        if (status.Contains("Pending"))
                        { invoiceStatus = true; }
                    }
                    foreach (GridViewRow row in gvCreditReturn.Rows)
                    {
                        string status = row.Cells[3].Text;
                        if (status.Contains("Pending"))
                        { invoiceStatus = true; }
                    }
                    foreach (GridViewRow row in gvReturnInvoice.Rows)
                    {
                        string status = row.Cells[3].Text;
                        if (status.Contains("Pending"))
                        { invoiceStatus = true; }
                    }
                    foreach (GridViewRow row in gvFuelInvoice.Rows)
                    {
                        string status = row.Cells[3].Text;
                        if (status.Contains("Pending"))
                        { invoiceStatus = true; }
                    }
                    foreach (GridViewRow row in gvOtherinvoice.Rows)
                    {
                        string status = row.Cells[3].Text;
                        if (status.Contains("Pending"))
                        { invoiceStatus = true; }
                    }
                    foreach (GridViewRow row in gvSaleEntry.Rows)
                    {
                        string status = row.Cells[3].Text;
                        if (status.Contains("Pending"))
                        { invoiceStatus = true; }
                    }
                    if (invoiceStatus == false)
                    {
                        sql = "";
                        sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='C-Store' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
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
                        //sql = "";
                        //sql = "EXEC [dbo].[usp_InsertCstoreConsolidate] '" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDocNo.Text + "','" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MM-dd") + "','" + txtCStoreSale.Text + "','" + txtCigarettes.Text + "','" + txtTobaccoSale.Text + "','" + txtOnlineLottoSale.Text + "','" + txtScratchandWin.Text + "','" + txtBtlDepositSkipDish.Text + "','" + txtSkipDishes.Text + "', " +
                        //    "'" + txtTotalonlineSale.Text + "','" + txtPhoneCardSaleAndActFees.Text + "','" + txtMiscChargesandDep.Text + "','" + txtActivationFee.Text + "','" + txtGSTCollected.Text + "','" + txtPSTCollected.Text + "','" + txtTotalNonCash.Text + "','" + txtDiffPDIvsCStoreSale.Text + "','" + txtTotalFuelVolumePDI.Text + "','" + txtTotalFuelSalePDI.Text + "','" + txtTotalNonCashTransaction.Text + "','" + txtGiftCardPDI.Text + "','" + txtRentableSalesGMRent.Text + "','" + txtCarWashRent.Text + "','" + txtTotalGstpaidonRentable.Text + "'," +
                        //    "'" + txtSkipRent.Text + "','" + txtSkipRentGst.Text + "','" + txtDoordashRent.Text + "','" + txtDoordashRentGst.Text + "','" + txtSkipUber.Text + "','" + txtGrandTotalGSTPaid.Text + "','" + txtFuelCommission.Text + "','" + txtTotalGST.Text + "','" + txtSkipCstoresaleandGstRefund.Text + "','" + txtUberCstoresaleandGstRefund.Text + "','" + txtOtherCharges.Text + "','" + txtOtherCredits.Text + "','" + txtTotalSettlement.Text + "','" + txtEFTNotification.Text + "',0,0,0,'" + Session["EId"].ToString() + "','" + txtInit.Text + "','" + arr[0].ToString() + "'";

                        //string sql = "";

                        sql = "EXEC [dbo].[usp_InsertCstoreConsolidate] '" +
                              Session["VId"].ToString() + "','" +
                              Session["SId"].ToString() + "','" +
                              txtDocNo.Text + "','" +
                              Convert.ToDateTime(txtDate.Text).ToString("yyyy-MM-dd") + "','" +
                              GetDecimalValue(txtCStoreSale.Text) + "','" +
                              GetDecimalValue(txtCigarettes.Text) + "','" +
                              GetDecimalValue(txtTobaccoSale.Text) + "','" +
                              GetDecimalValue(txtOnlineLottoSale.Text) + "','" +
                              GetDecimalValue(txtScratchandWin.Text) + "','" +
                              GetDecimalValue(txtBtlDepositSkipDish.Text) + "','" +
                              GetDecimalValue(txtSkipDishes.Text) + "','" +
                              GetDecimalValue(txtTotalonlineSale.Text) + "','" +
                              GetDecimalValue(txtPhoneCardSaleAndActFees.Text) + "','" +
                              GetDecimalValue(txtMiscChargesandDep.Text) + "','" +
                              GetDecimalValue(txtActivationFee.Text) + "','" +
                              GetDecimalValue(txtGSTCollected.Text) + "','" +
                              GetDecimalValue(txtPSTCollected.Text) + "','" +
                              GetDecimalValue(txtTotalNonCash.Text) + "','" +
                              GetDecimalValue(txtDiffPDIvsCStoreSale.Text) + "','" +
                              GetDecimalValue(txtTotalFuelVolumePDI.Text) + "','" +
                              GetDecimalValue(txtTotalFuelSalePDI.Text) + "','" +
                              GetDecimalValue(txtTotalNonCashTransaction.Text) + "','" +
                              GetDecimalValue(txtGiftCardPDI.Text) + "','" +
                              GetDecimalValue(txtRentableSalesGMRent.Text) + "','" +
                              GetDecimalValue(txtCarWashRent.Text) + "','" +
                              GetDecimalValue(txtTotalGstpaidonRentable.Text) + "','" +
                              GetDecimalValue(txtSkipRent.Text) + "','" +
                              GetDecimalValue(txtSkipRentGst.Text) + "','" +
                              GetDecimalValue(txtDoordashRent.Text) + "','" +
                              GetDecimalValue(txtDoordashRentGst.Text) + "','" +
                              GetDecimalValue(txtSkipUber.Text) + "','" +
                              GetDecimalValue(txtGrandTotalGSTPaid.Text) + "','" +
                              GetDecimalValue(txtFuelCommission.Text) + "','" +
                              GetDecimalValue(txtTotalGST.Text) + "','" +
                              GetDecimalValue(txtSkipCstoresaleandGstRefund.Text) + "','" +
                              GetDecimalValue(txtUberCstoresaleandGstRefund.Text) + "','" +
                              GetDecimalValue(txtOtherCharges.Text) + "','" +
                              GetDecimalValue(txtOtherCredits.Text) + "','" +
                              GetDecimalValue(txtTotalSettlement.Text) + "','" +
                              GetDecimalValue(txtEFTNotification.Text) + "'," +
                              "0,0,0,'" +
                              Session["EId"].ToString() + "','" +
                              txtInit.Text.Replace("'", "''") + "','" +
                              arr[0].ToString() + "'";

                        UpdateLastEntry();
                        DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);                        
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Consolidation Details saved successfully.');", true);
                        
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Pending Details...!');", true);
                    }
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }
        private string GetDecimalValue(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "0" : value.Trim();
        }
        private string GetDbDecimalValue(object value)
        {
            if (value == null || value == DBNull.Value)
                return "0";
            return GetDecimalValue(value.ToString());
        }
        private void UpdateLastEntry()
        {
            Query.ShowResult.DMLanguage("INSERT INTO [tbl_EntryDate]([CompId],[SiteId],[InitDate],[InitBy]) VALUES('" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "','" + Session["EId"].ToString() + "')");
        }
        void GetTenderDetails()
        {
            ViewState["_parkTenderDetailId"] = new TenderProvider().GetTenderIdByDate(Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            decimal.TryParse(ViewState["_parkTenderDetailId"].ToString(), out decimal tenderId);
            TenderDetailModel model = new TenderProvider().GetTenderDetailById(tenderId, Session["SId"].ToString());
            if (model != null)
            {
                txtDate.Text = model.StrSessionDate;
                txtCStoreSale.Text = GetDecimalValue(model.CStoreSale.ToString());
                //txtCigarettes.Text = GetDecimalValue(model.CigaretteSale.ToString());
                txtTobaccoSale.Text = GetDecimalValue(model.TobaccoSale.ToString());
                txtOnlineLottoSale.Text = GetDecimalValue(model.OnlineLottoSale.ToString());
                txtScratchandWin.Text = GetDecimalValue(model.ScratchandWin.ToString());
                txtBtlDepositSkipDish.Text = GetDecimalValue(model.BottleDepositSkipSale.ToString());
                txtSkipDishes.Text = GetDecimalValue(model.SkipDishesSale.ToString());
                txtPhoneCardSaleAndActFees.Text = GetDecimalValue(model.PhoneCardActivationFeesSale.ToString());
                txtGSTCollected.Text = GetDecimalValue(model.GSTCollected.ToString());
                txtCigarettes.Text = GetDecimalValue(model.CigaretteSales.ToString());
                txtPSTCollected.Text = GetDecimalValue(model.PSTCollected.ToString());
                txtMiscChargesandDep.Text = GetDecimalValue(model.MiscChargesDep.ToString());
                txtTotalonlineSale.Text = GetDecimalValue(model.TotalOnlineSale.ToString());
                txtActivationFee.Text = GetDecimalValue(model.TotalCStoreSale.ToString());
                txtTotalNonCash.Text = GetDecimalValue(model.TotalNonCash.ToString());
                txtDiffPDIvsCStoreSale.Text = GetDecimalValue(model.PDIvsCStoreSale.ToString());
                txtInit.Text = model.DEOComment;
                GetElectronicSettlement();
                
            }
        }
        void GetElectronicSettlement()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetElectronicSettlement] '" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MM-dd") + "','" + Session["SId"].ToString() + "'";
            DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                txtTotalFuelVolumePDI.Text = GetDbDecimalValue(dt.Rows[0]["TotalFuelVolume"]);
                txtTotalFuelSalePDI.Text = GetDbDecimalValue(dt.Rows[0]["TotalFuelSale"]);
                txtTotalNonCashTransaction.Text = GetDbDecimalValue(dt.Rows[0]["TotalNonCashTransaction"]);
                txtGiftCardPDI.Text = GetDbDecimalValue(dt.Rows[0]["GiftCardSale"]);
                txtRentableSalesGMRent.Text = GetDbDecimalValue(dt.Rows[0]["RentableSaleGMRent"]);
                txtCigaretteGMRent.Text = GetDbDecimalValue(dt.Rows[0]["CigaretteSale"]);
                txtTotalGST.Text = GetDbDecimalValue(dt.Rows[0]["TotalGstPaidOnRentableSales"]);
                txtFuelCommission.Text = GetDbDecimalValue(dt.Rows[0]["FuelCommission"]);
                //txtGSTFuelCommission.Text = GetDbDecimalValue(dt.Rows[0]["GSTFuelCommision"]);
                //txtSkpiCstoreGSTRefund.Text = GetDbDecimalValue(dt.Rows[0]["SkipCStoreSaleAndGSTRefund"]);
                //txTotalSettlement.Text = GetDbDecimalValue(dt.Rows[0]["TotalSettlement"]);
                //txtEFTNotification.Text = GetDbDecimalValue(dt.Rows[0]["EFTNotification"]);
                txtOtherCharges.Text = GetDbDecimalValue(dt.Rows[0]["OtherCharges"]);
                txtOtherCredits.Text = GetDbDecimalValue(dt.Rows[0]["OtherCredits"]);
                txtCarWashRent.Text = GetDbDecimalValue(dt.Rows[0]["CarWashRent"]);
                txtTotalGstpaidonRentable.Text = GetDbDecimalValue(dt.Rows[0]["TotalGstPaidOnRentableSales"]);
                txtSkipRent.Text = GetDbDecimalValue(dt.Rows[0]["SkipRent"]);
                txtSkipRentGst.Text = GetDbDecimalValue(dt.Rows[0]["SkipRentGST"]);
                txtUberEatsRent.Text = GetDbDecimalValue(dt.Rows[0]["UberEatsRent"]);
                txtUberEatsGst.Text = GetDbDecimalValue(dt.Rows[0]["UberEatsGst"]);
                //txtInit.Text = dt.Rows[0]["DEOComment"].ToString();
                txtDoordashRent.Text = GetDbDecimalValue(dt.Rows[0]["DoordashRent"]);
                txtDoordashRentGst.Text = GetDbDecimalValue(dt.Rows[0]["DoordashRentGst"]);
                txtSkipUber.Text = GetDbDecimalValue(dt.Rows[0]["SkipUberDoordashAdjustments"]);
                //txtGSTFuelCommission.Text = GetDbDecimalValue(dt.Rows[0]["GSTFuelCommission"]);
                txtSkpiCstoreGSTRefund.Text = GetDbDecimalValue(dt.Rows[0]["DoordashCstoreSaleandGstRefund"]);
                txtTotalSettlement.Text = GetDbDecimalValue(dt.Rows[0]["TotalSettlementfromPDI"]);
                txtEFTNotification.Text = GetDbDecimalValue(dt.Rows[0]["EFTNotification"]);
                txtGrandTotalGSTPaid.Text = GetDbDecimalValue(dt.Rows[0]["GrandTotalGSTPaid"]);
                txtSkipCstoresaleandGstRefund.Text = GetDbDecimalValue(dt.Rows[0]["SkipCstoreSaleandGstRefund"]);
                txtUberCstoresaleandGstRefund.Text = GetDbDecimalValue(dt.Rows[0]["UberCstoreSaleandGstRefund"]);
            }
        }
        //protected void txtTotalGstpaidonRentable_TextChanged(object sender, EventArgs e)
        //{
        //    txtGrandTotalGSTPaid.Text = (Convert.ToDecimal(txtTotalGstpaidonRentable.Text) + Convert.ToDecimal(txtSkipRentGst.Text) + Convert.ToDecimal(txtUberEatsGst.Text) + Convert.ToDecimal(txtDoordashRentGst.Text)).ToString();
        //}
        //protected void txtDoordashRent_TextChanged(object sender, EventArgs e)
        //{
        //    txtGrandTotalGSTPaid.Text = (Convert.ToDecimal(txtTotalGstpaidonRentable.Text) + Convert.ToDecimal(txtSkipRentGst.Text) + Convert.ToDecimal(txtUberEatsGst.Text) + Convert.ToDecimal(txtDoordashRentGst.Text)).ToString();
        //}
        //protected void txtUberEatsGst_TextChanged(object sender, EventArgs e)
        //{
        //    txtGrandTotalGSTPaid.Text = (Convert.ToDecimal(txtTotalGstpaidonRentable.Text) + Convert.ToDecimal(txtSkipRentGst.Text) + Convert.ToDecimal(txtUberEatsGst.Text) + Convert.ToDecimal(txtDoordashRentGst.Text)).ToString();
        //}
        //protected void txtSkipRentGst_TextChanged(object sender, EventArgs e)
        //{
        //    txtGrandTotalGSTPaid.Text = (Convert.ToDecimal(txtTotalGstpaidonRentable.Text) + Convert.ToDecimal(txtSkipRentGst.Text) + Convert.ToDecimal(txtUberEatsGst.Text) + Convert.ToDecimal(txtDoordashRentGst.Text)).ToString();
        //}
    }
}
