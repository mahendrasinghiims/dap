using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Data_Access;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class BackToFront : System.Web.UI.Page
    {
        DataTable itemDt = null; DataTable itemDt2 = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                Query.FillDDNon(ddlCat, "SELECT [CategoryId],[CategoryName] FROM [tbl_Category] ORDER BY [CategoryName]", "CategoryName", "CategoryId");
                ddlCat.Items.Insert(0,new ListItem("---Select---","0"));
                txtReceiptDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            }
        }

        protected void btnShift_Click(object sender, EventArgs e)
        {
            if (ddlCat.SelectedIndex > 0 && txtReceiptDate.Text.Trim() != "")
            {
                if (gvShift != null)
                {
                    double balQ = 0.00;
                    foreach (GridViewRow rw in gvShift.Rows)
                    {
                        Label Item = (Label)rw.FindControl("Item");
                        HiddenField hfItem = (HiddenField)rw.FindControl("hfItem");
                        Label lblBalInBack = (Label)rw.FindControl("lblBalInBack");
                        TextBox txtShiftQty = (TextBox)rw.FindControl("txtShiftQty");
                        if (lblBalInBack.Text.Trim() != "")
                        {
                            if (txtShiftQty.Text.Trim() == "") txtShiftQty.Text = "0.00";
                            balQ = Convert.ToDouble(lblBalInBack.Text) - Convert.ToDouble(txtShiftQty.Text);
                            Query.ShowResult.DMLanguage("INSERT INTO [tbl_BackToFront]([CompId],[SiteId],[ItemCat],[Item],[BackQty],[ShiftQty],[BalQty],[EntryDate]) VALUES('" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + ddlCat.SelectedValue + "','" + hfItem.Value + "','" + lblBalInBack.Text + "','" + txtShiftQty.Text + "','" + balQ + "','" + txtReceiptDate.Text + "')");
                        }
                        balQ = 0.00;
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this,this.GetType(),"alert","alert('Please Select Category and Entry Date...!');",true);
            }
        }

        protected void ddlCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCat.SelectedIndex > 0)
            {
                DataTable srchItm = Query.ShowResult.FetchDataTable("SELECT [ItemId],[Item] FROM [tbl_Item] WHERE [Category]='" + ddlCat.SelectedValue + "'");
                if (srchItm != null)
                {
                    gvShift.DataSource = srchItm;
                    gvShift.DataBind();
                    foreach (GridViewRow rw in gvShift.Rows)
                    {
                        Label Item = (Label)rw.FindControl("Item");
                        HiddenField hfItem = (HiddenField)rw.FindControl("hfItem");
                        Label lblBalInBack = (Label)rw.FindControl("lblBalInBack");
                        itemDt = Query.ShowResult.FetchDataTable("SELECT [BalQty] FROM [tbl_BackToFront] WHERE [Item]='" + hfItem.Value + "' AND [EntryDate]=(SELECT MAX([EntryDate]) FROM [tbl_BackToFront] WHERE [Item]='" + hfItem.Value + "' AND [SiteId]='" + Session["SId"].ToString() + "')");
                        if (itemDt != null)
                        {
                            if (itemDt.Rows.Count > 0)
                            {
                                lblBalInBack.Text = itemDt.Rows[0]["BalQty"].ToString();
                            }
                            else
                            {
                                itemDt2 = Query.ShowResult.FetchDataTable("SELECT SUM([Qty]) AS [BalQty] FROM [tbl_InventoryDetail] WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [ItemCat]='" + ddlCat.SelectedValue + "' AND [Item]='" + hfItem.Value + "'  ");
                                if (itemDt2 != null)
                                {
                                    if (itemDt2.Rows.Count > 0)
                                    {
                                        lblBalInBack.Text = itemDt2.Rows[0]["BalQty"].ToString();
                                    }
                                    itemDt2.Dispose(); itemDt2.Clear(); itemDt2 = null;
                                }
                            }
                            itemDt.Dispose(); itemDt.Clear(); itemDt = null;
                        }

                    }
                    srchItm.Dispose(); srchItm.Clear(); srchItm = null;
                }
               
            }
            else
            {
                gvShift.DataSource = gvShift.EmptyDataText;
                gvShift.DataBind();
            }
        }

        protected void txtDate_TextChanged(object sender, EventArgs e)
        {

        }
    }
}