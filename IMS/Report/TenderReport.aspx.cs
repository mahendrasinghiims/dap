using Data_Access;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Report
{
    public partial class TenderReport : System.Web.UI.Page
    {
        SqlDatabase db;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                //if (Session["SId"].ToString() != string.Empty)
                //    ddlSite.SelectedValue = Session["SId"].ToString();
                //txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                //if (!string.IsNullOrEmpty(txtDate.Text))
                //    ViewState["_tenderDetailId"] = new TenderProvider().GetTenderIdByDate(txtDate.Text, Session["SId"].ToString());
                //decimal.TryParse(ViewState["_tenderDetailId"].ToString(), out decimal tenderId);
                //if (tenderId > 0M)
                //    GetTenderDetails();
                //GetSalesData();
            }
        }

        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtDate.Text))
                ViewState["_tenderDetailId"] = new TenderProvider().GetTenderIdByDate(txtDate.Text, ddlSite.SelectedValue);
            decimal.TryParse(ViewState["_tenderDetailId"].ToString(), out decimal tenderId);
            if (tenderId > 0M)
                GetTenderDetails();
            GetSalesData();
        }
        void GetTenderDetails()
        {
            decimal.TryParse(ViewState["_tenderDetailId"].ToString(), out decimal tenderDetailId);
            TenderDetailModel model = new TenderProvider().GetTenderDetailById(tenderDetailId, ddlSite.SelectedValue);
            txtDocNo.Text = model.TenderDocNo;
            txtDate.Text = model.StrSessionDate;
            txtCStoreSale.Text = model.MerchandiseSale.ToString();
            //txtCStoreSale.Text = model.CStoreSale.ToString();
            txtTobaccoSale.Text = model.TobaccoSale.ToString();
            txtOnlineLottoSale.Text = model.OnlineLottoSale.ToString();
            txtScratchandWin.Text = model.ScratchandWin.ToString();
            txtMilkSale.Text = model.MilkSale.ToString();
            txtWWF.Text = model.WWFSale.ToString();
            txtPhoneCardSale.Text = model.PhoneCardSale.ToString();
            txtGiftCardSale.Text = model.GiftCardSale.ToString();
            txtActivationFee.Text = model.ActivationFee.ToString();
            TextOtherSale.Text = model.OtherSale.ToString();
            txtTotAllCat.Text = model.TotalOfCategoriesSale.ToString("0.00");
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
            //txtInit.Text = model.DEOComment;
            txtCigaretteSales.Text = model.CigaretteSales.ToString();
        }
        void GetSalesData()
        {
            string sql = "";
            sql = "EXEC [dbo].[usp_GetSalesData] '" + txtDate.Text + "','" + ddlSite.SelectedValue + "'";
            DataSet ds = db.ExecuteDataSet(CommandType.Text, sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtMilkSale.Text = ds.Tables[0].Rows[0]["Milk"].ToString();
                txtTobaccoSale.Text = ds.Tables[0].Rows[0]["Tobacco"].ToString();
                txtWWF.Text = ds.Tables[0].Rows[0]["WWF"].ToString();
                txtScratchandWin.Text = ds.Tables[0].Rows[0]["ScratchWinQty"].ToString();
                txtOnlineLottoSale.Text = ds.Tables[0].Rows[0]["TotalSold"].ToString();
                txtCigaretteSales.Text = ds.Tables[0].Rows[0]["ECigarette"].ToString();
            }
        }
    }
}