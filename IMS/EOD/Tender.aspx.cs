using Data_Access;
using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class Tender : System.Web.UI.Page
    {
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        bool _flag = false;
        static string _SiteId = string.Empty;
        string salesDocDate = "";
        #region [Sales Document Voucher Primary Key]
        /// <summary>
        /// Sales Document Voucher Primary Key
        /// </summary>
        public decimal Pk_SalesDocId
        {
            get
            {
                decimal id = 0;
                decimal.TryParse(pk_SalesDocId.Value, out id);
                return id;
            }
            set
            {
                pk_SalesDocId.Value = value.ToString();
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    if (Request.QueryString["VId"] == null)
                    {
                        if (Session["mRoleID"].ToString().Trim() == "1") txtApp1.ReadOnly = false;
                        btnSubmit.Style["display"] = "inline-block";
                        btnApproved.Style["display"] = "none";
                        btnReturn.Style["display"] = "none";
                        lblMsg.Text = "";
                        if (Session["DEODt"] != null)
                            txtDate.Text = Session["DEODt"].ToString();
                        else
                            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                        BindEODfile();
                        BindMerchandisandFuelSaleAmount();
                        if (Session["mDesig"].ToString().Trim() == "1")
                        {
                            // Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [DEO]='" + Session["EId"].ToString() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                            //Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                            //  ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                            Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [SiteCode]='" + Session["SId"].ToString() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                            ddlSite.SelectedValue = Session["SId"].ToString();

                        }
                        else
                        {
                            Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [SiteCode]='" + Session["SId"].ToString() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                        }
                        //Edit Sale
                        sql = "";
                        //sql = "SELECT [SaleDocId],[SaleDocDate],[SaleType],[SaleItem] [Item],[VendorPayout],[LotteryPayout],[SafeDrop] FROM [tbl_EODTenderDetail] WHERE [SaleType]='Tender' AND [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'";
                        sql = "SELECT a.[SaleDocId],a.[SaleDocDate],a.[SaleType],b.[SaleItem] [Item],b.[VendorPayout],b.[LotteryPayout],b.[SafeDrop],a.[Discount],a.[Tax],a.[ContainerDeposite],a.[OverShort] FROM [tbl_EODTender] a INNER JOIN [tbl_EODTenderDetail] b ON a.[SaleDocId]=b.[SaleDocId] WHERE a.[SaleDocDate]='" + txtDate.Text + "' AND a.[InitiateBy]='" + Session["EId"].ToString() + "' AND a.Status IS NULL";
                        DataTable dt = Query.ShowResult.FetchDataTable(sql);
                        if (dt != null)
                        {
                            gvTender.DataSource = dt;
                            gvTender.DataBind();
                            if (dt.Rows.Count > 0)
                            {
                                TextBox txtFVPayOut = (TextBox)gvTender.FooterRow.FindControl("txtFVPayOut");
                                TextBox txtFLPayout = (TextBox)gvTender.FooterRow.FindControl("txtFLPayout");
                                TextBox txtFSafeDrop = (TextBox)gvTender.FooterRow.FindControl("txtFSafeDrop");
                                foreach (GridViewRow rw in gvTender.Rows)
                                {
                                    TextBox txtVPayOut = (TextBox)rw.FindControl("txtVPayOut");
                                    TextBox txtLPayout = (TextBox)rw.FindControl("txtLPayout");
                                    TextBox txtSafeDrop = (TextBox)rw.FindControl("txtSafeDrop");
                                    txtFVPayOut.Text = (Convert.ToDouble(txtFVPayOut.Text) + Convert.ToDouble(txtVPayOut.Text.Trim() != "" ? txtVPayOut.Text : "0.00")).ToString("0.000");
                                    txtFLPayout.Text = (Convert.ToDouble(txtFLPayout.Text) + Convert.ToDouble(txtLPayout.Text.Trim() != "" ? txtLPayout.Text : "0.00")).ToString("0.000");
                                    txtFSafeDrop.Text = (Convert.ToDouble(txtFSafeDrop.Text) + Convert.ToDouble(txtFSafeDrop.Text.Trim() != "" ? txtFSafeDrop.Text : "0.00")).ToString("0.000");
                                }
                                txtDocNo.Text = dt.Rows[0]["SaleDocId"].ToString();
                                txtDis.Text = dt.Rows[0]["Discount"].ToString();
                                txtTax.Text = dt.Rows[0]["Tax"].ToString();
                                txtContainer.Text = dt.Rows[0]["ContainerDeposite"].ToString();
                                txtOverShort.Text = dt.Rows[0]["OverShort"].ToString();
                                btnSubmit.Style["display"] = "none";
                                btnUpdate.Style["display"] = "inline-block";
                            }
                            else
                            {
                                gvbind();
                                btnSubmit.Style["display"] = "inline-block";
                                btnUpdate.Style["display"] = "none";
                            }
                            dt.Dispose(); dt.Clear(); dt = null;
                        }
                        //End

                        BindUploadedEODfile();
                    }
                    else
                    {
                        Pk_SalesDocId = Convert.ToDecimal(Request.QueryString["VId"]);
                        if (Pk_SalesDocId > 0M)
                        {
                            BindSalesDocVoucherDetais();
                        }
                        sql = "";
                        sql = "SELECT [SaleDocId],[SaleDocDate],[SaleType],[SaleItem] [Item],[VendorPayout],[LotteryPayout],[SafeDrop] FROM [tbl_EODTenderDetail] WHERE [SaleType]='Tender' AND [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'";
                        DataTable dt = Query.ShowResult.FetchDataTable(sql);
                        //if (DataReader != null) DataReader.Close();
                        //DataReader = db.ExecuteReader(CommandType.Text, sql);
                        if (dt != null)
                        //if (DataReader.Read())
                        {
                            gvTender.DataSource = dt;// DataReader;
                            gvTender.DataBind();
                            //DataReader.Close();
                            TextBox txtFVPayOut = (TextBox)gvTender.FooterRow.FindControl("txtFVPayOut");
                            TextBox txtFLPayout = (TextBox)gvTender.FooterRow.FindControl("txtFLPayout");
                            TextBox txtFSafeDrop = (TextBox)gvTender.FooterRow.FindControl("txtFSafeDrop");
                            foreach (GridViewRow rw in gvTender.Rows)
                            {
                                TextBox txtVPayOut = (TextBox)rw.FindControl("txtVPayOut");
                                TextBox txtLPayout = (TextBox)rw.FindControl("txtLPayout");
                                TextBox txtSafeDrop = (TextBox)rw.FindControl("txtSafeDrop");
                                txtFVPayOut.Text = (Convert.ToDouble(txtFVPayOut.Text) + Convert.ToDouble(txtVPayOut.Text.Trim() != "" ? txtVPayOut.Text : "0.00")).ToString("0.000");
                                txtFLPayout.Text = (Convert.ToDouble(txtFLPayout.Text) + Convert.ToDouble(txtLPayout.Text.Trim() != "" ? txtLPayout.Text : "0.00")).ToString("0.000");
                                txtFSafeDrop.Text = (Convert.ToDouble(txtFSafeDrop.Text) + Convert.ToDouble(txtSafeDrop.Text.Trim() != "" ? txtSafeDrop.Text : "0.00")).ToString("0.000");
                            }
                            dt.Dispose(); dt.Clear(); dt = null;
                        }
                        sql = "";
                        sql = "SELECT *,Convert(varchar,[SaleDocDate],106) AS [DocDate] FROM [tbl_EODTender] WHERE [SaleType]='Tender' AND [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'";
                        if (DataReader != null) DataReader.Close();
                        DataReader = db.ExecuteReader(CommandType.Text, sql);
                        if (DataReader.Read())
                        {
                            Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [SiteCode]='" + DataReader["SiteId"].ToString().Trim() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                            if (DataReader["Status"].ToString().Trim() == "0" && DataReader["App1"].ToString().Trim() == Session["mRoleID"].ToString().Trim())
                            {
                                txtApp1.ReadOnly = false;
                                btnSubmit.Style["display"] = "none";
                                btnApproved.Style["display"] = "inline-block";
                                btnReturn.Style["display"] = "inline-block";
                            }
                            else if (DataReader["Status"].ToString().Trim() == "2" && DataReader["App2"].ToString().Trim() == Session["mRoleID"].ToString().Trim())
                            {
                                txtApp2.ReadOnly = false;
                                btnSubmit.Style["display"] = "none";
                                btnApproved.Style["display"] = "inline-block";
                                btnReturn.Style["display"] = "inline-block";
                            }
                            else if (DataReader["Status"].ToString().Trim() == "3" && DataReader["App3"].ToString().Trim() == Session["mRoleID"].ToString().Trim())
                            {
                                txtApp3.ReadOnly = false;
                                btnSubmit.Style["display"] = "none";
                                btnApproved.Style["display"] = "inline-block";
                                btnReturn.Style["display"] = "inline-block";
                            }
                            ViewState["_Status"] = DataReader["Status"].ToString().Trim();
                            txtDocNo.Text = Request.QueryString["VId"].ToString();
                            txtDate.Text = DataReader["DocDate"].ToString();
                            txtInit.Text = DataReader["InitiateComment"].ToString();
                            txtApp1.Text = DataReader["App1Comment"].ToString();
                            txtApp2.Text = DataReader["App2Comment"].ToString();
                            txtApp3.Text = DataReader["App3Comment"].ToString();
                            DataReader.Close();
                        }
                        DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODFile] WHERE [SaleType]='Tender' AND [SaleDocId] IS NULL AND [InitDate]='" + txtDate.Text + "'");//='" + Request.QueryString["VId"].ToString() + "'");
                                                                                                                                                                                                //DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODlink] where [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'");
                        if (srch != null)
                        {
                            gvUpload.DataSource = srch;
                            gvUpload.DataBind();
                            srch.Dispose(); srch.Clear(); srch = null;
                        }
                        //dvApp.Style["display"] = "inline-block";
                        //btnSubmit.Style["display"] = "none";
                        //btnApproved.Style["display"] = "inline-block";
                        //btnReturn.Style["display"] = "inline-block";
                    }
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        public void BindMerchandisandFuelSaleAmount()
        {
            salesDocDate = txtDate.Text.ToString();
            ConsolidateModel model = new ConsolidateProvider().GetFuelandMerchandiseAMtForDeo(salesDocDate, Session["SId"].ToString());
            if (model != null)
            {
                txtTotalMerchSale.Text = model.MerchandiseAmount.ToString();
                txtTotalFuelSale.Text = model.FuelSaleAmount.ToString();
            }
        }
        void gvbind()
        {
            var voucherRecord = new SalesDocProvider().GetSalesDocVoucherForTender(Convert.ToDateTime(txtDate.Text), ItemCategoryEnum.Tender, Session["SId"].ToString());
            Pk_SalesDocId = voucherRecord.SalesDocId;
            _SiteId = voucherRecord.SiteId;
            ddlSite.SelectedValue = _SiteId;
            txtDis.Text = decimal.Round(voucherRecord.Discount, 2).ToString();
            txtTax.Text = decimal.Round(voucherRecord.Tax, 2).ToString();
            txtContainer.Text = decimal.Round(voucherRecord.ContainerDeposite, 2).ToString();
            txtOverShort.Text = decimal.Round(voucherRecord.OverShort, 2).ToString();
            txtApp1.Text = voucherRecord.App1Comment;
            gvTender.DataSource = voucherRecord.SalesDocVoucherItemList;
            gvTender.DataBind();
            if (voucherRecord.SalesDocVoucherItemList.Count > 0)
            {
                TextBox txtVendorPayout = (TextBox)gvTender.FooterRow.FindControl("txtFVPayOut");
                TextBox txtLottoryPayout = (TextBox)gvTender.FooterRow.FindControl("txtFLPayout");
                TextBox txtSafeDrop = (TextBox)gvTender.FooterRow.FindControl("txtFSafeDrop");
                foreach (GridViewRow rw in gvTender.Rows)
                {
                    txtVendorPayout.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.VendorPayout).ToString();
                    txtLottoryPayout.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.LotteryPayout).ToString();
                    txtSafeDrop.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.SafeDrop).ToString();
                }
            }
            ViewState["TotalVendorAmount"] = voucherRecord.SalesDocVoucherItemList.Sum(cc => cc.VoucherVendorPayout);
            ViewState["TotalLotteryAmount"] = voucherRecord.SalesDocVoucherItemList.Sum(cc => cc.VoucherLotteryPayout);
            ViewState["TotalSafeDrop"] = voucherRecord.SalesDocVoucherItemList.Sum(cc => cc.VoucherSafeDrop);
            if (voucherRecord.SalesDocVoucherDetailModelList.Count > 0)
            {
                _flag = true;
                txtDocNo.Text = voucherRecord.SaleDocNo;
                btnSubmit.Style["display"] = "none";
                btnUpdate.Style["display"] = "inline-block";
            }
            else
            {
                _flag = false;
                btnSubmit.Style["display"] = "inline-block";
                btnUpdate.Style["display"] = "none";
            }
            txtDocNo.Text = new SalesDocProvider().GenerateVoucherNoByItemCategory
                        (Session["VId"].ToString(), Session["SId"].ToString(), ItemCategoryEnum.Tender);
        }
        void BindSalesDocVoucherDetais()
        {
            var voucherRecord = new CommonProvider().GetSalesDocVoucherDetails(Pk_SalesDocId, ItemCategoryEnum.Tender, Session["SId"].ToString());
            txtDate.Text = voucherRecord.SaleDocDate.ToString("dd MMM yyyy");
            ddlSite.SelectedValue = voucherRecord.SiteId;
            txtDis.Text = decimal.Round(voucherRecord.Discount, 2).ToString();
            txtGiftCard.Text = decimal.Round(voucherRecord.GiftCardActivation, 2).ToString();
            txtTax.Text = decimal.Round(voucherRecord.Tax, 2).ToString();
            txtContainer.Text = decimal.Round(voucherRecord.ContainerDeposite, 2).ToString();
            txtOverShort.Text = decimal.Round(voucherRecord.OverShort, 2).ToString();
            txtApp1.Text = voucherRecord.App1Comment;
            gvTender.DataSource = voucherRecord.SalesDocVoucherItemList;
            gvTender.DataBind();
            if (voucherRecord.SalesDocVoucherItemList.Count > 0)
            {
                TextBox txtVendorPayout = (TextBox)gvTender.FooterRow.FindControl("txtFVPayOut");
                TextBox txtLottoryPayout = (TextBox)gvTender.FooterRow.FindControl("txtFLPayout");
                TextBox txtSafeDrop = (TextBox)gvTender.FooterRow.FindControl("txtFSafeDrop");
                foreach (GridViewRow rw in gvTender.Rows)
                {
                    txtVendorPayout.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.VendorPayout).ToString();
                    txtLottoryPayout.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.LotteryPayout).ToString();
                    txtSafeDrop.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.SafeDrop).ToString();
                }
            }
            if (voucherRecord.SalesDocVoucherDetailModelList.Count > 0)
            {
                _flag = true;
                txtDocNo.Text = voucherRecord.SaleDocNo;
                btnSubmit.Style["display"] = "none";
                btnUpdate.Style["display"] = "inline-block";
            }
            else
            {
                _flag = false;
                btnSubmit.Style["display"] = "inline-block";
                btnUpdate.Style["display"] = "none";
            }
        }
        public void BindEODfile()
        {
            string saleType = "Sale";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            dlImg.DataSource = result;
            dlImg.DataBind();
        }
        public void BindUploadedEODfile()
        {
            string saleType = "Tender";
            List<EODFileModel> result = new SalesDocProvider().GetEodDEOUploadedFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), txtDocNo.Text);
            gvUpload.DataSource = result;
            gvUpload.DataBind();
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            btnSubmit.Enabled = false;
            SalesDocVoucherModel salesDocVoucherModel = new SalesDocVoucherModel();
            salesDocVoucherModel.SalesDocId = Pk_SalesDocId;
            if (!string.IsNullOrWhiteSpace(txtApp1.Text))
            {
                contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                try
                {
                    salesDocVoucherModel.InitiateBy = Session["EId"].ToString();
                    salesDocVoucherModel.App1Comment = txtApp1.Text.Trim();
                    decimal discount = 0M, tax = 0M, containerDeposit = 0M, totalVendorAmount = 0M,
                        totalLotteryAmount = 0M, totalSafeDrop = 0M, giftCardActivation = 0M, overShortage = 0M;
                    txtDis.Text = txtDis.Text.Trim() != "" ? txtDis.Text : "0.000";
                    txtGiftCard.Text = !string.IsNullOrWhiteSpace(txtGiftCard.Text) ? txtGiftCard.Text : "0.000";
                    txtTax.Text = txtTax.Text.Trim() != "" ? txtTax.Text : "0.000";
                    txtContainer.Text = txtContainer.Text.Trim() != "" ? txtContainer.Text : "0.000";
                    txtOverShort.Text = txtOverShort.Text.Trim() != "" ? txtOverShort.Text : "0.000";
                    decimal.TryParse(txtDis.Text, out discount);
                    decimal.TryParse(txtTax.Text, out tax);
                    decimal.TryParse(txtContainer.Text, out containerDeposit);
                    decimal.TryParse(txtGiftCard.Text, out giftCardActivation);
                    decimal.TryParse(txtOverShort.Text, out overShortage);
                    string txtTotalVendorPayOut = ((TextBox)gvTender.FooterRow.FindControl("txtFVPayOut")).Text;
                    string txtTotalLotteryPayOut = ((TextBox)gvTender.FooterRow.FindControl("txtFLPayout")).Text;
                    string txtTotalSafeDrop = ((TextBox)gvTender.FooterRow.FindControl("txtFSafeDrop")).Text;
                    decimal.TryParse(txtTotalVendorPayOut, out totalVendorAmount);
                    decimal.TryParse(txtTotalLotteryPayOut, out totalLotteryAmount);
                    decimal.TryParse(txtTotalSafeDrop, out totalSafeDrop);
                    salesDocVoucherModel.Discount = discount;
                    salesDocVoucherModel.Tax = tax;
                    salesDocVoucherModel.GiftCardActivation = giftCardActivation;
                    salesDocVoucherModel.ContainerDeposite = containerDeposit;
                    salesDocVoucherModel.CompId = Session["VId"] != null ? Session["VId"].ToString() : string.Empty;
                    salesDocVoucherModel.SiteId = ddlSite.SelectedValue;
                    salesDocVoucherModel.TotalVendorPayout = totalVendorAmount;
                    salesDocVoucherModel.TotalLotteryPayout = totalLotteryAmount;
                    salesDocVoucherModel.TotalSafeDrop = totalSafeDrop;
                    ViewState["TotalVendorAmount"] = totalVendorAmount;
                    ViewState["TotalLotteryAmount"] = totalLotteryAmount;
                    ViewState["TotalSafeDrop"] = totalSafeDrop;
                    salesDocVoucherModel.OverShort = overShortage;
                    salesDocVoucherModel.SaleDocNo = txtDocNo.Text.Trim();
                    salesDocVoucherModel.InitiateBy = Session["EId"].ToString();
                    foreach (GridViewRow rw in gvTender.Rows)
                    {
                        decimal pk_ItemId = 0;
                        HiddenField hdfPk_ItemId = (HiddenField)rw.FindControl("hdfItemId");//itemId
                        decimal.TryParse(hdfPk_ItemId.Value, out pk_ItemId);
                        Label lblItem = (Label)rw.FindControl("lblItem");
                        TextBox txtVPayOut = (TextBox)rw.FindControl("txtVPayOut");
                        TextBox txtLPayout = (TextBox)rw.FindControl("txtLPayout");
                        TextBox txtSafeDrop = (TextBox)rw.FindControl("txtSafeDrop");
                        if (txtVPayOut.Text.Trim() == "") txtVPayOut.Text = "0";
                        if (txtLPayout.Text.Trim() == "") txtLPayout.Text = "0";
                        if (txtSafeDrop.Text.Trim() == "") txtSafeDrop.Text = "0";
                        decimal vendorPayout = 0, lotteryPayout, safeDrop = 0;
                        decimal.TryParse(txtVPayOut.Text, out vendorPayout);
                        decimal.TryParse(txtLPayout.Text, out lotteryPayout);
                        decimal.TryParse(txtSafeDrop.Text, out safeDrop);
                        DateTime salesDocDate = new DateTime();
                        DateTime.TryParse(txtDate.Text, out salesDocDate);
                        salesDocVoucherModel.SaleDocDate = salesDocDate;
                        if (vendorPayout > 0 || lotteryPayout > 0 || safeDrop > 0)
                        {
                            // decimal unitPirce = soldAmount / soldQty;
                            salesDocVoucherModel.SalesDocVoucherDetailModelList.Add(new SalesDocVoucherDetailModel
                            {
                                Pk_ItemId = pk_ItemId,
                                VendorPayout = vendorPayout,
                                LotteryPayout = lotteryPayout,
                                SafeDrop = safeDrop
                            });
                        }
                    }



                    foreach (GridViewRow rw2 in gvUpload.Rows)
                    {
                        HiddenField hfUpload = (HiddenField)rw2.FindControl("hfUpload");
                        sql = "";
                        sql = "UPDATE [tbl_EODFile] SET [SaleDocId]='" + txtDocNo.Text + "',[SaleDocDate]='" + txtDate.Text + "' WHERE [SaleLink]='" + hfUpload.Value + "' AND [SaleType]='Tender'";
                        cmd = new SqlCommand(sql, contran);
                        cmd.Transaction = tran;
                        cmd.ExecuteNonQuery();
                    }
                    /**************************** Saving To New Sales Doc Table ****************************************/
                    /*****************************************************************************************************/

                    salesDocVoucherModel.TotalVendorPayout = salesDocVoucherModel.SalesDocVoucherDetailModelList.Sum(cc => cc.VendorPayout);
                    salesDocVoucherModel.TotalLotteryPayout = salesDocVoucherModel.SalesDocVoucherDetailModelList.Sum(cc => cc.LotteryPayout);
                    salesDocVoucherModel.TotalSafeDrop = salesDocVoucherModel.SalesDocVoucherDetailModelList.Sum(cc => cc.SafeDrop);
                    int screenMsgCode = new SalesDocProvider().SaveDocVoucher(salesDocVoucherModel, ItemCategoryEnum.Tender);
                    tran.Commit(); contran.Close();
                    //lblMsg.Text = ScreenMessage.GetScreenMessage(screenMsgCode);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Successfully saved !'); window.location='" + Request.ApplicationPath + "/EOD/Tender.aspx';", true);
                }
                catch
                {
                    tran.Rollback();
                    lblMsg.Text = "Error In Saving...!";
                }
            }
            else
            {
                lblMsg.Text = "Please Enter Comment...!";
                return;
            }
        }
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (flUploadImage != null)
            {
                string filePath = null;
                string file = "";
                string fileName = null;
                if (flUploadImage.PostedFile != null)
                {
                    if (flUploadImage.PostedFile.FileName != "" && flUploadImage.PostedFile.FileName != null)
                    {
                        string imgType = flUploadImage.PostedFile.ContentType;
                        string imgName = flUploadImage.PostedFile.FileName.ToString();
                        if (imgName != "" && flUploadImage.PostedFile.FileName != null)
                        {
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                            {
                                fileName = flUploadImage.PostedFile.FileName.ToString().Substring(flUploadImage.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);

                                file = (txtDocNo.Text).Replace("/", " ") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                flUploadImage.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODlink]([SaleDocId],[SaleDocDate],[SaleType],[SaleLink],[LinkName]) VALUES('" + txtDocNo.Text + "','" + txtDate.Text + "','Milk','" + file + "','" + imgName + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODlink] WHERE [SaleDocId]='" + txtDocNo.Text + "'");
                                if (srch != null)
                                {
                                    gvUpload.DataSource = srch;
                                    gvUpload.DataBind();
                                    srch.Dispose(); srch.Clear(); srch = null;
                                }
                                lblMsg.Text = "File Attached!!";
                                Session["imagename"] = file;
                            }
                        }
                    }
                }
            }
            else
            {
                lblMsg.Text = "Please Browse the File...!";
            }
        }
        protected void DeleteCustomer(object sender, EventArgs e)
        {
            LinkButton lnkRemove = (LinkButton)sender;
            Query.ShowResult.DMLanguage("DELETE FROM [tbl_EODlink] WHERE [SaleLink]='" + lnkRemove.CommandName.ToString() + "'");

            DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODlink] where [SaleDocId]='" + txtDocNo.Text + "'");
            if (srch != null)
            {
                gvUpload.DataSource = srch;
                gvUpload.DataBind();
                srch.Dispose(); srch.Clear(); srch = null;
            }

        }
        protected void btnApproved_Click(object sender, EventArgs e)
        {
            if (ViewState["_Status"].ToString() == "2")
            {
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODTender] SET [Status]='3',[Discount]='" + txtDis.Text.Trim() != "" ? txtDis.Text : "0.000" + "',[Tax]='" + txtTax.Text.Trim() != "" ? txtTax.Text : "0.000" + "',[ContainerDeposite]='" + txtContainer.Text.Trim() != "" ? txtContainer.Text : "0.000" + "',[OverShort]='" + txtOverShort.Text.Trim() != "" ? txtOverShort.Text : "0.000" + "',App2Comment='" + txtApp2.Text.Trim().Replace("'", "''") + "',App2Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
                foreach (GridViewRow rw in gvTender.Rows)
                {
                    TextBox txtVPayOut = (TextBox)rw.FindControl("txtVPayOut");
                    TextBox txtLPayout = (TextBox)rw.FindControl("txtLPayout");
                    TextBox txtSafeDrop = (TextBox)rw.FindControl("txtSafeDrop");
                    Query.ShowResult.DMLanguage("UPDATE [tbl_EODTenderDetail] SET [VendorPayout]='" + txtVPayOut.Text.Trim() != "" ? txtVPayOut.Text : "0.00" + "',[LotteryPayout]='" + txtLPayout.Text.Trim() != "" ? txtLPayout.Text : "0.00" + "',[SafeDrop]='" + txtSafeDrop.Text.Trim() != "" ? txtSafeDrop.Text : "0.00" + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
                }
            }
            else if (ViewState["_Status"].ToString() == "3")
            {
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODTender] SET [Status]='7',[Discount]='" + txtDis.Text.Trim() != "" ? txtDis.Text : "0.000" + "',[Tax]='" + txtTax.Text.Trim() != "" ? txtTax.Text : "0.000" + "',[ContainerDeposite]='" + txtContainer.Text.Trim() != "" ? txtContainer.Text : "0.000" + "',[OverShort]='" + txtOverShort.Text.Trim() != "" ? txtOverShort.Text : "0.000" + "',App3Comment='" + txtApp3.Text.Trim().Replace("'", "''") + "',App3Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
                foreach (GridViewRow rw in gvTender.Rows)
                {
                    TextBox txtVPayOut = (TextBox)rw.FindControl("txtVPayOut");
                    TextBox txtLPayout = (TextBox)rw.FindControl("txtLPayout");
                    TextBox txtSafeDrop = (TextBox)rw.FindControl("txtSafeDrop");
                    Query.ShowResult.DMLanguage("UPDATE [tbl_EODTenderDetail] SET [VendorPayout]='" + txtVPayOut.Text.Trim() != "" ? txtVPayOut.Text : "0.00" + "',[LotteryPayout]='" + txtLPayout.Text.Trim() != "" ? txtLPayout.Text : "0.00" + "',[SafeDrop]='" + txtSafeDrop.Text.Trim() != "" ? txtSafeDrop.Text : "0.00" + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
                }
            }
            else if (ViewState["_Status"].ToString() == "4")
            {
                // Query.ShowResult.DMLanguage("UPDATE [tbl_EOD] SET [Status]='5',App4Comment='" + txtApp4.Text.Trim().Replace("'", "''") + "',App4Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'");
            }
        }
        protected void btnReturn_Click(object sender, EventArgs e)
        {
            if (ViewState["_Status"].ToString() == "2")
            {
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODTender] SET [Status]='12',App2Comment='" + txtApp2.Text.Trim().Replace("'", "''") + "',App2Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
            }
            else if (ViewState["_Status"].ToString() == "3")
            {
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODTender] SET [Status]='13',App3Comment='" + txtApp3.Text.Trim().Replace("'", "''") + "',App3Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
            }
            else if (ViewState["_Status"].ToString() == "4")
            {
                // Query.ShowResult.DMLanguage("UPDATE [tbl_EOD] SET [Status]='5',App4Comment='" + txtApp4.Text.Trim().Replace("'", "''") + "',App4Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'");
            }
        }
        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtDate.Text))
            {
                sql = "";
                //sql = "SELECT [SaleDocId],[SaleDocDate],[SaleType],[SaleItem] [Item],[VendorPayout],[LotteryPayout],[SafeDrop] FROM [tbl_EODTenderDetail] WHERE [SaleType]='Tender' AND [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'";
                sql = "SELECT a.[SaleDocId],a.[SaleDocDate],a.[SaleType],b.[SaleItem] [Item],b.[VendorPayout],b.[LotteryPayout],b.[SafeDrop],a.[Discount],a.[Tax],a.[ContainerDeposite],a.[OverShort] FROM [tbl_EODTender] a INNER JOIN [tbl_EODTenderDetail] b ON a.[SaleDocId]=b.[SaleDocId] WHERE a.[SaleDocDate]='" + txtDate.Text + "' AND a.[InitiateBy]='" + Session["EId"].ToString() + "' AND a.Status IS NULL";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt != null)
                {
                    gvTender.DataSource = dt;
                    gvTender.DataBind();
                    if (dt.Rows.Count > 0)
                    {
                        TextBox txtFVPayOut = (TextBox)gvTender.FooterRow.FindControl("txtFVPayOut");
                        TextBox txtFLPayout = (TextBox)gvTender.FooterRow.FindControl("txtFLPayout");
                        TextBox txtFSafeDrop = (TextBox)gvTender.FooterRow.FindControl("txtFSafeDrop");
                        foreach (GridViewRow rw in gvTender.Rows)
                        {
                            TextBox txtVPayOut = (TextBox)rw.FindControl("txtVPayOut");
                            TextBox txtLPayout = (TextBox)rw.FindControl("txtLPayout");
                            TextBox txtSafeDrop = (TextBox)rw.FindControl("txtSafeDrop");
                            txtFVPayOut.Text = (Convert.ToDouble(txtFVPayOut.Text) + Convert.ToDouble(txtVPayOut.Text.Trim() != "" ? txtVPayOut.Text : "0.00")).ToString("0.000");
                            txtFLPayout.Text = (Convert.ToDouble(txtFLPayout.Text) + Convert.ToDouble(txtLPayout.Text.Trim() != "" ? txtLPayout.Text : "0.00")).ToString("0.000");
                            txtFSafeDrop.Text = (Convert.ToDouble(txtFSafeDrop.Text) + Convert.ToDouble(txtFSafeDrop.Text.Trim() != "" ? txtFSafeDrop.Text : "0.00")).ToString("0.000");
                        }
                        txtDocNo.Text = dt.Rows[0]["SaleDocId"].ToString();
                        txtDis.Text = dt.Rows[0]["Discount"].ToString();
                        txtTax.Text = dt.Rows[0]["Tax"].ToString();
                        txtContainer.Text = dt.Rows[0]["ContainerDeposite"].ToString();
                        txtOverShort.Text = dt.Rows[0]["OverShort"].ToString();
                        btnSubmit.Style["display"] = "none";
                        btnUpdate.Style["display"] = "inline-block";
                    }
                    else
                    {
                        gvbind();
                        btnSubmit.Style["display"] = "inline-block";
                        btnUpdate.Style["display"] = "none";
                    }
                    dt.Dispose(); dt.Clear(); dt = null;
                    BindUploadedEODfile();
                    BindEODfile();
                }
            }
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtDocNo.Text.Trim() != "" && txtDate.Text.Trim() != "")
            {
                contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                try
                {
                    foreach (GridViewRow rw in gvTender.Rows)
                    {
                        Label lblItem = (Label)rw.FindControl("lblItem");//item
                        //Label lblSellPrice = (Label)rw.FindControl("lblSellPrice");
                        TextBox txtVPayOut = (TextBox)rw.FindControl("txtVPayOut");//totamt
                        //Label lblSoldAmt = (Label)rw.FindControl("lblSoldAmt");
                        //Label lblNetSale = (Label)rw.FindControl("lblNetSale");
                        TextBox txtLPayout = (TextBox)rw.FindControl("txtLPayout");//qty
                        TextBox txtSafeDrop = (TextBox)rw.FindControl("txtSafeDrop");//qty
                        //TextBox txtRedn = (TextBox)rw.FindControl("txtRedn");
                        //TextBox txtRefunds = (TextBox)rw.FindControl("txtRefunds");
                        //if (lblSellPrice.Text.Trim() == "") lblSellPrice.Text = "0";
                        if (txtVPayOut.Text.Trim() == "") txtVPayOut.Text = "0";
                        if (txtLPayout.Text.Trim() == "") txtLPayout.Text = "0";

                        if (txtSafeDrop.Text.Trim() == "") txtSafeDrop.Text = "0";

                        sql = "";
                        sql = "UPDATE [tbl_EODTenderDetail] SET [VendorPayout]='" + txtVPayOut.Text + "',[LotteryPayout]='" + txtLPayout.Text + "',[SafeDrop]='" + txtSafeDrop.Text + "' WHERE [SaleDocId]='" + txtDocNo.Text + "' AND [SaleItem]='" + lblItem.Text + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' ";
                        cmd = new SqlCommand(sql, contran);
                        cmd.Transaction = tran;
                        cmd.ExecuteNonQuery();
                    }
                    tran.Commit();
                    contran.Close();
                    lblMsg.Text = "Successfully Updated";
                }
                catch
                {
                    tran.Rollback();
                    lblMsg.Text = "Error In Updating...!";
                }
            }
            else
            {
                lblMsg.Text = "Please Enter Date and Sales Doc No...!";
            }
        }
    }
}