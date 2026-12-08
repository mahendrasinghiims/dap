using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Data_Access;

namespace IMS.PhysInventory
{
    public partial class LottoFront_OffPhysicalInventory : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;//IDataReader
        bool _flag = false;
        private int _CategoryId = 0;
        private string companyId, siteId, _EmployeeId = string.Empty;
        #region [Physical Inventory Voucher Primary Key]
        /// <summary>
        /// Physical Inventory Voucher Primary Key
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

                    if (Session["EId"].ToString() != string.Empty)
                        _EmployeeId = Session["EId"].ToString();
                    _CategoryId = (int)ItemCategoryEnum.Lotto;
                    gvbind();
                    BindLottoGrid(Convert.ToDateTime(txtDate.Text), _CategoryId, 0, 0);
                    BindTransferredItemsGrid();
                    btnSubmit.Visible = true;
                    BindEODfile();
                }
                else { Response.Redirect("../default.aspx"); }

            }
        }
        public void BindEODfile()
        {
            string loadSiteId = Session["SId"].ToString();
            if (!string.IsNullOrEmpty(Request.QueryString["SiteId"]))
                loadSiteId = Request.QueryString["SiteId"];
            string saleType = "Lotto";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), loadSiteId);
            dlImg.DataSource = result;
            dlImg.DataBind();
        }
        private void gvbind()
        {
            txtDocNo.Text = new PhysicalInventoryProvider().GenerateVoucherNoByItemCategory
                        (Session["VId"].ToString(), Session["SId"].ToString(), ItemCategoryEnum.Lotto, StockPointEnum.FrontOffice);
        }

        private void BindLottoGrid(DateTime dt, int _CategoryId, int subCategoryId = 0, int subSubCategoryId = 0)
        {
            try
            {
                dt = dt.Date;
                string loadSiteId = Session["SId"].ToString();
                if (!string.IsNullOrEmpty(Request.QueryString["SiteId"]))
                    loadSiteId = Request.QueryString["SiteId"];
                var voucherRecord = new LottoryProvider().GetLottoPhysicalInventoryVoucher(Convert.ToDateTime(txtDate.Text), _CategoryId, loadSiteId);
                // var voucherRecord1 = new FrontOfficePhysicalInventoryProvider().GetPhysicalInventoryForFrontEndVoucher(Convert.ToDateTime(txtDate.Text), _CategoryId);
                Pk_SalesDocId = voucherRecord.PhysicalInventoryId;
                gvFuel.DataSource = voucherRecord.PhysicalInventoryVoucherItemList.Where(cc => LottoPhysicalInventoryMerge.ShouldDisplayItem(cc.Pk_ItemId)
                                                      && (cc.SubCategoryId == subCategoryId || subCategoryId == 0)
                                                      && (cc.SubSubCategoryId == subSubCategoryId || subSubCategoryId == 0)).ToList(); ;
                gvFuel.DataBind();
                DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetConsolidateStatus '" + txtDate.Text + "','" + loadSiteId + "'");
                if (voucherRecord.PhysicalInventoryVoucherItemList.Count > 0)
                {
                    TextBox txtFVolume = (TextBox)gvFuel.FooterRow.FindControl("lblFVolume");
                    TextBox txtFValueSold = (TextBox)gvFuel.FooterRow.FindControl("lblFValueSold");
                    TextBox txtSoldQuantity = (TextBox)gvFuel.FooterRow.FindControl("lblTSoldQuantity");
                    TextBox lblTLastDayInventory = (TextBox)gvFuel.FooterRow.FindControl("lblTLastDayInventory");
                    TextBox lblTReceivedStock = (TextBox)gvFuel.FooterRow.FindControl("lblTReceivedStock");
                    TextBox lblTTransferredQuantity= (TextBox)gvFuel.FooterRow.FindControl("lblTTransferredQuantity");
                    if (dtCon.Rows[0][0].ToString() != "0")
                    {
                        if (Session["mRoleID"].ToString() != "8")
                        {
                            foreach (GridViewRow rw in gvFuel.Rows)
                            {
                                ((TextBox)rw.FindControl("txtVolume")).Enabled = false;
                                ((TextBox)rw.FindControl("txtReturnQuantity")).Enabled = false;
                                Label lblIdSoldQuantity = ((Label)rw.FindControl("lblIdSoldQuantity"));
                            }
                        }
                    }
                    txtFVolume.Text = voucherRecord.PhysicalInventoryVoucherItemList.Sum(cc => cc.ItemQuantity).ToString();
                    txtSoldQuantity.Text = voucherRecord.PhysicalInventoryVoucherItemList.Sum(cc => cc.SoldQuantity).ToString();
                    lblTLastDayInventory.Text= voucherRecord.PhysicalInventoryVoucherItemList.Sum(cc => cc.ItemPhysicalQuantityForDayBefore).ToString();
                    lblTTransferredQuantity.Text = voucherRecord.PhysicalInventoryVoucherItemList.Sum(cc => cc.TransferredQuantity).ToString();
                    lblTReceivedStock.Text = voucherRecord.PhysicalInventoryVoucherItemList.Sum(cc => cc.ReceivedStock).ToString();
                }
                if (voucherRecord.PhysicalInventoryVoucherDetailModelList.Count > 0)
                {
                    _flag = true;
                    txtDocNo.Text = voucherRecord.PhysicalInventoryDocNo;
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
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            btnSubmit.Enabled = false;
            PhysicalInventoryModel physicalInventoryModel = new PhysicalInventoryModel();
            physicalInventoryModel.PhysicalInventoryId = Pk_SalesDocId;

            physicalInventoryModel.InitiateBy = _EmployeeId;
            physicalInventoryModel.InitiateComment = txtInit.Text.Trim();

            string NetSale = "", Redn = "", Refunds = "", PackSize = "";
            contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());

                sql = "";
                sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='LottoFront_OffPhysicalInventory' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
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

                //string txtFValueSold = ((TextBox)gvFuel.FooterRow.FindControl("lblFValueSold")).Text;
                decimal totalValue = 0;
                //decimal.TryParse(txtFValueSold, out totalValue);
                DateTime physicalInventoryDocDate = new DateTime();
                DateTime.TryParse(txtDate.Text, out physicalInventoryDocDate);
                physicalInventoryModel.PhysicalInventoryDocNo = txtDocNo.Text.Trim();
                physicalInventoryModel.PhysicalInventoryDocDate = physicalInventoryDocDate;
                physicalInventoryModel.CompId = Session["VId"] != null ? Session["VId"].ToString() : string.Empty;
                physicalInventoryModel.SiteId = Session["SId"].ToString();

                foreach (GridViewRow rw in gvFuel.Rows)
                {
                    decimal pk_ItemId = 0;
                    HiddenField hdfPk_ItemId = (HiddenField)rw.FindControl("hdfItemId");//itemId
                    decimal.TryParse(hdfPk_ItemId.Value, out pk_ItemId);
                    Label lblFuelGrade = (Label)rw.FindControl("lblFuelGrade");//item
                    Label lblBalanceQuantity = (Label)rw.FindControl("lblBalanceQuantity");//balance quantity
                    Label lblDifferenceQuantity = (Label)rw.FindControl("lblDifferenceQuantity");//difference quantity
                    TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");//qty
                    TextBox txtReturnQuantity = (TextBox)rw.FindControl("txtReturnQuantity");//txtReturnQuantity
                    if (txtVolume.Text.Trim() == "") txtVolume.Text = "0";
                    NetSale = "0";
                    decimal soldAmount = 0, soldQty = 0, diffenceQty = 0M, balanceQty = 0M, ReturnQuantity = 0;
                    decimal.TryParse(txtVolume.Text, out soldQty);
                    //decimal.TryParse(lblDifferenceQuantity.Text, out diffenceQty);
                    decimal.TryParse(lblBalanceQuantity.Text, out balanceQty);
                    decimal.TryParse(txtReturnQuantity.Text, out ReturnQuantity);
                    diffenceQty = soldQty - balanceQty;
                    //if (soldQty > 0)
                    //{
                    physicalInventoryModel.PhysicalInventoryVoucherDetailModelList.Add(new PhysicalInventoryDetailModel
                    {
                        Pk_ItemId = pk_ItemId,
                        Quantity = soldQty,
                        DifferenceQuantity = diffenceQty,
                        ReturnQuantity = ReturnQuantity,
                    });
                    //}
                }

                /**************************** Saving To New Physical Inventory Table ****************************************/
                /*****************************************************************************************************/
                physicalInventoryModel.StockPointId = (int)StockPointEnum.FrontOffice;

                physicalInventoryModel.InitiateBy = Session["EId"].ToString();
                if (!string.IsNullOrEmpty(txtInit.Text))
                    physicalInventoryModel.InitiateComment = txtInit.Text.Trim();
                physicalInventoryModel.App1 = arr[0].ToString();
                if (!string.IsNullOrEmpty(txtApp1.Text))
                    physicalInventoryModel.App1Comment = txtApp1.Text.Trim();
                physicalInventoryModel.App2 = arr[1].ToString();
                if (!string.IsNullOrEmpty(txtApp2.Text))
                    physicalInventoryModel.App2Comment = txtApp2.Text.Trim();
                physicalInventoryModel.App3 = arr[2].ToString();
                if (!string.IsNullOrEmpty(txtApp3.Text))
                    physicalInventoryModel.App3Comment = txtApp3.Text.Trim();
                physicalInventoryModel.Status = 0;

                physicalInventoryModel.TotalQuantity = physicalInventoryModel.PhysicalInventoryVoucherDetailModelList.Sum(cc => cc.Quantity);
                int screenMsgCode = new PhysicalInventoryProvider().SavePhysicalInventoryVoucher(physicalInventoryModel, (int)ItemCategoryEnum.Lotto);
                BindLottoGrid(physicalInventoryDocDate, (int)ItemCategoryEnum.Lotto);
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

        private void BindTransferredItemsGrid()
        {
            var result = new LottoryProvider().GetLottoTransferredItemsDetail(txtDate.Text, Session["SId"].ToString());
            gvStockTransferredItemDetails.DataSource = result;
            gvStockTransferredItemDetails.DataBind();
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
    }
}