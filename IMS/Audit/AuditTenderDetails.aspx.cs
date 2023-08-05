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
    public partial class AuditTenderDetails : System.Web.UI.Page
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
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    if (Request.QueryString["VId"] != null)
                    {

                        ViewState["_tenderDetailId"] = Request.QueryString["vid"];
                        txtDate.Text = Request.QueryString["Date"].ToString();

                        // txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                        BindMerchandisandFuelSaleAmount();
                        BindEODfile();
                        string str = "T" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
                        txtDocNo.Text = new TenderProvider().GenerateDocumentNoBySiteId(str);
                        GetTenderDetails();
                    }
                    GetCurrentStatusOfTransaction();
                    FillConversation();
                    fillForwardTo();
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        private void fillForwardTo()
        {
            DataTable dt = Query.ShowResult.FetchDataTable("EXEC usp_getforwardto '" + Session["EId"].ToString() + "','"+ Session["SId"].ToString()+"'");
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
        public void BindEODfile()
        {
            string saleType = "Sale";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            dlImg.DataSource = result;
            dlImg.DataBind();
        }
        public void BindMerchandisandFuelSaleAmount()
        {
            salesDocDate = txtDate.Text.ToString();
            ConsolidateModel model = new ConsolidateProvider().GetFuelandMerchandiseAMtForDeo(salesDocDate, Session["SId"].ToString());
            if (model != null)
            {
                txtMerchandise.Text = model.MerchandiseAmount.ToString();
                txtFuel.Text = model.FuelSaleAmount.ToString();
            }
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

                int msgCode = 0;
                decimal cStoreSale = 0M, tobaccoSale = 0M, onlineLottoSale = 0M, scratchandwin = 0M, milkSale = 0M, wwfSale = 0M,
                    phoneCardSale = 0M, giftCardSale = 0M, activationFee = 0M, otherSale = 0M, totalofAllCategories = 0M, differenceOfCategories = 0M,
                    merchandiseSale = 0M, fuelSale = 0M, tax = 0M, containerDeposits = 0M, discounts = 0M, totalofSalesandTax = 0M, airmileCash = 0M,
                    airmileCollector = 0M, debit = 0M, credit = 0M, lotteryWinner = 0M, uberEats = 0M, cash = 0M, payouts = 0M, safeDrop = 0M, totalOfTender = 0M,
                    shortage = 0M, giftCardActivation = 0M, CarWash = 0M;
                decimal.TryParse(ViewState["_tenderDetailId"].ToString(), out decimal tenderDetailId);
                decimal.TryParse(txtCStoreSale.Text, out cStoreSale);
                decimal.TryParse(txtTobaccoSale.Text, out tobaccoSale);
                decimal.TryParse(txtOnlineLottoSale.Text, out onlineLottoSale);
                decimal.TryParse(txtScratchandWin.Text, out scratchandwin);
                decimal.TryParse(txtMilkSale.Text, out milkSale);
                decimal.TryParse(txtWWF.Text, out wwfSale);
                decimal.TryParse(txtPhoneCardSale.Text, out phoneCardSale);
                decimal.TryParse(txtGiftCardSale.Text, out giftCardSale);
                decimal.TryParse(txtActivationFee.Text, out activationFee);
                decimal.TryParse(TextOtherSale.Text, out otherSale);
                decimal.TryParse(txtTotAllCat.Text, out totalofAllCategories);
                decimal.TryParse(txtDifference.Text, out differenceOfCategories);
                decimal.TryParse(txtMerchandise.Text, out merchandiseSale);
                decimal.TryParse(txtFuel.Text, out fuelSale);
                decimal.TryParse(txtTax.Text, out tax);
                decimal.TryParse(txtContainerDep.Text, out containerDeposits);
                decimal.TryParse(txtDiscount.Text, out discounts);
                decimal.TryParse(txtSalesTaxTotal.Text, out totalofSalesandTax);
                decimal.TryParse(txtAirmileCash.Text, out airmileCash);
                decimal.TryParse(txtAirMilesCollector.Text, out airmileCollector);
                decimal.TryParse(txtDebit.Text, out debit);
                decimal.TryParse(txtCredit.Text, out credit);
                decimal.TryParse(txtLottoWinner.Text, out lotteryWinner);
                decimal.TryParse(txtUberEats.Text, out uberEats);
                decimal.TryParse(txtCash.Text, out cash);
                decimal.TryParse(txtPayout.Text, out payouts);
                decimal.TryParse(txtSafeDrop.Text, out safeDrop);
                decimal.TryParse(txttotalTender.Text, out totalOfTender);
                decimal.TryParse(txtOverShort.Text, out shortage);
                decimal.TryParse(txtGiftCardActivation.Text, out giftCardActivation);
                decimal.TryParse(txtCarWash.Text, out CarWash);
                if (totalofSalesandTax > 0M && totalOfTender > 0M)
                {
                    TenderDetailModel tenderDetailModel = new TenderDetailModel();
                    tenderDetailModel.TenderId = tenderDetailId;
                    tenderDetailModel.CStoreSale = cStoreSale;
                    tenderDetailModel.TobaccoSale = tobaccoSale;
                    tenderDetailModel.OnlineLottoSale = onlineLottoSale;
                    tenderDetailModel.ScratchandWin = scratchandwin;
                    tenderDetailModel.MilkSale = milkSale;
                    tenderDetailModel.WWFSale = wwfSale;
                    tenderDetailModel.PhoneCardSale = phoneCardSale;
                    tenderDetailModel.GiftCardSale = giftCardSale;
                    tenderDetailModel.ActivationFee = activationFee;
                    tenderDetailModel.OtherSale = otherSale;
                    tenderDetailModel.TotalOfCategoriesSale = totalofAllCategories;
                    tenderDetailModel.DifferenceOfCategory = differenceOfCategories;
                    tenderDetailModel.MerchandiseSale = merchandiseSale;
                    tenderDetailModel.FuelSale = fuelSale;
                    tenderDetailModel.Tax = tax;
                    tenderDetailModel.ContainerDeposit = containerDeposits;
                    tenderDetailModel.Discount = discounts;
                    tenderDetailModel.GiftCardActivationFee = giftCardActivation;
                    tenderDetailModel.TotalOfSaleandTax = totalofSalesandTax;
                    tenderDetailModel.AirmileCash = airmileCash;
                    tenderDetailModel.AirmileCollector = airmileCollector;
                    tenderDetailModel.Debit = debit;
                    tenderDetailModel.Credit = credit;
                    tenderDetailModel.LotteryWinner = lotteryWinner;
                    tenderDetailModel.UberEats = uberEats;
                    tenderDetailModel.Cash = cash;
                    tenderDetailModel.Payout = payouts;
                    tenderDetailModel.SafeDrop = safeDrop;
                    tenderDetailModel.Shortage = shortage;
                    tenderDetailModel.TotalOfTender = totalOfTender;
                    tenderDetailModel.DEOComment = txtInit.Text.Trim();
                    tenderDetailModel.TenderDocNo = txtDocNo.Text.Trim();
                    tenderDetailModel.SaleDocDate = Convert.ToDateTime(txtDate.Text);
                    tenderDetailModel.StrSessionDate = txtDate.Text.Trim();
                    tenderDetailModel.InitiateBy = Session["EId"].ToString();
                    tenderDetailModel.SiteCode = Session["SId"].ToString();
                    tenderDetailModel.App1 = arr[0].ToString();
                    tenderDetailModel.App2 = arr[1].ToString();
                    tenderDetailModel.App3 = arr[2].ToString();
                    tenderDetailModel.Status = 0;
                    tenderDetailModel.CarWash = CarWash;
                    //tenderDetailModel.CigaretteSales = CigaretteSales;
                    msgCode = new TenderProvider().SaveUpdateTenderDetail(tenderDetailModel);

                    //UpdateSalesStatus();
                    string msg = ScreenMessage.GetScreenMessage(msgCode);
                    Response.Write(msg);
                    //ClearScreen();
                }
                else msgCode = (int)ScreenMessageEnum.FieldsCannotBeLeftBlank;
                lblMsg.Text = ScreenMessage.GetScreenMessage(msgCode);
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }
        void ClearScreen()
        {
            txtDocNo.Text = txtDate.Text = txtCStoreSale.Text = txtTobaccoSale.Text = txtOnlineLottoSale.Text =
                txtScratchandWin.Text = txtMilkSale.Text = txtWWF.Text = txtPhoneCardSale.Text = txtGiftCardSale.Text =
            txtActivationFee.Text = TextOtherSale.Text = txtTotAllCat.Text = txtDifference.Text = txtMerchandise.Text =
            txtFuel.Text = txtTax.Text = txtContainerDep.Text = txtDiscount.Text = txtSalesTaxTotal.Text = txtAirmileCash.Text =
            txtAirMilesCollector.Text = txtDebit.Text = txtCredit.Text = txtLottoWinner.Text = txtUberEats.Text =
            txtCash.Text = txtPayout.Text = txtSafeDrop.Text = txttotalTender.Text = txtOverShort.Text = txtCarWash.Text = string.Empty;
        }
        void GetTenderDetails()
        {
            decimal tenderDetailId = Convert.ToDecimal(ViewState["_tenderDetailId"].ToString());
            TenderDetailModel model = new TenderProvider().GetTenderDetailById(tenderDetailId, Session["SId"].ToString());
            txtDocNo.Text = model.TenderDocNo;
            txtDate.Text = model.StrSessionDate;
            txtCStoreSale.Text = model.CStoreSale.ToString();
            txtTobaccoSale.Text = model.TobaccoSale.ToString();
            txtOnlineLottoSale.Text = model.OnlineLottoSale.ToString();
            txtScratchandWin.Text = model.ScratchandWin.ToString();
            txtMilkSale.Text = model.MilkSale.ToString();
            txtWWF.Text = model.WWFSale.ToString();
            txtPhoneCardSale.Text = model.PhoneCardSale.ToString();
            txtGiftCardSale.Text = model.GiftCardSale.ToString();
            txtActivationFee.Text = model.ActivationFee.ToString();
            TextOtherSale.Text = model.OtherSale.ToString();
            txtTotAllCat.Text = model.TotalOfCategoriesSale.ToString();
            txtDifference.Text = model.DifferenceOfCategory.ToString();
            txtMerchandise.Text = model.MerchandiseSale.ToString();
            txtFuel.Text = model.FuelSale.ToString();
            txtTax.Text = model.Tax.ToString();
            txtContainerDep.Text = model.ContainerDeposit.ToString();
            txtDiscount.Text = model.Discount.ToString();
            txtSalesTaxTotal.Text = model.TotalOfSaleandTax.ToString();
            txtAirmileCash.Text = model.AirmileCash.ToString();
            txtAirMilesCollector.Text = model.AirmileCollector.ToString();
            txtDebit.Text = model.Debit.ToString();
            txtCredit.Text = model.Credit.ToString();
            txtLottoWinner.Text = model.LotteryWinner.ToString();
            txtUberEats.Text = model.UberEats.ToString();
            txtCash.Text = model.Cash.ToString();
            txtPayout.Text = model.Payout.ToString();
            txtSafeDrop.Text = model.SafeDrop.ToString();
            txttotalTender.Text = model.TotalOfTender.ToString();
            txtOverShort.Text = model.Shortage.ToString();
            txtGiftCardActivation.Text = model.ActivationFee.ToString();
            txtCarWash.Text = model.CarWash.ToString();
            txtInit.Text = "";
        }
        private void UpdateSalesStatus()
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                sql = "update TenderDetail set IsReturned=0,DEOComment='" + txtInit.Text + "', Status=4 where  TenderID=" + ViewState["_tenderDetailId"];
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(1, "ATD", Session["EId"].ToString()); //Update by initiator
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tender Detail is forward  to next level.');", true);
                btnApproved.Visible = false;
                //btnReturn.Visible = false;

            }
            catch (Exception ex)
            {
                tran.Rollback();
                contran.Close();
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
                    sql = "update TenderDetail set IsReturned=0,App1Comments='" + txtInit.Text + "', Status=3,IsApproved=1, ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  TenderID=" + ViewState["_tenderDetailId"];
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update TenderDetail set IsReturned=0,App2Comments='" + txtInit.Text + "', Status=3,IsApproved=1, ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  TenderID=" + ViewState["_tenderDetailId"];
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "ATD", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tender Detail is approved.');", true);
                btnApproved.Visible = false;
                //btnReturn.Visible = false;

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
                    sql = "update TenderDetail set IsReturned=1,App1Comments='" + txtInit.Text.Trim() + "',Status=1 where  TenderID=" + ViewState["_tenderDetailId"];
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update TenderDetail set IsReturned=1,App2Comments='" + txtInit.Text.Trim() + "',Status=1 where TenderID=" + ViewState["_tenderDetailId"];
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "ATD", Session["EId"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tender Detail is returned back to initiator.');", true);
                btnApproved.Visible = false;
                //btnReturn.Visible = false;

            }
            catch
            {
                tran.Rollback();
                contran.Close();
            }
        }
        private void DisableControl()
        {
            txtDocNo.Enabled = false;
            txtDate.Enabled = false;
            txtCStoreSale.Enabled = false;
            txtTobaccoSale.Enabled = false;
            txtOnlineLottoSale.Enabled = false;
            txtScratchandWin.Enabled = false;
            txtMilkSale.Enabled = false;
            txtWWF.Enabled = false;
            txtPhoneCardSale.Enabled = false;
            txtGiftCardSale.Enabled = false;
            txtActivationFee.Enabled = false;
            TextOtherSale.Enabled = false;
            txtTotAllCat.Enabled = false;
            txtDifference.Enabled = false;
            txtMerchandise.Enabled = false;
            txtFuel.Enabled = false;
            txtTax.Enabled = false;
            txtContainerDep.Enabled = false;
            txtDiscount.Enabled = false;
            txtSalesTaxTotal.Enabled = false;
            txtAirmileCash.Enabled = false;
            txtAirMilesCollector.Enabled = false;
            txtDebit.Enabled = false;
            txtCredit.Enabled = false;
            txtLottoWinner.Enabled = false;
            txtUberEats.Enabled = false;
            txtCash.Enabled = false;
            txtPayout.Enabled = false;
            txtSafeDrop.Enabled = false;
            txttotalTender.Enabled = false;
            txtOverShort.Enabled = false;
            txtGiftCardActivation.Enabled = false;
            txtCarWash.Enabled = false;

        }
        private void GetCurrentStatusOfTransaction()
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetTransactionCurrentStatus " + ViewState["_tenderDetailId"] + ",'ATD'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (Session["mRoleID"].ToString() == "3" || Session["mRoleID"].ToString() == "4")
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["ForwardedTo"].ToString())
                        {
                            btnApproved.Visible = true;
                        }
                        else { btnApproved.Visible = false; }
                    }
                    //DisableControl();
                    btnSubmit.Visible = false;
                }
                else
                {
                    btnSubmit.Visible = true;
                    btnApproved.Visible = false;

                }

            }
            catch (Exception ex)
            {

                throw ex;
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
                    sql = "update TenderDetail set IsReturned=0,App1Comments='" + txtInit.Text + "', Status=2 where  TenderID=" + ViewState["_tenderDetailId"];
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                    InsertConversation(2, "ATD", Session["EId"].ToString()); //Forward to management
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tender Details is forward to next level.');", true);
                    btnApproved.Visible = false;
                    //btnReturn.Visible = false;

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
        private void InsertConversation(int Status, string FlowType, string ForwardedBy)
        {
            try
            {
                sql = "";
                sql = "EXEC [dbo].[usp_InsertConversation]  " + ViewState["_tenderDetailId"] + "," + Session["EId"].ToString() + ",'" + ddlForwardTo.SelectedValue + "','" + txtInit.Text + "','ATD'";
                bool val = Query.ShowResult.DMLanguage(sql);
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
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='ATD' AND TransactionID=" + ViewState["_tenderDetailId"]; ;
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
    }
}