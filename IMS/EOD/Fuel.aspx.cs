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

namespace IMS.EOD
{
    public partial class Fuel : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;//IDataReader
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
                    _RoleId = Session["mRoleID"].ToString();
                    if (Request.QueryString["VId"] == null)
                    {
                        if (Session["mRoleID"].ToString().Trim() == "1" || Session["mRoleID"].ToString().Trim() == "8") txtApp1.ReadOnly = false;
                        //btnSubmit.Style["display"] = "inline-block";
                        btnApproved.Style["display"] = "none";
                        btnReturn.Style["display"] = "none";
                        lblMsg.Text = "";
                        if (Session["DEODt"] != null)
                            datepicker.Text = Session["DEODt"].ToString(); //DateTime.Now.ToString("dd-MMM-yyyy");
                        else
                            datepicker.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                        if (!string.IsNullOrWhiteSpace(datepicker.Text))
                        {
                            BindEODfile();
                        }

                        Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                        ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                        ddlSite.SelectedValue = Session["SId"].ToString();

                        if (!_flag)
                        {
                            gvbind();
                        }
                        DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODlink] WHERE [SaleType]='Fuel' AND [SaleDocDate]='" + datepicker.Text + "'");//='" + Request.QueryString["VId"].ToString() + "'");
                        if (srch != null)
                        {
                            gvUpload.DataSource = srch;
                            gvUpload.DataBind();
                            srch.Dispose(); srch.Clear(); srch = null;
                        }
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
                            datepicker.Text = DataReader["DocDate"].ToString();
                            txtInit.Text = DataReader["InitiateComment"].ToString();
                            txtApp1.Text = DataReader["App1Comment"].ToString();
                            txtApp2.Text = DataReader["App2Comment"].ToString();
                            txtApp3.Text = DataReader["App3Comment"].ToString();
                            DataReader.Close();
                        }
                        DataTable srch = Query.ShowResult.FetchDataTable("SELECT * from [tbl_EODlink] WHERE [SaleType]='Fuel' AND [SaleDocId] IS NULL AND [SaleDocDate]='" + datepicker.Text + "'");//='" + Request.QueryString["VId"].ToString() + "'");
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

        //void gvbind()
        //{
        //    sql = "";
        //    sql = "SELECT MAX(SNo)+1 AS DId FROM [tbl_EODFuel]";
        //    if (DataReader != null) DataReader.Close();
        //    DataReader = db.ExecuteReader(CommandType.Text, sql);
        //    if (DataReader.Read())
        //    {
        //        if (DataReader[0].ToString().Trim() != "")
        //        {
        //            txtDocNo.Text = "F" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/" + DataReader[0].ToString();
        //        }
        //        else
        //        {
        //            txtDocNo.Text = "F" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/1";
        //        }
        //        DataReader.Close();
        //    }
        //    else
        //    {
        //        txtDocNo.Text = "F" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/1";
        //    }
        //    if (DataReader != null)
        //    {
        //        DataReader.Close();
        //    }

        //    // 
        //    sql = "";
        //    sql = "SELECT *,'' [SoldQty],'' [SoldAmt],''[Pk_ItemId],'' [ItemRedn],'' [Refund],'' [NetSale],'' [AvgPrice] FROM [tbl_Item] WHERE [Category]='C00001'";//[tblFuelEOD]
        //    DataTable dt = Query.ShowResult.FetchDataTable(sql);
        //    if (dt != null)
        //    {
        //        gvFuel.DataSource = dt;
        //        gvFuel.DataBind();
        //        dt.Dispose(); dt.Clear(); dt = null;
        //    }
        //    //if (DataReader != null) DataReader.Close();
        //    //DataReader = db.ExecuteReader(CommandType.Text, sql);
        //    //if (DataReader.Read())
        //    //{
        //    //    gvFuel.DataSource = DataReader;
        //    //    gvFuel.DataBind();
        //    //    DataReader.Close();
        //    //}
        //    //else
        //    //{
        //    //    gvFuel.DataSource = gvFuel.EmptyDataText;
        //    //    gvFuel.DataBind();
        //    //}
        //    //if (DataReader != null)
        //    //{
        //    //    DataReader.Close();
        //    //}
        //}
        private void DisableEnable()
        {
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetCStoreStatus '" + datepicker.Text + "','" + Session["SId"].ToString() + "'");
            if (dtCon.Rows.Count > 0)
            {
                if (dtCon.Rows[0][0].ToString() != "0")
                {
                    if (Session["mRoleID"].ToString() != "8")
                    {
                        form.Style["pointer-events"] = "none";
                    }
                }
            }
        }
        void BindSalesDocVoucherDetais()
        {
            var voucherRecord = new CommonProvider().GetSalesDocVoucherDetails(Pk_SalesDocId, ItemCategoryEnum.Fuel, Session["SId"].ToString());
            datepicker.Text = voucherRecord.SaleDocDate.ToString("dd-MMM-yyyy");
            Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [SiteCode]='" + voucherRecord.SiteId + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
            ddlSite.SelectedValue = voucherRecord.SiteId;
            txtApp1.Text = voucherRecord.App1Comment;
            txtDocNo.Text = voucherRecord.SaleDocNo;
            gvFuel.DataSource = voucherRecord.SalesDocVoucherDetailModelList;
            gvFuel.DataBind();
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetCStoreStatus '" + datepicker.Text + "','" + Session["SId"].ToString() + "'");
            BindEODfile();
            if (voucherRecord.SalesDocVoucherDetailModelList.Count > 0)
            {
                TextBox txtFVolume = (TextBox)gvFuel.FooterRow.FindControl("lblFVolume");
                TextBox txtFValueSold = (TextBox)gvFuel.FooterRow.FindControl("lblFValueSold");
                //TextBox txtFStockInhand = (TextBox)gvFuel.FooterRow.FindControl("lblFStockInhand");
                //TextBox txtFBalanceStock = (TextBox)gvFuel.FooterRow.FindControl("lblFBalanceStock");
                //txtFStockInhand.Text = voucherRecord.SalesDocVoucherItemList.Sum(cc => cc.StockInHand).ToString();
                //txtFBalanceStock.Text = voucherRecord.SalesDocVoucherItemList.Sum(cc => cc.BalanceQuantity).ToString();
                foreach (GridViewRow rw in gvFuel.Rows)
                {
                    TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                    TextBox txtValueSold = (TextBox)rw.FindControl("txtValueSold");
                    TextBox txtBalanceStock = (TextBox)rw.FindControl("txtBalanceStock");
                    txtFVolume.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.Quantity).ToString();
                    txtFValueSold.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.NetAmount).ToString();
                    //txtBalanceStock.Text=
                    if (Session["mRoleID"].ToString() != "8")
                    {
                        if (dtCon.Rows[0][0].ToString() != "0")
                        {
                            ((TextBox)rw.FindControl("txtValueSold")).Enabled = false;
                            ((TextBox)rw.FindControl("txtVolume")).Enabled = false;
                            ((TextBox)rw.FindControl("txtAdjustmentQty")).Enabled = false;
                        }
                    }
                }
            }
            if (_RoleId == "1")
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

            else if (_RoleId == "3")
            {
                btnApproved.Style["display"] = "inline-block";
                btnSubmit.Style["display"] = "none";
                btnUpdate.Style["display"] = "none";
            }
        }

        private void gvbind()
        {
            var voucherRecord = new SalesDocProvider().GetSalesDocVoucher(datepicker.Text, ItemCategoryEnum.Fuel, Session["SId"].ToString());
            Pk_SalesDocId = voucherRecord.SalesDocId;
            //_SiteId = voucherRecord.SiteId;
            //ddlSite.SelectedValue = _SiteId;
            gvFuel.DataSource = voucherRecord.SalesDocVoucherItemList;
            gvFuel.DataBind();
            txtApp1.Text = voucherRecord.App1Comment;
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetCStoreStatus '" + datepicker.Text + "','" + Session["SId"].ToString() + "'");
            if (voucherRecord.SalesDocVoucherItemList.Count > 0)
            {
                TextBox txtFVolume = (TextBox)gvFuel.FooterRow.FindControl("lblFVolume");

                TextBox txtFValueSold = (TextBox)gvFuel.FooterRow.FindControl("lblFValueSold");
                foreach (GridViewRow rw in gvFuel.Rows)
                {
                    TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                    TextBox txtValueSold = (TextBox)rw.FindControl("txtValueSold");
                    txtFVolume.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.Quantity).ToString();
                    txtFValueSold.Text = voucherRecord.SalesDocVoucherDetailModelList.Sum(cc => cc.NetAmount).ToString();
                    if (dtCon.Rows[0][0].ToString() != "0")
                    {
                        ((TextBox)rw.FindControl("txtValueSold")).Enabled = false;
                        ((TextBox)rw.FindControl("txtVolume")).Enabled = false;
                        ((TextBox)rw.FindControl("txtAdjustmentQty")).Enabled = false;
                    }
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
            txtDocNo.Text = new SalesDocProvider().GenerateVoucherNoByItemCategory
                        (Session["VId"].ToString(), Session["SId"].ToString(), ItemCategoryEnum.Fuel);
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
            SalesDocVoucherModel salesDocVoucherModel = new SalesDocVoucherModel();
            salesDocVoucherModel.SalesDocId = Pk_SalesDocId;
            if (!string.IsNullOrWhiteSpace(txtApp1.Text))
            {
                sql = "";
                sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='Fuel Sale' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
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
                    string txtFValueSold = ((TextBox)gvFuel.FooterRow.FindControl("lblFValueSold")).Text;
                    decimal totalValue = 0;
                    decimal.TryParse(txtFValueSold, out totalValue);
                    DateTime salesDocDate = new DateTime();
                    DateTime.TryParse(datepicker.Text, out salesDocDate);
                    salesDocVoucherModel.SaleDocNo = txtDocNo.Text.Trim();
                    salesDocVoucherModel.SaleDocDate = salesDocDate;

                    salesDocVoucherModel.TotalAmount = totalValue;
                    salesDocVoucherModel.CompId = Session["VId"] != null ? Session["VId"].ToString() : string.Empty;
                    salesDocVoucherModel.SiteId = ddlSite.SelectedValue;

                    foreach (GridViewRow rw in gvFuel.Rows)
                    {
                        decimal pk_ItemId = 0;
                        HiddenField hdfPk_ItemId = (HiddenField)rw.FindControl("hdfItemId");//itemId
                        decimal.TryParse(hdfPk_ItemId.Value, out pk_ItemId);
                        Label lblFuelGrade = (Label)rw.FindControl("lblFuelGrade");//item
                        Label lblSellPrice = (Label)rw.FindControl("lblSellPrice");
                        TextBox lblValueSold = (TextBox)rw.FindControl("txtValueSold");//totamt
                        TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");//qty
                        TextBox txtAdjustQty = (TextBox)rw.FindControl("txtAdjustmentQty");//qty
                        if (lblSellPrice.Text.Trim() == "") lblSellPrice.Text = "0";
                        if (lblValueSold.Text.Trim() == "") lblValueSold.Text = "0";
                        if (txtVolume.Text.Trim() == "") txtVolume.Text = "0";
                        NetSale = "0";
                        decimal soldAmount = 0, soldQty = 0, AdjustQty = 0;
                        decimal.TryParse(lblValueSold.Text, out soldAmount);
                        decimal.TryParse(txtVolume.Text, out soldQty);
                        decimal.TryParse(txtAdjustQty.Text, out AdjustQty);
                        //if (soldAmount > 0 && soldQty > 0)
                        //{
                        decimal unitPirce = 0;
                        if (soldQty == 0) { unitPirce = 0; }
                        else
                        {
                            unitPirce = soldAmount / soldQty;
                        }
                        salesDocVoucherModel.SalesDocVoucherDetailModelList.Add(new SalesDocVoucherDetailModel
                        {
                            Pk_ItemId = pk_ItemId,
                            UnitPrice = unitPirce,
                            Quantity = soldQty,
                            NetAmount = soldAmount,
                            AdjustQty = AdjustQty,
                        });
                        //}
                    }
                    foreach (GridViewRow rw2 in gvUpload.Rows)
                    {
                        HiddenField hfUpload = (HiddenField)rw2.FindControl("hfUpload");
                        sql = "";
                        sql = "UPDATE [tbl_EODlink] SET [SaleDocId]='" + txtDocNo.Text + "',[SaleDocDate]='" + datepicker.Text + "' WHERE [SaleLink]='" + hfUpload.Value + "' AND [SaleType]='Fuel'";
                        cmd = new SqlCommand(sql, contran);
                        cmd.Transaction = tran;
                        cmd.ExecuteNonQuery();
                    }
                    //if (_RoleId == "1")
                    //    salesDocVoucherModel.Status = 1;
                    salesDocVoucherModel.Status = 0;
                    /**************************** Saving To New Sales Doc Table ****************************************/
                    /*****************************************************************************************************/
                    salesDocVoucherModel.StrSaleDocDate = datepicker.Text;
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
                    //if (salesDocVoucherModel.TotalAmount > 0M)
                    //{
                    int screenMsgCode = new SalesDocProvider().SaveDocVoucher(salesDocVoucherModel, ItemCategoryEnum.Fuel);
                    lblMsg.Text = ScreenMessage.GetScreenMessage(screenMsgCode);
                    tran.Commit(); contran.Close();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Record saved successfully');", true);
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Successfully saved !'); window.location='" + Request.ApplicationPath + "/EOD/Fuel.aspx';", true);
                    return;
                    //}
                    //else
                    //{
                    //    lblMsg.Text = "Oops! something went wrong.";
                    //    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Oops! something went wrong.');", true);
                    //    return;
                    //}

                }
                catch (Exception EX)
                {
                    tran.Rollback();
                    lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
                }

            }
            else
            {
                lblMsg.Text = "Please Enter Comment...!";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please Enter Comment...!');", true);
                return;
            }

        }
        #endregion
        public void BindEODfile()
        {
            string saleType = "Fuel";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(datepicker.Text), Session["SId"].ToString());

            string SurveyShift = "End Of Day Report";
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksByDateSurveyShift(SurveyShift, Convert.ToDateTime(datepicker.Text), Session["SId"].ToString());
            List<EODFileModel> combinedResult = result1.Concat(result).ToList();

            dlImg.DataSource = combinedResult;
            dlImg.DataBind();
        }
        public void BindUploadedEODfile()
        {
            string saleType = "Fuel";
            List<EODFileModel> result = new SalesDocProvider().GetEodDEOUploadedFileLinksByDate(saleType, Convert.ToDateTime(datepicker.Text), txtDocNo.Text);
            string saleType1 = "Delivery";
            result = new SalesDocProvider().GetEodDEOUploadedFileLinksByDate(saleType1, Convert.ToDateTime(datepicker.Text), txtDocNo.Text);
            gvUpload.DataSource = result;
            gvUpload.DataBind();
        }
        public void PopulateRecord()
        {
            //SalesDocVoucherModel model = new SalesDocProvider().GetSalesDocVoucherByDate(Convert.ToDateTime(datepicker.Text));
            //dgfgdfg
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
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf" || imgType.Trim() == "image/png" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || imgType.Trim() == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                            {
                                fileName = flUploadImage.PostedFile.FileName.ToString().Substring(flUploadImage.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);

                                file = (txtDocNo.Text).Replace("/", " ") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                flUploadImage.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODlink]([SaleDocId],[SaleDocDate],[SaleType],[SaleLink],[LinkName]) VALUES('" + txtDocNo.Text + "','" + datepicker.Text + "','Fuel','" + file + "','" + imgName + "')");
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
                //int screenMsgCode = new SalesDocProvider().PostSaleDocVoucher(Pk_SalesDocId, ItemCategoryEnum.Fuel);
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
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODFuel] SET [Status]='12',App2Comment='" + txtApp2.Text.Trim().Replace("'", "''") + "',App2Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
            }
            else if (ViewState["_Status"].ToString() == "3")
            {
                Query.ShowResult.DMLanguage("UPDATE [tbl_EODFuel] SET [Status]='13',App3Comment='" + txtApp3.Text.Trim().Replace("'", "''") + "',App3Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
            }
            else if (ViewState["_Status"].ToString() == "4")
            {
                // Query.ShowResult.DMLanguage("UPDATE [tbl_EOD] SET [Status]='5',App4Comment='" + txtApp4.Text.Trim().Replace("'", "''") + "',App4Date='" + DateTime.Now + "' WHERE [SaleDocId]='" + Request.QueryString["VId"].ToString() + "'");
            }
        }

        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            sql = "";
            //sql = "SELECT [SaleDocId],[SaleDocDate],[SaleType],[SaleItem] [Item],[AvgPrice],[PackSize] [ServiceMehod],[SoldQty],[SoldAmt],[ItemRedn],[Refund],[NetSale] FROM [tbl_EODFuelDetail] WHERE [SaleType]='Fuel' AND [SaleDocDate]='" + datepicker.Text + "'";
            sql = "SELECT a.[SaleDocId],a.[SaleDocDate],a.[SaleType],b.[SaleItem] [Item],CAST(b.[AvgPrice] AS numeric(12,3)) AS [AvgPrice],b.[PackSize] [ServiceMehod],b.[SoldQty],b.[SoldAmt],b.[ItemRedn],b.[Refund],b.[NetSale] FROM [tbl_EODFuel] a INNER JOIN [tbl_EODFuelDetail] b ON a.[SaleDocId]=b.[SaleDocId] WHERE a.[SaleDocDate]='" + datepicker.Text + "' AND a.[InitiateBy]='" + Session["EId"].ToString() + "' AND a.Status IS NULL";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt != null)
            {
                gvFuel.DataSource = dt;
                gvFuel.DataBind();
                if (dt.Rows.Count > 0)
                {
                    TextBox txtFVolume = (TextBox)gvFuel.FooterRow.FindControl("lblFVolume");
                    TextBox txtFValueSold = (TextBox)gvFuel.FooterRow.FindControl("lblFValueSold");
                    foreach (GridViewRow rw in gvFuel.Rows)
                    {
                        TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                        TextBox txtValueSold = (TextBox)rw.FindControl("txtValueSold");
                        txtFVolume.Text = (Convert.ToDouble(txtFVolume.Text) + Convert.ToDouble(txtVolume.Text.Trim() != "" ? txtVolume.Text : "0.00")).ToString("0.000");
                        txtFValueSold.Text = (Convert.ToDouble(txtFValueSold.Text) + Convert.ToDouble(txtValueSold.Text.Trim() != "" ? txtValueSold.Text : "0.00")).ToString("0.000");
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
                BindEODfile();
                BindUploadedEODfile();
            }
        }

        protected void gvFuel_DataBound(object sender, EventArgs e)
        {
            SetTabIndexes();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtDocNo.Text.Trim() != "" && datepicker.Text.Trim() != "")
            {
                contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                try
                {
                    foreach (GridViewRow rw in gvFuel.Rows)
                    {
                        Label lblFuelGrade = (Label)rw.FindControl("lblFuelGrade");//item
                        Label lblSellPrice = (Label)rw.FindControl("lblSellPrice");
                        TextBox lblValueSold = (TextBox)rw.FindControl("txtValueSold");//totamt
                        //Label lblSoldAmt = (Label)rw.FindControl("lblSoldAmt");
                        //Label lblNetSale = (Label)rw.FindControl("lblNetSale");
                        TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");//qty
                        //TextBox txtRedn = (TextBox)rw.FindControl("txtRedn");
                        //TextBox txtRefunds = (TextBox)rw.FindControl("txtRefunds");
                        if (lblSellPrice.Text.Trim() == "") lblSellPrice.Text = "0";
                        if (lblValueSold.Text.Trim() == "") lblValueSold.Text = "0";
                        if (txtVolume.Text.Trim() == "") txtVolume.Text = "0";

                        if (txtVolume.Text.Trim() == "") txtVolume.Text = "0";

                        sql = "";
                        sql = "UPDATE tbl_EODFuelDetail SET [SoldQty]='" + txtVolume.Text + "',[SoldAmt]='" + lblValueSold.Text + "' WHERE [SaleDocId]='" + txtDocNo.Text + "' AND [SaleItem]='" + lblFuelGrade.Text + "' AND [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' ";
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
        private void SetTabIndexes()
        {
            short currentTabIndex = 0;
            //inputFieldBeforeGridView.TabIndex = ++currentTabIndex;

            foreach (GridViewRow gvr in gvFuel.Rows)
            {
                //DropDownList dropDown1 = (DropDownList)gvr.FindControl("dropDown1");
                //dropDown1.TabIndex = ++currentTabIndex;

                TextBox inputField1 = (TextBox)gvr.FindControl("txtVolume");
                inputField1.TabIndex = ++currentTabIndex;

                TextBox inputField2 = (TextBox)gvr.FindControl("txtValueSold");
                inputField2.TabIndex = ++currentTabIndex;

                //TextBox inputField3 = (TextBox)gvr.FindControl("inputField3");
                //inputField3.TabIndex = ++currentTabIndex;
            }

            //someLinkAfterGridView.TabIndex = ++currentTabIndex;
        }
    }
}