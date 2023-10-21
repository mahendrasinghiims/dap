using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class TenderDetails_Hsuky_EFTNotification : System.Web.UI.Page
    {

        decimal fuelSaleSettlement = 0M, fuelCommissionIncGst = 0M, rentAdjustment = 0M, rentAdjustmentGST = 0M, debitCardPaid = 0M, otherCharges = 0M, otherCredits = 0M, eFTNotification = 0M, diffFuelSale = 0M, status = 0M, diffPOS = 0M,
            netRent = 0M, gstPaidRent = 0M, netFuelCommission = 0M, gstRecvdFC = 0M, totalCredit = 0M, totalDebit = 0M, settlement = 0M, settlementDifference = 0M;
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
                            ViewState["_huskyTenderDetailId"] = new TenderProvider().GetHuskyTenderIdByDate(txtDate.Text);
                        decimal.TryParse(ViewState["_huskyTenderDetailId"].ToString(), out decimal tenderId);

                        if (tenderId > 0M)
                        {
                            GetTenderDetails();
                           // btnCalculate.Text = "Update";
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
                    ViewState["_huskyTenderDetailId"] = new TenderProvider().GetParkTenderIdByDate(txtDate.Text, Session["SId"].ToString());
                decimal.TryParse(ViewState["_huskyTenderDetailId"].ToString(), out decimal tenderId);
                int msgCode = 0;
                decimal.TryParse(txtFuelSaleSettlement.Text, out fuelSaleSettlement);
                decimal.TryParse(txtFuelCommissionIncGST.Text, out fuelCommissionIncGst);
                decimal.TryParse(txtRentAdjustment.Text, out rentAdjustment);
                decimal.TryParse(txtRentAdjustmentGST.Text, out rentAdjustmentGST);
                decimal.TryParse(txtDebitCardPaid.Text, out debitCardPaid);
                decimal.TryParse(txtOtherCharges.Text, out otherCharges);
                decimal.TryParse(txtOtherCredits.Text, out otherCredits);
                decimal.TryParse(txt4348Status.Text, out status);
                decimal.TryParse(txtEFTNotification.Text, out eFTNotification);
                decimal.TryParse(txtDiffFuelSale.Text, out diffFuelSale);
                decimal.TryParse(txtDiffPOS.Text, out diffPOS);
                decimal.TryParse(txtNetRent.Text, out netRent);
                decimal.TryParse(txtGSTPaidRent.Text, out gstPaidRent);
                decimal.TryParse(txtNetFuelCommission.Text, out netFuelCommission);
                decimal.TryParse(txtGSTRecdFC.Text, out gstRecvdFC);
                decimal.TryParse(txtTotalCredit.Text, out totalCredit);
                decimal.TryParse(txtTotalDebit.Text, out totalDebit);
                decimal.TryParse(txtSettlement.Text, out settlement);
                decimal.TryParse(txtSettlementDiff.Text, out settlementDifference);
                if ( otherCharges> 0M && otherCredits > 0M)
                {
                    TenderDetailsHuskyModel tenderDetailModel = new TenderDetailsHuskyModel();
                    tenderDetailModel.HuskyTenderID = tenderId;
                    tenderDetailModel.FuelSaleSettlement = fuelSaleSettlement;
                    tenderDetailModel.FuelCommissionIncludingGST = fuelCommissionIncGst;
                    tenderDetailModel.RentAdjustment = rentAdjustment;
                    tenderDetailModel.RentAdjustmentGST = rentAdjustmentGST;
                    tenderDetailModel.DebitCardPaid = debitCardPaid;
                    tenderDetailModel.OtherCharges = otherCharges;
                    tenderDetailModel.OtherCredits = otherCredits;
                    tenderDetailModel.Status = status;
                    tenderDetailModel.EFTNotification = eFTNotification;
                    tenderDetailModel.DifferenceFuelSale = diffFuelSale;
                    tenderDetailModel.DifferencePOS = diffPOS;
                    tenderDetailModel.NetRent = netRent;
                    tenderDetailModel.GSTPaidOnRent = gstPaidRent;
                    tenderDetailModel.NetFuelCommission = netFuelCommission;
                    tenderDetailModel.GSTReceivedOnFuelCommission = gstRecvdFC;
                    tenderDetailModel.TotalCredit = totalCredit;
                    tenderDetailModel.TotalDebit = totalDebit;
                    tenderDetailModel.Settlement = settlement;
                    tenderDetailModel.SettlementDifference = settlementDifference;
                    //tenderDetailModel.TenderDocNo = txtDocNo.Text.Trim();
                    tenderDetailModel.SaleDocDate = Convert.ToDateTime(txtDate.Text);
                    tenderDetailModel.StrSessionDate = txtDate.Text.Trim();
                    tenderDetailModel.InitiateBy = Session["EId"].ToString();
                    //tenderDetailModel.SiteCode = Session["SId"].ToString();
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
        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtDate.Text))
                ViewState["_parkTenderDetailId"] = new TenderProvider().GetParkTenderIdByDate(txtDate.Text, Session["SId"].ToString());
            decimal.TryParse(ViewState["_parkTenderDetailId"].ToString(), out decimal tenderId);
            TenderDetailParkModel tenderDetailParkModel = new TenderDetailParkModel();
            tenderDetailParkModel = new TenderProvider().GetParkTenderDetailById(tenderId);
            if(tenderDetailParkModel.ParkTenderID>0)
            {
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
                //decimal.TryParse(txtTotalFuelSale.Text, out totalFuelSale);
               // decimal.TryParse(txtTotalFuelSalePDI.Text, out totalFuelSalePDI);
               // //decimal.TryParse(txtTotalFuelVolume.Text, out totalFuelVolume);
               //// decimal.TryParse(txtTotalFuelVolumePDI.Text, out totalFuelVolumePDI);
               // decimal.TryParse(txtTotalNonCash.Text, out totalNonCash);
               // decimal.TryParse(txtGiftCardPDI.Text, out giftCardPDI);
               // decimal.TryParse(txtRentableSalesGMRent.Text, out rentableSalesGMRent);
               // decimal.TryParse(txtCigaretteGMRent.Text, out cigaretteGMRent);
               // decimal.TryParse(txtTotalGST.Text, out totalGST);
               // decimal.TryParse(txtFuelCommission.Text, out fuelCommission);
               // decimal.TryParse(txtSettlements.Text, out settlement);
               // decimal.TryParse(txtEFTNotification.Text, out eFTNotification);
               // decimal.TryParse(txtOtherCharges.Text, out otherCharges);
               // decimal.TryParse(txtOtherCredits.Text, out otherCredits);
               // decimal.TryParse(txtDiffPOS.Text, out diffPOS);
               // decimal.TryParse(txtTotalDailyRent.Text, out totalDailyRent);
               // decimal.TryParse(txtTotalDailyCharges.Text, out totalDailyCharges);
               // decimal.TryParse(txtTotalDailyCredits.Text, out totalDailyCredits);
               // decimal.TryParse(txTotalSettlement.Text, out totalSettlements);
               // decimal.TryParse(txtDiffEFTNotification.Text, out diffEFTNotification);
               // decimal.TryParse(txtDiffSettlements.Text, out diffSettlements);
               // decimal.TryParse(txtGSTFuelCommission.Text, out gSTFuelCommission);
               //// decimal.TryParse(txtSkpiCstoreGSTRefund.Text, out skpiCstoreGSTRefund);
               // diffPOS = (totalNonCash + giftCardPDI) - (tenderDetailParkModel.TotalPOS + tenderDetailParkModel.Coupons);
               // totalDailyRent = rentableSalesGMRent + cigaretteGMRent;
               // totalDailyCharges = totalFuelSalePDI + totalDailyRent + totalGST + otherCharges;
               // totalDailyCredits = tenderDetailParkModel.TotalPOS + fuelCommission + gSTFuelCommission + skpiCstoreGSTRefund + otherCredits;
               // settlement = totalDailyCharges + totalDailyCredits;
               // diffSettlements = settlement - totalSettlements;
               // diffEFTNotification = totalSettlements - otherCharges;
               // txtDiffPOS.Text = diffPOS.ToString();
                //txtTotalDailyRent.Text = totalDailyRent.ToString();
                //txtTotalDailyCharges.Text = totalDailyCharges.ToString();
                //txtTotalDailyCredits.Text = totalDailyCredits.ToString();
                //txtDiffSettlements.Text = diffSettlements.ToString();
                //txtDiffEFTNotification.Text = diffEFTNotification.ToString();
                //txtSettlements.Text = settlement.ToString();
                btnCalculate.Visible = false;
            }
            
        }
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
            ViewState["_hsukyTenderDetailId"] = new TenderProvider().GetParkTenderIdByDate(txtDate.Text, Session["SId"].ToString());
            decimal.TryParse(ViewState["_huskyTenderDetailId"].ToString(), out decimal tenderId);
            TenderDetailsHuskyModel tenderDetailModel = new TenderProvider().GetHuskyTenderDetailById(tenderId);
            txtDate.Text = tenderDetailModel.StrSessionDate;
            tenderDetailModel.HuskyTenderID = tenderId;
            txtFuelSaleSettlement.Text= tenderDetailModel.FuelSaleSettlement.ToString();
            txtFuelCommissionIncGST.Text= tenderDetailModel.FuelCommissionIncludingGST.ToString();
            txtRentAdjustment.Text = tenderDetailModel.RentAdjustment.ToString();
            txtRentAdjustmentGST.Text= tenderDetailModel.RentAdjustmentGST.ToString();
            txtDebitCardPaid.Text= tenderDetailModel.DebitCardPaid.ToString();
            txtOtherCharges.Text= tenderDetailModel.OtherCharges.ToString();
            txtOtherCredits.Text= tenderDetailModel.OtherCredits.ToString();
            txt4348Status.Text= tenderDetailModel.Status.ToString();
            txtEFTNotification.Text= tenderDetailModel.EFTNotification.ToString();
            txtDiffFuelSale.Text= tenderDetailModel.DifferenceFuelSale.ToString();
            txtDiffPOS.Text= tenderDetailModel.DifferencePOS.ToString();
            txtNetRent.Text= tenderDetailModel.NetRent.ToString();
            txtGSTPaidRent.Text= tenderDetailModel.GSTPaidOnRent.ToString();
            txtNetFuelCommission.Text= tenderDetailModel.NetFuelCommission.ToString();
            txtGSTRecdFC.Text= tenderDetailModel.GSTReceivedOnFuelCommission.ToString();
            txtTotalCredit.Text= tenderDetailModel.TotalCredit.ToString();
            txtTotalDebit.Text= tenderDetailModel.TotalDebit.ToString();
            txtSettlement.Text= tenderDetailModel.Settlement.ToString();
            txtSettlementDiff.Text= tenderDetailModel.SettlementDifference.ToString();
            //tenderDetailModel.TenderDocNo = txtDocNo.Text.Trim();
            tenderDetailModel.SaleDocDate = Convert.ToDateTime(txtDate.Text);
            tenderDetailModel.StrSessionDate = txtDate.Text.Trim();
            tenderDetailModel.InitiateBy = Session["EId"].ToString();
            //tenderDetailModel.SiteCode = Session["SId"].ToString();
            tenderDetailModel.ApprovedDate = DateTime.Now;
            //txtSettlements.Text = model.Settlements.ToString();
            //txtEFTNotification.Text = model.EFTNotification.ToString();
            //txtOtherCharges.Text = model.OtherCharges.ToString();
            //txtOtherCredits.Text = model.OtherCredits.ToString();
            //txtTotalPOS.Text = model.TotalPOS.ToString();
            //txtCoupons.Text = model.Coupons.ToString();
            //txtTotalFuelSale.Text = model.TotalFuelSale.ToString();
            //txtTotalFuelVolume.Text = model.TotalFuelVolume.ToString();
            //txtTotalFuelVolumePDI.Text = model.TotalFuelVolumePDI.ToString();
            //txtTotalFuelSalePDI.Text = model.TotalFuelSalePDI.ToString();
            //txtTotalNonCash.Text = model.TotalNonCashTransactions.ToString();
            //txtGiftCardPDI.Text = model.GiftCard.ToString();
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
            txtInit.Text = tenderDetailModel.DEOComment;
        }
    }
}