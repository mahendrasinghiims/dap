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
                            ViewState["_parkTenderDetailId"] = new TenderProvider().GetTenderIdByDate(txtDate.Text);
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
                txtCigarettes.Text = ds.Tables[0].Rows[0]["ECigarette"].ToString();
                txtTobaccoSale.Text = ds.Tables[0].Rows[0]["Tobacco"].ToString();
                txtOnlineLottoSale.Text = ds.Tables[0].Rows[0]["TotalSold"].ToString();
                txtScratchandWin.Text = ds.Tables[0].Rows[0]["ScratchWinQty"].ToString();
                //txtWWF.Text = ds.Tables[0].Rows[0]["WWF"].ToString();
                txtPhoneCardSaleAndActFees.Text = ds.Tables[0].Rows[0]["PhoneCard"].ToString();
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
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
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
                //DataReader.Close();
                //if (!string.IsNullOrEmpty(txtDate.Text))
                //    ViewState["_parkTenderDetailId"] = new TenderProvider().GetTenderIdByDate(txtDate.Text);
                //decimal.TryParse(ViewState["_parkTenderDetailId"].ToString(), out decimal tenderId);
                //int msgCode = 0;
                //decimal.TryParse(txtCStoreSale.Text, out cStoreSale);
                //decimal.TryParse(txtTobaccoSale.Text, out tobaccoSale);
                //decimal.TryParse(txtOnlineLottoSale.Text, out onlineLottoSale);
                //decimal.TryParse(txtScratchandWin.Text, out scratchandwin);
                //decimal.TryParse(txtBtlDepositSkipDish.Text, out btlDepositSkipDish);
                //decimal.TryParse(txtCigarettes.Text, out cigarettes);
                //decimal.TryParse(txtSkipDishes.Text, out skipDishes);
                //decimal.TryParse(txtPhoneCardSaleAndActFees.Text, out phoneCardSaleAndActFees);
                //decimal.TryParse(txtGSTCollected.Text, out giftCardSale);
                //decimal.TryParse(txtActivationFee.Text, out TotalCStoreSale);
                //decimal.TryParse(txtPSTCollected.Text, out otherSale);

                //TenderDetailModel tenderDetailModel = new TenderDetailModel();
                //tenderDetailModel.TenderId = tenderId;
                //tenderDetailModel.CStoreSale = cStoreSale;
                //tenderDetailModel.CigaretteSales = cigarettes;
                //tenderDetailModel.TobaccoSale = tobaccoSale;
                //tenderDetailModel.OnlineLottoSale = onlineLottoSale;
                //tenderDetailModel.ScratchandWin = scratchandwin;
                //tenderDetailModel.BottleDepositSkipSale = btlDepositSkipDish;
                //tenderDetailModel.SkipDishesSale = skipDishes;
                //tenderDetailModel.TotalOnlineSale = Convert.ToDecimal(txtTotalonlineSale.Text);
                //tenderDetailModel.PhoneCardActivationFeesSale = phoneCardSaleAndActFees;
                //tenderDetailModel.MiscChargesDep = Convert.ToDecimal(txtMiscChargesandDep.Text);
                //tenderDetailModel.TotalCStoreSale = TotalCStoreSale;
                //tenderDetailModel.DEOComment = txtInit.Text.Trim();
                //tenderDetailModel.TenderDocNo = txtDocNo.Text.Trim();
                //tenderDetailModel.SaleDocDate = Convert.ToDateTime(txtDate.Text);
                //tenderDetailModel.StrSessionDate = txtDate.Text.Trim();
                //tenderDetailModel.InitiateBy = Session["EId"].ToString();
                //tenderDetailModel.SiteCode = Session["SId"].ToString();
                //tenderDetailModel.DEOComment = txtInit.Text;
                //tenderDetailModel.InitiateBy = "";
                //tenderDetailModel.InitiateDate = DateTime.Now;
                //tenderDetailModel.ApprovedDate = DateTime.Now;
                //tenderDetailModel.GSTCollected = Convert.ToDecimal(txtGSTCollected.Text);
                //tenderDetailModel.PSTCollected = Convert.ToDecimal(txtPSTCollected.Text);
                //tenderDetailModel.PDIvsCStoreSale = Convert.ToDecimal(txtDiffPDIvsCStoreSale.Text);
                //tenderDetailModel.TotalNonCash = Convert.ToDecimal(txtTotalNonCash.Text);

                sql = "";
                sql = "EXEC [dbo].[usp_InsertCstoreConsolidate] '" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDocNo.Text + "','" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MM-dd") + "','" + txtCStoreSale.Text + "','" + txtCigarettes.Text + "','" + txtTobaccoSale.Text + "','" + txtOnlineLottoSale.Text + "','" + txtScratchandWin.Text + "','" + txtBtlDepositSkipDish.Text + "','"+ txtSkipDishes.Text+ "', " +
                    "'" + txtTotalonlineSale.Text + "','" + txtPhoneCardSaleAndActFees.Text + "','" + txtMiscChargesandDep.Text + "','" + txtActivationFee.Text + "','" + txtGSTCollected.Text + "','" + txtPSTCollected.Text + "','" + txtTotalNonCash.Text + "','" + txtDiffPDIvsCStoreSale.Text + "','" + txtTotalFuelVolumePDI.Text + "','" + txtTotalFuelSalePDI.Text + "','" + txtTotalNonCashTransaction.Text + "','" + txtGiftCardPDI.Text + "','" + txtRentableSalesGMRent.Text + "','"+ txtCarWashRent.Text+ "','"+ txtTotalGstpaidonRentable.Text+ "'," +
                    "'"+ txtSkipRent.Text+ "','"+ txtSkipRentGst.Text+ "','"+ txtDoordashRent.Text+ "','"+ txtDoordashRentGst.Text+ "','"+ txtSkipUber.Text+ "','"+ txtGrandTotalGSTPaid.Text+ "','"+ txtFuelCommission.Text+ "','"+ txtTotalGST.Text+ "','"+ txtSkipCstoresaleandGstRefund.Text+ "','"+ txtUberCstoresaleandGstRefund.Text+ "','"+ txtOtherCharges.Text+ "','"+ txtOtherCredits.Text+ "','"+ txtTotalSettlement.Text+ "','"+ txtEFTNotification .Text+ "',0,0,0,'"+ Session["EId"].ToString() + "','"+ txtInit.Text + "','"+ arr[0].ToString()+"'";
                DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
                //msgCode = new TenderProvider().SaveUpdateTenderDetail(tenderDetailModel);
                //string msg = ScreenMessage.GetScreenMessage(msgCode);
                //Response.Write(msg);
                //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Approval authority details not filled. Contact Administrator.');", true);
                //ClearScreen();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Consolidation Details saved successfully.');", true);
                //Response.Redirect("~/EOD/TenderDetails_Park.aspx");
                //}
                //else
                //{
                //    msgCode = (int)ScreenMessageEnum.FieldsCannotBeLeftBlank;
                //    lblMsg.Text = ScreenMessage.GetScreenMessage(msgCode);
                //}
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }

        void GetTenderDetails()
        {
            ViewState["_parkTenderDetailId"] = new TenderProvider().GetTenderIdByDate(txtDate.Text);
            decimal.TryParse(ViewState["_parkTenderDetailId"].ToString(), out decimal tenderId);
            TenderDetailModel model = new TenderProvider().GetTenderDetailById(tenderId, Session["SId"].ToString());
            if (model != null)
            {
                txtDate.Text = model.StrSessionDate;
                txtCStoreSale.Text = model.CStoreSale.ToString();
                //txtCigarettes.Text = model.CigaretteSale.ToString();
                txtTobaccoSale.Text = model.TobaccoSale.ToString();
                txtOnlineLottoSale.Text = model.OnlineLottoSale.ToString();
                txtScratchandWin.Text = model.ScratchandWin.ToString();
                txtBtlDepositSkipDish.Text = model.BottleDepositSkipSale.ToString();
                txtSkipDishes.Text = model.SkipDishesSale.ToString();
                txtPhoneCardSaleAndActFees.Text = model.PhoneCardActivationFeesSale.ToString();
                txtGSTCollected.Text = model.GSTCollected.ToString();
                txtCigarettes.Text = model.CigaretteSales.ToString();
                txtPSTCollected.Text = model.PSTCollected.ToString();
                txtMiscChargesandDep.Text = model.MiscChargesDep.ToString();
                txtTotalonlineSale.Text = model.TotalOnlineSale.ToString();
                txtActivationFee.Text = model.TotalCStoreSale.ToString();
                txtTotalNonCashTransaction.Text = model.TotalNonCash.ToString();
                txtDiffPDIvsCStoreSale.Text = model.PDIvsCStoreSale.ToString();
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
                txtTotalFuelVolumePDI.Text = dt.Rows[0]["TotalFuelVolume"].ToString();
                txtTotalFuelSalePDI.Text = dt.Rows[0]["TotalFuelSale"].ToString();
                txtTotalNonCashTransaction.Text = dt.Rows[0]["TotalNonCashTransaction"].ToString();
                txtGiftCardPDI.Text = dt.Rows[0]["GiftCardSale"].ToString();
                txtRentableSalesGMRent.Text = dt.Rows[0]["RentableSaleGMRent"].ToString();
                txtCigaretteGMRent.Text = dt.Rows[0]["CigaretteSale"].ToString();
                txtTotalGST.Text = dt.Rows[0]["TotalGstPaidOnRentableSales"].ToString();
                txtFuelCommission.Text = dt.Rows[0]["FuelCommission"].ToString();
                //txtGSTFuelCommission.Text = dt.Rows[0]["GSTFuelCommision"].ToString();
                txtSkpiCstoreGSTRefund.Text = dt.Rows[0]["SkipCStoreSaleAndGSTRefund"].ToString();
                //txTotalSettlement.Text = dt.Rows[0]["TotalSettlement"].ToString();
                //txtEFTNotification.Text = dt.Rows[0]["EFTNotification"].ToString();
                txtOtherCharges.Text = dt.Rows[0]["OtherCharges"].ToString();
                txtOtherCredits.Text = dt.Rows[0]["OtherCredits"].ToString();
                txtCarWashRent.Text = dt.Rows[0]["CarWashRent"].ToString();
                txtTotalGstpaidonRentable.Text = dt.Rows[0]["TotalGstPaidOnRentableSales"].ToString();
                txtSkipRent.Text = dt.Rows[0]["SkipRent"].ToString();
                txtSkipRentGst.Text = dt.Rows[0]["SkipRentGST"].ToString();
                txtUberEatsRent.Text = dt.Rows[0]["UberEatsRent"].ToString();
                txtUberEatsGst.Text = dt.Rows[0]["UberEatsGst"].ToString();
                //txtInit.Text = dt.Rows[0]["DEOComment"].ToString();
                txtDoordashRent.Text = dt.Rows[0]["DoordashRent"].ToString();
                txtDoordashRentGst.Text = dt.Rows[0]["DoordashRentGst"].ToString();
                txtSkipUber.Text = dt.Rows[0]["SkipUberDoordashAdjustments"].ToString();
                //txtGSTFuelCommission.Text = dt.Rows[0]["GSTFuelCommission"].ToString();
                txtSkpiCstoreGSTRefund.Text = dt.Rows[0]["SkipCstoreSaleandGstRefund"].ToString();
                txtTotalSettlement.Text = dt.Rows[0]["TotalSettlementfromPDI"].ToString();
                txtEFTNotification.Text = dt.Rows[0]["EFTNotification"].ToString();
                txtGrandTotalGSTPaid.Text = dt.Rows[0]["GrandTotalGSTPaid"].ToString();
                txtSkipCstoresaleandGstRefund.Text = dt.Rows[0]["SkipCstoreSaleandGstRefund"].ToString();
                txtUberCstoresaleandGstRefund.Text = dt.Rows[0]["UberCstoreSaleandGstRefund"].ToString();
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
