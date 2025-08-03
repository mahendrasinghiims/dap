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

namespace IMS.Audit
{
    public partial class AuditeCigaretteSale : System.Web.UI.Page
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
                    BindSubSubCategory();
                    if (Session["mRoleID"].ToString().Trim() == "1")
                        lblMsg.Text = "";
                    if (Request.QueryString["Date"] != null)
                    {
                        txtDate.Text = Request.QueryString["Date"].ToString();
                        Pk_SalesDocId = Convert.ToDecimal(Request.QueryString["VId"]);
                    }
                    else
                        txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                    BindEODfile();
                    BindTobaccoGrid(Convert.ToDateTime(txtDate.Text));
                    var voucherRecord = new SalesDocProvider().GetSalesDocVoucher(DateTime.Now.Date.ToString(), ItemCategoryEnum.ECigarette, Session["SId"].ToString());

                    Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                    ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlSite.SelectedValue = Session["SId"].ToString();

                    bool _flag = false;
                    if (voucherRecord.SalesDocVoucherDetailModelList.Count > 0)
                    {
                        _flag = true;
                        txtDocNo.Text = voucherRecord.SaleDocNo;
                        //btnUpdate.Style["display"] = "inline-block";
                    }
                    else
                    {
                        _flag = false;
                        //btnUpdate.Style["display"] = "none";
                    }


                    //End
                    if (!_flag)
                    {
                        GenerateDocNo();
                    }

                    BindUploadedEODfile();
                    //GetCurrentStatusOfTransaction();
                    FillConversation();
                    fillForwardTo();
                }
                else { Response.Redirect("../default.aspx"); }
            } // Is Post Back Ends.
        }
        #endregion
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
        void BindSalesDocVoucherDetais()
        {
            var voucherRecord = new CommonProvider().GetSalesDocVoucherDetails(Pk_SalesDocId, ItemCategoryEnum.ECigarette, Session["SId"].ToString());
            txtDate.Text = voucherRecord.SaleDocDate.ToString("dd-MMM-yyyy");
            Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [SiteCode]='" + voucherRecord.SiteId + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
            ddlSite.SelectedValue = voucherRecord.SiteId;
            txtDocNo.Text = voucherRecord.SaleDocNo;
            gvTobacco.DataSource = voucherRecord.SalesDocVoucherDetailModelList;
            gvTobacco.DataBind();
            BindEODfile();
            if (voucherRecord.SalesDocVoucherDetailModelList.Count > 0)
            {
                TextBox txtFVolume = (TextBox)gvTobacco.FooterRow.FindControl("lblFVolume");
                TextBox txtFValueSold = (TextBox)gvTobacco.FooterRow.FindControl("lblFValueSold");
                foreach (GridViewRow rw in gvTobacco.Rows)
                {
                    TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                    TextBox txtValueSold = (TextBox)rw.FindControl("txtValueSold");
                    txtFVolume.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.Quantity).ToString();
                    txtFValueSold.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.NetAmount).ToString();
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
        //private void BindBrandDropdown(List<string> lstBrandNames)
        //{
        //    ddlBrand.DataSource = lstBrandNames;
        //    ddlBrand.DataBind();
        //}
        public void BindEODfile()
        {
            string SurveyShift = "EOD Reconciliation";
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksByDateSurveyShift(SurveyShift, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());

            string saleType = "Merchandise Sales";
            List<EODFileModel> result2 = new SalesDocProvider().GetEodFileLinksByDateSurveyShift(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());

            List<EODFileModel> combinedResult = result1.Concat(result2).ToList();
            dlImg.DataSource = combinedResult;
            dlImg.DataBind();
        }
        //public void BindEODfile()
        //{
        //    string saleType = "Tobacco";
        //    List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
        //    dlImg.DataSource = result;
        //    dlImg.DataBind();
        //}
        public void BindUploadedEODfile()
        {
            string saleType = "eCig";
            List<EODFileModel> result = new SalesDocProvider().GetEodDEOUploadedFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text),txtDocNo.Text);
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
                var voucherRecord = new SalesDocProvider().GetSalesDocVoucher(txtDate.Text, ItemCategoryEnum.ECigarette, Session["SId"].ToString());
                Pk_SalesDocId = voucherRecord.SalesDocId;

                //List<string> lstBrandName = voucherRecord.SalesDocVoucherItemList.Where(cc => !string.IsNullOrEmpty(cc.Brand)).Select(cc => cc.Brand).Distinct().ToList();
                //lstBrandName.Insert(0, "--Select--");
                //BindBrandDropdown(lstBrandName);
                gvTobacco.DataSource = voucherRecord.SalesDocVoucherItemList.Where(cc => (cc.SubCategoryId == subCategoryId || subCategoryId == 0)
                                                      && (cc.SubSubCategoryId == subSubCategoryId || subSubCategoryId == 0)).ToList();
                gvTobacco.DataBind();
                Pk_SalesDocId = voucherRecord.SalesDocId;
                GetCurrentStatusOfTransaction(voucherRecord.IsApproved);
                TextBox txtFStockInhand = (TextBox)gvTobacco.FooterRow.FindControl("lblFStockInhand");
                TextBox txtFBalanceStock = (TextBox)gvTobacco.FooterRow.FindControl("lblFBalanceStock");
                txtFStockInhand.Text = voucherRecord.SalesDocVoucherItemList.Sum(cc => cc.StockInHand).ToString();
                txtFBalanceStock.Text = voucherRecord.SalesDocVoucherItemList.Sum(cc => cc.BalanceQuantity).ToString();
                if (voucherRecord.SalesDocVoucherItemList.Count > 0)
                {
                    TextBox txtFSoldQty = (TextBox)gvTobacco.FooterRow.FindControl("lblFVolume");
                    TextBox lblFSoldAmt = (TextBox)gvTobacco.FooterRow.FindControl("lblFValueSold");
                    foreach (GridViewRow rw in gvTobacco.Rows)
                    {
                        TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                        TextBox txtValueSold = (TextBox)rw.FindControl("txtValueSold");
                        txtFSoldQty.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.Quantity).ToString();
                        lblFSoldAmt.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.NetAmount).ToString();
                    }
                }
                txtInit.Text = voucherRecord.InitiateComment;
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
                                                      .Where(cc => cc.ItemCategoryId == (int)ItemCategoryEnum.ECigarette).ToList();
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
        private void GenerateDocNo()
        {
            txtDocNo.Text = new SalesDocProvider().GenerateVoucherNoByItemCategory
                 (Session["VId"].ToString(), Session["SId"].ToString(), ItemCategoryEnum.ECigarette);
        }

        #region [Save Button Click Event]
        /// <summary>
        /// Save Button Click Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            SalesDocVoucherModel salesDocVoucherModel = new SalesDocVoucherModel();
            salesDocVoucherModel.SalesDocId = Pk_SalesDocId;

            sql = "";
            sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='Fuel Sale' and [FromAmount]>='0' and [TOAmount] >='500000'";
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


            string NetSale = "", Redn = "", Refunds = "", PackSize = "";
            contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {
                string txtFValueSold = ((TextBox)gvTobacco.FooterRow.FindControl("lblFValueSold")).Text;
                decimal totalValue = 0;
                decimal.TryParse(txtFValueSold, out totalValue);
                DateTime salesDocDate = new DateTime();
                DateTime.TryParse(txtDate.Text, out salesDocDate);
                salesDocVoucherModel.SaleDocNo = txtDocNo.Text.Trim();
                salesDocVoucherModel.SaleDocDate = salesDocDate;
                salesDocVoucherModel.TotalAmount = totalValue;
                salesDocVoucherModel.CompId = Session["VId"] != null ? Session["VId"].ToString() : string.Empty;
                salesDocVoucherModel.SiteId = Session["SId"].ToString();
                foreach (GridViewRow rw in gvTobacco.Rows)
                {
                    decimal pk_ItemId = 0;
                    HiddenField hdfPk_ItemId = (HiddenField)rw.FindControl("hdfItemId");//itemId
                    decimal.TryParse(hdfPk_ItemId.Value, out pk_ItemId);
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
                        salesDocVoucherModel.SalesDocVoucherDetailModelList.Add(new SalesDocVoucherDetailModel
                        {
                            Pk_ItemId = pk_ItemId,
                            Quantity = soldQty,
                            NetAmount = soldAmount
                        });
                    }
                }
                foreach (GridViewRow rw2 in gvUpload.Rows)
                {
                    HiddenField hfUpload = (HiddenField)rw2.FindControl("hfUpload");
                    sql = "";
                    sql = "UPDATE [tbl_EODFile] SET [SaleDocId]='" + txtDocNo.Text + "',[SaleDocDate]='" + txtDate.Text + "' WHERE [SaleLink]='" + hfUpload.Value + "' AND [SaleType]='eCig'";
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                }
                if (_RoleId == "1")
                    salesDocVoucherModel.Status = 1;

                /**************************** Saving To New Sales Doc Table ****************************************/
                /*****************************************************************************************************/

                salesDocVoucherModel.TotalAmount = salesDocVoucherModel.SalesDocVoucherDetailModelList.Sum(cc => cc.NetAmount);
                int screenMsgCode = new SalesDocProvider().SaveDocVoucher(salesDocVoucherModel, ItemCategoryEnum.ECigarette);
                tran.Commit(); contran.Close();
                //btnUpdate.Enabled = false;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Successfully saved !');", true);
            }
            catch
            {
                tran.Rollback();
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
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
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                            {
                                fileName = flUploadImage.PostedFile.FileName.ToString().Substring(flUploadImage.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);

                                file = (txtDocNo.Text).Replace("/", " ") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                flUploadImage.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODlink]([SaleDocId],[SaleDocDate],[SaleType],[SaleLink],[LinkName]) VALUES('" + txtDocNo.Text + "','" + txtDate.Text + "','eCig','" + file + "','" + imgName + "')");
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
                InsertConversation(77, "AECS", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('E-Cigarette sales is approved.');", true);
                btnApproved.Visible = false;
                btnForwardToManagement.Visible = false;
                btnUpdate.Visible = false;


            }
            catch (Exception ex)
            {
                tran.Rollback();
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
                InsertConversation(0, "AECS", Session["EId"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('E-Cigarette sales is returned back to initiator.');", true);
                btnApproved.Visible = false;
                btnForwardToManagement.Visible = false;
                btnUpdate.Visible = false;

            }
            catch
            {
                tran.Rollback();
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

                sql = "update tbl_SalesDocVoucher set IsReturned=0,InitiateComment='" + txtInit.Text + "', Status=4 where  SalesDocID=" + Pk_SalesDocId;
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(1, "AECS", Session["EId"].ToString()); //Update by initiator
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('E-Cigarette sales is forward  to next level.');", true);
                btnApproved.Visible = false;
                btnForwardToManagement.Visible = false;
                btnUpdate.Visible = false;

            }
            catch (Exception ex)
            {

                tran.Rollback();
                contran.Close();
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
            BindTobaccoGrid(dt, 0, subSubCategoryId);
        }        
        private void GetCurrentStatusOfTransaction(bool isApproved)
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetTransactionCurrentStatus " + Pk_SalesDocId + ",'AECS'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (Session["mRoleID"].ToString() == "3" || Session["mRoleID"].ToString() == "4")
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["ForwardedTo"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnForwardToManagement.Visible = true; 
                            btnUpdate.Visible = true;
                        }
                        else { btnApproved.Visible = false; btnForwardToManagement.Visible = false; btnUpdate.Visible = false; }
                    }
                    else
                    {
                        btnUpdate.Visible = false;
                        btnApproved.Visible = false;
                        btnForwardToManagement.Visible = false;
                    }
                }
                else if (Session["mRoleID"].ToString() == "1")
                {
                    //EnableDisable();
                    btnUpdate.Visible = true;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }
                else
                {
                    btnUpdate.Visible = true;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }
                if(isApproved)
                {
                    btnUpdate.Visible = false;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = false;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void DisableControl()
        {
            foreach (GridViewRow item in gvUpload.Rows)
            {
                ((LinkButton)item.FindControl("lnkRemove")).Visible = false;

            }
            foreach (GridViewRow item in gvTobacco.Rows)
            {
                //((LinkButton)item.FindControl("lnkRemove")).Visible = false;
                ((TextBox)item.FindControl("txtVolume")).Enabled = false;
                ((TextBox)item.FindControl("txtStockInhand")).Enabled = false;
            }
            flUploadImage.Visible = false;
            btnUpload.Visible = false;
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
                    InsertConversation(2, "AECS", Session["EId"].ToString()); //Forward to management
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('E-Cegarette sales is forward to next level.');", true);
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = false;
                    btnUpdate.Visible = false;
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
                //string str = "EXEC [dbo].[usp_GetCurrentStatusBankDrops]  " + _CashPayoutId + ",'" + dtFlow.Rows[0][0].ToString() + "' " + Convert.ToInt32(Session["EId"]) + "";
                sql = "EXEC [dbo].[usp_InsertConversation]  " + Pk_SalesDocId + "," + Session["EId"].ToString() + ",'" + ddlForwardTo.SelectedValue + "','" + txtInit.Text + "','AECS'";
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
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='AECS' AND TransactionID=" + Pk_SalesDocId;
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