using Data_Access;
using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;

namespace IMS.EOD
{
    public partial class Other : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;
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
                        if (Session["mRoleID"].ToString().Trim() == "1" || Session["mRoleID"].ToString().Trim()== "8") txtApp1.ReadOnly = false;
                        btnSubmit.Style["display"] = "inline-block";
                        btnApproved.Style["display"] = "none";
                        btnReturn.Style["display"] = "none";
                        lblMsg.Text = "";
                        if (Session["DEODt"] != null)
                            txtDate.Text = Session["DEODt"].ToString();
                        else
                            txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                        BindOthersItemGrid(Convert.ToDateTime(txtDate.Text));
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
                        gvbind();
                        //DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODFile] WHERE [SaleType] IN('WWF','Phone Card','Gift Card') AND [SaleDocId] IS NULL AND [InitDate]='" + txtDate.Text + "'");//='" + Request.QueryString["VId"].ToString() + "'");
                        //if (srch != null)
                        //{
                        //    gvUpload.DataSource = srch;
                        //    gvUpload.DataBind();
                        //    srch.Dispose(); srch.Clear(); srch = null;
                        //}
                    }
                    else
                    {
                        sql = "";
                        sql = "SELECT [SaleDocId],[SaleDocDate],[SaleType],[SaleItem] [Item],CAST([AvgPrice] AS numeric(12,3)) AS [AvgPrice],[PackSize] [ServiceMehod],[SoldQty],[SoldAmt],[ItemRedn],[Refund],[NetSale] FROM [tbl_EODOtherDetail] WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'";
                        DataTable dt = Query.ShowResult.FetchDataTable(sql);
                        //if (DataReader != null) DataReader.Close();
                        //DataReader = db.ExecuteReader(CommandType.Text, sql);
                        if (dt != null)
                        //if (DataReader.Read())
                        {
                            gvOthers.DataSource = dt;// DataReader;
                            gvOthers.DataBind();
                            //DataReader.Close();
                            TextBox txtFSoldQty = (TextBox)gvOthers.FooterRow.FindControl("txtFSoldQty");
                            TextBox txtFSoldAmt = (TextBox)gvOthers.FooterRow.FindControl("txtFSoldAmt");
                            foreach (GridViewRow rw in gvOthers.Rows)
                            {
                                TextBox txtSoldQty = (TextBox)rw.FindControl("txtSoldQty");
                                TextBox txtSoldAmt = (TextBox)rw.FindControl("txtSoldAmt");
                                txtFSoldQty.Text = (Convert.ToDouble(txtFSoldQty.Text) + Convert.ToDouble(txtSoldQty.Text.Trim() != "" ? txtSoldQty.Text : "0.00")).ToString("0.000");
                                txtFSoldAmt.Text = (Convert.ToDouble(txtFSoldAmt.Text) + Convert.ToDouble(txtSoldAmt.Text.Trim() != "" ? txtSoldAmt.Text : "0.00")).ToString("0.000");
                            }
                            dt.Dispose(); dt.Clear(); dt = null;
                        }
                        sql = "";
                        sql = "SELECT *,Convert(varchar,[SaleDocDate],106) AS [DocDate] FROM [tbl_EODOther] WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND SiteId='"+Session["SId"].ToString()+"'";
                        if (DataReader != null) DataReader.Close();
                        DataReader = db.ExecuteReader(CommandType.Text, sql);
                        if (DataReader.Read())
                        {
                            Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [SiteCode]='" + DataReader["SiteId"].ToString().Trim() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                            if (DataReader["Status"].ToString().Trim() == "0" && (DataReader["App1"].ToString().Trim() == Session["mRoleID"].ToString().Trim()|| Session["mRoleID"].ToString().Trim()=="8"))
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
                        DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODFile] WHERE [SaleType] IN('WWF') AND [SaleDocId] IS NULL AND [InitDate]='" + txtDate.Text + "'");//='" + Request.QueryString["VId"].ToString() + "'");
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
                    BindEODfile();
                }
                else { Response.Redirect("../default.aspx"); }
                DisableEnable();
            }
        }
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
        public void BindEODfile()
        {
            string saleType = "WWF";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksByDateSurveyShift("Merchandise Sales", Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            var newList = result.Concat(result1);
            dlImg.DataSource = newList;
            dlImg.DataBind();
        }
        void gvbind()
        {
            sql = "";
            sql = "SELECT MAX(SalesDocID)+1 AS DId FROM [Tbl_SalesDocVoucher]";
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (DataReader != null) DataReader.Close();
            DataReader = db.ExecuteReader(CommandType.Text, sql);
            if (DataReader.Read())
            {
                if (DataReader[0].ToString().Trim() != "")
                {
                    txtDocNo.Text = "O" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/" + DataReader[0].ToString();
                }
                else
                {
                    txtDocNo.Text = "O" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/1";
                }
                DataReader.Close();
            }
            else
            {
                txtDocNo.Text = "O" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/1";
            }
            if (DataReader != null)
            {
                DataReader.Close();
            }

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            SalesDocVoucherModel salesDocVoucherModel = new SalesDocVoucherModel();
            salesDocVoucherModel.SalesDocId = Pk_SalesDocId;
            if (!string.IsNullOrWhiteSpace(txtApp1.Text))
            {
                sql = "";
                sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='Other' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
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
                salesDocVoucherModel.App1Comment = txtApp1.Text.Trim();


                string NetSale = "", Redn = "", Refunds = "", PackSize = "";
                contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                try
                {
                    string txtFValueSold = ((TextBox)gvOthers.FooterRow.FindControl("lblFValueSold")).Text;
                    decimal totalValue = 0;
                    decimal.TryParse(txtFValueSold, out totalValue);
                    DateTime salesDocDate = new DateTime();
                    DateTime.TryParse(txtDate.Text, out salesDocDate);
                    salesDocVoucherModel.SaleDocNo = txtDocNo.Text.Trim();
                    salesDocVoucherModel.SaleDocDate = salesDocDate;
                    salesDocVoucherModel.TotalAmount = totalValue;
                    salesDocVoucherModel.CompId = Session["VId"] != null ? Session["VId"].ToString() : string.Empty;
                    salesDocVoucherModel.SiteId = ddlSite.SelectedValue;
                    foreach (GridViewRow rw in gvOthers.Rows)
                    {
                        decimal pk_ItemId = 0;
                        HiddenField hdfPk_ItemId = (HiddenField)rw.FindControl("hdfItemId");//itemId
                        decimal.TryParse(hdfPk_ItemId.Value, out pk_ItemId);
                        Label lblFuelGrade = (Label)rw.FindControl("lblFuelGrade");//item
                        TextBox txtNetPurchasePrice = (TextBox)rw.FindControl("txtNetPurchasePrice");
                        TextBox lblValueSold = (TextBox)rw.FindControl("txtValueSold");//totamt
                        TextBox txtUsedOutside = (TextBox)rw.FindControl("txtUsedOutside");//UsedOutsideQty
                        TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");//qty
                        if (txtNetPurchasePrice.Text.Trim() == "") txtNetPurchasePrice.Text = "0";
                        if (lblValueSold.Text.Trim() == "") lblValueSold.Text = "0";
                        if (txtVolume.Text.Trim() == "") txtVolume.Text = "0";
                        NetSale = "0";
                        decimal soldAmount = 0, soldQty = 0, usedOutsideQty = 0, unitPirce = 0;
                        decimal.TryParse(lblValueSold.Text, out soldAmount);
                        decimal.TryParse(txtVolume.Text, out soldQty);
                        decimal.TryParse(txtUsedOutside.Text, out usedOutsideQty);
                        decimal.TryParse(txtNetPurchasePrice.Text, out unitPirce);
                        //if (soldQty > 0)
                        //{
                            //decimal unitPirce = soldAmount / soldQty;
                            salesDocVoucherModel.SalesDocVoucherDetailModelList.Add(new SalesDocVoucherDetailModel
                            {

                                Pk_ItemId = pk_ItemId,
                                UnitPrice = unitPirce,
                                UsedOutsideQuantity = usedOutsideQty,
                                Quantity = soldQty,
                                NetAmount = soldAmount
                            });
                        //}
                    }
                    foreach (GridViewRow rw2 in gvUpload.Rows)
                    {
                        HiddenField hfUpload = (HiddenField)rw2.FindControl("hfUpload");
                        sql = "";
                        sql = "UPDATE [tbl_EODFile] SET [SaleDocId]='" + txtDocNo.Text + "',[SaleDocDate]='" + txtDate.Text + "' WHERE [SaleLink]='" + hfUpload.Value + "' AND [SaleType]='WWF'";
                        cmd = new SqlCommand(sql, contran);
                        cmd.Transaction = tran;
                        cmd.ExecuteNonQuery();
                    }
                    //if (_RoleId == "1")
                    //    salesDocVoucherModel.Status = 1;
                    salesDocVoucherModel.Status = 0;
                    /**************************** Saving To New Sales Doc Table ****************************************/
                    /*****************************************************************************************************/


                    salesDocVoucherModel.StrSaleDocDate = txtDate.Text.Trim();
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
                    salesDocVoucherModel.TotalAmount = salesDocVoucherModel.SalesDocVoucherDetailModelList.Sum(cc => cc.NetAmount);
                    int screenMsgCode = new SalesDocProvider().SaveDocVoucher(salesDocVoucherModel, ItemCategoryEnum.Other);
                    tran.Commit(); contran.Close();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Successfully saved !'); window.location='" + Request.ApplicationPath + "/EOD/Other.aspx';", true);
                    return;
                }
                catch
                {
                    tran.Rollback();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Oops, something went worng');", true);
                    return;
                }

            }

            else
            {
                lblMsg.Text = "Please Enter Comment...!";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please Enter Comment...!');", true);
                return;
            }
        }

        #region [Bind Others Grid]
        /// <summary>
        /// Bind Others Grid
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="subCategoryId"></param>
        /// <param name="subSubCategoryId"></param>
        private void BindOthersItemGrid(DateTime dt, int subCategoryId = 0, int subSubCategoryId = 0)
        {
            try
            {
                dt = dt.Date;
                var voucherRecord = new SalesDocProvider().GetSalesDocVoucher(txtDate.Text, ItemCategoryEnum.Other, Session["SId"].ToString());
                Pk_SalesDocId = voucherRecord.SalesDocId;

                gvOthers.DataSource = voucherRecord.SalesDocVoucherItemList.Where(cc => (cc.SubCategoryId == subCategoryId || subCategoryId == 0)
                                                      && (cc.SubSubCategoryId == subSubCategoryId || subSubCategoryId == 0)).ToList();
                gvOthers.DataBind();
                Pk_SalesDocId = voucherRecord.SalesDocId;
                TextBox txtFStockInhand = (TextBox)gvOthers.FooterRow.FindControl("lblFStockInhand");
                TextBox txtFBalanceStock = (TextBox)gvOthers.FooterRow.FindControl("lblFBalanceStock");
                txtFStockInhand.Text = voucherRecord.SalesDocVoucherItemList.Sum(cc => cc.StockInHand).ToString();
                txtFBalanceStock.Text = voucherRecord.SalesDocVoucherItemList.Sum(cc => cc.BalanceQuantity).ToString();
                txtApp1.Text = voucherRecord.App1Comment;
                DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetCStoreStatus '" + txtDate.Text + "','" + Session["SId"].ToString() + "'");
                if (voucherRecord.SalesDocVoucherItemList.Count > 0)
                {
                    TextBox txtFSoldQty = (TextBox)gvOthers.FooterRow.FindControl("lblFVolume");
                    TextBox lblFSoldAmt = (TextBox)gvOthers.FooterRow.FindControl("lblFValueSold");
                    TextBox lblFBalanceStockAmt = (TextBox)gvOthers.FooterRow.FindControl("lblFBalanceStockAmt");
                    foreach (GridViewRow rw in gvOthers.Rows)
                    {
                        TextBox txtUsedOutside = (TextBox)rw.FindControl("txtUsedOutside");
                        TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                        TextBox txtValueSold = (TextBox)rw.FindControl("txtValueSold");
                        TextBox txtBalanceStockAmt = (TextBox)rw.FindControl("txtBalanceStockAmt");
                        txtFSoldQty.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.Quantity).ToString();
                        lblFSoldAmt.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.NetAmount).ToString();
                        lblFBalanceStockAmt.Text = (Convert.ToDecimal(lblFBalanceStockAmt.Text) + Convert.ToDecimal(txtBalanceStockAmt.Text)).ToString();
                        if (Session["mRoleID"].ToString() != "8")
                        {
                            if (dtCon.Rows[0][0].ToString() != "0")
                            {
                                ((TextBox)rw.FindControl("txtUsedOutside")).Enabled = false;
                                ((TextBox)rw.FindControl("txtVolume")).Enabled = false;
                                ((TextBox)rw.FindControl("txtValueSold")).Enabled = false;
                                ((TextBox)rw.FindControl("txtBalanceStockAmt")).Enabled = false;
                                ((TextBox)rw.FindControl("txtUsedOutsideAmt")).Enabled = false;
                            }
                        }
                    }
                }
                txtDocNo.Text = voucherRecord.SaleDocNo;
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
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
                string fileName = null; string file_Type = "";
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
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODlink]([SaleDocId],[SaleDocDate],[SaleType],[SaleLink],[LinkName]) VALUES('" + txtDocNo.Text + "','" + txtDate.Text + "','" + file_Type + "','" + file + "','" + imgName + "')");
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
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODOther] SET [Status]='3',App2Comment='" + txtApp2.Text.Trim().Replace("'", "''") + "',App2Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
                foreach (GridViewRow rw in gvOthers.Rows)
                {
                    TextBox txtSoldQty = (TextBox)rw.FindControl("txtSoldQty");
                    TextBox txtSoldAmt = (TextBox)rw.FindControl("txtSoldAmt");
                    Query.ShowResult.DMLanguage("UPDATE [tbl_EODOtherDetail] SET [SoldQty]='" + txtSoldQty.Text.Trim() != "" ? txtSoldQty.Text : "0.00" + "',[SoldAmt]='" + txtSoldAmt.Text.Trim() != "" ? txtSoldAmt.Text : "0.00" + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
                }
            }
            else if (ViewState["_Status"].ToString() == "3")
            {
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODOther] SET [Status]='7',App3Comment='" + txtApp3.Text.Trim().Replace("'", "''") + "',App3Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
                foreach (GridViewRow rw in gvOthers.Rows)
                {
                    TextBox txtSoldQty = (TextBox)rw.FindControl("txtSoldQty");
                    TextBox txtSoldAmt = (TextBox)rw.FindControl("txtSoldAmt");
                    Query.ShowResult.DMLanguage("UPDATE [tbl_EODOtherDetail] SET [SoldQty]='" + txtSoldQty.Text.Trim() != "" ? txtSoldQty.Text : "0.00" + "',[SoldAmt]='" + txtSoldAmt.Text.Trim() != "" ? txtSoldAmt.Text : "0.00" + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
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
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODOther] SET [Status]='12',App2Comment='" + txtApp2.Text.Trim().Replace("'", "''") + "',App2Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
            }
            else if (ViewState["_Status"].ToString() == "3")
            {
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODOther] SET [Status]='13',App3Comment='" + txtApp3.Text.Trim().Replace("'", "''") + "',App3Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
            }
            else if (ViewState["_Status"].ToString() == "4")
            {
                // Query.ShowResult.DMLanguage("UPDATE [tbl_EOD] SET [Status]='5',App4Comment='" + txtApp4.Text.Trim().Replace("'", "''") + "',App4Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'");
            }
        }

        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            sql = "";
            //sql = "SELECT [SaleDocId],[SaleDocDate],[SaleType],[SaleItem] [Item],[AvgPrice],[PackSize] [ServiceMehod],[SoldQty],[SoldAmt],[ItemRedn],[Refund],[NetSale] FROM [tbl_EODOtherDetail] WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'";
            sql = "SELECT a.[SaleDocId],a.[SaleDocDate],a.[SaleType],b.[SaleItem] [Item],b.[AvgPrice],b.[PackSize],b.[SoldQty],b.[SoldAmt],b.[ItemRedn],b.[Refund],b.[NetSale] FROM [tbl_EODOther] a INNER JOIN [tbl_EODOtherDetail] b ON a.[SaleDocId]=b.[SaleDocId] WHERE a.[SaleDocDate]='" + txtDate.Text + "' AND a.[InitiateBy]='" + Session["EId"].ToString() + "' AND a.SiteId='"+Session["SId"].ToString()+"' AND a.Status IS NULL";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt != null)
            {
                gvOthers.DataSource = dt;
                gvOthers.DataBind();
                if (dt.Rows.Count > 0)
                {
                    TextBox txtFSoldQty = (TextBox)gvOthers.FooterRow.FindControl("txtFSoldQty");
                    TextBox txtFSoldAmt = (TextBox)gvOthers.FooterRow.FindControl("txtFSoldAmt");
                    foreach (GridViewRow rw in gvOthers.Rows)
                    {
                        TextBox txtSoldQty = (TextBox)rw.FindControl("txtSoldQty");
                        TextBox txtSoldAmt = (TextBox)rw.FindControl("txtSoldAmt");
                        txtFSoldQty.Text = (Convert.ToDouble(txtFSoldQty.Text) + Convert.ToDouble(txtSoldQty.Text.Trim() != "" ? txtSoldQty.Text : "0.00")).ToString("0.000");
                        txtFSoldAmt.Text = (Convert.ToDouble(txtFSoldAmt.Text) + Convert.ToDouble(txtSoldAmt.Text.Trim() != "" ? txtSoldAmt.Text : "0.00")).ToString("0.000");
                    }
                    txtDocNo.Text = dt.Rows[0]["SaleDocId"].ToString();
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
                    foreach (GridViewRow rw in gvOthers.Rows)
                    {
                        Label lblItem = (Label)rw.FindControl("lblItem");//item
                        //Label lblSellPrice = (Label)rw.FindControl("lblSellPrice");
                        TextBox txtSoldAmt = (TextBox)rw.FindControl("txtSoldAmt");//totamt
                        //Label lblSoldAmt = (Label)rw.FindControl("lblSoldAmt");
                        //Label lblNetSale = (Label)rw.FindControl("lblNetSale");
                        TextBox txtSoldQty = (TextBox)rw.FindControl("txtSoldQty");//qty
                        //TextBox txtRedn = (TextBox)rw.FindControl("txtRedn");
                        //TextBox txtRefunds = (TextBox)rw.FindControl("txtRefunds");
                        //if (lblSellPrice.Text.Trim() == "") lblSellPrice.Text = "0";
                        if (txtSoldAmt.Text.Trim() == "") txtSoldAmt.Text = "0";
                        if (txtSoldQty.Text.Trim() == "") txtSoldQty.Text = "0";

                        //if (txtVolume.Text.Trim() == "") txtVolume.Text = "0";

                        sql = "";
                        sql = "UPDATE [tbl_EODOtherDetail] SET [SoldQty]='" + txtSoldQty.Text + "',[SoldAmt]='" + txtSoldAmt.Text + "' WHERE [SaleDocId]='" + txtDocNo.Text + "' AND [SaleItem]='" + lblItem.Text + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' ";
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