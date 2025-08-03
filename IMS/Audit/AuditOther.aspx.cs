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
    public partial class AuditOther : System.Web.UI.Page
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
                    if (Request.QueryString["VId"] != null)
                    {
                        Pk_SalesDocId = Convert.ToDecimal(Request.QueryString["VId"]);
                        if (Session["mRoleID"].ToString().Trim() == "1")
                            //    btnSubmit.Style["display"] = "inline-block";
                            //btnApproved.Style["display"] = "none";
                            //btnReturn.Style["display"] = "none";
                            lblMsg.Text = "";
                        if (Request.QueryString["Date"] != null)
                            txtDate.Text = Request.QueryString["Date"].ToString();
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

                    }
                    else
                    {
                        Pk_SalesDocId = Convert.ToDecimal(Request.QueryString["VId"]);
                        sql = "";
                        sql = "SELECT [SaleDocId],[SaleDocDate],[SaleType],[SaleItem] [Item],CAST([AvgPrice] AS numeric(12,3)) AS [AvgPrice],[PackSize] [ServiceMehod],[SoldQty],[SoldAmt],[ItemRedn],[Refund],[NetSale] FROM [tbl_EODOtherDetail] WHERE [SaleDocId]='" + Pk_SalesDocId + "'";
                        DataTable dt = Query.ShowResult.FetchDataTable(sql);
                        //if (DataReader != null) DataReader.Close();
                        //DataReader = db.ExecuteReader(CommandType.Text, sql);
                        if (dt != null)
                        //if (DataReader.Read())
                        {
                            gvOthers.DataSource = dt;// DataReader;
                            gvOthers.DataBind();
                            foreach (GridViewRow rw in gvOthers.Rows)
                            {
                                //TextBox txtSoldQty = (TextBox)rw.FindControl("txtSoldQty");
                                //TextBox txtSoldAmt = (TextBox)rw.FindControl("txtSoldAmt");
                                //txtFSoldQty.Text = (Convert.ToDouble(txtFSoldQty.Text) + Convert.ToDouble(txtSoldQty.Text.Trim() != "" ? txtSoldQty.Text : "0.00")).ToString("0.000");
                                //txtFSoldAmt.Text = (Convert.ToDouble(txtFSoldAmt.Text) + Convert.ToDouble(txtSoldAmt.Text.Trim() != "" ? txtSoldAmt.Text : "0.00")).ToString("0.000");
                            }
                            dt.Dispose(); dt.Clear(); dt = null;
                        }
                        sql = "";
                        sql = "SELECT *,Convert(varchar,[SaleDocDate],106) AS [DocDate] FROM [tbl_EODOther] WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'";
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
                            else if (DataReader["Status"].ToString().Trim() == "3" && DataReader["App3"].ToString().Trim() == Session["mRoleID"].ToString().Trim())
                            {
                                // txtApp3.ReadOnly = false;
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
                            //txtApp3.Text = DataReader["App3Comment"].ToString();
                            DataReader.Close();
                        }
                        //dvApp.Style["display"] = "inline-block";
                        //btnSubmit.Style["display"] = "none";
                        //btnApproved.Style["display"] = "inline-block";
                        //btnReturn.Style["display"] = "inline-block";
                    }
                    //DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODFile] WHERE [SaleType] IN('WWF') AND [SaleDocId] IS NULL AND [InitDate]='" + txtDate.Text + "' and SiteId='" + Session["SId"].ToString() + "'");//='" + Request.QueryString["VId"].ToString() + "'");
                    //                                                                                                                                                                                                                        //DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODlink] where [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'");
                    //if (srch != null)
                    //{
                    //    //gvUpload.DataSource = srch;
                    //    //gvUpload.DataBind();
                    //    dlImg.DataSource = srch;
                    //    dlImg.DataBind();
                    //    srch.Dispose(); srch.Clear(); srch = null;
                    //}
                    BindEODfile();
                    FillConversation();                    
                    fillForwardTo();
                }
                else { Response.Redirect("../default.aspx"); }
            }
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
        void gvbind()
        {
            sql = "";
            sql = "SELECT MAX(SNo)+1 AS DId FROM [tbl_EODOther]";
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
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            SalesDocVoucherModel salesDocVoucherModel = new SalesDocVoucherModel();
            salesDocVoucherModel.SalesDocId = Pk_SalesDocId;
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
            salesDocVoucherModel.App1Comment = txtInit.Text.Trim();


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
                    Label lblSellPrice = (Label)rw.FindControl("lblSellPrice");
                    TextBox lblValueSold = (TextBox)rw.FindControl("txtValueSold");//totamt
                    TextBox txtUsedOutside = (TextBox)rw.FindControl("txtUsedOutside");//UsedOutsideQty
                    TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");//qty
                    //if (lblSellPrice.Text.Trim() == "") lblSellPrice.Text = "0";
                    if (lblValueSold.Text.Trim() == "") lblValueSold.Text = "0";
                    if (txtVolume.Text.Trim() == "") txtVolume.Text = "0";
                    NetSale = "0";
                    decimal soldAmount = 0, soldQty = 0, usedOutsideQty = 0;
                    decimal.TryParse(lblValueSold.Text, out soldAmount);
                    decimal.TryParse(txtVolume.Text, out soldQty);
                    decimal.TryParse(txtUsedOutside.Text, out usedOutsideQty);
                    if (soldQty > 0)
                    {
                        decimal unitPirce = soldAmount / soldQty;
                        salesDocVoucherModel.SalesDocVoucherDetailModelList.Add(new SalesDocVoucherDetailModel
                        {

                            Pk_ItemId = pk_ItemId,
                            // UnitPrice = unitPirce,
                            UsedOutsideQuantity = usedOutsideQty,
                            Quantity = soldQty,
                            NetAmount = soldAmount
                        });
                    }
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
                if (_RoleId == "1")
                    salesDocVoucherModel.Status = 1;

                /**************************** Saving To New Sales Doc Table ****************************************/
                /*****************************************************************************************************/

                salesDocVoucherModel.TotalAmount = salesDocVoucherModel.SalesDocVoucherDetailModelList.Sum(cc => cc.NetAmount);
                int screenMsgCode = new SalesDocProvider().SaveDocVoucher(salesDocVoucherModel, ItemCategoryEnum.Other);
               // UpdateSalesStatus();
                tran.Commit(); contran.Close();
                //btnSubmit.Enabled = false;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Successfully saved !');", true);
            }
            catch
            {
                tran.Rollback();
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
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
                GetCurrentStatusOfTransaction(voucherRecord.IsApproved);
                Pk_SalesDocId = voucherRecord.SalesDocId;
                TextBox txtFStockInhand = (TextBox)gvOthers.FooterRow.FindControl("lblFStockInhand");
                TextBox txtFBalanceStock = (TextBox)gvOthers.FooterRow.FindControl("lblFBalanceStock");
                txtFStockInhand.Text = voucherRecord.SalesDocVoucherItemList.Sum(cc => cc.StockInHand).ToString();
                txtFBalanceStock.Text = voucherRecord.SalesDocVoucherItemList.Sum(cc => cc.BalanceQuantity).ToString();
                if (voucherRecord.SalesDocVoucherItemList.Count > 0)
                {
                    TextBox txtFSoldQty = (TextBox)gvOthers.FooterRow.FindControl("lblFVolume");
                    TextBox lblFSoldAmt = (TextBox)gvOthers.FooterRow.FindControl("lblFValueSold");
                    foreach (GridViewRow rw in gvOthers.Rows)
                    {
                        TextBox txtUsedOutside = (TextBox)rw.FindControl("txtUsedOutside");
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
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODlink]([SaleDocId],[SaleDocDate],[SaleType],[SaleLink],[LinkName]) VALUES('" + txtDocNo.Text + "','" + txtDate.Text + "','WWF','" + file + "','" + imgName + "')");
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
                InsertConversation(77, "AOS", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Others sales is approved.');", true);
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
                InsertConversation(0, "AOS", Session["EId"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Others sales is returned back to initiator.');", true);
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

        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            sql = "";
            //sql = "SELECT [SaleDocId],[SaleDocDate],[SaleType],[SaleItem] [Item],[AvgPrice],[PackSize] [ServiceMehod],[SoldQty],[SoldAmt],[ItemRedn],[Refund],[NetSale] FROM [tbl_EODOtherDetail] WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'";
            sql = "SELECT a.[SaleDocId],a.[SaleDocDate],a.[SaleType],b.[SaleItem] [Item],b.[AvgPrice],b.[PackSize],b.[SoldQty],b.[SoldAmt],b.[ItemRedn],b.[Refund],b.[NetSale] FROM [tbl_EODOther] a INNER JOIN [tbl_EODOtherDetail] b ON a.[SaleDocId]=b.[SaleDocId] WHERE a.[SaleDocDate]='" + txtDate.Text + "' AND a.[InitiateBy]='" + Session["EId"].ToString() + "' AND a.Status IS NULL";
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

                }
                else
                {
                    gvbind();
                }
                dt.Dispose(); dt.Clear(); dt = null;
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
                InsertConversation(1, "AOS", Session["EId"].ToString()); //Update by initiator
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Others sales is forward  to next level.');", true);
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
        private void DisableControl()
        {
            foreach (GridViewRow item in gvUpload.Rows)
            {
                ((LinkButton)item.FindControl("lnkRemove")).Visible = false;
            }
            flUploadImage.Visible = false;
            btnUpload.Visible = false;
            foreach (GridViewRow item in gvOthers.Rows)
            {
                ((TextBox)item.FindControl("txtStockInhand")).Enabled = false;
                ((TextBox)item.FindControl("txtUsedOutside")).Enabled = false;
                ((TextBox)item.FindControl("txtVolume")).Enabled = false;
                ((TextBox)item.FindControl("txtBalanceStock")).Enabled = false;
                ((TextBox)item.FindControl("txtValueSold")).Enabled = false;
            }
        }
        private void GetCurrentStatusOfTransaction(bool IsApproved)
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetTransactionCurrentStatus " + Pk_SalesDocId + ",'AOS'";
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
                    InsertConversation(2, "AOS", Session["mRoleID"].ToString()); //Forward to management
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('WWF is forward to next level.');", true);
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
                sql = "EXEC [dbo].[usp_InsertConversation]  " + Pk_SalesDocId + "," + Session["EId"].ToString() + ",'" + ddlForwardTo.SelectedValue + "','" + txtInit.Text + "','AOS'";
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
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='AOS' AND TransactionID=" + Pk_SalesDocId;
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