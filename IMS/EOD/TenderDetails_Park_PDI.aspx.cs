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
    public partial class TenderDetails_Park_PDI : System.Web.UI.Page
    {
        decimal TotalFuelVolumePDI = 0M, TotalFuelSalePDI = 0M, TotalNonCash = 0M, GiftCardPDI = 0M, RentableSalesGMRent = 0M, CigaretteGMRent = 0M, CarWashRent = 0M, TotalGstpaidonRentable = 0M, SkipRent = 0M, SkipRentGst = 0M, UberEatsRent = 0M,
            UberEatsGst = 0M, DoordashRent = 0M, DoordashRentGst = 0M, SkipUber = 0M, FuelCommission = 0M, TotalGST = 0M, GSTFuelCommission = 0M, SkpiCstoreGSTRefund = 0M, TotalSettlement = 0M, OtherCharges = 0M,
            OtherCredits = 0M, EFTNotification = 0M, FuelSale = 0M, TotalPos = 0M, FuelVolumeLiters = 0M, JournieFuel = 0M, DiffPOS = 0M, TotalDailyRent = 0M, TotalDailyCharges = 0M, TotalDailyCredits = 0M, Settlements = 0M, DiffSettlements = 0M, DiffEFTNotification = 0M, skpiCstoreGSTRefund = 0M;

       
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
                            ViewState["_parkTenderDetailId"] = new TenderProvider().GetParkTenderIdByDate(txtDate.Text);
                        decimal.TryParse(ViewState["_parkTenderDetailId"].ToString(), out decimal tenderId);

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
                    BindEODfile();
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        public void BindEODfile()
        {
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate("Sale", Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksByDate("Bulloach", Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            var list = result.Concat(result1);
            dlImg.DataSource = list;
            dlImg.DataBind();
        }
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
                    ViewState["_parkTenderDetailId"] = new TenderProvider().GetParkTenderIdByDate(txtDate.Text);
                decimal.TryParse(ViewState["_parkTenderDetailId"].ToString(), out decimal tenderId);
                int msgCode = 0;
                decimal.TryParse(txtTotalFuelVolumePDI.Text, out TotalFuelVolumePDI);
                decimal.TryParse(txtTotalFuelSalePDI.Text, out TotalFuelSalePDI);
                decimal.TryParse(txtTotalNonCash.Text, out TotalNonCash);
                decimal.TryParse(txtGiftCardPDI.Text, out GiftCardPDI);
                decimal.TryParse(txtRentableSalesGMRent.Text, out RentableSalesGMRent);
                decimal.TryParse(txtCigaretteGMRent.Text, out CigaretteGMRent);
                decimal.TryParse(txtCarWashRent.Text, out CarWashRent);
                decimal.TryParse(txtTotalGstpaidonRentable.Text, out TotalGstpaidonRentable);
                decimal.TryParse(txtSkipRent.Text, out SkipRent);
                decimal.TryParse(txtSkipRentGst.Text, out SkipRentGst);
                decimal.TryParse(txtUberEatsRent.Text, out UberEatsRent);
                decimal.TryParse(txtUberEatsGst.Text, out UberEatsGst);
                decimal.TryParse(txtDoordashRent.Text, out DoordashRent);
                decimal.TryParse(txtDoordashRentGst.Text, out DoordashRentGst);
                decimal.TryParse(txtSkipUber.Text, out SkipUber);
                decimal.TryParse(txtFuelCommission.Text, out FuelCommission);
                decimal.TryParse(txtTotalGST.Text, out TotalGST);
                decimal.TryParse(txtGSTFuelCommission.Text, out GSTFuelCommission);
                decimal.TryParse(txtSkpiCstoreGSTRefund.Text, out SkpiCstoreGSTRefund);
                decimal.TryParse(txTotalSettlement.Text, out TotalSettlement);
                decimal.TryParse(txtOtherCharges.Text, out OtherCharges);
                decimal.TryParse(txtOtherCredits.Text, out OtherCredits);
                decimal.TryParse(txtEFTNotification.Text, out EFTNotification);
                decimal.TryParse(txtFuelSale.Text, out FuelSale);
                decimal.TryParse(txtTotalPos.Text, out TotalPos);
                decimal.TryParse(txtFuelVolumeLiters.Text, out FuelVolumeLiters);
                decimal.TryParse(txtJournieFuel.Text, out JournieFuel);
                decimal.TryParse(txtDiffPOS.Text, out DiffPOS);
                decimal.TryParse(txtTotalDailyRent.Text, out TotalDailyRent);
                decimal.TryParse(txtTotalDailyCharges.Text, out TotalDailyCharges);
                decimal.TryParse(txtTotalDailyCredits.Text, out TotalDailyCredits);
                decimal.TryParse(txtSettlements.Text, out Settlements);
                decimal.TryParse(txtDiffSettlements.Text, out DiffSettlements);
                decimal.TryParse(txtDiffEFTNotification.Text, out DiffEFTNotification);
                decimal.TryParse(txtSkpiCstoreGSTRefund.Text, out skpiCstoreGSTRefund);

                TenderDetailParkModel tenderDetailModel = new TenderDetailParkModel();
                tenderDetailModel.ParkTenderID = tenderId;
                tenderDetailModel.TotalFuelVolumePDI = TotalFuelVolumePDI;
                tenderDetailModel.TotalFuelSalePDI = TotalFuelSalePDI;
                tenderDetailModel.TotalNonCash = TotalNonCash;
                tenderDetailModel.GiftCardPDI = GiftCardPDI;
                tenderDetailModel.RentableSalesGMRent = RentableSalesGMRent;
                tenderDetailModel.SkipRent = SkipRent;
                tenderDetailModel.SkipRentGst = SkipRentGst;
                tenderDetailModel.UberEatsRent = UberEatsRent;
                tenderDetailModel.UberEatsGst = UberEatsGst;
                tenderDetailModel.DoordashRent = DoordashRent;
                tenderDetailModel.DoordashRentGst = DoordashRentGst;
                tenderDetailModel.SkipUber = SkipUber;
                tenderDetailModel.FuelCommission = FuelCommission;
                tenderDetailModel.TotalGSTPaid = TotalGST;
                tenderDetailModel.GSTFuelCommission = GSTFuelCommission;
                tenderDetailModel.SkpiCstoreGSTRefund = SkpiCstoreGSTRefund;
                tenderDetailModel.TotalSettlement = TotalSettlement;
                tenderDetailModel.EFTNotification = EFTNotification;
                tenderDetailModel.OtherCharges = OtherCharges;
                tenderDetailModel.OtherCredits = OtherCredits;
                tenderDetailModel.FuelSale = FuelSale;
                tenderDetailModel.TotalPos = TotalPos;
                tenderDetailModel.FuelVolumeLiters = FuelVolumeLiters;
                tenderDetailModel.JournieFuel = JournieFuel;
                tenderDetailModel.DiffPOS = DiffPOS;
                tenderDetailModel.TotalDailyRent = TotalDailyRent;
                tenderDetailModel.TotalDailyCharges = TotalDailyCharges;
                tenderDetailModel.TotalDailyCredits = TotalDailyCredits;
                tenderDetailModel.Settlements = Settlements;
                tenderDetailModel.DiffEFTNotification = DiffEFTNotification;
                tenderDetailModel.skpiCstoreGSTRefund = skpiCstoreGSTRefund;
                tenderDetailModel.DEOComment = txtInit.Text.Trim();
                tenderDetailModel.TenderDocNo = txtDocNo.Text.Trim();
                tenderDetailModel.SaleDocDate = Convert.ToDateTime(txtDate.Text);
                tenderDetailModel.StrSessionDate = txtDate.Text.Trim();
                tenderDetailModel.InitiateBy = Session["EId"].ToString();                
                tenderDetailModel.DEOComment = txtInit.Text;
                tenderDetailModel.InitiateBy = "";
                tenderDetailModel.InitiateDate = DateTime.Now;
                tenderDetailModel.ApprovedDate = DateTime.Now;
                msgCode = new TenderProvider().SaveUpdateParkTenderDetail(tenderDetailModel);
                string msg = ScreenMessage.GetScreenMessage(msgCode);                
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Tender Details saved successfully.');", true);

            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }
        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            decimal TotalDailyRentExcedingGST = 0M,TotalDailyCharges=0M, TotalDailyCredits=0M;
            TotalDailyRentExcedingGST = Convert.ToDecimal(txtRentableSalesGMRent.Text) + Convert.ToDecimal(txtCigaretteGMRent.Text) + Convert.ToDecimal(txtCarWashRent.Text) + Convert.ToDecimal(txtSkipRent.Text) + Convert.ToDecimal(txtUberEatsRent.Text) + Convert.ToDecimal(txtDoordashRent.Text);
            TotalDailyCharges = Convert.ToDecimal(txtTotalFuelVolumePDI.Text) + Convert.ToDecimal(txtSkipUber.Text) + Convert.ToDecimal(txtGrandTotalGSTPaid.Text) + TotalDailyRentExcedingGST + Convert.ToDecimal(txtOtherCharges.Text);
            TotalDailyCredits = Convert.ToDecimal(txtTotalFuelSalePDI.Text) + Convert.ToDecimal(txtGiftCardPDI.Text) + Convert.ToDecimal(txtFuelCommission.Text) + Convert.ToDecimal(txtTotalGST.Text) + Convert.ToDecimal(txtSkpiCstoreGSTRefund.Text) + Convert.ToDecimal(txtDoordashRent.Text) + Convert.ToDecimal(txtOtherCredits.Text);

            txtDiffPOS.Text = (Convert.ToDecimal(txtTotalNonCash.Text) - TotalDailyRentExcedingGST).ToString();
            txtTotalDailyRent.Text = TotalDailyRentExcedingGST.ToString();
            txtTotalDailyCharges.Text = TotalDailyCharges.ToString();
            txtTotalDailyCredits.Text = TotalDailyCredits.ToString();
            txtSettlements.Text = (TotalDailyCharges - TotalDailyCredits).ToString();
            txtDiffEFTNotification.Text = (Convert.ToDecimal(txtSettlements.Text) - Convert.ToDecimal(txtTotalSettlement.Text)).ToString();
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
            ViewState["_parkTenderDetailId"] = new TenderProvider().GetParkTenderIdByDate(txtDate.Text);
            decimal.TryParse(ViewState["_parkTenderDetailId"].ToString(), out decimal tenderId);
            TenderDetailParkModel model = new TenderProvider().GetParkTenderDetailById(tenderId);
            txtDate.Text = model.StrSessionDate;
            txtSettlements.Text = model.Settlements.ToString();
            //txtEFTNotification.Text = model.EFTNotification.ToString();
            //txtOtherCharges.Text = model.OtherCharges.ToString();
            //txtOtherCredits.Text = model.OtherCredits.ToString();
            //txtTotalPOS.Text = model.TotalPOS.ToString();
            //txtCoupons.Text = model.Coupons.ToString();
            //txtTotalFuelSale.Text = model.TotalFuelSale.ToString();
            //txtTotalFuelVolume.Text = model.TotalFuelVolume.ToString();
            txtTotalFuelVolumePDI.Text = model.TotalFuelVolumePDI.ToString();
            txtTotalFuelSalePDI.Text = model.TotalFuelSalePDI.ToString();
            txtTotalNonCash.Text = model.TotalNonCashTransactions.ToString();
            txtGiftCardPDI.Text = model.GiftCard.ToString();
            txtRentableSalesGMRent.Text = model.RentableSaleGMRent.ToString();
            txtCigaretteGMRent.Text = model.CigaretteGMRent.ToString();
            txtTotalGST.Text = model.TotalGSTPaid.ToString();
            txtFuelCommission.Text = model.FuelCommission.ToString();
            txtGSTFuelCommission.Text = model.GSTFuelCommision.ToString();
            txtSkpiCstoreGSTRefund.Text = model.SkipCStoreSaleAndGSTRefund.ToString();
            txTotalSettlement.Text = model.TotalSettlement.ToString();
            txtSettlements.Text = model.Settlements.ToString();
            txtEFTNotification.Text = model.EFTNotification.ToString();
            txtOtherCharges.Text = model.OtherCharges.ToString();
            txtOtherCredits.Text = model.OtherCredits.ToString();
            txtDiffPOS.Text = model.DifferencePOS.ToString();
            txtTotalDailyRent.Text = model.TotalDailyRent.ToString();
            txtTotalDailyCredits.Text = model.TotalDailyCredits.ToString();
            txtTotalDailyCharges.Text = model.TotalDailyCharges.ToString();
            txtDiffSettlements.Text = model.DifferenceSettlements.ToString();
            txtDiffEFTNotification.Text = model.DifferenceEFTNotifications.ToString();
            txtInit.Text = model.DEOComment;
            txtDoordashRent.Text = model.DoordashRent.ToString();
            txtDoordashRentGst.Text = model.DoordashRentGst.ToString();
            txtSkipUber.Text = model.SkipUber.ToString();
            txtGSTFuelCommission.Text = model.GSTFuelCommission.ToString();
            txtSkpiCstoreGSTRefund.Text = model.SkpiCstoreGSTRefund.ToString();
            txtTotalSettlement.Text = model.TotalSettlement.ToString();
            txtEFTNotification.Text = model.EFTNotification.ToString();

        }
        protected void txtTotalGstpaidonRentable_TextChanged(object sender, EventArgs e)
        {
            txtGrandTotalGSTPaid.Text = (Convert.ToDecimal(txtTotalGstpaidonRentable.Text) + Convert.ToDecimal(txtSkipRentGst.Text) + Convert.ToDecimal(txtUberEatsGst.Text) + Convert.ToDecimal(txtDoordashRentGst.Text)).ToString();
        }
        protected void txtDoordashRent_TextChanged(object sender, EventArgs e)
        {
            txtGrandTotalGSTPaid.Text = (Convert.ToDecimal(txtTotalGstpaidonRentable.Text) + Convert.ToDecimal(txtSkipRentGst.Text) + Convert.ToDecimal(txtUberEatsGst.Text) + Convert.ToDecimal(txtDoordashRentGst.Text)).ToString();
        }
        protected void txtUberEatsGst_TextChanged(object sender, EventArgs e)
        {
            txtGrandTotalGSTPaid.Text = (Convert.ToDecimal(txtTotalGstpaidonRentable.Text) + Convert.ToDecimal(txtSkipRentGst.Text) + Convert.ToDecimal(txtUberEatsGst.Text) + Convert.ToDecimal(txtDoordashRentGst.Text)).ToString();
        }
        protected void txtSkipRentGst_TextChanged(object sender, EventArgs e)
        {
            txtGrandTotalGSTPaid.Text = (Convert.ToDecimal(txtTotalGstpaidonRentable.Text) + Convert.ToDecimal(txtSkipRentGst.Text) + Convert.ToDecimal(txtUberEatsGst.Text) + Convert.ToDecimal(txtDoordashRentGst.Text)).ToString();
        }
    }
}