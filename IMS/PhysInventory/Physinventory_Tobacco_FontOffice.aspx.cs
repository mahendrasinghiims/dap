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
using System.Web.UI;
using System.Web.UI.WebControls;
using Data_Access;
using System.Collections.Generic;


namespace IMS.PhysInventory
{
    public partial class Physinventory_Tobacco_FontOffice : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;//IDataReader
        bool _flag = false;
        static private int _CategoryId = 0;
        private string companyId, siteId, _EmployeeId = string.Empty;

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
                    if (Session["mRoleID"].ToString().Trim() == "2")
                        btnApproved.Style["display"] = "none";
                    btnReturn.Style["display"] = "none";
                    lblMsg.Text = "";
                    if (Session["EODDt"] != null && Session["EODDt"].ToString() != "")
                    {
                        txtDate.Text = Session["EODDt"].ToString();
                    }
                    else
                    {
                        txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                    }
                    if (!string.IsNullOrEmpty(Request.QueryString["EODDt"]))
                    {
                        txtDate.Text = Request.QueryString["EODDt"].ToString();
                    }

                    if (Session["SId"].ToString() != string.Empty)
                        siteId = Session["SId"].ToString();
                    BindTransferredItemsGrid();
                    if (Session["EId"].ToString() != string.Empty)
                        _EmployeeId = Session["EId"].ToString();
                    gvbind();
                    BindMilkGrid(Convert.ToDateTime(txtDate.Text), (int)ItemCategoryEnum.Tobacco, 0, 0);
                    btnSubmit.Visible = true;
                    BindEODfile();
                }
                else { Response.Redirect("../default.aspx"); }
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
            string loadSiteId = Session["SId"].ToString();
            if (!string.IsNullOrEmpty(Request.QueryString["SiteId"]))
                loadSiteId = Request.QueryString["SiteId"];
            string SurveyShift = "EOD Reconciliation";
            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksByDateSurveyShift(SurveyShift, Convert.ToDateTime(txtDate.Text), loadSiteId);

            string saleType = "Merchandise Sales";
            List<EODFileModel> result2 = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), loadSiteId);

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
                string loadSiteId = Session["SId"].ToString();
                if (!string.IsNullOrEmpty(Request.QueryString["SiteId"]))
                    loadSiteId = Request.QueryString["SiteId"];
                var voucherRecord = new FrontOfficePhysicalInventoryProvider().GetPhysicalInventoryForFrontEndVoucher(Convert.ToDateTime(txtDate.Text), (int)ItemCategoryEnum.Tobacco, loadSiteId);
                Pk_PhysicalInventoryDocId = voucherRecord.FrontOfficePhysicalInventoryId;

                gvFrontendTobaccoInventory.DataSource = voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Where(cc => (cc.SubCategoryId == subCategoryId || subCategoryId == 0)
                                                        && (cc.SubSubCategoryId == subSubCategoryId || subSubCategoryId == 0)).ToList();
                gvFrontendTobaccoInventory.DataBind();
                DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetConsolidateStatus '" + txtDate.Text + "','" + loadSiteId + "'");
                if (voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Count > 0)
                {
                    TextBox txtFVolume = (TextBox)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFVolume");
                    TextBox txtTReturnQty = (TextBox)gvFrontendTobaccoInventory.FooterRow.FindControl("lblTReturnQty");
                    TextBox lblFTobaccoDifferenceQuantity = (TextBox)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFTobaccoDifferenceQuantity");
                    TextBox lblFSoldQuantity = (TextBox)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFSoldQuantity");
                    TextBox lblFTobaccoLastDayInventory = (TextBox)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFTobaccoLastDayInventory");
                    TextBox lblFTransferredQuantity = (TextBox)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFTransferredQuantity");
                    

                    if (dtCon.Rows[0][0].ToString() != "0")
                    {
                        if (Session["mRoleID"].ToString() != "8")
                        {
                            foreach (GridViewRow rw in gvFrontendTobaccoInventory.Rows)
                            {
                                ((TextBox)rw.FindControl("txtVolume")).Enabled = false;
                                ((TextBox)rw.FindControl("txtReturnQuantity")).Enabled = false;
                            }
                        }
                    }
                    lblFTobaccoDifferenceQuantity.Text = voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Sum(cc => cc.ItemDifferenceQuantityForDayBefore).ToString();
                    txtFVolume.Text = voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Sum(cc => cc.ItemQuantity).ToString();
                    txtTReturnQty.Text = voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Sum(cc => cc.ReturnQuantity).ToString();
                    lblFSoldQuantity.Text = voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Sum(cc => cc.SoldQuantity).ToString();
                    lblFTobaccoLastDayInventory.Text = voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Sum(cc => cc.ItemQuantityForDayBefore).ToString();
                    lblFTransferredQuantity.Text = voucherRecord.FrontOfficePhysicalInventoryVoucherItemList.Sum(cc => cc.TransferredQuantity).ToString();
                }
                if (voucherRecord.FrontOfficePhysicalInventoryVoucherDetailModelList.Count > 0)
                {
                    _flag = true;
                    txtDocNo.Text = voucherRecord.FrontOfficePhysicalInventoryDocNo;
                    btnSubmit.Style["display"] = "none";
                    btnUpdate.Style["display"] = "inline-block";
                }
                else
                {
                    _flag = false;
                    btnSubmit.Style["display"] = "inline-block";
                    btnUpdate.Style["display"] = "none";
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
        private void BindTransferredItemsGrid()
        {
            //var result = new FrontOfficePhysicalInventoryProvider().GetTransferredItemsDetail(Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            //gvStockTransferredItemDetails.DataSource = result;
            //gvStockTransferredItemDetails.DataBind();
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            sql = "";
            sql = "EXEC usp_GetitemTransferDetails '"+ Convert.ToDateTime(txtDate.Text).ToString("yyyy-MM-dd") + "','"+ Session["SId"].ToString() + "','4'";
            DataSet ds=db.ExecuteDataSet(CommandType.Text, sql);
            if(ds.Tables[0].Rows.Count>0)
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
            btnSubmit.Enabled = false;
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
                physicalInventoryModel.Status = 0;
                physicalInventoryModel.App1 = arr[0].ToString();
                physicalInventoryModel.App1Comment = txtApp1.Text;
                physicalInventoryModel.App2 = arr[1].ToString();
                physicalInventoryModel.App2Comment = txtApp2.Text;
                physicalInventoryModel.App3 = arr[2].ToString();
                physicalInventoryModel.App3 = txtApp3.Text;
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

        protected void gvStockTransferredItemDetails_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Select")
            {

                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvFrontendTobaccoInventory.Rows[index];
                HiddenField hdn = (HiddenField)row.Cells[2].FindControl("hdfItemSubCategoryId");
                if (hdn.Value == "23")
                {
                    Response.Redirect("../PhysInventory/PhyInventoryTobaccoFrontOfficeReport.aspx?CategoryId=4&SubCategortId=23");
                }
                else if (hdn.Value == "26")
                {
                    Response.Redirect("../PhysInventory/PhyInventoryTobaccoFrontOfficeReport.aspx?CategoryId=4&SubCategortId=26");
                }
                else if (hdn.Value == "27")
                {
                    Response.Redirect("../PhysInventory/PhyInventoryTobaccoFrontOfficeReport.aspx?CategoryId=4&SubCategortId=27");
                }
                else if (hdn.Value == "28")
                {
                    Response.Redirect("../PhysInventory/PhyInventoryTobaccoFrontOfficeReport.aspx?CategoryId=4&SubCategortId=28");
                }


            }
        }
    }
}