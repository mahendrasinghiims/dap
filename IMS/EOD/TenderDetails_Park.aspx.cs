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

namespace IMS.EOD
{
    public partial class TenderDetails_Park : System.Web.UI.Page
    {
        decimal cStoreSale = 0M, cigarettes = 0M, btlDepositSkipDish = 0M, skipDishes = 0M, phoneCardSaleAndActFees = 0M, tobaccoSale = 0M, onlineLottoSale = 0M, scratchandwin = 0M, milkSale = 0M, wwfSale = 0M,
                    giftCardSale = 0M, otherSale = 0M, giftCardGiftCertificates = 0M, totalPOS = 0M, coupons = 0M, totalFuelSale = 0M, totalFuelVolume = 0M, totalFuelVolumePDI = 0M, totalNonCash = 0M,
                    giftCardPDI = 0M, rentableSalesGMRent = 0M, cigaretteGMRent = 0M, totalGST = 0M, fuelCommission = 0M, settlement = 0M, eFTNotification = 0M, otherCharges = 0M, otherCredits = 0M,
                    skpiCstoreGSTRefund = 0M, gSTFuelCommission = 0M, totalFuelSalePDI = 0M, diffPOS = 0M, totalDailyRent = 0M, totalDailyCharges = 0M, totalDailyCredits = 0M, totalSettlements = 0M, diffEFTNotification = 0M, diffSettlements = 0M, TotalCStoreSale=0M;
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
        //public void BindEODfile()
        //{
        //    string saleType = "Sale";
        //    List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text));
        //    dlImg.DataSource = result;
        //    dlImg.DataBind();
        //}
        //public void BindMerchandisandFuelSaleAmount()
        //{
        //    salesDocDate = txtDate.Text.ToString();
        //    ConsolidateModel model = new ConsolidateProvider().GetFuelandMerchandiseAMtForDeo(salesDocDate);
        //    if (model != null)
        //    {
        //        txtMerchandise.Text = model.MerchandiseAmount.ToString();
        //        txtFuel.Text = model.FuelSaleAmount.ToString();
        //    }
        //}
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                sql = "";
                sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='Tender' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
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
                DataReader.Close();
                if (!string.IsNullOrEmpty(txtDate.Text))
                    ViewState["_parkTenderDetailId"] = new TenderProvider().GetTenderIdByDate(txtDate.Text);
                decimal.TryParse(ViewState["_parkTenderDetailId"].ToString(), out decimal tenderId);
                int msgCode = 0;
                decimal.TryParse(txtCStoreSale.Text, out cStoreSale);
                decimal.TryParse(txtTobaccoSale.Text, out tobaccoSale);
                decimal.TryParse(txtOnlineLottoSale.Text, out onlineLottoSale);
                decimal.TryParse(txtScratchandWin.Text, out scratchandwin);
                decimal.TryParse(txtBtlDepositSkipDish.Text, out btlDepositSkipDish);
                decimal.TryParse(txtCigarettes.Text, out cigarettes);
                decimal.TryParse(txtSkipDishes.Text, out skipDishes);
                decimal.TryParse(txtPhoneCardSaleAndActFees.Text, out phoneCardSaleAndActFees);
                decimal.TryParse(txtGSTCollected.Text, out giftCardSale);
                decimal.TryParse(txtActivationFee.Text, out TotalCStoreSale);
                decimal.TryParse(txtPSTCollected.Text, out otherSale);
                
                TenderDetailModel tenderDetailModel = new TenderDetailModel();
                tenderDetailModel.TenderId = tenderId;
                tenderDetailModel.CStoreSale = cStoreSale;
                tenderDetailModel.CigaretteSales = cigarettes;
                tenderDetailModel.TobaccoSale = tobaccoSale;                
                tenderDetailModel.OnlineLottoSale = onlineLottoSale;
                tenderDetailModel.ScratchandWin = scratchandwin;
                tenderDetailModel.BottleDepositSkipSale = btlDepositSkipDish;
                tenderDetailModel.SkipDishesSale = skipDishes;
                tenderDetailModel.TotalOnlineSale = Convert.ToDecimal(txtTotalonlineSale.Text);
                tenderDetailModel.PhoneCardActivationFeesSale = phoneCardSaleAndActFees;
                tenderDetailModel.MiscChargesDep = Convert.ToDecimal(txtMiscChargesandDep.Text);
                tenderDetailModel.TotalCStoreSale = TotalCStoreSale;                
                tenderDetailModel.DEOComment = txtInit.Text.Trim();
                tenderDetailModel.TenderDocNo = txtDocNo.Text.Trim();
                tenderDetailModel.SaleDocDate = Convert.ToDateTime(txtDate.Text);
                tenderDetailModel.StrSessionDate = txtDate.Text.Trim();
                tenderDetailModel.InitiateBy = Session["EId"].ToString();
                tenderDetailModel.SiteCode = Session["SId"].ToString();                
                tenderDetailModel.DEOComment = txtInit.Text;
                tenderDetailModel.InitiateBy = "";
                tenderDetailModel.InitiateDate = DateTime.Now;
                tenderDetailModel.ApprovedDate = DateTime.Now;
                tenderDetailModel.GSTCollected = Convert.ToDecimal(txtGSTCollected.Text);
                tenderDetailModel.PSTCollected = Convert.ToDecimal(txtPSTCollected.Text);
                tenderDetailModel.PDIvsCStoreSale = Convert.ToDecimal(txtDiffPDIvsCStoreSale.Text);
                tenderDetailModel.TotalNonCash = Convert.ToDecimal(txtTotalNonCash.Text);

                msgCode = new TenderProvider().SaveUpdateTenderDetail(tenderDetailModel);
                string msg = ScreenMessage.GetScreenMessage(msgCode);
                //Response.Write(msg);
                //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Approval authority details not filled. Contact Administrator.');", true);
                //ClearScreen();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Tender Details saved successfully.');", true);
                Response.Redirect("~/EOD/TenderDetails_Park.aspx");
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
                txtTotalNonCash.Text = model.TotalNonCash.ToString();
                txtDiffPDIvsCStoreSale.Text = model.PDIvsCStoreSale.ToString();
                //txtTotalFuelVolumePDI.Text = model.TotalFuelVolumePDI.ToString();
                //txtTotalFuelSalePDI.Text = model.TotalFuelSalePDI.ToString();
                //txtTotalNonCash.Text = model.TotalNonCashTransactions.ToString();
                //txtGiftCardPDI.Text = model.GiftCardActivationFee.ToString();
                //txtRentableSalesGMRent.Text = model.RentableSaleGMRent.ToString();
                //txtCigaretteGMRent.Text = model.CigaretteGMRent.ToString();
                //txtTotalGST.Text = model.TotalGSTPaid.ToString();
                //txtFuelCommission.Text = model.FuelCommission.ToString();
                //txtGSTFuelCommission.Text = model.GSTFuelCommision.ToString();
                //txtSkpiCstoreGSTRefund.Text = model.SkipCStoreSaleAndGSTRefund.ToString();
                //txTotalSettlement.Text = model.TotalSettlement.ToString();
                //txtSettlements.Text = model.Settlements.ToString();
                //txtEFTNotification.Text = model.EFTNotification.ToString();
                //txtOtherCharges.Text = model.OtherCharges.ToString();
                //txtOtherCredits.Text = model.OtherCredits.ToString();
                //txtDiffPOS.Text = model.DifferencePOS.ToString();
                //txtTotalDailyRent.Text = model.TotalDailyRent.ToString();
                //txtTotalDailyCredits.Text = model.TotalDailyCredits.ToString();
                //txtTotalDailyCharges.Text = model.TotalDailyCharges.ToString();
                //txtDiffSettlements.Text = model.DifferenceSettlements.ToString();
                //txtDiffEFTNotification.Text = model.DifferenceEFTNotifications.ToString();
                txtInit.Text = model.DEOComment;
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