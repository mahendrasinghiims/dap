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
    public partial class AuditTender : System.Web.UI.Page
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
                    if (Request.QueryString["VId"] != null)
                    {
                        Pk_SalesDocId = Convert.ToDecimal(Request.QueryString["VId"]);
                        if (Session["mRoleID"].ToString().Trim() == "1")
                            //txtApp1.ReadOnly = false;
                            //btnSubmit.Style["display"] = "inline-block";
                            //btnApproved.Style["display"] = "none";
                            //btnReturn.Style["display"] = "none";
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

                            }
                            else
                            {
                                gvbind();

                            }
                            dt.Dispose(); dt.Clear(); dt = null;
                        }
                        //End

                        BindUploadedEODfile();
                        GetCurrentStatusOfTransaction();
                        FillConversation();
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
                                //txtApp1.ReadOnly = false;
                                btnSubmit.Style["display"] = "none";
                                btnApproved.Style["display"] = "inline-block";
                                //btnReturn.Style["display"] = "inline-block";
                            }
                            else if (DataReader["Status"].ToString().Trim() == "2" && DataReader["App2"].ToString().Trim() == Session["mRoleID"].ToString().Trim())
                            {
                                //txtApp2.ReadOnly = false;
                                btnSubmit.Style["display"] = "none";
                                btnApproved.Style["display"] = "inline-block";
                                //btnReturn.Style["display"] = "inline-block";
                            }

                            ViewState["_Status"] = DataReader["Status"].ToString().Trim();
                            txtDocNo.Text = Request.QueryString["VId"].ToString();
                            txtDate.Text = DataReader["DocDate"].ToString();
                            txtInit.Text = DataReader["InitiateComment"].ToString();
                            //txtApp1.Text = DataReader["App1Comment"].ToString();
                            //txtApp2.Text = DataReader["App2Comment"].ToString();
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
                    fillForwardTo();
                }
                else { Response.Redirect("../default.aspx"); }
            }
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
            //Pk_SalesDocId = voucherRecord.SalesDocId;
            _SiteId = voucherRecord.SiteId;
            ddlSite.SelectedValue = _SiteId;
            txtDis.Text = decimal.Round(voucherRecord.Discount, 2).ToString();
            txtTax.Text = decimal.Round(voucherRecord.Tax, 2).ToString();
            txtContainer.Text = decimal.Round(voucherRecord.ContainerDeposite, 2).ToString();
            txtOverShort.Text = decimal.Round(voucherRecord.OverShort, 2).ToString();
            //txtApp1.Text = voucherRecord.App1Comment;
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

            }
            else
            {
                _flag = false;

            }
            txtDocNo.Text = new SalesDocProvider().GenerateVoucherNoByItemCategory
                        (Session["VId"].ToString(), Session["SId"].ToString(), ItemCategoryEnum.Tender);
        }
        void BindSalesDocVoucherDetais()
        {
            var voucherRecord = new CommonProvider().GetSalesDocVoucherDetails(Pk_SalesDocId, ItemCategoryEnum.Tender, Session["SId"].ToString());
            txtDate.Text = voucherRecord.SaleDocDate.ToString("dd-MMM-yyyy");
            ddlSite.SelectedValue = voucherRecord.SiteId;
            txtDis.Text = decimal.Round(voucherRecord.Discount, 2).ToString();
            txtGiftCard.Text = decimal.Round(voucherRecord.GiftCardActivation, 2).ToString();
            txtTax.Text = decimal.Round(voucherRecord.Tax, 2).ToString();
            txtContainer.Text = decimal.Round(voucherRecord.ContainerDeposite, 2).ToString();
            txtOverShort.Text = decimal.Round(voucherRecord.OverShort, 2).ToString();
            //txtApp1.Text = voucherRecord.App1Comment;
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

            }
            else
            {
                _flag = false;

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
            SalesDocVoucherModel salesDocVoucherModel = new SalesDocVoucherModel();
            salesDocVoucherModel.SalesDocId = Pk_SalesDocId;
            if (!string.IsNullOrWhiteSpace(txtInit.Text))
            {
                contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                try
                {
                    salesDocVoucherModel.InitiateBy = Session["EId"].ToString();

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
                    //UpdateSalesStatus();
                    tran.Commit(); contran.Close();
                    lblMsg.Text = ScreenMessage.GetScreenMessage(screenMsgCode);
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

                    }
                    else
                    {
                        gvbind();

                    }
                    dt.Dispose(); dt.Clear(); dt = null;
                    BindUploadedEODfile();
                    BindEODfile();
                }
            }
        }
        private void UpdateSalesStatus()
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {
                sql = "update TenderDetail set IsReturned=0,DEOComment='" + txtInit.Text + "', Status=4 where  TenderID=" + Pk_SalesDocId;
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(1, "TSA", Session["EId"].ToString()); //Update by initiator
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tender is forward  to next level.');", true);
                btnApproved.Visible = false;
                //btnReturn.Visible = false;

            }
            catch (Exception ex)
            {
                tran.Rollback();
                contran.Close();
            }
        }
        private void DisableControl()
        {
            foreach (GridViewRow item in gvUpload.Rows)
            {
                ((LinkButton)item.FindControl("lnkRemove")).Visible = false;
            }
            flUploadImage.Visible = false;
            btnUpload.Visible = false;
            foreach (GridViewRow item in gvTender.Rows)
            {
                //((TextBox)item.FindControl("txtStockInhand")).Enabled = false;
                //((TextBox)item.FindControl("txtSoldQty")).Enabled = false;
                ((TextBox)item.FindControl("txtSoldQty")).Enabled = false;
                //((TextBox)item.FindControl("txtBalanceStock")).Enabled = false;
            }
        }
        private void GetCurrentStatusOfTransaction()
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetTransactionCurrentStatus " + Pk_SalesDocId + ",'TSA'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (Session["mRoleID"].ToString() == "3" || Session["mRoleID"].ToString() == "4")
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["ForwardedTo"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnForwardToManagement.Visible = true; btnSubmit.Visible = true;
                        }
                        else { btnApproved.Visible = false; btnForwardToManagement.Visible = false; btnSubmit.Visible = false; }
                    }
                    //DisableControl();
                    btnSubmit.Visible = false;
                }
                else if (Session["mRoleID"].ToString() == "1")
                {
                    //DisableControl();
                    btnSubmit.Visible = false;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }
                else
                {
                    btnSubmit.Visible = true;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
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

                    sql = "update TenderDetail set IsReturned=0,App1Comment='" + txtInit.Text + "', Status=2 where  TenderID=" + Pk_SalesDocId;
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                    InsertConversation(2, "TSA", Session["EId"].ToString()); //Forward to management
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Tender sales is forward to next level.');", true);
                    btnApproved.Visible = false;
                    // btnReturn.Visible = false;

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
                //string str = "EXEC [dbo].[usp_GetCurrentStatusBankDrops]  " + _CashPayoutId + ",'" + dtFlow.Rows[0][0].ToString() + "' " + Convert.ToInt32(Session["EId"]) + "";
                sql = "EXEC [dbo].[usp_InsertConversation]  " + Pk_SalesDocId + "," + Session["EId"].ToString() + ",'','" + txtInit.Text + "','TSA'";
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
                    sql = "update TenderDetail set IsReturned=0,App1Comment='" + txtInit.Text + "', Status=3,IsApproved=1,App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  TenderID=" + Pk_SalesDocId;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update TenderDetail set IsReturned=0,App2Comment='" + txtInit.Text + "', Status=3,IsApproved=1,App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  TenderID=" + Pk_SalesDocId;
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "TSA", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Milk sales is approved.');", true);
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
                    sql = "update TenderDetail set IsReturned=1,App1Comment='" + txtInit.Text.Trim() + "',App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  TenderID=" + Pk_SalesDocId;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update TenderDetail set IsReturned=1,App2Comment='" + txtInit.Text.Trim() + "',App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  TenderID=" + Pk_SalesDocId;
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "TSA", Session["EId"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Milk sales is returned back to initiator.');", true);
                btnApproved.Visible = false;
                //btnReturn.Visible = false;

            }
            catch
            {
                tran.Rollback();
                contran.Close();
            }
        }

        private void FillConversation()
        {
            try
            {
                sql = "";
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='TSA' AND TransactionID=" + Pk_SalesDocId;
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
        private void DesableControl()
        {

        }
    }
}