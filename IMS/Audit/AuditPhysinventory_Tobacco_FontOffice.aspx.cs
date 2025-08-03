using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web.UI.WebControls;
using Data_Access;
using System.Web.UI;
using System.Collections.Generic;

namespace IMS.Audit
{
    public partial class AuditPhysinventory_Tobacco_FontOffice : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;//IDataReader
        bool _flag = false;
        static private int _CategoryId = 0;
        static decimal PhysicalInventoryID = 0M;
        private static string companyId, siteId, _EmployeeId = string.Empty;

        #region [Physical Inventory Voucher Primary Key]
        /// <summary>
        /// Physical Inventory Voucher Primary Key
        /// </summary>
        public decimal Pk_PhysicalInventoryDocId
        {
            get
            {
                decimal id = 0;
                decimal.TryParse(pk_PhysicalInventoryDocId.Value, out id);
                return id;
            }
            set
            {
                pk_PhysicalInventoryDocId.Value = value.ToString();
            }
        }
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    if (Request.QueryString["vid"] != null)
                    {
                        txtDate.Text = Request.QueryString["Date"];
                        PhysicalInventoryID = Convert.ToDecimal(Request.QueryString["vid"]);
                        siteId = Request.QueryString["Siteid"].ToString();
                        BindTransferredItemsGrid();
                        gvbind();
                        BindMilkGrid(Convert.ToDateTime(txtDate.Text), (int)ItemCategoryEnum.Tobacco, 0, 0);
                        //GetCurrentStatusOfTransaction();
                        FillConversation();
                        BindEODfile();
                        fillForwardTo();
                    }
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
        //public void BindEODfile()
        //{
        //    string saleType = "Tobacco";
        //    List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
        //    dlImg.DataSource = result;
        //    dlImg.DataBind();
        //}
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

        private void gvbind()
        {

            txtDocNo.Text = new FrontOfficePhysicalInventoryProvider().GenerateVoucherNoByItemCategory
                        (Session["VId"].ToString(), Session["SId"].ToString(), ItemCategoryEnum.Tobacco, StockPointEnum.FrontOffice);
        }

        private void BindMilkGrid(DateTime dt, int _CategoryId, int subCategoryId = 0, int subSubCategoryId = 0)
        {
            try
            {
                dt = dt.Date;
                _CategoryId = (int)ItemCategoryEnum.Tobacco;
                var voucherRecord = new FrontOfficePhysicalInventoryProvider().GetPhysicalInventoryForFrontEndVoucher(Convert.ToDateTime(txtDate.Text), (int)ItemCategoryEnum.Tobacco, Session["SId"].ToString());
                Pk_PhysicalInventoryDocId = voucherRecord.FrontOfficePhysicalInventoryId;

                gvFrontendTobaccoInventory.DataSource = voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Where(cc => (cc.SubCategoryId == subCategoryId || subCategoryId == 0)
                                                        && (cc.SubSubCategoryId == subSubCategoryId || subSubCategoryId == 0)).ToList(); ;
                gvFrontendTobaccoInventory.DataBind();
                GetCurrentStatusOfTransaction(voucherRecord.IsApproved);
                if (voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Count > 0)
                {
                    TextBox txtFVolume = (TextBox)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFVolume");
                    TextBox lblFTobaccoDifferenceQuantity = (TextBox)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFTobaccoDifferenceQuantity");
                    TextBox lblFTransferredQuantity = (TextBox)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFTransferredQuantity");
                    TextBox lblFTobaccoLastDayInventory = (TextBox)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFTobaccoLastDayInventory");
                    //TextBox lblFTransferredQuantity = (TextBox)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFTransferredQuantity");
                    foreach (GridViewRow rw in gvFrontendTobaccoInventory.Rows)
                    {
                        TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                        txtFVolume.Text = voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Sum(cc => cc.ItemQuantity).ToString();
                        Label lblTobaccoDifferenceQuantity = (Label)rw.FindControl("lblTobaccoDifferenceQuantity");
                        lblFTobaccoDifferenceQuantity.Text = voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Sum(cc => cc.ItemDifferenceQuantityForDayBefore).ToString();
                    }
                    TextBox lblFSoldQuantity = (TextBox)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFSoldQuantity");
                    lblFSoldQuantity.Text = voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Sum(cc => cc.SoldQuantity).ToString();
                    lblFTransferredQuantity.Text = voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Sum(cc => cc.TransferredQuantity).ToString();
                    lblFTobaccoLastDayInventory.Text = voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Sum(cc => cc.ItemQuantityForDayBefore).ToString();


                }
                if (voucherRecord.FrontOfficePhysicalInventoryVoucherDetailModelList.Count > 0)
                {
                    _flag = true;
                    txtDocNo.Text = voucherRecord.FrontOfficePhysicalInventoryDocNo;

                }
                else
                {
                    _flag = false;

                }
                gvbind();
                txtInit.Text = voucherRecord.InitiateComment;
            }
            catch (Exception ex)
            {
                throw ex;
                //string errorMsg = ex.Message;
                //lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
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
                    sql = "update Tbl_FrontOfficePhysicalInventory set IsReturn=0,App1Comment='" + txtInit.Text + "', Status=3,IsApproved=1,App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  FrontOfficePhysicalInventoryID=" + PhysicalInventoryID;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update Tbl_FrontOfficePhysicalInventory set IsReturn=0,App2Comment='" + txtInit.Text + "', Status=3,IsApproved=1,App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "', ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  FrontOfficePhysicalInventoryID=" + PhysicalInventoryID;
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "ATF", Session["EID"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Physical inventory is approved.');", true);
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
                    sql = "update Tbl_FrontOfficePhysicalInventory set IsReturn=1,App1Comment='" + txtInit.Text.Trim() + "',App1Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  FrontOfficePhysicalInventoryID='" + PhysicalInventoryID + "'";
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update Tbl_FrontOfficePhysicalInventory set IsReturn=1,App2Comment='" + txtInit.Text.Trim() + "',App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=1 where  FrontOfficePhysicalInventoryID='" + PhysicalInventoryID + "'";
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "ATF", Session["EID"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Physical inventory is returned back to initiator.');", true);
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

                    sql = "update Tbl_FrontOfficePhysicalInventory set IsReturn=0,App1Comment='" + txtInit.Text + "', Status=2 where  FrontOfficePhysicalInventoryID=" + PhysicalInventoryID;
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                    InsertConversation(2, "ATF", Session["EID"].ToString()); //Forward to management
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Physical inventory is forward to next level.');", true);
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
        private void BindTransferredItemsGrid()
        {            
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            sql = "";
            sql = "EXEC usp_GetitemTransferDetails '" + Convert.ToDateTime(txtDate.Text).ToString("yyyy-MM-dd") + "','" + Session["SId"].ToString() + "','4'";
            DataSet ds = db.ExecuteDataSet(CommandType.Text, sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                gvStockTransferredItemDetails.DataSource = ds.Tables[0];
                gvStockTransferredItemDetails.DataBind();
            }
        }
        protected void OnRowDataBound(object sender, GridViewRowEventArgs e)
        {
            for (int i = 0; i <= gvStockTransferredItemDetails.Rows.Count - 1; i++)
            {
                Label lblTransferredQty = (Label)gvStockTransferredItemDetails.Rows[i].FindControl("lblTransferredQty");
                Label lblPackSize = (Label)gvStockTransferredItemDetails.Rows[i].FindControl("lblPackSize");
                Label lblTotal = (Label)gvStockTransferredItemDetails.Rows[i].FindControl("lblTotal");
                decimal itemQty = 0M, total = 0M;
                decimal.TryParse(lblTransferredQty.Text, out itemQty);
                decimal.TryParse(lblTotal.Text, out total);
                if (itemQty > 0M)
                {
                    gvStockTransferredItemDetails.Rows[i].Cells[2].BackColor = Color.LawnGreen;
                    lblTransferredQty.ForeColor = Color.Black;
                }
                if (!string.IsNullOrWhiteSpace(lblPackSize.Text))
                {
                    gvStockTransferredItemDetails.Rows[i].Cells[3].BackColor = Color.LawnGreen;
                    lblTransferredQty.ForeColor = Color.Black;
                }
                if (total > 0M)
                {
                    gvStockTransferredItemDetails.Rows[i].Cells[4].BackColor = Color.LawnGreen;
                    lblTransferredQty.ForeColor = Color.Black;
                }
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //btnSubmit.Enabled = false;
            FrontOfficePhysicalInventoryModel physicalInventoryModel = new FrontOfficePhysicalInventoryModel();
            physicalInventoryModel.FrontOfficePhysicalInventoryId = Pk_PhysicalInventoryDocId;
            physicalInventoryModel.InitiateBy = _EmployeeId;
            physicalInventoryModel.InitiateComment = txtInit.Text.Trim();
            contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {
                DateTime physicalInventoryDocDate = new DateTime();
                DateTime.TryParse(txtDate.Text, out physicalInventoryDocDate);
                physicalInventoryModel.FrontOfficePhysicalInventoryDocNo = txtDocNo.Text.Trim();
                physicalInventoryModel.PhysicalInventoryDocDate = physicalInventoryDocDate;
                physicalInventoryModel.CompId = Session["VId"] != null ? Session["VId"].ToString() : string.Empty;
                physicalInventoryModel.SiteId = Session["SId"].ToString();
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                sql = "";
                sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='TobaccoFrontOffice' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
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

                foreach (GridViewRow rw in gvFrontendTobaccoInventory.Rows)
                {
                    int subCategoryId = 0;
                    HiddenField hdfItemSubCategoryId = (HiddenField)rw.FindControl("hdfItemSubCategoryId");//itemId
                    int.TryParse(hdfItemSubCategoryId.Value, out subCategoryId);
                    Label lblBalanceQuantity = (Label)rw.FindControl("lblBalanceQuantity");//balance quantity
                    Label lblTransferredQuantity = (Label)rw.FindControl("lblTransferredQuantity");//balance quantity
                    Label lblTobaccoDifferenceQuantity = (Label)rw.FindControl("lblTobaccoDifferenceQuantity");//difference quantity
                    TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");//qty
                    TextBox txtReturnQuantity = (TextBox)rw.FindControl("txtReturnQuantity");//txtReturnQuantity
                    if (txtVolume.Text.Trim() == "") txtVolume.Text = "0";
                    decimal soldAmount = 0, soldQty = 0, diffenceQty = 0M, balanceQty = 0M, ReturnQuantity = 0;
                    decimal.TryParse(txtVolume.Text, out soldQty);
                    decimal.TryParse(txtReturnQuantity.Text, out ReturnQuantity);
                    //decimal.TryParse(lblDifferenceQuantity.Text, out diffenceQty);
                    decimal.TryParse(lblBalanceQuantity.Text, out balanceQty);
                    diffenceQty = soldQty - balanceQty;
                    //if (soldQty > 0 && txtVolume.Enabled)
                    //{
                    physicalInventoryModel.FrontOfficePhysicalInventoryVoucherDetailModelList.Add(new FrontOfficePhysicalInventoryDetailModel
                    {
                        ItemSubCategoryId = subCategoryId,
                        Quantity = soldQty,
                        DifferenceQuantity = diffenceQty,
                        ReturnQuantity = ReturnQuantity,
                    });
                    //}
                }

                /**************************** Saving To New Physical Inventory Table ****************************************/
                /*****************************************************************************************************/               
                physicalInventoryModel.StockPointId = (int)StockPointEnum.FrontOffice;
                physicalInventoryModel.TotalQuantity = physicalInventoryModel.FrontOfficePhysicalInventoryVoucherDetailModelList.Sum(cc => cc.Quantity);
                int screenMsgCode = new FrontOfficePhysicalInventoryProvider().SaveFrontOfficePhysicalInventoryVoucher(physicalInventoryModel, (int)ItemCategoryEnum.Tobacco);
                BindMilkGrid(physicalInventoryDocDate, Convert.ToInt32((int)ItemCategoryEnum.Tobacco));
                tran.Commit(); contran.Close();
                //lblMsg.Text = ScreenMessage.GetScreenMessage(screenMsgCode);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Record saved successfully');", true);
                return;
            }
            catch (Exception ex)
            {
                throw ex;
                //tran.Rollback();
                //lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }

        }
        private void InsertConversation(int Status, string FlowType, string ForwardedBy)
        {
            try
            {

                sql = "";
                //string str = "EXEC [dbo].[usp_GetCurrentStatusBankDrops]  " + _CashPayoutId + ",'" + dtFlow.Rows[0][0].ToString() + "' " + Convert.ToInt32(Session["EId"]) + "";
                sql = "EXEC [dbo].[usp_InsertConversation] " + PhysicalInventoryID + ",'" + Session["EId"].ToString() + "','" + ddlForwardTo.SelectedValue + "','" + txtInit.Text + "','ATF'";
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
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='ATF' AND TransactionID=" + PhysicalInventoryID;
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
        private void EnableDisable()
        {
            try
            {
                foreach (GridViewRow rw in gvFrontendTobaccoInventory.Rows)
                {
                    ((TextBox)rw.FindControl("txtVolume")).Enabled = false;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void GetCurrentStatusOfTransaction(bool IsApproved)
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetTransactionCurrentStatus " + PhysicalInventoryID + ",'ATF'";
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
                else if (Session["mRoleID"].ToString() == "1")
                {
                    //EnableDisable();
                    btnSubmit.Visible = true;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }
                else
                {
                    btnSubmit.Visible = true;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }
                if (IsApproved)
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
        private void UpdateStatus()
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                sql = "update Tbl_FrontOfficePhysicalInventory set IsReturn=0,InitiateComment='" + txtInit.Text + "', Status=4 where  FrontOfficePhysicalInventoryID=" + PhysicalInventoryID;
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Physical inventory is forward to next level.');", true);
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

        protected void btnReturnAuditor_Click(object sender, EventArgs e)
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            { // management return to auditor

                if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update Tbl_FrontOfficePhysicalInventory set IsReturn=0,App2Comment='" + txtInit.Text.Trim() + "',App2Date='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "',Status=4 where  FrontOfficePhysicalInventoryID='" + PhysicalInventoryID + "'";
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(3, "ATF", Session["EID"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Physical inventory is returned back to initiator.');", true);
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
    }
}