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
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class StockTransfer : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;

        private int itemCategoryId = 0;
        public List<StockTransferDetailModel> ItemList
        {
            get
            {
                if (ViewState["ItemViewState"] == null)
                {
                    return new List<StockTransferDetailModel>();
                }
                return ViewState["ItemViewState"] as List<StockTransferDetailModel>;
            }
            set
            {
                ViewState["ItemViewState"] = value;
            }
        }
        public List<StockTransferModel> ItemStockDetailList
        {
            get
            {
                if (ViewState["StockViewState"] == null)
                {
                    return new List<StockTransferModel>();
                }
                return ViewState["StockViewState"] as List<StockTransferModel>;
            }
            set
            {
                ViewState["StockViewState"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindItemCategory();
                GenerateVoucherNumber();
                BindStockPoint();
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
            }
        }
        void GenerateVoucherNumber()
        {
            string str = "StockVoucher" + DateTime.Now.ToString("yyMMdd") + "/";
            txtStockVoucherNo.Text = new StockTransferProvider().GenerateVoucherNo(str);
            txtStockVoucherNo.Enabled = true;
        }
        void GetStockInHandDefault()
        {
            decimal pkItemId = 0M;
            decimal.TryParse(ddlItem.SelectedValue, out pkItemId);
            string stockInHand = new StockTransferProvider().GetStockInHandForStore(pkItemId, Session["SId"].ToString());
            txtStoreQuantity.Text = stockInHand;
            //uomName.Text = "(in " + ddlUOM.SelectedItem.Text + ")";
        }
        void GetStockInHandByUOMId()
        {
            decimal pkItemId = 0M;
            int uomId = 0;
            decimal.TryParse(ddlItem.SelectedValue, out pkItemId);
            int.TryParse(ViewState["uomId"].ToString(), out uomId);
            decimal uomCompoundValue = 0M;
            uomCompoundValue = new StockTransferProvider().UOMValueById(uomId);
            ViewState["uomCompoundValue"] = uomCompoundValue;
            //uomName.Text ="(in " + ddlUOM.SelectedItem.Text+" )";
            decimal stockInHand = new StockTransferProvider().GetStockInHandForStoreForCompund(pkItemId);
            if ((Convert.ToInt32(ddlCategory.SelectedValue) == (int)ItemCategoryEnum.Tobacco) || (Convert.ToInt32(ddlCategory.SelectedValue) == (int)ItemCategoryEnum.ECigarette))
            {
                if (stockInHand > 0M)
                {
                    decimal calc = 0M;
                    calc = stockInHand / uomCompoundValue;
                    txtStoreQuantity.Text = calc.ToString() + " Carton";
                }
                else
                {
                    txtStoreQuantity.Text = "0 Carton";
                }
            }
        }
        void BindStockGrid()
        {
            List<StockTransferModel> stockTransferList = new StockTransferProvider().GetStockTransferDetailByDate(txtDate.Text, Session["SId"].ToString());

            List<StockTransferModel> lststockTransfer = new List<StockTransferModel>();
            lststockTransfer = ItemStockDetailList;
            foreach (var item in stockTransferList)
            {
                var result = item.StockTransferVoucherDetailModelList;
                foreach (var items in result)
                {
                    StockTransferModel model = new StockTransferModel();
                    model.ItemName = items.ItemName;
                    model.ItemQuantity = items.ItemQuantity;
                    model.StockTransferVoucherNumber = item.StockTransferVoucherNumber;
                    model.StrStockTransferVoucherDate = item.StrStockTransferVoucherDate;
                    lststockTransfer.Add(model);
                }
            }
            ItemStockDetailList = lststockTransfer;
            grdStockTransferDetail.DataSource = ItemStockDetailList;
            grdStockTransferDetail.DataBind();
        }
        public void BindStockPoint()
        {
            List<StockTransferModel> result = new StockTransferProvider().StockPointList();
            ddlFrom.DataSource = result.Where(cc => cc.StockPointId == (int)StockPointEnum.Store);
            ddlFrom.DataTextField = "StockPointName";
            ddlFrom.DataValueField = "StockPointId";
            ddlFrom.DataBind();
            ddlTo.DataSource = result.Where(cc => cc.StockPointId == (int)StockPointEnum.FrontOffice);
            ddlTo.DataTextField = "StockPointName";
            ddlTo.DataValueField = "StockPointId";
            ddlTo.DataBind();
        }
        public void BindItemCategory()
        {
            List<ItemCategoryModel> result = ProductItemProvider.GetItemCategoryForDropdown()
                .Where(cc => cc.ItemCategoryId == (int)ItemCategoryEnum.Tobacco ||
                cc.ItemCategoryId == (int)ItemCategoryEnum.Lotto || cc.ItemCategoryId == (int)ItemCategoryEnum.ECigarette).ToList();
            result.Insert(0, new ItemCategoryModel
            {
                ItemCategoryId = 0,
                ItemCategoryName = "<-Select->"
            });
            ddlCategory.DataSource = result;
            ddlCategory.DataTextField = "ItemCategoryName";
            ddlCategory.DataValueField = "ItemCategoryId";
            ddlCategory.SelectedIndex = 0;
            ddlCategory.DataBind();
        }
        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCategory.SelectedIndex > 0)
            {
                itemCategoryId = Convert.ToInt32(ddlCategory.SelectedValue);
                txtStoreQuantity.Text = "";
                BindItemDropdown();
            }
            else
            {
                ddlCategory.SelectedIndex = 0;
                itemCategoryId = 0;
                txtStoreQuantity.Text = "";
                BindItemDropdown();
            }
        }
        private void BindItemDropdown()
        {
            List<ItemModel> result = new StockTransferProvider().GetItemListByCategoryId(itemCategoryId);
            result.Insert(0, new ItemModel
            {
                Pk_ItemId = 0,
                Item = "<-Select->"
            });
            ddlItem.DataSource = result;
            ddlItem.DataTextField = "Item";
            ddlItem.DataValueField = "Pk_ItemId";
            ddlItem.DataBind();
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtQuantity.Text) && ddlItem.SelectedIndex > 0)
            {
                List<StockTransferDetailModel> lststockItem = new List<StockTransferDetailModel>();
                lststockItem = ItemList;
                //ItemList
                decimal pkItemId = 0M, itemQuantity = 0M, stockQuantity = 0M;
                string stockQuantity1 = Regex.Match(txtStoreQuantity.Text.ToString(), @"\d+").Value;
                decimal.TryParse(ddlItem.SelectedValue, out pkItemId);
                decimal.TryParse(txtQuantity.Text, out itemQuantity);
                decimal.TryParse(stockQuantity1, out stockQuantity);
                string uom = txtUOMName.Text.Trim();//ProductItemProvider.GetUOMByItemId(pkItemId);
                decimal.TryParse(ViewState["uomCompoundValue"].ToString(), out decimal uomValue);
                if (stockQuantity >= itemQuantity)
                {
                    lststockItem.Add(new StockTransferDetailModel
                    {
                        Pk_ItemId = pkItemId,
                        ItemQuantityForSplitValue = itemQuantity,
                        ItemQuantity = itemQuantity * uomValue,
                        ItemName = ddlItem.SelectedItem.Text,
                        UOM = uom,
                    });
                }
                else
                {
                    Response.Write("<script>alert('" + "Transferred quantity can not be greater than store quantity" + "')</script>");
                    txtQuantity.Text = string.Empty;
                    return;
                }
                ItemList = lststockItem;
                grdItems.DataSource = ItemList;
                grdItems.DataBind();
                ResetItemFields();
            }
        }
        protected void grdItems_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("DeleteRow"))
                {
                    GridViewRow oItem = (GridViewRow)((Button)e.CommandSource).NamingContainer;
                    int RowIndex = oItem.RowIndex;
                    string itemName = grdItems.Rows[RowIndex].Cells[1].Text;
                    foreach (var item in ItemList)
                    {
                        if (item.ItemName == itemName)
                        {
                            ItemList.Remove(item);
                            grdItems.DataSource = ItemList;
                            grdItems.DataBind();
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", ex.Message, true);
            }
        }
        protected void btnShift_Click(object sender, EventArgs e)
        {
            btnShift.Enabled = false;
            if (!string.IsNullOrWhiteSpace(txtDate.Text))
            {
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                sql = "";
                sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='StockTransferVoucher' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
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

                int fromStockPointId = 0, toStockPointId = 0;
                int.TryParse(ddlFrom.SelectedValue, out fromStockPointId);
                int.TryParse(ddlTo.SelectedValue, out toStockPointId);
                StockTransferModel model = new StockTransferModel();
                model.FromStockPointId = fromStockPointId;
                model.ToStockPointId = toStockPointId;

                model.InitiateBy = Session["EId"].ToString();
                model.App1 = arr[0].ToString();
                model.App2 = arr[1].ToString();
                model.App3 = arr[2].ToString();


                model.StockTransferVoucherNumber = txtStockVoucherNo.Text.Trim();
                model.StockTransferVoucherDate = Convert.ToDateTime(txtDate.Text);
                model.SessionEntryDate = txtDate.Text.Trim();
                model.SiteId = Session["SId"].ToString();
                model.EmployeeId = Session["EId"].ToString();
                model.CreatedBy = Session["EId"].ToString();
                model.StockTransferVoucherDetailModelList = ItemList;
                int screenMsgCode = new StockTransferProvider().SaveStockTransferVoucher(model);
                //Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(screenMsgCode) + "')</script>");
                GenerateVoucherNumber();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Stock Transfred Successful..');", true);
                return;
            }
        }
        protected void ddlItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlItem.SelectedIndex > 0)
            {
                decimal pkItemId = Convert.ToDecimal(ddlItem.SelectedValue);
                List<UOMModel> result = new ProductItemProvider().GetUOMByPKItemId(pkItemId);
                txtUOMName.Text = result.Select(cc => cc.UOMName).FirstOrDefault();
                int uomId = result.Select(cc => cc.UOMId).FirstOrDefault();
                ViewState["uomId"] = uomId.ToString();
                //result.Insert(0, new UOMModel
                //{
                //    UOMId = 0,
                //    UOMName = "<-Select->"
                //});
                // CommonFunctions.BindDropDownGeneric(result, "UOMId", "UOMName", ddlUOM);
                GetStockInHandDefault();
            }
        }
        void ResetItemFields()
        {
            ddlCategory.SelectedIndex = 0;
            ddlItem.SelectedIndex = 0;
            txtQuantity.Text = txtStoreQuantity.Text = string.Empty;
            ViewState["uomCompoundValue"] = 1;
            //ddlUOM.SelectedIndex = 0;
        }

        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            BindStockGrid();
        }

        //protected void ddlUOM_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    GetStockInHandByUOMId();
        //}
    }
}