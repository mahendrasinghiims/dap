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
    public partial class AuditMilk : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        bool _flag = false;
        static string _RoleId, _SiteId = string.Empty;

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

        #region [Page Load Event New]
        /// <summary>
        /// Page Load Event New
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    Pk_SalesDocId = Convert.ToDecimal(Request.QueryString["VId"]);
                    BindSubCategory();
                    BindSubSubCategory();
                    if (Session["mRoleID"].ToString().Trim() == "1")
                        lblMsg.Text = "";
                    if (Request.QueryString["Date"] != null)
                        txtDate.Text = Request.QueryString["Date"].ToString();
                    else
                        txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                    BindMilkGrid(Convert.ToDateTime(txtDate.Text));
                    BindEODfile();

                    var voucherRecord = new SalesDocProvider().GetSalesDocVoucher(txtDate.Text, ItemCategoryEnum.Milk, Session["SId"].ToString());
                    Pk_SalesDocId = voucherRecord.SalesDocId;
                    gvMilk.DataSource = voucherRecord.SalesDocVoucherItemList;
                    gvMilk.DataBind();
                    TextBox txtFStockInhand = (TextBox)gvMilk.FooterRow.FindControl("lblFStockInhand");
                    TextBox txtFBalanceStock = (TextBox)gvMilk.FooterRow.FindControl("lblFBalanceStock");
                    txtFStockInhand.Text = voucherRecord.SalesDocVoucherItemList.Sum(cc => cc.StockInHand).ToString();
                    txtFBalanceStock.Text = voucherRecord.SalesDocVoucherItemList.Sum(cc => cc.BalanceQuantity).ToString();
                    if (voucherRecord.SalesDocVoucherItemList.Count > 0)
                    {
                        TextBox txtFSoldQty = (TextBox)gvMilk.FooterRow.FindControl("txtFSoldQty");
                        TextBox lblFSoldAmt = (TextBox)gvMilk.FooterRow.FindControl("lblFSoldAmt");
                        TextBox txtFExpiredQty = (TextBox)gvMilk.FooterRow.FindControl("txtFExpiredQty");
                        foreach (GridViewRow rw in gvMilk.Rows)
                        {
                            TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                            TextBox txtValueSold = (TextBox)rw.FindControl("txtValueSold");
                            TextBox txtExpiredQty = (TextBox)rw.FindControl("txtExpiredQty");
                            txtFSoldQty.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.Quantity).ToString();
                            lblFSoldAmt.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.NetAmount).ToString();
                            txtFExpiredQty.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.ExpiredQty).ToString();
                        }
                    }

                    if (Session["mDesig"].ToString().Trim() == "1")
                    {
                        // Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [DEO]='" + Session["EId"].ToString() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                        Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                        ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                        ddlSite.SelectedValue = Session["SId"].ToString();
                    }
                    else
                    {
                        Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [SiteCode]='" + Session["SId"].ToString() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                    }
                    bool _flag = false;
                    if (voucherRecord.SalesDocVoucherDetailModelList.Count > 0)
                    {
                        _flag = true;
                        txtDocNo.Text = voucherRecord.SaleDocNo;
                    }
                    else
                    {
                        _flag = false;
                    }
                    
                    
                    FillConversation();
                    fillForwardTo();
                    //}
                }
                else { Response.Redirect("../default.aspx"); }
            } // Is Post Back Ends.
        }
        #endregion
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
        #region [Bind Milk Grid]
        /// <summary>
        /// Bind Lotto Grid
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="subCategoryId"></param>
        /// <param name="subSubCategoryId"></param>
        private void BindMilkGrid(DateTime dt, int subCategoryId = 0, int subSubCategoryId = 0)
        {
            try
            {
                dt = dt.Date;
                var voucherRecord = new SalesDocProvider().GetSalesDocVoucher(dt.ToString("dd-MMM-yyyy"), ItemCategoryEnum.Milk, Session["SId"].ToString());
                //Pk_SalesDocId = voucherRecord.SalesDocId;
                _SiteId = voucherRecord.SiteId;
                ddlSite.SelectedValue = _SiteId;
                List<string> lstBrandName = voucherRecord.SalesDocVoucherItemList.Where(cc => !string.IsNullOrEmpty(cc.Brand)).Select(cc => cc.Brand).ToList();
                lstBrandName.Insert(0, "--Select--");
                BindBrandDropdown(lstBrandName);
                gvMilk.DataSource = voucherRecord.SalesDocVoucherItemList.Where(cc => (cc.SubCategoryId == subCategoryId || subCategoryId == 0)
                                                      && (cc.SubSubCategoryId == subSubCategoryId || subSubCategoryId == 0)).ToList();
                gvMilk.DataBind();
                GetCurrentStatusOfTransaction(voucherRecord.IsApproved);
                //Pk_SalesDocId = voucherRecord.SalesDocId;
                if (voucherRecord.SalesDocVoucherItemList.Count > 0)
                {
                    TextBox txtFSoldQty = (TextBox)gvMilk.FooterRow.FindControl("txtFSoldQty");
                    TextBox lblFSoldAmt = (TextBox)gvMilk.FooterRow.FindControl("lblFSoldAmt");
                    foreach (GridViewRow rw in gvMilk.Rows)
                    {
                        TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                        TextBox txtValueSold = (TextBox)rw.FindControl("txtValueSold");
                        txtFSoldQty.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.Quantity).ToString();
                        lblFSoldAmt.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.NetAmount).ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }
        #endregion

        void BindSalesDocVoucherDetais()
        {
            var voucherRecord = new CommonProvider().GetSalesDocVoucherDetails(Pk_SalesDocId, ItemCategoryEnum.Milk, Session["SId"].ToString());
            txtDate.Text = voucherRecord.SaleDocDate.ToString("dd MMM yyyy");
            ddlSite.SelectedValue = voucherRecord.SiteId;
            gvMilk.DataSource = voucherRecord.SalesDocVoucherDetailModelList;
            gvMilk.DataBind();

            if (voucherRecord.SalesDocVoucherDetailModelList.Count > 0)
            {
                TextBox txtFSoldQty = (TextBox)gvMilk.FooterRow.FindControl("txtFSoldQty");
                TextBox lblFSoldAmt = (TextBox)gvMilk.FooterRow.FindControl("lblFSoldAmt");
                foreach (GridViewRow rw in gvMilk.Rows)
                {
                    TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                    TextBox txtValueSold = (TextBox)rw.FindControl("txtValueSold");
                    txtFSoldQty.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.Quantity).ToString();
                    lblFSoldAmt.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.NetAmount).ToString();
                }
            }
            if (_RoleId == "1")
            {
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


        }
        private void BindBrandDropdown(List<string> lstBrandNames)
        {
            ddlBrand.DataSource = lstBrandNames;
            ddlBrand.DataBind();
        }
        public void BindEODfile()
        {
            string SurveyShift = "End Of Day Report";
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksByDateSurveyShift(SurveyShift, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());

            string saleType = "Merchandise Sales";
            List<EODFileModel> result2 = new SalesDocProvider().GetEodFileLinksByDateSurveyShift(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());

            List<EODFileModel> combinedResult = result1.Concat(result2).ToList();
            dlImg.DataSource = combinedResult;
            dlImg.DataBind();
        }
        //public void BindEODfile()
        //{
        //    string saleType = "Milk";
        //    List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
        //    dlImg.DataSource = result;
        //    dlImg.DataBind();
        //}
        public void BindUploadedEODfile()
        {
            string saleType = "Milk";
            List<EODFileModel> result = new SalesDocProvider().GetEodDEOUploadedFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), txtDocNo.Text);
            gvUpload.DataSource = result;
            gvUpload.DataBind();
        }
        private void BindSubCategory()
        {
            List<ItemCategoryModel> lstSubCategory = new SubCategoryProvider().GetSubCategoryForGrid()
                                                      .Where(cc => cc.ItemCategoryId == (int)ItemCategoryEnum.Milk).ToList();
            lstSubCategory.Insert(0, new ItemCategoryModel
            {
                ItemSubCategoryId = 0,
                ItemSubCategoryName = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(lstSubCategory, "ItemSubCategoryId", "ItemSubCategoryName", ddlSubCat);
        }

        private void BindSubSubCategory()
        {
            int subCategoryId = 0;
            int.TryParse(ddlSubCat.SelectedValue, out subCategoryId);
            List<ItemCategoryModel> lstSubSubCategory = new SubSubCategoryProvider().GetSubSubCategoryForGrid().Where(cc => cc.ItemSubCategoryId == subCategoryId).ToList();
            lstSubSubCategory.Insert(0, new ItemCategoryModel
            {
                SubSubCategoryId = 0,
                SubSubCategoryName = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(lstSubSubCategory, "SubSubCategoryId", "SubSubCategoryName", ddlSubSubCat);
        }

        private void gvbind()
        {
            txtDocNo.Text = new SalesDocProvider().GenerateVoucherNoByItemCategory
                        (Session["VId"].ToString(), Session["SId"].ToString(), ItemCategoryEnum.Milk);
        }


        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            SalesDocVoucherModel salesDocVoucherModel = new SalesDocVoucherModel();
            salesDocVoucherModel.SalesDocId = Pk_SalesDocId;
            if (!string.IsNullOrWhiteSpace(txtInit.Text))
            {
                //btnSubmit.Enabled = false;
                sql = "";
                sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='Milk Sale' and [FromAmount]>='0' and [TOAmount] >='500000' and [RequestedID]='1'";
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

                salesDocVoucherModel.InitiateBy = Session["EId"].ToString();
                salesDocVoucherModel.App1Comment = txtInit.Text.Trim();

                contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                try
                {

                    string txtFValueSold = ((TextBox)gvMilk.FooterRow.FindControl("lblFSoldAmt")).Text;
                    decimal totalValue = 0;
                    decimal.TryParse(txtFValueSold, out totalValue);
                    DateTime salesDocDate = new DateTime();
                    DateTime.TryParse(txtDate.Text, out salesDocDate);
                    salesDocVoucherModel.SaleDocNo = txtDocNo.Text.Trim();
                    salesDocVoucherModel.SaleDocDate = salesDocDate;
                    salesDocVoucherModel.TotalAmount = totalValue;
                    salesDocVoucherModel.CompId = Session["VId"] != null ? Session["VId"].ToString() : string.Empty;
                    salesDocVoucherModel.SiteId = ddlSite.SelectedValue;


                    //sql = "";
                    //sql = "INSERT INTO tbl_EODMilk([SaleDocId],[SaleDocDate],[SaleType],[InitiateBy],[InitiateDate],[InitiateComment],[App1],[App2],[App3],[App4],[App5],[App1Comment],[CompId],[SiteId]) VALUES('" + txtDocNo.Text + "','" + txtDate.Text.Trim() + "','Milk','" + Session["EId"].ToString() + "','" + DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss") + "','','" + arr[0].ToString() + "','" + arr[1].ToString() + "','" + arr[2].ToString() + "','" + arr[3].ToString() + "','" + arr[4].ToString() + "','" + txtApp1.Text.Trim().Replace("'", "''") + "','" + Session["VId"].ToString() + "','" + ddlSite.SelectedValue + "')";
                    //cmd = new SqlCommand(sql, contran);
                    //cmd.Transaction = tran;
                    //cmd.ExecuteNonQuery();
                    foreach (GridViewRow rw in gvMilk.Rows)
                    {
                        decimal pk_ItemId = 0;
                        HiddenField hdfPk_ItemId = (HiddenField)rw.FindControl("hdfItemId");//itemId
                        decimal.TryParse(hdfPk_ItemId.Value, out pk_ItemId);

                        Label lblItem = (Label)rw.FindControl("lblItem");
                        //Label lblSellPrice = (Label)rw.FindControl("lblSellPrice");
                        Label lblPackSize = (Label)rw.FindControl("lblPackSize");
                        TextBox lblSoldAmt = (TextBox)rw.FindControl("lblSoldAmt");
                        Label lblNetSale = (Label)rw.FindControl("lblNetSale");
                        TextBox txtSoldQty = (TextBox)rw.FindControl("txtSoldQty");
                        TextBox txtExpiredQty = (TextBox)rw.FindControl("txtExpiredQty");

                        //TextBox txtRedn = (TextBox)rw.FindControl("txtRedn");
                        //TextBox txtRefunds = (TextBox)rw.FindControl("txtRefunds");
                        //if (lblSellPrice.Text.Trim() == "") lblSellPrice.Text = "0";
                        if (lblSoldAmt.Text.Trim() == "") lblSoldAmt.Text = "0";
                        if (lblNetSale.Text.Trim() == "") lblNetSale.Text = "0";
                        if (txtSoldQty.Text.Trim() == "") txtSoldQty.Text = "0";
                        if (txtExpiredQty.Text.Trim() == "") txtExpiredQty.Text = "0";
                        //if (txtRedn.Text.Trim() == "") txtRedn.Text = "0";
                        //if (txtRefunds.Text.Trim() == "") txtRefunds.Text = "0";
                        //sql = "";
                        //sql = "INSERT INTO tbl_EODMilkdetail([SaleDocId],[SaleDocDate],[SaleType],[SaleItem],[AvgPrice],[PackSize],[SoldQty],[ItemRedn],[Refund],[NetSale],[CompId],[SiteId]) VALUES('" + txtDocNo.Text + "','" + txtDate.Text.Trim() + "','Milk','" + lblItem.Text.Replace("'", "''") + "','" + lblSellPrice.Text + "','" + lblPackSize.Text + "','" + txtSoldQty.Text + "','" + txtRedn.Text.Trim() + "','" + txtRefunds.Text.Trim() + "','" + lblNetSale.Text + "','" + Session["VId"].ToString() + "','" + ddlSite.SelectedValue + "')";
                        //cmd = new SqlCommand(sql, contran);
                        //cmd.Transaction = tran;
                        //cmd.ExecuteNonQuery();

                        decimal soldAmount = 0, soldQty = 0, SoldAmt = 0, ExpiredQty = 0;
                        decimal.TryParse(lblSoldAmt.Text, out SoldAmt);
                        decimal.TryParse(txtSoldQty.Text, out soldQty);
                        decimal.TryParse(txtExpiredQty.Text, out ExpiredQty);
                        soldAmount = SoldAmt;
                        if (soldQty > 0)
                        {
                            decimal unitPirce = soldAmount / soldQty;
                            salesDocVoucherModel.SalesDocVoucherDetailModelList.Add(new SalesDocVoucherDetailModel
                            {

                                Pk_ItemId = pk_ItemId,
                                UnitPrice = unitPirce,
                                Quantity = soldQty,
                                NetAmount = soldAmount,
                                ExpiredQty = ExpiredQty
                            });
                        }

                    }
                    foreach (GridViewRow rw2 in gvUpload.Rows)
                    {
                        HiddenField hfUpload = (HiddenField)rw2.FindControl("hfUpload");
                        sql = "";
                        sql = "UPDATE [tbl_EODFile] SET [SaleDocId]='" + txtDocNo.Text + "',[SaleDocDate]='" + txtDate.Text + "' WHERE [SaleLink]='" + hfUpload.Value + "' AND [SaleType]='Milk'";
                        cmd = new SqlCommand(sql, contran);
                        cmd.Transaction = tran;
                        cmd.ExecuteNonQuery();
                    }
                    //if (_RoleId == "1")
                    //    salesDocVoucherModel.Status = 1;
                    salesDocVoucherModel.Status = 0;
                    salesDocVoucherModel.StrSaleDocDate = txtDate.Text;
                    salesDocVoucherModel.InitiateBy = Session["EId"].ToString();
                    if (!string.IsNullOrEmpty(txtInit.Text))
                        salesDocVoucherModel.InitiateComment = txtInit.Text.Trim();
                    salesDocVoucherModel.App1 = arr[0].ToString();
                    /**************************** Saving To New Sales Doc Table ****************************************/
                    /*****************************************************************************************************/
                    salesDocVoucherModel.TotalAmount = salesDocVoucherModel.SalesDocVoucherDetailModelList.Sum(cc => cc.NetAmount);
                    int screenMsgCode = new SalesDocProvider().SaveDocVoucher(salesDocVoucherModel, ItemCategoryEnum.Milk);
                    tran.Commit(); contran.Close();
                    //UpdateSalesStatus();
                    //lblMsg.Text = ScreenMessage.GetScreenMessage(screenMsgCode);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Successfully saved !');", true);
                }
                catch
                {
                    tran.Rollback();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Some thing Went Worng...!');", true);
                }

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Please Enter Comment...!');", true);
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
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                if (Session["mRoleID"].ToString() == "3") // For Auditor Role
                {
                    sql = "update Tbl_SalesDocVoucher set IsReturned=0,App1Comment='" + txtInit.Text + "', Status=3,IsApproved=1,App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  SalesDocID=" + Pk_SalesDocId;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update Tbl_SalesDocVoucher set IsReturned=0,App2Comment='" + txtInit.Text + "', Status=3,IsApproved=1,App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  SalesDocID=" + Pk_SalesDocId;
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "AMS", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Milk sales is approved.');", true);
                btnSubmit.Visible = false;
                btnApproved.Visible = false;
                btnForwardToManagement.Visible = false;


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
                    sql = "update Tbl_SalesDocVoucher set IsReturned=1,App1Comment='" + txtInit.Text.Trim() + "',App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  SalesDocID=" + Pk_SalesDocId;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update Tbl_SalesDocVoucher set IsReturned=1,App2Comment='" + txtInit.Text.Trim() + "',App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  SalesDocID=" + Pk_SalesDocId;
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "AMS", Session["EId"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Milk sales is returned back to initiator.');", true);
                btnSubmit.Visible = false;
                btnApproved.Visible = false;
                btnForwardToManagement.Visible = false;


            }
            catch
            {
                tran.Rollback();
                contran.Close();
            }
        }

        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtDate.Text))
            {
                sql = "";
                //sql = "SELECT [SaleDocId],[SaleDocDate],[SaleType],[SaleItem] [Item],[AvgPrice] [SellPrice],[PackSize] [ServiceMehod],[SoldQty],[SoldAmt],[ItemRedn],[Refund],[NetSale] FROM [tbl_EODMilkdetail] WHERE [SaleType]='Milk' AND [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'";
                sql = "SELECT a.[SaleDocId],a.[SaleDocDate],a.[SaleType],b.[SaleItem] [Item],b.[AvgPrice],b.[PackSize],b.[SoldQty],b.[SoldAmt],b.[ItemRedn],b.[Refund],b.[NetSale] FROM [tbl_EODMilk] a INNER JOIN [tbl_EODMilkdetail] b ON a.[SaleDocId]=b.[SaleDocId] WHERE a.[SaleDocDate]='" + txtDate.Text + "' AND a.[InitiateBy]='" + Session["EId"].ToString() + "' AND a.Status IS NULL";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt != null)
                {
                    gvMilk.DataSource = dt;
                    gvMilk.DataBind();
                    if (dt.Rows.Count > 0)
                    {
                        TextBox txtFSoldQty = (TextBox)gvMilk.FooterRow.FindControl("txtFSoldQty");
                        TextBox lblFSoldAmt = (TextBox)gvMilk.FooterRow.FindControl("lblFSoldAmt");
                        foreach (GridViewRow rw in gvMilk.Rows)
                        {
                            TextBox txtSoldQty = (TextBox)rw.FindControl("txtSoldQty");
                            TextBox lblSoldAmt = (TextBox)rw.FindControl("lblSoldAmt");
                            txtFSoldQty.Text = (Convert.ToDouble(txtFSoldQty.Text) + Convert.ToDouble(txtSoldQty.Text.Trim() != "" ? txtSoldQty.Text : "0.00")).ToString("0.000");
                            lblFSoldAmt.Text = (Convert.ToDouble(lblFSoldAmt.Text) + Convert.ToDouble(lblSoldAmt.Text.Trim() != "" ? lblSoldAmt.Text : "0.00")).ToString("0.000");
                        }
                        txtDocNo.Text = dt.Rows[0]["SaleDocId"].ToString();
                    }
                    else
                    {
                        gvbind();

                    }
                    dt.Dispose(); dt.Clear(); dt = null;
                }

                BindEODfile();
                BindUploadedEODfile();
            }
        }

        protected void ddlSubCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime dt = new DateTime();
            if (!DateTime.TryParse(txtDate.Text, out dt)) dt = DateTime.Now;
            int subCategoryId = 0;
            int.TryParse(ddlSubCat.SelectedValue, out subCategoryId);
            BindMilkGrid(dt, subCategoryId);
            List<ItemCategoryModel> lstSubSubCategory = new SubSubCategoryProvider().GetSubSubCategoryForGrid().Where(cc => cc.ItemSubCategoryId == subCategoryId).ToList();
            lstSubSubCategory.Insert(0, new ItemCategoryModel
            {
                SubSubCategoryId = 0,
                SubSubCategoryName = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(lstSubSubCategory, "SubSubCategoryId", "SubSubCategoryName", ddlSubSubCat);
        }
        protected void ddlSubSubCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime dt = new DateTime();
            if (!DateTime.TryParse(txtDate.Text, out dt)) dt = DateTime.Now;
            int subSubCategoryId = 0;
            int.TryParse(ddlSubSubCat.SelectedValue, out subSubCategoryId);
            BindMilkGrid(dt, 0, subSubCategoryId);
        }


        private void UpdateSalesStatus()
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                sql = "update tbl_SalesDocVoucher set IsReturned=0,InitiateComment='" + txtInit.Text + "', Status=4 where  SalesDocID=" + Pk_SalesDocId;
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(1, "AMS", Session["EId"].ToString()); //Update by initiator
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Milk Sales is forward back to next level.');", true);
                btnApproved.Visible = false;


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
            foreach (GridViewRow item in gvMilk.Rows)
            {
                //((TextBox)item.FindControl("txtStockInhand")).Enabled = false;
                //((TextBox)item.FindControl("txtSoldQty")).Enabled = false;
                ((TextBox)item.FindControl("txtSoldQty")).Enabled = false;
                //((TextBox)item.FindControl("txtBalanceStock")).Enabled = false;
            }
        }
        private void GetCurrentStatusOfTransaction(bool IsApproved)
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetTransactionCurrentStatus " + Pk_SalesDocId + ",'AMS'";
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
                    //btnSubmit.Visible = true;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }
                if(IsApproved)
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
                    sql = "update tbl_SalesDocVoucher set IsReturned=0,App1Comment='" + txtInit.Text + "', Status=2 where  SalesDocID=" + Pk_SalesDocId;
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                    InsertConversation(2, "AMS", Session["EId"].ToString()); //Forward to management
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Milk sales is forward to next level.');", true);
                    btnSubmit.Visible = false;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = false;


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
                sql = "EXEC [dbo].[usp_InsertConversation]  " + Pk_SalesDocId + "," + Session["EId"].ToString() + ",'" + ddlForwardTo.SelectedValue + "','" + txtInit.Text + "','AMS'";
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
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='AMS' AND TransactionID=" + Pk_SalesDocId + " ORDER BY Datetime DESC";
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