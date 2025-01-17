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
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    // Tobacco
    public partial class Tobacco : System.Web.UI.Page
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
                    BindSubCategory();
                    //BindSubSubCategory();
                    if (Request.QueryString["VId"] == null)
                    {
                        if (Session["mRoleID"].ToString().Trim() == "1" || Session["mRoleID"].ToString().Trim() == "8") txtApp1.ReadOnly = false;
                        //btnSubmit.Style["display"] = "inline-block";
                        btnApproved.Style["display"] = "none";
                        btnReturn.Style["display"] = "none";
                        lblMsg.Text = "";
                        if (Session["DEODt"] != null)
                            txtDate.Text = Session["DEODt"].ToString();
                        else
                            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                        BindEODfile();
                        BindTobaccoGrid(Convert.ToDateTime(txtDate.Text));
                        var voucherRecord = new SalesDocProvider().GetSalesDocVoucher(txtDate.Text, ItemCategoryEnum.Tobacco, Session["SId"].ToString());

                        if (Session["mDesig"].ToString().Trim() == "1")
                        {
                            Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                            //Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                            ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                            ddlSite.SelectedValue = Session["SId"].ToString();

                        }
                        else
                        {
                            Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                            ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                            ddlSite.SelectedValue = Session["SId"].ToString();
                        }
                        bool _flag = false;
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


                        //End
                        if (!_flag)
                        {
                            GenerateDocNo();
                        }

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
                        sql = "SELECT *,Convert(varchar,[SaleDocDate],106) AS [DocDate] FROM [tbl_EODFuel] WHERE [SaleType]='Fuel' AND [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'";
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
                        DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODFile] WHERE [SaleType]='Tobacco' AND [SaleDocId] IS NULL AND [InitDate]='" + txtDate.Text + "'");//='" + Request.QueryString["VId"].ToString() + "'");
                        if (srch != null)
                        {
                            gvUpload.DataSource = srch;
                            gvUpload.DataBind();
                            srch.Dispose(); srch.Clear(); srch = null;
                        }
                    }
                    DisableEnable();
                }
                else { Response.Redirect("../default.aspx"); }
            } // Is Post Back Ends.
        }
        #endregion

        private void DisableEnable()
        {
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetCStoreStatus '" + txtDate.Text + "','" + Session["SId"].ToString() + "'");
            if (dtCon.Rows[0][0].ToString() != "0")
            {
                if (Session["mRoleID"].ToString() != "8")
                {
                    form.Style["pointer-events"] = "none";
                }
            }
        }
        void BindSalesDocVoucherDetais()
        {
            var voucherRecord = new CommonProvider().GetSalesDocVoucherDetails(Pk_SalesDocId, ItemCategoryEnum.Tobacco, Session["SId"].ToString());
            txtDate.Text = voucherRecord.SaleDocDate.ToString("dd-MMM-yyyy");
            Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [SiteCode]='" + voucherRecord.SiteId + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
            ddlSite.SelectedValue = voucherRecord.SiteId;
            txtDocNo.Text = voucherRecord.SaleDocNo;
            gvTobacco.DataSource = voucherRecord.SalesDocVoucherDetailModelList;
            gvTobacco.DataBind();
            txtApp1.Text = voucherRecord.App1Comment;
            BindEODfile();
            if (voucherRecord.SalesDocVoucherDetailModelList.Count > 0)
            {
                TextBox txtFVolume = (TextBox)gvTobacco.FooterRow.FindControl("lblFVolume");
                TextBox lblFStockInhand = (TextBox)gvTobacco.FooterRow.FindControl("lblFStockInhand");
                TextBox txtFValueSold = (TextBox)gvTobacco.FooterRow.FindControl("lblFValueSold");
                foreach (GridViewRow rw in gvTobacco.Rows)
                {
                    TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                    TextBox txtValueSold = (TextBox)rw.FindControl("txtValueSold");
                    txtFVolume.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.Quantity).ToString();
                    txtFValueSold.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.NetAmount).ToString();
                }
                //lblFStockInhand.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.ItemQuantityForDayBefore).ToString();
            }
            if (Session["mRoleID"].ToString() == "1")
            {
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

            else if (Session["mRoleID"].ToString() == "3")
            {
                btnApproved.Style["display"] = "inline-block";
                btnSubmit.Style["display"] = "none";
                btnUpdate.Style["display"] = "none";
            }
        }
        //private void BindBrandDropdown(List<string> lstBrandNames)
        //{
        //    ddlBrand.DataSource = lstBrandNames;
        //    ddlBrand.DataBind();
        //}

        public void BindEODfile()
        {
            string saleType = "Tobacco";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksByDateSurveyShift("Merchandise Sales", Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            List<EODFileModel> result2 = new SalesDocProvider().GetEodFileLinksByDateSurveyShift("End Of Day Report", Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            var newList = result.Concat(result1).Concat(result2);
            dlImg.DataSource = newList;
            dlImg.DataBind();
        }
        public void BindEODfileWithSurveyShift()
        {
            string saleType = "Tobacco";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            dlImg.DataSource = result;
            dlImg.DataBind();
        }
        public void BindUploadedEODfile()
        {
            string saleType = "Tobacco";
            List<EODFileModel> result = new SalesDocProvider().GetEodDEOUploadedFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), txtDocNo.Text);
            gvUpload.DataSource = result;
            gvUpload.DataBind();
        }
        #region [Bind Tobacco Grid]
        /// <summary>
        /// Bind Tobacco Grid
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="subCategoryId"></param>
        /// <param name="subSubCategoryId"></param>
        private void BindTobaccoGrid(DateTime dt, int subCategoryId = 0, int subSubCategoryId = 0)
        {
            try
            {
                dt = dt.Date;
                var voucherRecord = new SubCategoryWiseSaleProvider().GetItemsForDEOSalesBySubcategory(dt, (int)ItemCategoryEnum.Tobacco, Session["SId"].ToString());
                Pk_SalesDocId = voucherRecord.SaleDocId;

                //List<string> lstBrandName = voucherRecord.SalesDocVoucherItemList.Where(cc => !string.IsNullOrEmpty(cc.Brand)).Select(cc => cc.Brand).ToList();
                //lstBrandName.Insert(0, "--Select--");
                //BindBrandDropdown(lstBrandName);
                gvTobacco.DataSource = voucherRecord.SaleVoucherItemList.Where(cc => (cc.SubCategoryId == subCategoryId || subCategoryId == 0)
                                                        && (cc.SubSubCategoryId == subSubCategoryId || subSubCategoryId == 0)).ToList(); ;
                gvTobacco.DataBind();
                Pk_SalesDocId = voucherRecord.SaleDocId;
                TextBox txtFStockInhand = (TextBox)gvTobacco.FooterRow.FindControl("lblFStockInhand");
                TextBox txtFBalanceStock = (TextBox)gvTobacco.FooterRow.FindControl("lblFBalanceStock");
                txtFStockInhand.Text = voucherRecord.SaleVoucherItemList.Sum(cc => cc.ItemQuantityForDayBefore).ToString();
                txtApp1.Text = voucherRecord.App1Comment;
                // txtFBalanceStock.Text = voucherRecord.SaleVoucherItemList.Sum(cc => cc.BalanceQuantity).ToString();
                DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetCStoreStatus '" + txtDate.Text + "','" + Session["SId"].ToString() + "'");
                if (voucherRecord.SaleVoucherItemList.Count > 0)
                {
                    TextBox txtFSoldQty = (TextBox)gvTobacco.FooterRow.FindControl("lblFVolume");
                    TextBox lblFSoldAmt = (TextBox)gvTobacco.FooterRow.FindControl("lblFValueSold");
                    TextBox lblFStockInhand = (TextBox)gvTobacco.FooterRow.FindControl("lblFStockInhand");
                    lblFSoldAmt.Text = voucherRecord.SaleVoucherItemList.Sum(cc => cc.BalanceQuantity).ToString();
                    foreach (GridViewRow rw in gvTobacco.Rows)
                    {
                        TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                        TextBox txtValueSold = (TextBox)rw.FindControl("txtValueSold");
                        txtFSoldQty.Text = voucherRecord.SaleVoucherDetailModelList.Sum(cc => cc.Quantity).ToString();
                        lblFSoldAmt.Text = voucherRecord.SaleVoucherDetailModelList.Sum(cc => cc.NetAmount).ToString();
                       
                        if (Session["mRoleID"].ToString() != "8")
                        {
                            if (dtCon.Rows[0][0].ToString() != "0")
                            {
                                ((TextBox)rw.FindControl("txtVolume")).Enabled = false;
                                ((TextBox)rw.FindControl("txtValueSold")).Enabled = false;
                            }
                        }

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


        private void BindSubCategory()
        {
            List<ItemCategoryModel> lstSubCategory = new SubCategoryProvider().GetSubCategoryForGrid()
                                                      .Where(cc => cc.ItemCategoryId == (int)ItemCategoryEnum.Tobacco).ToList();
            lstSubCategory.Insert(0, new ItemCategoryModel
            {
                ItemSubCategoryId = 0,
                ItemSubCategoryName = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(lstSubCategory, "ItemSubCategoryId", "ItemSubCategoryName", ddlSubCat);
        }
        //private void BindSubSubCategory()
        //{
        //    int subCategoryId = 0;
        //    int.TryParse(ddlSubCat.SelectedValue, out subCategoryId);
        //    List<ItemCategoryModel> lstSubSubCategory = new SubSubCategoryProvider().GetSubSubCategoryForGrid().Where(cc => cc.ItemSubCategoryId == subCategoryId).ToList();
        //    lstSubSubCategory.Insert(0, new ItemCategoryModel
        //    {
        //        SubSubCategoryId = 0,
        //        SubSubCategoryName = "--Select--"
        //    });
        //    CommonFunctions.BindDropDownGeneric(lstSubSubCategory, "SubSubCategoryId", "SubSubCategoryName", ddlSubSubCat);
        //}
        private void GenerateDocNo()
        {
            txtDocNo.Text = new SubCategoryWiseSaleProvider().GenerateVoucherNoByItemCategory
                 (Session["VId"].ToString(), Session["SId"].ToString(), ItemCategoryEnum.Tobacco);
        }

        #region [Save Button Click Event]
        /// <summary>
        /// Save Button Click Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //btnSubmit.Enabled = false;
            SubCategoryWiseSaleModel salesDocVoucherModel = new SubCategoryWiseSaleModel();
            salesDocVoucherModel.SaleDocId = Pk_SalesDocId;
            if (!string.IsNullOrWhiteSpace(txtApp1.Text))
            {
                sql = "";
                sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='Tobacco Sale' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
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

                string NetSale = "", Redn = "", Refunds = "", PackSize = "";
                contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                try
                {
                    //  string txtFValueSold = ((TextBox)gvTobacco.FooterRow.FindControl("lblFValueSold")).Text;
                    string txtTotalSoldQuantity = ((TextBox)gvTobacco.FooterRow.FindControl("lblFVolume")).Text;
                    decimal totalValue = 0M, totalSoldQty = 0M;
                    // decimal.TryParse(txtFValueSold, out totalValue);
                    decimal.TryParse(txtTotalSoldQuantity, out totalSoldQty);
                    DateTime salesDocDate = new DateTime();
                    DateTime.TryParse(txtDate.Text, out salesDocDate);
                    salesDocVoucherModel.SaleDocNo = txtDocNo.Text.Trim();
                    salesDocVoucherModel.SaleDocDate = salesDocDate;
                    salesDocVoucherModel.TotalAmount = totalValue;
                    salesDocVoucherModel.TotalQuantity = totalSoldQty;
                    salesDocVoucherModel.CompId = Session["VId"] != null ? Session["VId"].ToString() : string.Empty;
                    salesDocVoucherModel.SiteId = ddlSite.SelectedValue;
                    salesDocVoucherModel.StrSaleDocVoucherDate = txtDate.Text.Trim();
                    foreach (GridViewRow rw in gvTobacco.Rows)
                    {
                        int pk_ItemId = 0;
                        HiddenField hdfPk_ItemId = (HiddenField)rw.FindControl("hdfItemId");//itemId
                        int.TryParse(hdfPk_ItemId.Value, out pk_ItemId);
                        Label lblFuelGrade = (Label)rw.FindControl("lblFuelGrade");//item
                        Label lblSellPrice = (Label)rw.FindControl("lblSellPrice");
                        TextBox lblValueSold = (TextBox)rw.FindControl("txtValueSold");//totamt
                        TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");//qty
                        if (lblSellPrice.Text.Trim() == "") lblSellPrice.Text = "0";
                        if (lblValueSold.Text.Trim() == "") lblValueSold.Text = "0";
                        if (txtVolume.Text.Trim() == "") txtVolume.Text = "0";
                        NetSale = "0";
                        decimal soldAmount = 0, soldQty = 0;
                        decimal.TryParse(lblValueSold.Text, out soldAmount);
                        decimal.TryParse(txtVolume.Text, out soldQty);
                        if (soldQty > 0)
                        {
                            decimal unitPirce = soldAmount / soldQty;
                            salesDocVoucherModel.SaleVoucherDetailModelList.Add(new SubCategorySaleDocDetailModel
                            {

                                ItemSubCategoryId = pk_ItemId,
                                //UnitPrice = unitPirce,
                                Quantity = soldQty,
                                NetAmount = soldAmount,
                            });
                        }
                    }
                    foreach (GridViewRow rw2 in gvUpload.Rows)
                    {
                        HiddenField hfUpload = (HiddenField)rw2.FindControl("hfUpload");
                        sql = "";
                        sql = "UPDATE [tbl_EODFile] SET [SaleDocId]='" + txtDocNo.Text + "',[SaleDocDate]='" + txtDate.Text + "' WHERE [SaleLink]='" + hfUpload.Value + "' AND [SaleType]='Tobacco'";
                        cmd = new SqlCommand(sql, contran);
                        cmd.Transaction = tran;
                        cmd.ExecuteNonQuery();
                    }
                    //if (_RoleId == "1")
                    //    salesDocVoucherModel.Status = 1;
                    salesDocVoucherModel.Status = 0;
                    /**************************** Saving To New Sales Doc Table ****************************************/
                    /*****************************************************************************************************/
                    salesDocVoucherModel.StockPointId = (int)StockPointEnum.FrontOffice;

                    salesDocVoucherModel.StrSaleDocVoucherDate = txtDate.Text;
                    salesDocVoucherModel.InitiateBy = Session["EId"].ToString();
                    if (!string.IsNullOrEmpty(txtInit.Text))
                        salesDocVoucherModel.InitiateComment = txtInit.Text.Trim();
                    salesDocVoucherModel.App1 = arr[0].ToString();
                    if (!string.IsNullOrEmpty(txtApp1.Text))
                        salesDocVoucherModel.App1Comment = txtApp1.Text.Trim();
                    salesDocVoucherModel.App2 = arr[1].ToString();
                    if (!string.IsNullOrEmpty(txtApp2.Text))
                        salesDocVoucherModel.App2Comment = txtApp2.Text.Trim();
                    salesDocVoucherModel.App3 = arr[2].ToString();
                    if (!string.IsNullOrEmpty(txtApp3.Text))
                        salesDocVoucherModel.App3Comment = txtApp3.Text.Trim();

                    salesDocVoucherModel.TotalAmount = salesDocVoucherModel.SaleVoucherDetailModelList.Sum(cc => cc.NetAmount);
                    salesDocVoucherModel.TotalQuantity = salesDocVoucherModel.SaleVoucherDetailModelList.Sum(cc => cc.Quantity);
                    int screenMsgCode = new SubCategoryWiseSaleProvider().SaveSaleDocVoucherBySubcategory(salesDocVoucherModel, (int)ItemCategoryEnum.Tobacco);
                    tran.Commit(); contran.Close();
                    lblMsg.Text = ScreenMessage.GetScreenMessage(screenMsgCode);
                    //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Record saved successfully');", true);
                    string path = HttpContext.Current.Request.Url.AbsolutePath;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Successfully saved !'); window.location='" + Request.ApplicationPath + "/EOD/Tobacco.aspx';", true);
                    return;
                }
                catch
                {
                    tran.Rollback();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error: Oops, something went worng');", true);
                    //lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
                }

            }

            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Comment...!');", true);
            }
        }
        #endregion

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
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                            {
                                fileName = flUploadImage.PostedFile.FileName.ToString().Substring(flUploadImage.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);

                                file = (txtDocNo.Text).Replace("/", " ") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                flUploadImage.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODlink]([SaleDocId],[SaleDocDate],[SaleType],[SaleLink],[LinkName]) VALUES('" + txtDocNo.Text + "','" + txtDate.Text + "','Tobacco','" + file + "','" + imgName + "')");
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
            try
            {
                //int screenMsgCode = new SalesDocProvider().PostSaleDocVoucher(Pk_SalesDocId, ItemCategoryEnum.Tobacco);
                //lblMsg.Text = ScreenMessage.GetScreenMessage(screenMsgCode);
            }
            catch
            {
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }

        protected void btnReturn_Click(object sender, EventArgs e)
        {
            if (ViewState["_Status"].ToString() == "2")
            {
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODMilk] SET [Status]='12',App2Comment='" + txtApp2.Text.Trim().Replace("'", "''") + "',App2Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
            }
            else if (ViewState["_Status"].ToString() == "3")
            {
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODMilk] SET [Status]='13',App3Comment='" + txtApp3.Text.Trim().Replace("'", "''") + "',App3Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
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
                DateTime dt = new DateTime();
                if (!DateTime.TryParse(txtDate.Text, out dt)) dt = DateTime.Now;
                BindTobaccoGrid(dt);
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
            BindTobaccoGrid(dt, subCategoryId);
            //List<ItemCategoryModel> lstSubSubCategory = new SubSubCategoryProvider().GetSubSubCategoryForGrid().Where(cc => cc.ItemSubCategoryId == subCategoryId).ToList();
            //lstSubSubCategory.Insert(0, new ItemCategoryModel
            //{
            //    SubSubCategoryId = 0,
            //    SubSubCategoryName = "--Select--"
            //});
            //CommonFunctions.BindDropDownGeneric(lstSubSubCategory, "SubSubCategoryId", "SubSubCategoryName", ddlSubSubCat);
        }

        //protected void ddlSubSubCat_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    DateTime dt = new DateTime();
        //    if (!DateTime.TryParse(txtDate.Text, out dt)) dt = DateTime.Now;
        //    int subSubCategoryId = 0;
        //    int.TryParse(ddlSubSubCat.SelectedValue, out subSubCategoryId);
        //    BindTobaccoGrid(dt, 0, subSubCategoryId);
        //}

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtDocNo.Text.Trim() != "" && txtDate.Text.Trim() != "")
            {
                contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                try
                {
                    foreach (GridViewRow rw in gvTobacco.Rows)
                    {
                        Label lblItem = (Label)rw.FindControl("lblItem");//item
                        //Label lblSellPrice = (Label)rw.FindControl("lblSellPrice");
                        //TextBox lblValueSold = (TextBox)rw.FindControl("txtValueSold");//totamt
                        //Label lblSoldAmt = (Label)rw.FindControl("lblSoldAmt");
                        //Label lblNetSale = (Label)rw.FindControl("lblNetSale");
                        TextBox txtSoldQty = (TextBox)rw.FindControl("txtSoldQty");//qty
                        //TextBox txtRedn = (TextBox)rw.FindControl("txtRedn");
                        //TextBox txtRefunds = (TextBox)rw.FindControl("txtRefunds");
                        //if (lblSellPrice.Text.Trim() == "") lblSellPrice.Text = "0";
                        //if (lblValueSold.Text.Trim() == "") lblValueSold.Text = "0";
                        if (txtSoldQty.Text.Trim() == "") txtSoldQty.Text = "0";

                        //if (txtVolume.Text.Trim() == "") txtVolume.Text = "0";

                        sql = "";
                        sql = "UPDATE [tbl_EODMilkdetail] SET [SoldQty]='" + txtSoldQty.Text + "' WHERE [SaleDocId]='" + txtDocNo.Text + "' AND [SaleItem]='" + lblItem.Text + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' ";
                        cmd = new SqlCommand(sql, contran);
                        cmd.Transaction = tran;
                        cmd.ExecuteNonQuery();
                    }
                    tran.Commit();
                    contran.Close();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Successfully Updated');", true);
                    return;

                }
                catch
                {
                    tran.Rollback();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Error In Updating...!');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please Enter Date and Sales Doc No...!');", true);
                return;
            }
        }
    }
}