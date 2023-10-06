using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace IMS.EOD
{
    public partial class C_Store_Park : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        DateTime saleDocDate = DateTime.Now;
        string salesDocDate = "";
        decimal cStoreId = 0M;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Session["mRoleID"] != null)
                {
                    if (Session["DEODt"] != null)
                        txtDate.Text = Session["DEODt"].ToString();
                    else
                        txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                    txtApp1.ReadOnly = false;
                    string str = "CONSO" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/";
                    txtDocNo.Text = new CSStoreProvider().GenerateDocumentNoBySiteId(str);
                    if (!string.IsNullOrWhiteSpace(txtDate.Text))
                        txtDate_TextChanged(null, null);
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        void GetCStoreDetails()
        {
            
            cStoreId = new TenderProvider().GetParkTenderIdByDate(txtDate.Text, Session["SId"].ToString());
            TenderDetailParkModel consolidateModel = new TenderProvider().GetParkTenderDetailById(cStoreId);
            txtDocNo.Text = consolidateModel.TenderDocNo;
            txtCStore.Text = consolidateModel.CStoreSale.ToString();
            txtCigarettes.Text = consolidateModel.CigaretteSale.ToString();
            txtTobacco.Text = consolidateModel.TobaccoSale.ToString();
            txtLotto.Text = consolidateModel.OnlineLottoSale.ToString();
            txtScratchandWin.Text = consolidateModel.ScratchandWin.ToString();
            txtbtlDepositSkipSale.Text = consolidateModel.BottleDepositSkipSale.ToString();
            txtbtlSkipDishes.Text = consolidateModel.SkipDishesSale.ToString();
            txtPhonecardSaleActivationFees.Text = consolidateModel.PhoneCardActivationFeesSale.ToString();
            txtGiftCardandGiftCert.Text = consolidateModel.GiftCardGiftCertificates.ToString();
            txtGiftCardSale.Text = consolidateModel.GiftCardSale.ToString();
            lblDifferencePOS.Text = consolidateModel.DifferencePOS.ToString();
            lblSettlements.Text = consolidateModel.Settlements.ToString();
            lblDiffSettlements.Text = consolidateModel.DifferenceSettlements.ToString();
            lblDiffEFTNotification.Text = consolidateModel.DifferenceEFTNotifications.ToString();
            lblTotalDailyCredits.Text = consolidateModel.TotalDailyCredits.ToString();
            txtOther.Text = consolidateModel.OtherSale.ToString();
            lblTotalDailyCharges.Text = consolidateModel.TotalDailyCharges.ToString();
            lblTotalDailyRent.Text = consolidateModel.TotalDailyRent.ToString();

            //txtTotalMerchSale.Text = decimal.Round(consolidateModel.TotalMerchantdiser, 2).ToString();
            //txtTotalFuelSale.Text = decimal.Round(consolidateModel.TotalFuelSale, 2).ToString();
            //txtMilkSale.Text = decimal.Round(consolidateModel.MilkSale, 2).ToString();
            //txtTobacco.Text = decimal.Round(consolidateModel.TobaccoSale, 2).ToString();
            //txtLotto.Text = decimal.Round(consolidateModel.LottoSale, 2).ToString();
            //txtWWF.Text = decimal.Round(consolidateModel.WWF, 2).ToString();
            //txtOther.Text = decimal.Round(consolidateModel.OtherSale, 2).ToString();
            //txtTotAllCat.Text = decimal.Round(consolidateModel.TotalAllCategory, 2).ToString();
            //txtCStore.Text = decimal.Round(consolidateModel.CStoreSale, 2).ToString();
            //lblMerchandise.Text = decimal.Round(consolidateModel.MerchntdiseSale, 2).ToString();
            //lblFuel.Text = decimal.Round(consolidateModel.FuelSale, 2).ToString();
            //lblOverShort.Text = decimal.Round(consolidateModel.OverShort, 2).ToString();
            //lblContainerDep.Text = decimal.Round(consolidateModel.ContainerDeposits, 2).ToString();
            //lblTax.Text = decimal.Round(consolidateModel.Tax, 2).ToString();
            //lblDiscount.Text = decimal.Round(consolidateModel.Discounts, 2).ToString();
            //btnSubmit.Visible = false;
            //lblAirMileCash.Text = decimal.Round(consolidateModel.AirMilesCash, 2).ToString();
            //lblAirMileCollector.Text = decimal.Round(consolidateModel.AirMilesCollector, 2).ToString();
            //lblDebit.Text = decimal.Round(consolidateModel.Debit, 2).ToString();
            //lblCredit.Text = decimal.Round(consolidateModel.Credit, 2).ToString();
            //lblCash.Text = decimal.Round(consolidateModel.Cash, 2).ToString();
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (txtDate.Text.Trim() != "")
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
                DataReader.Close();

                decimal totalMerchantdiser, totalFuelSale, milkSale, tobaccoSale, lottoSale, wWF, otherSale, totalAllCategory,
                    cStoreSale, merchntdiseSale, fuelSale, overShort, lotteryWinnerSDrop, debitSDrop, creditSDrop, cashSDrop,
                    airMilesCollectorSDrop, airMilesCashSDrop, lotteryWinnerPO, debitPO, creditPO, cashPO, airMilesCashPO, airMilesCollectorPO,
                    lotteryWinner, debit, credit, cash, airMilesCollector, airMilesCash, containerDeposits, tax, discounts = 0M;
                //CSStoreModel consolidateModel = new CSStoreModel();
                //consolidateModel.CompId = Session["VId"].ToString();
                //consolidateModel.SiteId = Session["SId"].ToString();
                //consolidateModel.SaleDocId = txtDocNo.Text;
                //consolidateModel.SaleDate = txtDate.Text;
                //consolidateModel.SaleDocDate = Convert.ToDateTime(txtDate.Text);
                ////decimal.TryParse(txtMilkSale.Text, out milkSale);
                ////consolidateModel.MilkSale = milkSale;
                ////decimal.TryParse(txtTobacco.Text, out tobaccoSale);
                ////consolidateModel.TobaccoSale = tobaccoSale;
                ////decimal.TryParse(txtLotto.Text, out lottoSale);
                ////consolidateModel.LottoSale = lottoSale;
                ////decimal.TryParse(txtWWF.Text, out wWF);
                ////consolidateModel.WWF = wWF;
                ////decimal.TryParse(txtOther.Text, out otherSale);
                ////consolidateModel.OtherSale = otherSale;
                ////decimal.TryParse(txtTotAllCat.Text, out totalAllCategory);
                ////consolidateModel.TotalAllCategory = totalAllCategory;
                ////decimal.TryParse(txtCStore.Text, out cStoreSale);
                ////consolidateModel.CStoreSale = cStoreSale;
                ////decimal.TryParse(lblMerchandise.Text, out merchntdiseSale);
                ////consolidateModel.MerchntdiseSale = merchntdiseSale;
                ////decimal.TryParse(lblFuel.Text, out fuelSale);
                ////consolidateModel.FuelSale = fuelSale;
                ////consolidateModel.InitiateBy = Session["EId"].ToString();
                ////consolidateModel.InitiateDate = DateTime.Now;
                ////decimal.TryParse(lblOverShort.Text, out overShort);
                ////consolidateModel.OverShort = overShort;
                ////decimal.TryParse(lblContainerDep.Text, out containerDeposits);
                ////consolidateModel.ContainerDeposits = containerDeposits;
                ////decimal.TryParse(lblTax.Text, out tax);
                ////consolidateModel.Tax = tax;
                ////decimal.TryParse(lblDiscount.Text, out discounts);
                //consolidateModel.Discounts = discounts;
                //consolidateModel.Status = 2;
                //consolidateModel.App1 = arr[0].ToString();
                //consolidateModel.App2 = arr[1].ToString();
                //consolidateModel.App3 = arr[2].ToString();
                //var msgCode = new CSStoreProvider().SaveUpdateConsolidateFileForDEO(consolidateModel);
                CommonModel commonModel = new CommonModel();
                commonModel.CompId = Session["VId"].ToString();
                commonModel.SiteId = Session["SId"].ToString();
                commonModel.InitBy = Session["EId"].ToString();
                if (Session["EODDt"] != null)
                    commonModel.EntryDate = Convert.ToDateTime(Session["EODDt"].ToString());
                if (Session["EODDt"] != null)
                    commonModel.LastUpdatedDate = Convert.ToDateTime(Session["EODDt"].ToString());
                new CommonProvider().UpdateEntryDate(commonModel);
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(1) + "')</script>");
                btnSubmit.Visible = false;
                cStoreId = 0;
                txtDate.Text = string.Empty;
                Session["EODDt"] = null;
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Merchandiser Sale And Fuel Sale...!');", true);
            }
        }

        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            //gvbind();
            if (!string.IsNullOrEmpty(txtDate.Text))
            {
                
                cStoreId = new TenderProvider().GetParkTenderIdByDate(txtDate.Text, Session["SId"].ToString());
                if (cStoreId > 0)
                {
                    GetCStoreDetails();
                }
                else
                {
                   // BindMerchandisandFuelSaleAmount();
                    // BindAllSalesAmount();
                    //BindSalesAmount();
                    btnSubmit.Visible = true;
                }
            }
        }

     
        //protected void txtMerchandiseSale_TextChanged(object sender, EventArgs e)
        //{
        //    txtCatSale.Text = (Convert.ToDouble(txtMerchandiseSale.Text) - Convert.ToDouble(txtMerchandiseSale.Text)).ToString("0.000");
        //}

        //protected void txtFuelSale_TextChanged(object sender, EventArgs e)
        //{
        //    txtDiffFuelSale.Text = (Convert.ToDouble(txtFuelSale.Text) - Convert.ToDouble(txtTotalFuelSale.Text)).ToString("0.000");
        //}
        //protected void btnUpload_Click(object sender, EventArgs e)
        //{
        //    if (flUploadImage != null)
        //    {
        //        string filePath = null;
        //        string file = "";
        //        string fileName = null;
        //        if (flUploadImage.PostedFile != null)
        //        {
        //            if (flUploadImage.PostedFile.FileName != "" && flUploadImage.PostedFile.FileName != null)
        //            {
        //                string imgType = flUploadImage.PostedFile.ContentType;
        //                string imgName = flUploadImage.PostedFile.FileName.ToString();
        //                if (imgName != "" && flUploadImage.PostedFile.FileName != null)
        //                {
        //                    if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
        //                    {
        //                        fileName = flUploadImage.PostedFile.FileName.ToString().Substring(flUploadImage.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);

        //                        file = (txtDocNo.Text).Replace("/", " ") + "_" + fileName;
        //                        filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
        //                        if (File.Exists(filePath))
        //                            File.Delete(filePath);
        //                        flUploadImage.PostedFile.SaveAs(filePath);
        //                        Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODlink]([SaleDocId],[SaleDocDate],[SaleType],[SaleLink],[LinkName]) VALUES('" + txtDocNo.Text + "','" + txtDate.Text + "','C-Store','" + file + "','" + imgName + "')");
        //                        DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODlink] WHERE [SaleDocId]='" + txtDocNo.Text + "'");
        //                        if (srch != null)
        //                        {
        //                            gvUpload.DataSource = srch;
        //                            gvUpload.DataBind();
        //                            srch.Dispose(); srch.Clear(); srch = null;
        //                        }
        //                        ScriptManager.RegisterStartupScript(this,this.GetType(),"alert","alert('File Attached.');",true);
        //                        Session["imagename"] = file;
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    else
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Browse the File...!');", true);
        //    }
        //}
        //protected void DeleteCustomer(object sender, EventArgs e)
        //{
        //    LinkButton lnkRemove = (LinkButton)sender;
        //    Query.ShowResult.DMLanguage("DELETE FROM [tbl_EODlink] WHERE [SaleLink]='" + lnkRemove.CommandName.ToString() + "'");

        //    DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODlink] where [SaleDocId]='" + txtDocNo.Text + "'");
        //    if (srch != null)
        //    {
        //        gvUpload.DataSource = srch;
        //        gvUpload.DataBind();
        //        srch.Dispose(); srch.Clear(); srch = null;
        //    }

        //}
    }
}