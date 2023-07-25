using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

namespace IMS.EOD
{
    public partial class TenderDetails_Husky : System.Web.UI.Page
    {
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
                            ViewState["_huskyTenderDetailId"] = new TenderProvider().GetHuskyTenderIdByDate(txtDate.Text);
                            decimal.TryParse(ViewState["_huskyTenderDetailId"].ToString(), out decimal tenderId);
                            if (tenderId > 0M)
                            {
                                GetTenderDetails();
                                //btnCalculate.Text = "Update";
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
                    ViewState["_huskyTenderDetailId"] = new TenderProvider().GetHuskyTenderIdByDate(txtDate.Text);
                decimal.TryParse(ViewState["_huskyTenderDetailId"].ToString(), out decimal tenderId);
                int msgCode = 0;
                decimal totalSale = 0M, code100MotorFuelSale = 0M, vapePST=0M,totalPOS = 0M,lottoSale = 0M, cStoreSale = 0M, cigaretteSale = 0M, tobaccoSale = 0M, phonePrepaidCards = 0M, financialCards = 0M, depositEnvironment = 0M, gstCollected = 0M, gSTVape = 0M,
                    pstCollected = 0M, gstHstFuel = 0M, fuelVolumeLitres = 0M, creditPayment = 0M, huskyRewards = 0M;
                decimal.TryParse(txtTotalSale.Text, out totalSale);
                decimal.TryParse(txtMotorFuelSaleDollar.Text, out code100MotorFuelSale);
                decimal.TryParse(txtCstoreSale.Text, out cStoreSale);
                decimal.TryParse(txtCigarette.Text, out cigaretteSale);
                decimal.TryParse(txtTobacco.Text, out tobaccoSale);
                decimal.TryParse(txtLottoSale.Text, out lottoSale);
                decimal.TryParse(txtPrepaidCards.Text, out phonePrepaidCards);
                decimal.TryParse(txtFinancialCards.Text, out financialCards);
                decimal.TryParse(txtDepositEnvironment.Text, out depositEnvironment);
                decimal.TryParse(txtGSTCollected.Text, out gstCollected);
                decimal.TryParse(txtGSTVape.Text, out gSTVape);
                decimal.TryParse(txtPSTCollected.Text, out pstCollected);
                decimal.TryParse(txtGSTHSTFuel.Text, out gstHstFuel);
                decimal.TryParse(txtFuelVolumeLtrs.Text, out fuelVolumeLitres);
                decimal.TryParse(txtCreditPayment.Text, out creditPayment);
                decimal.TryParse(txtHuskyRewards.Text, out huskyRewards);
                decimal.TryParse(txtTotalPOS.Text, out totalPOS);
                decimal.TryParse(txtVapePST.Text, out vapePST);
                if (totalSale > 0M || code100MotorFuelSale > 0M || cStoreSale > 0M || cigaretteSale> 0M || tobaccoSale > 0M || phonePrepaidCards >0M || financialCards > 0M || depositEnvironment > 0M || gstCollected > 0M || gSTVape > 0M || pstCollected > 0M || gstHstFuel > 0M || fuelVolumeLitres > 0M || creditPayment> 0M || huskyRewards>0M)
                {
                    TenderDetailsHuskyModel tenderDetailModel = new TenderDetailsHuskyModel();
                    tenderDetailModel.TotalSale = totalSale;
                    tenderDetailModel.StrSessionDate = txtDate.Text;
                    tenderDetailModel.SaleDocDate =Convert.ToDateTime(txtDate.Text);
                    tenderDetailModel.Code100MotorFuelSale = code100MotorFuelSale;
                    tenderDetailModel.CStoreSale = cStoreSale;
                    tenderDetailModel.Code2CigaretteSale = cigaretteSale;
                    tenderDetailModel.Code3TobaccoSale = tobaccoSale;
                    tenderDetailModel.Code27LottoSale = lottoSale;
                    tenderDetailModel.Code32PhonePrepaidCards = phonePrepaidCards;
                    tenderDetailModel.Code34FinancialCards = financialCards;
                    tenderDetailModel.Code89DepositEnvironment = depositEnvironment;
                    tenderDetailModel.GSTCollected = gstCollected;
                    tenderDetailModel.GSTonVape = gSTVape;
                    tenderDetailModel.PSTCollected = pstCollected;
                    tenderDetailModel.GSTHSTFuel = gstHstFuel;
                    tenderDetailModel.FuelVolumeLitres = fuelVolumeLitres;
                    tenderDetailModel.CreditPaymentTypeTotal = creditPayment;
                    tenderDetailModel.HuskyRewards = huskyRewards;
                    tenderDetailModel.TotalPOS = totalPOS;
                    tenderDetailModel.DEOComment = txtInit.Text;
                    tenderDetailModel.InitiateBy = "";
                    tenderDetailModel.VapePST = vapePST;
                    tenderDetailModel.InitiateDate = DateTime.Now;
                    tenderDetailModel.ApprovedDate = DateTime.Now;
                    msgCode = new TenderProvider().SaveUpdateHuskyTenderDetail(tenderDetailModel);
                    string msg = ScreenMessage.GetScreenMessage(msgCode);
                    //Response.Write(msg);
                    //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Approval authority details not filled. Contact Administrator.');", true);
                    //ClearScreen();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Tender Details saved successfully.');", true);
                }
                else
                {
                    msgCode = (int)ScreenMessageEnum.FieldsCannotBeLeftBlank;
                    lblMsg.Text = ScreenMessage.GetScreenMessage(msgCode);
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }
        //protected void btnCalculate_Click(object sender, EventArgs e)
        //{
        //    decimal.TryParse(ViewState["_parkTenderDetailId"].ToString(), out decimal tenderDetailId);
        //    decimal.TryParse(txtCStoreSale.Text, out cStoreSale);
        //    decimal.TryParse(txtTobaccoSale.Text, out tobaccoSale);
        //    decimal.TryParse(txtOnlineLottoSale.Text, out onlineLottoSale);
        //    decimal.TryParse(txtScratchandWin.Text, out scratchandwin);
        //    decimal.TryParse(txtBtlDepositSkipDish.Text, out btlDepositSkipDish);
        //    decimal.TryParse(txtCigarettes.Text, out cigarettes);
        //    decimal.TryParse(txtSkipDishes.Text, out skipDishes);
        //    decimal.TryParse(txtPhoneCardSaleAndActFees.Text, out phoneCardSaleAndActFees);
        //    decimal.TryParse(txtGiftCardSale.Text, out giftCardSale);
        //    decimal.TryParse(txtActivationFee.Text, out giftCardGiftCertificates);
        //    decimal.TryParse(TextOtherSale.Text, out otherSale);
        //    decimal.TryParse(txtTotalPOS.Text, out totalPOS);
        //    decimal.TryParse(txtCoupons.Text, out coupons);
        //    decimal.TryParse(txtTotalFuelSale.Text, out totalFuelSale);
        //    decimal.TryParse(txtTotalFuelSalePDI.Text, out totalFuelSalePDI);
        //    decimal.TryParse(txtTotalFuelVolume.Text, out totalFuelVolume);
        //    decimal.TryParse(txtTotalFuelVolumePDI.Text, out totalFuelVolumePDI);
        //    decimal.TryParse(txtTotalNonCash.Text, out totalNonCash);
        //    decimal.TryParse(txtGiftCardPDI.Text, out giftCardPDI);
        //    decimal.TryParse(txtRentableSalesGMRent.Text, out rentableSalesGMRent);
        //    decimal.TryParse(txtCigaretteGMRent.Text, out cigaretteGMRent);
        //    decimal.TryParse(txtTotalGST.Text, out totalGST);
        //    decimal.TryParse(txtFuelCommission.Text, out fuelCommission);
        //    decimal.TryParse(txtSettlements.Text, out settlement);
        //    decimal.TryParse(txtEFTNotification.Text, out eFTNotification);
        //    decimal.TryParse(txtOtherCharges.Text, out otherCharges);
        //    decimal.TryParse(txtOtherCredits.Text, out otherCredits);
        //    decimal.TryParse(txtDiffPOS.Text, out diffPOS);
        //    decimal.TryParse(txtTotalDailyRent.Text, out totalDailyRent);
        //    decimal.TryParse(txtTotalDailyCharges.Text, out totalDailyCharges);
        //    decimal.TryParse(txtTotalDailyCredits.Text, out totalDailyCredits);
        //    decimal.TryParse(txTotalSettlement.Text, out totalSettlements);
        //    decimal.TryParse(txtDiffEFTNotification.Text, out diffEFTNotification);
        //    decimal.TryParse(txtDiffSettlements.Text, out diffSettlements);
        //    decimal.TryParse(txtGSTFuelCommission.Text, out gSTFuelCommission);
        //    decimal.TryParse(txtSkpiCstoreGSTRefund.Text, out skpiCstoreGSTRefund);
        //    diffPOS = (totalNonCash + giftCardPDI)-(totalPOS+coupons);
        //    totalDailyRent = rentableSalesGMRent + cigaretteGMRent;
        //    totalDailyCharges = totalFuelSalePDI + totalDailyRent + totalGST + otherCharges;
        //    totalDailyCredits = totalPOS + fuelCommission + gSTFuelCommission + skpiCstoreGSTRefund + otherCredits;
        //    settlement = totalDailyCharges = totalDailyCredits;
        //    diffSettlements = settlement - totalSettlements;
        //    diffEFTNotification = totalSettlements - otherCharges;
        //    txtDiffPOS.Text = diffPOS.ToString();
        //    txtTotalDailyRent.Text = totalDailyRent.ToString();
        //    txtTotalDailyCharges.Text = totalDailyCharges.ToString();
        //    txtTotalDailyCredits.Text = totalDailyCredits.ToString();
        //    txtDiffSettlements.Text = diffSettlements.ToString();
        //    txtDiffEFTNotification.Text = diffEFTNotification.ToString();
        //    btnCalculate.Visible = false;
        //}
        //void ClearScreen()
        //{
        //    txtDocNo.Text = txtDate.Text = txtCStoreSale.Text = txtTobaccoSale.Text = txtOnlineLottoSale.Text =
        //        txtScratchandWin.Text = txtGiftCardSale.Text =
        //    txtActivationFee.Text = TextOtherSale.Text = txtTotAllCat.Text = txtDifference.Text = txtMerchandise.Text =
        //    txtFuel.Text = txtTax.Text = txtContainerDep.Text = txtDiscount.Text = txtSalesTaxTotal.Text = txtAirmileCash.Text =
        //    txtAirMilesCollector.Text = txtDebit.Text = txtCredit.Text = txtLottoWinner.Text = txtUberEats.Text =
        //    txtCash.Text = txtPayout.Text = txtSafeDrop.Text = txttotalTender.Text = txtOverShort.Text = string.Empty;
        //}
        void GetTenderDetails()
        {
            ViewState["_huskyTenderDetailId"] = new TenderProvider().GetHuskyTenderIdByDate(txtDate.Text);
            decimal.TryParse(ViewState["_huskyTenderDetailId"].ToString(), out decimal tenderId);
            TenderDetailsHuskyModel tenderDetailModel = new TenderProvider().GetHuskyTenderDetailById(tenderId);
            txtTotalSale.Text = tenderDetailModel.TotalSale.ToString();
            txtVapePST.Text = tenderDetailModel.VapePST.ToString();
            txtDate.Text = tenderDetailModel.SaleDocDate.ToString();
            txtMotorFuelSaleDollar.Text = tenderDetailModel.Code100MotorFuelSale.ToString();
            txtCstoreSale.Text = tenderDetailModel.CStoreSale.ToString();
            txtCigarette.Text = tenderDetailModel.Code2CigaretteSale.ToString();
            txtTobacco.Text = tenderDetailModel.Code3TobaccoSale.ToString();
            txtLottoSale.Text = tenderDetailModel.Code27LottoSale.ToString();
            txtPrepaidCards.Text = tenderDetailModel.Code32PhonePrepaidCards.ToString();
            txtFinancialCards.Text = tenderDetailModel.Code34FinancialCards.ToString();
            txtDepositEnvironment.Text = tenderDetailModel.Code89DepositEnvironment.ToString();
            txtGSTCollected.Text = tenderDetailModel.GSTCollected.ToString();
            txtGSTVape.Text = tenderDetailModel.GSTonVape.ToString();
            txtPSTCollected.Text = tenderDetailModel.PSTCollected.ToString();
            txtGSTHSTFuel.Text = tenderDetailModel.GSTHSTFuel.ToString();
            txtFuelVolumeLtrs.Text = tenderDetailModel.FuelVolumeLitres.ToString();
            txtCreditPayment.Text= tenderDetailModel.CreditPaymentTypeTotal.ToString();
            txtHuskyRewards.Text= tenderDetailModel.HuskyRewards.ToString();
            txtTotalPOS.Text= tenderDetailModel.TotalPOS.ToString();
            tenderDetailModel.DEOComment = txtInit.Text;
            tenderDetailModel.InitiateBy = "";
            tenderDetailModel.InitiateDate = DateTime.Now;
            tenderDetailModel.ApprovedDate = DateTime.Now;
            txtInit.Text = tenderDetailModel.DEOComment;
        }
    }
}