using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Data_Access;
namespace IMS.PhysInventory
{
    public partial class LottoBack_OffPhysicalInventory : System.Web.UI.Page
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
                    string siteId = "0";
                    if (Session["EODDt"]!=null)
                    {
                        txtDate.Text = Session["EODDt"].ToString();
                    }                    
                    else
                    {
                        txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                    }
                    if (Request.QueryString["EODDt"] != null)
                    {
                        txtDate.Text = Request.QueryString["EODDt"].ToString();
                    }

                    if (Session["SId"].ToString() != string.Empty)
                        siteId = Session["SId"].ToString();

                    if (Session["EId"].ToString() != string.Empty)
                        _EmployeeId = Session["EId"].ToString();
                    if(Session["SId"]!=null)
                    {
                        siteId = Session["SId"].ToString();
                    }
                    if (Request.QueryString["SiteId"] != null)
                    {
                        siteId = Request.QueryString["SiteId"].ToString();
                    }
                    gvbind(siteId);
                    BindMilkGrid(Convert.ToDateTime(txtDate.Text), (int)ItemCategoryEnum.Lotto, 0, 0);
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
            List<EODFileModel> result = new SalesDocProvider().GetEodPurchaseFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), "Lotto", loadSiteId);
            dlImg.DataSource = result;
            dlImg.DataBind();
        }
        private void gvbind(string siteId)
        {

            txtDocNo.Text = new PhysicalInventoryProvider().GenerateVoucherNoByItemCategory
                        (Session["VId"].ToString(), siteId, ItemCategoryEnum.Lotto, StockPointEnum.Store);
        }
        private void BindMilkGrid(DateTime dt, int _CategoryId, int subCategoryId = 0, int subSubCategoryId = 0)
        {
            try
            {
                dt = dt.Date;
                string siteId = "0";
                _CategoryId = (int)ItemCategoryEnum.Lotto;
                string loadSiteId = Session["SId"].ToString();
                if (!string.IsNullOrEmpty(Request.QueryString["SiteId"]))
                    loadSiteId = Request.QueryString["SiteId"];
                var voucherRecord = new LottoryProvider().GetLottoBackOffPhysicalInventoryVoucher(Convert.ToDateTime(txtDate.Text), (int)ItemCategoryEnum.Lotto, loadSiteId);

                Pk_SalesDocId = voucherRecord.PhysicalInventoryId;
                gvFuel.DataSource = voucherRecord.PhysicalInventoryVoucherItemList.Where(cc => (cc.SubCategoryId != 20)
                                                      && LottoPhysicalInventoryMerge.ShouldDisplayItem(cc.Pk_ItemId)
                                                      && (cc.SubSubCategoryId == subSubCategoryId || subSubCategoryId == 0)).ToList(); ;
                gvFuel.DataBind();
                DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetConsolidateStatus '" + txtDate.Text + "','" + loadSiteId + "'");
                if (voucherRecord.PhysicalInventoryVoucherItemList.Count > 0)
                {
                    TextBox txtFVolume = (TextBox)gvFuel.FooterRow.FindControl("lblFVolume");
                    TextBox txtFValueSold = (TextBox)gvFuel.FooterRow.FindControl("lblFValueSold");
                    TextBox txtTReturnQty = (TextBox)gvFuel.FooterRow.FindControl("lblTReturnQty");
                    if (dtCon.Rows[0][0].ToString() != "0")
                    {
                        if (Session["mRoleID"].ToString() != "8")
                        {
                            foreach (GridViewRow rw in gvFuel.Rows)
                            {
                                ((TextBox)rw.FindControl("txtVolume")).Enabled = false;
                                ((TextBox)rw.FindControl("txtReturnQuantity")).Enabled = false;
                            }
                        }
                    }
                    txtFVolume.Text = voucherRecord.PhysicalInventoryVoucherItemList.Sum(cc => cc.ItemQuantity).ToString();
                    txtTReturnQty.Text = voucherRecord.PhysicalInventoryVoucherItemList.Sum(cc => cc.ReturnQuantity).ToString();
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
                if (Session["SId"] != null)
                {
                    siteId = Session["SId"].ToString();
                }
                if (Request.QueryString["SiteId"] != null)
                {
                    siteId = Request.QueryString["SiteId"].ToString();
                }
                gvbind(siteId);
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
            contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());

                sql = "";
                sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='LottoBack_OffPhysicalInventory' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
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
                    Label lblTransferredQuantity = (Label)rw.FindControl("lblTransferredQuantity");//balance quantity
                    Label lblDifferenceQuantity = (Label)rw.FindControl("lblDifferenceQuantity");//difference quantity
                    TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");//qty
                    TextBox txtReturnQuantity = (TextBox)rw.FindControl("txtReturnQuantity");//txtReturnQuantity
                    if (txtVolume.Text.Trim() == "") txtVolume.Text = "0";
                    decimal soldAmount = 0, soldQty = 0, diffenceQty = 0M, balanceQty = 0M, ReturnQuantity = 0;
                    decimal.TryParse(txtVolume.Text, out soldQty);
                    //decimal.TryParse(lblDifferenceQuantity.Text, out diffenceQty);
                    decimal.TryParse(lblBalanceQuantity.Text, out balanceQty);
                    decimal.TryParse(txtReturnQuantity.Text, out ReturnQuantity);
                    string uomId = (rw.FindControl("lblUOMId") as Label).Text; ;
                    string itemCompoundQty = (rw.FindControl("lblCompoundValue") as Label).Text;
                    diffenceQty = soldQty - balanceQty;
                    decimal.TryParse(itemCompoundQty, out decimal itemCompoundQuantity);
                    //if (soldQty > 0 && txtVolume.Enabled)
                    //{
                    if (itemCompoundQuantity > 0M)
                    {
                        physicalInventoryModel.PhysicalInventoryVoucherDetailModelList.Add(new PhysicalInventoryDetailModel
                        {
                            Pk_ItemId = pk_ItemId,
                            Quantity = soldQty,
                            DifferenceQuantity = diffenceQty,
                            ReturnQuantity = ReturnQuantity,
                            //Quantity = soldQty * itemCompoundQuantity,
                            //DifferenceQuantity = diffenceQty * itemCompoundQuantity,
                            //ReturnQuantity = ReturnQuantity * itemCompoundQuantity,
                        });
                    }
                    else
                    {
                        physicalInventoryModel.PhysicalInventoryVoucherDetailModelList.Add(new PhysicalInventoryDetailModel
                        {
                            Pk_ItemId = pk_ItemId,
                            Quantity = soldQty,
                            DifferenceQuantity = diffenceQty,
                            ReturnQuantity = ReturnQuantity,
                        });
                    }
                    //}
                }

                /**************************** Saving To New Physical Inventory Table ****************************************/
                /*****************************************************************************************************/
                physicalInventoryModel.StockPointId = (int)StockPointEnum.Store;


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
                BindMilkGrid(physicalInventoryDocDate, Convert.ToInt32((int)ItemCategoryEnum.Lotto));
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
        protected void gvFuel_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Invoice")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvFuel.Rows[index];
                Label lblPurchasedQuantity = (Label)row.Cells[2].FindControl("lblPurchasedQuantity");
                string date = txtDate.Text;
                //Response.Redirect("../EOD/Invoice.aspx?date="+ date+"targe=_blank");
                if (Convert.ToDecimal(lblPurchasedQuantity.Text) > 0)
                {
                    Session["EODDt"] = date;
                    string url = $"../EOD/Invoice.aspx?d={Server.UrlEncode(date)}";
                    string script = $"window.open('{url}', '_blank');";
                    ClientScript.RegisterStartupScript(this.GetType(), "OpenNewTab", script, true);
                }
            }
        }
    }
}