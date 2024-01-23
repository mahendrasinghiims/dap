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
using Data_Access;

namespace IMS.Audit
{
    public partial class AuditElectronicSettlement : System.Web.UI.Page
    {
        decimal TotalFuelVolumePDI = 0M, TotalFuelSalePDI = 0M, TotalNonCash = 0M, GiftCardPDI = 0M, RentableSalesGMRent = 0M, CigaretteGMRent = 0M, CarWashRent = 0M, TotalGstpaidonRentable = 0M, SkipRent = 0M, SkipRentGst = 0M, UberEatsRent = 0M,
             UberEatsGst = 0M, DoordashRent = 0M, DoordashRentGst = 0M, SkipUber = 0M, FuelCommission = 0M, TotalGST = 0M, GSTFuelCommission = 0M, SkpiCstoreGSTRefund = 0M, TotalSettlement = 0M, OtherCharges = 0M,
             OtherCredits = 0M, EFTNotification = 0M, FuelSale = 0M, TotalPos = 0M, FuelVolumeLiters = 0M, JournieFuel = 0M, DiffPOS = 0M, TotalDailyRent = 0M, TotalDailyCharges = 0M, TotalDailyCredits = 0M, Settlements = 0M, DiffSettlements = 0M, DiffEFTNotification = 0M, skpiCstoreGSTRefund = 0M, GstReceivedOnFuelCommission = 0M, SkipCstoreSaleandGstRefund = 0M, DoordashCstoresaleandGstRefund = 0M,
             UberCstoreSaleandGstRefund = 0M;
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
                if (Request.QueryString["Date"] != null && Request.QueryString["siteid"] != null)
                {
                    string param1Value = Request.QueryString["Date"];
                    string param2Value = Request.QueryString["siteid"];
                    txtDate.Text = param1Value;//Convert.ToDateTime(param1Value).ToString("yyyy-MM-dd");
                    Session["SId"] = param2Value;
                    if (!string.IsNullOrEmpty(txtDate.Text))
                        ViewState["_parkTenderDetailId"] = Request.QueryString["vid"];
                    decimal.TryParse(ViewState["_parkTenderDetailId"].ToString(), out decimal tenderId);

                    if (tenderId > 0M)
                    {
                        GetTenderDetails();
                    }
                    BindEODfile();
                    FillFueldata();
                    FillConversation();
                    fillForwardTo();
                }
                else
                {

                    Response.Redirect("../default.aspx");
                }
            }
        }
        private void FillFueldata()
        {
            sql = "EXEC [dbo].[usp_GetFuelSaleData] '" + Session["SId"].ToString() + "',1,'" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MMM-dd") + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                txtFuelSale.Text = dt.Rows[0]["TotalAmt"].ToString();
                txtFuelVolumeLiters.Text = dt.Rows[0]["TotalQty"].ToString();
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
                    ViewState["_parkTenderDetailId"] = new TenderProvider().GetParkTenderIdByDate(txtDate.Text, Session["SId"].ToString());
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
                decimal.TryParse(txtSkipUberDoordashAdjustments.Text, out SkipUber);
                decimal.TryParse(txtFuelCommission.Text, out FuelCommission);
                decimal.TryParse(txtGSTReceivedOnFuelcommission.Text, out GstReceivedOnFuelCommission);
                decimal.TryParse(txtSkipCstoreSaleandGstRefund.Text, out SkipCstoreSaleandGstRefund);
                decimal.TryParse(txtDoordashCstoresaleandGstRefund.Text, out DoordashCstoresaleandGstRefund);
                decimal.TryParse(txUberCstoreSaleandGstRefund.Text, out UberCstoreSaleandGstRefund);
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
                //decimal.TryParse(txtDoordashCstoresaleandGstRefund.Text, out skpiCstoreGSTRefund);

                TenderDetailParkModel tenderDetailModel = new TenderDetailParkModel();
                tenderDetailModel.ParkTenderID = tenderId;
                tenderDetailModel.TotalFuelVolumePDI = TotalFuelVolumePDI;
                tenderDetailModel.TotalFuelSalePDI = TotalFuelSalePDI;
                tenderDetailModel.TotalNonCash = TotalNonCash;
                tenderDetailModel.GiftCardPDI = GiftCardPDI;
                tenderDetailModel.RentableSalesGMRent = RentableSalesGMRent;
                tenderDetailModel.CigaretteSale = CigaretteGMRent;
                tenderDetailModel.CarWashRent = CarWashRent;
                tenderDetailModel.SkipRent = SkipRent;
                tenderDetailModel.SkipRentGst = SkipRentGst;
                tenderDetailModel.UberEatsRent = UberEatsRent;
                tenderDetailModel.UberEatsGst = UberEatsGst;
                tenderDetailModel.DoordashRent = DoordashRent;
                tenderDetailModel.DoordashRentGst = DoordashRentGst;
                tenderDetailModel.SkipUberDoordashAdjustments = Convert.ToDecimal(txtSkipUberDoordashAdjustments.Text);
                tenderDetailModel.FuelCommission = FuelCommission;
                tenderDetailModel.TotalGSTPaid = TotalGST;
                tenderDetailModel.GstReceivedOnFuelCommission = GstReceivedOnFuelCommission;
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
                tenderDetailModel.GrandTotalGSTPaid = Convert.ToDecimal(txtGrandTotalGSTPaid.Text);
                tenderDetailModel.TotalGstpaidonRentable = TotalGstpaidonRentable;
                tenderDetailModel.SkipCstoreSaleandGstRefund = SkipCstoreSaleandGstRefund;
                tenderDetailModel.UberCstoreSaleandGstRefund = UberCstoreSaleandGstRefund;
                tenderDetailModel.SiteCode = Session["SId"].ToString();
                tenderDetailModel.Remark = txtInit.Text;
                tenderDetailModel.TotalSettlementfromPDI = Convert.ToDecimal(txtTotalSettlement.Text);
                tenderDetailModel.DifferenceSettlements = DiffSettlements;

                msgCode = new TenderProvider().SaveUpdateParkTenderDetail(tenderDetailModel);
                string msg = ScreenMessage.GetScreenMessage(msgCode);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Electronic Settlement saved successfully.');", true);
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }
        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            decimal TotalDailyRentExcedingGST = 0M, TotalDailyCharges = 0M, TotalDailyCredits = 0M;
            txtGrandTotalGSTPaid.Text = (Convert.ToDecimal(txtTotalGstpaidonRentable.Text) + Convert.ToDecimal(txtSkipRentGst.Text) + Convert.ToDecimal(txtUberEatsGst.Text) + Convert.ToDecimal(txtDoordashRentGst.Text)).ToString();
            TotalDailyRentExcedingGST = Convert.ToDecimal(txtRentableSalesGMRent.Text) + Convert.ToDecimal(txtCigaretteGMRent.Text) + Convert.ToDecimal(txtCarWashRent.Text) + Convert.ToDecimal(txtSkipRent.Text) + Convert.ToDecimal(txtUberEatsRent.Text) + Convert.ToDecimal(txtDoordashRent.Text);

            TotalDailyCharges = Convert.ToDecimal(txtTotalFuelSalePDI.Text) + Convert.ToDecimal(txtSkipUberDoordashAdjustments.Text) + Convert.ToDecimal(txtGrandTotalGSTPaid.Text) + Convert.ToDecimal(txtTotalDailyRent.Text) + Convert.ToDecimal(txtOtherCharges.Text);

            TotalDailyCredits = Convert.ToDecimal(txtTotalPos.Text) + Convert.ToDecimal(txtJournieFuel.Text) + Convert.ToDecimal(txtFuelCommission.Text) + Convert.ToDecimal(txtGSTReceivedOnFuelcommission.Text) + +Convert.ToDecimal(txtSkipCstoreSaleandGstRefund.Text) + Convert.ToDecimal(txtDoordashCstoresaleandGstRefund.Text) + Convert.ToDecimal(txUberCstoreSaleandGstRefund.Text) + Convert.ToDecimal(txtOtherCredits.Text);// + Convert.ToDecimal(txtGiftCardPDI.Text) + Convert.ToDecimal(txtFuelCommission.Text)   + Convert.ToDecimal(txtDoordashRent.Text) + Convert.ToDecimal(txtOtherCredits.Text);

            txtDiffPOS.Text = ((Convert.ToDecimal(txtTotalNonCash.Text) - Convert.ToDecimal(txtTotalPos.Text)) - Convert.ToDecimal(txtGiftCardPDI.Text)).ToString();
            txtTotalDailyCharges.Text = TotalDailyCharges.ToString();

            txtTotalDailyRent.Text = TotalDailyRentExcedingGST.ToString();

            txtTotalDailyCredits.Text = TotalDailyCredits.ToString();
            txtSettlements.Text = (TotalDailyCharges - TotalDailyCredits).ToString();
            txtDiffEFTNotification.Text = (Convert.ToDecimal(txtEFTNotification.Text) - Convert.ToDecimal(txtTotalSettlement.Text)).ToString();
            txtDiffSettlements.Text = (Convert.ToDecimal(txtSettlements.Text) - Convert.ToDecimal(txtTotalSettlement.Text)).ToString();
            
        }
        void GetTenderDetails()
        {
            //ViewState["_parkTenderDetailId"] = new TenderProvider().GetParkTenderIdByDate(txtDate.Text, Session["SId"].ToString());
            decimal.TryParse(ViewState["_parkTenderDetailId"].ToString(), out decimal tenderId);
            TenderDetailParkModel model = new TenderProvider().GetParkTenderDetailById(tenderId);
            GetCurrentStatusOfTransaction(model.IsApproved);
            txtDate.Text = model.StrSessionDate;
            txtSettlements.Text = model.Settlements.ToString();
            txtTotalFuelVolumePDI.Text = model.TotalFuelVolume.ToString();
            txtTotalFuelSalePDI.Text = model.TotalFuelSale.ToString();
            txtTotalNonCash.Text = model.TotalNonCashTransaction.ToString();
            txtGiftCardPDI.Text = model.GiftCardSale.ToString();
            txtRentableSalesGMRent.Text = model.RentableSaleGMRent.ToString();
            txtCigaretteGMRent.Text = model.CigaretteSale.ToString();
            txtCarWashRent.Text = model.CarWashRent.ToString();
            txtTotalGstpaidonRentable.Text = model.TotalGstPaidOnRentableSales.ToString();
            txtSkipRent.Text = model.SkipRent.ToString();
            txtSkipRentGst.Text = model.SkipRentGST.ToString();
            txtUberEatsRent.Text = model.UberEatsRent.ToString();
            txtUberEatsGst.Text = model.UberEatsGst.ToString();
            txtDoordashRent.Text = model.DoordashRent.ToString();
            txtSkipUberDoordashAdjustments.Text = model.SkipUberDoordashAdjustments.ToString();
            txtGrandTotalGSTPaid.Text = model.GrandTotalGSTPaid.ToString();
            txtFuelCommission.Text = model.FuelCommission.ToString();
            txtGSTReceivedOnFuelcommission.Text = model.TotalGSTPaid.ToString();
            txtSkipCstoreSaleandGstRefund.Text = model.SkipCstoreSaleandGstRefund.ToString();
            txtDoordashCstoresaleandGstRefund.Text = model.DoordashCstoreSaleandGstRefund.ToString();
            txUberCstoreSaleandGstRefund.Text = model.UberCstoreSaleandGstRefund.ToString();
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
            txtDoordashRentGst.Text = model.DoordashRentGst.ToString();
            txtTotalSettlement.Text = model.TotalSettlementfromPDI.ToString();
            txtGSTReceivedOnFuelcommission.Text = model.GstReceivedOnFuelCommission.ToString();
            txtInit.Text = model.Remark;
            txtTotalPos.Text = model.TotalPOS.ToString();
            txtJournieFuel.Text = model.JournieFuelMerchReimbursement.ToString();
            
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
        private void fillForwardTo()
        {
            DataTable dt = Query.ShowResult.FetchDataTable("EXEC usp_getforwardto '" + Session["EId"].ToString() + "','" + Session["SId"].ToString() + "'");
            if (dt.Rows.Count > 0)
            {

                ddlForwardTo.Items.Clear();
                ddlForwardTo.DataSource = dt;
                ddlForwardTo.DataTextField = "EmpName";
                ddlForwardTo.DataValueField = "ForwardedTo";
                ddlForwardTo.DataBind();
                ddlForwardTo.Items.Insert(0, "<-Select->");
            }
        }
        private void FillConversation()
        {
            try
            {
                sql = "";
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='AES' AND TransactionID=" + ViewState["_parkTenderDetailId"] + " ORDER BY Datetime DESC";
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
        private void InsertConversation(int Status, string FlowType, string ForwardedBy)
        {
            try
            {
                sql = "";
                //string str = "EXEC [dbo].[usp_GetCurrentStatusBankDrops]  " + _CashPayoutId + ",'" + dtFlow.Rows[0][0].ToString() + "' " + Convert.ToInt32(Session["EId"]) + "";
                sql = "EXEC [dbo].[usp_InsertConversation]  " + ViewState["_parkTenderDetailId"] + "," + Session["EId"].ToString() + ",'" + ddlForwardTo.SelectedValue + "','" + txtInit.Text + "','AES'";
                bool val = Query.ShowResult.DMLanguage(sql);
            }
            catch (Exception ex)
            {
                throw;
            }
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
                    sql = "update TenderDetailsPark set IsReturned=0, Status=3,IsApproved=1, ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  ParkTenderID=" + ViewState["_parkTenderDetailId"];
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update TenderDetailsPark set IsReturned=0, Status=3,IsApproved=1,ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  ParkTenderID=" + ViewState["_parkTenderDetailId"];
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "AES", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('electronic settlement is approved.');", true);
                btnApproved.Visible = false;
                btnForwardToManagement.Visible = false;
                btnSubmit.Visible = false;

            }
            catch (Exception ex)
            {

                tran.Rollback();
                contran.Close();
            }
        }
        protected void btnForwardToManagement_Click(object sender, EventArgs e)
        {
            if (ddlForwardTo.SelectedIndex > 0 && txtInit.Text != "")
            {
                string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
                contran = new SqlConnection(cmg);
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                try
                {

                    sql = "update TenderDetailsPark set IsReturned=0, Status=2 where  ParkTenderID=" + ViewState["_parkTenderDetailId"];
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                    InsertConversation(2, "AES", Session["EId"].ToString()); //Forward to management
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('electronic settlement is forward to next level.');", true);
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = false;
                    btnSubmit.Visible = false;

                }
                catch (Exception ex)
                {

                    tran.Rollback();
                    contran.Close();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please select forward to and enter remark');", true);
            }
        }
        private void GetCurrentStatusOfTransaction(bool IsApproved)
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetTransactionCurrentStatus " + ViewState["_parkTenderDetailId"] + ",'AES'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (Session["mRoleID"].ToString() == "3" || Session["mRoleID"].ToString() == "4")
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["ForwardedTo"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnForwardToManagement.Visible = true;
                            btnSubmit.Visible = true;
                        }
                        else { btnApproved.Visible = false; btnForwardToManagement.Visible = false; btnSubmit.Visible = false; }
                    }
                    else
                    {
                        btnSubmit.Visible = false;
                        btnApproved.Visible = false;
                        btnForwardToManagement.Visible = false;
                    }
                }
                else
                {
                    btnSubmit.Visible = true;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }
                if (IsApproved)
                {
                    btnSubmit.Visible = false;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = false;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}