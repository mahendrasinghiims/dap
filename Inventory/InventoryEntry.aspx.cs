using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using Data_Access;
using System.Web.UI;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

namespace IMS.Inventory
{
    public partial class InventoryEntry : System.Web.UI.Page
    {
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql; DataSet ds; IDataReader DataReader = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());
            if (!IsPostBack)
            {
                Query.FillDDNon(ddlVendor, "SELECT [Vendor],[dbo].[udf_Vendor]([Vendor]) AS [VendorNm] FROM [tbl_Invoice] WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' ORDER BY VendorNm", "VendorNm", "Vendor");
                ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlItemCat, "SELECT SNo,[CategoryId],[CategoryName] FROM [tbl_Category] ORDER BY SNo", "CategoryName", "CategoryId");
                ddlItemCat.Items.Insert(0,new ListItem("---Select---","0"));
                txtEntryDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                btnSubmit.Style["display"] = "inline-block";
                gvbind();
            }
        }
        void gvbind()
        {
            sql = "";
            //sql = "SELECT MAX(SNo)+1 AS DId FROM [tbl_Inventory]";
            //if (DataReader != null) DataReader.Close();
            //DataReader = db.ExecuteReader(CommandType.Text, sql);
            //if (DataReader.Read())
            //{
            //    if (DataReader[0].ToString().Trim() != "")
            //    {
            //        txtReceiptNo.Text = "INV" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/" + DataReader[0].ToString();
            //    }
            //    else
            //    {
            //        txtReceiptNo.Text = "INV" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/1";
            //    }
            //    DataReader.Close();
            //}
            //else
            //{
            //    txtReceiptNo.Text = "INV" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/1";
            //}
            //if (DataReader != null)
            //{
            //    DataReader.Close();
            //}
            DataTable srch = null;
            //DataTable table;
            //table = MakeNamesTable();
            //DataRow row;
            //row = table.NewRow();
            //row["Item"] = "";
            //row["Brand"] = "";
            //row["QtyOrder"] = "";
            //row["QtyReceive"] = "";
            //row["QtyDiff"] = "";
            //table.Rows.Add(row);
            //srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_MaterialReceiptDetail] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [CompId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + DateTime.Now.ToString("dd-MMM-yyyy") + "'");
            //if (srch != null)
            //{
            //    if (srch.Rows.Count > 0)
            //    {
            //        gvReceipt.DataSource = srch;
            //        gvReceipt.DataBind();
            //    }
            //    else
            //    {
            //        gvReceipt.DataSource = gvReceipt.EmptyDataText;//table;
            //        gvReceipt.DataBind();
            //    }
            //    srch.Dispose(); srch.Clear(); srch = null;
            //}
            srch = Query.ShowResult.FetchDataTable("SELECT *,[dbo].[udf_Category]([ItemCat]) AS [ItemCatNm] FROM [tbl_Inventory] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [CompId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    gvInventory.DataSource = srch;
                    gvInventory.DataBind();
                }
                else
                {
                    gvInventory.DataSource = gvInventory.EmptyDataText;//table;
                    gvInventory.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (ddlItemCat.SelectedIndex > 0 && ddlInvNo.SelectedIndex>0 && txtInvDate.Text.Trim() != "")
            {
                if (ddlItem.SelectedIndex == 0)
                {
                    ScriptManager.RegisterStartupScript(this,this.GetType(),"alert","alert('Please Select Item...!');",true);
                    return;
                }
                if (txtQtyOrder.Text.Trim()=="")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Qty...!');", true);
                    return;
                }
                if (txtRate.Text.Trim() == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Rate...!');", true);
                    return;
                }
                if (txtAmount.Text.Trim() == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Amount...!');", true);
                    return;
                }
                if (txtGST.Text.Trim() == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter GST Amount...!');", true);
                    return;
                }
                if (txtTotAmt.Text.Trim() == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Total Amount...!');", true);
                    return;
                }
                Query.ShowResult.DMLanguage("INSERT INTO [tbl_InventoryDetail]([CompId],[SiteId],[InvNo],[InvDate],[ReceiptNo],[ReceiptDate],[EntryDate],[ItemCat],[Item],[Qty],[Rate],[Amount],[GST],[TotAmount]) VALUES('" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + ddlInvNo.SelectedValue + "','" + txtInvDate.Text + "','" + txtReceiptNo.Text + "','" + txtReceiptDate.Text + "','" + txtEntryDate.Text + "','" + ddlItemCat.SelectedValue + "','" + ddlItem.SelectedValue + "','" + txtQtyOrder.Text + "','" + txtRate.Text + "','" + txtAmount.Text + "','" + txtGST.Text + "','" + txtTotAmt.Text + "')");
                gvbindRec();

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Item Category, Enter Invoice No, Enter Invoice Date...!');", true);                
            }
        }

        protected void txtQtyOrder_TextChanged(object sender, EventArgs e)
        {
            txtAmount.Text = (Convert.ToDouble(txtQtyOrder.Text.Trim() != "" ? txtQtyOrder.Text : "0.000") * Convert.ToDouble(txtRate.Text.Trim() != "" ? txtRate.Text : "0.000")).ToString("0.000");
        }

        protected void txtRate_TextChanged(object sender, EventArgs e)
        {
            txtAmount.Text = (Convert.ToDouble(txtQtyOrder.Text.Trim() != "" ? txtQtyOrder.Text : "0.000") * Convert.ToDouble(txtRate.Text.Trim() != "" ? txtRate.Text : "0.000")).ToString("0.000");
        }

        protected void txtGST_TextChanged(object sender, EventArgs e)
        {
            if (txtGST.Text.Trim() == "") txtGST.Text = "0.00";
            txtTotAmt.Text = (Convert.ToDouble(txtAmount.Text) + Convert.ToDouble(txtGST.Text)).ToString();
        }
        void gvbindRec()
        {
            DataTable srch = Query.ShowResult.FetchDataTable("SELECT *,[dbo].[udf_Item]([Item]) AS [ItemNm] FROM [tbl_InventoryDetail] WHERE [CompId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And InvNo='" + ddlInvNo.SelectedValue + "'");//DateTime.Now.ToString("dd-MMM-yyyy") + "'
            if (srch != null)
            {
                gvReceipt.DataSource = srch;
                gvReceipt.DataBind();
                Label lblQtygF = (Label)gvReceipt.FooterRow.FindControl("lblQtygF");
                Label lblAmountgF = (Label)gvReceipt.FooterRow.FindControl("lblAmountgF");
                Label lblGSTgF = (Label)gvReceipt.FooterRow.FindControl("lblGSTgF");
                Label lblTotAmtgF = (Label)gvReceipt.FooterRow.FindControl("lblTotAmtgF");
                lblQtygF.Text = lblQtygF.Text.Trim() != "" ? lblQtygF.Text : "0.00";
                lblAmountgF.Text = lblAmountgF.Text.Trim() != "" ? lblAmountgF.Text : "0.00";
                lblGSTgF.Text = lblGSTgF.Text.Trim() != "" ? lblGSTgF.Text : "0.00";
                lblTotAmtgF.Text = lblTotAmtgF.Text.Trim() != "" ? lblTotAmtgF.Text : "0.00";
                foreach (GridViewRow rw in gvReceipt.Rows)
                {
                    Label lblQtyg = (Label)rw.FindControl("lblQtyg");
                    Label lblAmountg = (Label)rw.FindControl("lblAmountg");
                    Label lblGSTg = (Label)rw.FindControl("lblGSTg");
                    Label lblTotAmtg = (Label)rw.FindControl("lblTotAmtg");
                    lblQtygF.Text = (Convert.ToDouble(lblQtygF.Text) + Convert.ToDouble(lblQtyg.Text.Trim() != "" ? lblQtyg.Text : "0.00")).ToString("0.00");
                    lblAmountgF.Text = (Convert.ToDouble(lblAmountgF.Text) + Convert.ToDouble(lblAmountg.Text.Trim() != "" ? lblAmountg.Text : "0.00")).ToString("0.00");
                    lblGSTgF.Text = (Convert.ToDouble(lblGSTgF.Text) + Convert.ToDouble(lblGSTg.Text.Trim() != "" ? lblGSTg.Text : "0.00")).ToString("0.00");
                    lblTotAmtgF.Text = (Convert.ToDouble(lblTotAmtgF.Text) + Convert.ToDouble(lblTotAmtg.Text.Trim() != "" ? lblTotAmtg.Text : "0.00")).ToString("0.00");
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
        }

        protected void ddlItemCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlItemCat.SelectedIndex > 0)
            {
                Query.FillDDNon(ddlItem, "SELECT [ItemId],[Item] FROM [tbl_Item] WHERE [Category]='" + ddlItemCat.SelectedValue + "' ORDER BY [Item]", "Item", "ItemId");
                ddlItem.Items.Insert(0, new ListItem("---Select---", "0"));
            }
            else
            {
                ddlItem.Items.Clear();
                ddlItem.Items.Insert(0, new ListItem("---Select---", "0"));
            }
        }

        protected void gvInventory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Select")
            {
                Label lblInvNo = (Label)gvInventory.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblInvNo");
                DataTable dtInv = Query.ShowResult.FetchDataTable("SELECT *,Convert(varchar,ReceiptDate,106) ReceiptDateNm,Convert(varchar,InvDate,106) InvDateNm,Convert(varchar,EntryDate,106) EntryDateNm,Convert(varchar,DlvDocDate,106) DlvDocDateNm FROM [tbl_Inventory] WHERE [InvNo]='" + lblInvNo.Text + "'");
                if (dtInv != null)
                {
                    if (dtInv.Rows.Count > 0)
                    {
                        txtReceiptNo.Text = dtInv.Rows[0]["ReceiptNo"].ToString();
                        txtReceiptDate.Text = dtInv.Rows[0]["ReceiptDateNm"].ToString();
                        ddlInvNo.SelectedValue = dtInv.Rows[0]["InvNo"].ToString();
                        txtInvDate.Text = dtInv.Rows[0]["InvDateNm"].ToString();
                        ddlItemCat.SelectedValue = dtInv.Rows[0]["ItemCat"].ToString();
                        txtEntryDate.Text = dtInv.Rows[0]["EntryDateNm"].ToString();//EntryDate
                        txtTotAmt.Text = dtInv.Rows[0]["InvAmt"].ToString();
                        ddlVendor.SelectedValue = dtInv.Rows[0]["Vendor"].ToString();
                        txtAddress.Text = dtInv.Rows[0]["Address"].ToString();
                        txtDlvDocNo.Text = dtInv.Rows[0]["DlvDocNo"].ToString();
                        txtDlvDate.Text = dtInv.Rows[0]["DlvDocDateNm"].ToString();
                        txtInvGSTAmt.Text = dtInv.Rows[0]["InvGstAmt"].ToString();
                        txtTotalInvAmount.Text = dtInv.Rows[0]["TotalInvAmt"].ToString();

                    }
                    dtInv.Dispose(); dtInv.Clear(); dtInv = null;
                }
                dtInv = Query.ShowResult.FetchDataTable("SELECT *,[dbo].[udf_Item]([Item]) AS [ItemNm] FROM [tbl_InventoryDetail] WHERE [CompId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And InvNo='" + ddlInvNo.SelectedValue + "'");
                if (dtInv != null)
                {
                    gvReceipt.DataSource = dtInv;
                    gvReceipt.DataBind();
                    dtInv.Dispose(); dtInv.Clear(); dtInv = null;
                }

            }

        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (gvReceipt != null)
            {
                if (gvReceipt.Rows.Count > 0)
                {
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Details...!');", true);
                    return;
                }

                if (txtReceiptNo.Text.Trim() != "" && txtReceiptDate.Text.Trim() != "" && ddlInvNo.SelectedIndex > 0 && txtInvDate.Text.Trim() != "" && txtTotAmt.Text.Trim() != "")
                {
                    //if (ddlCheckedBy.SelectedValue != ddlVerifiedBy.SelectedValue)
                    //{
                        //if (ViewState["_Claim"].ToString().Trim() == "1")
                        //{
                        //    if (txtClaimNo.Text.Trim() != "" && txtClaimDate.Text.Trim() != "" && txtClaimAmount.Text.Trim() != "")
                        //    {
                        //    }
                        //    else
                        //    {
                        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Claim No, Claim Date and Claim Amount...!');", true);
                        //        return;
                        //    }
                        //}
                        contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());
                        contran.Open();
                        SqlTransaction tran = contran.BeginTransaction("mytran");
                        try
                        {
                            sql = "";
                            sql = "INSERT INTO [tbl_Inventory]([CompId],[SiteId],[InvNo],[InvDate],[ReceiptNo],[ReceiptDate],[EntryDate],[ItemCat],[InvAmt],[InitBy],[InitDate],[App1],[App2],[App3],[App4],[App5],[Status],[Vendor],[Address],[DlvDocNo],[DlvDocDate],[InvGstAmt],[TotalInvAmt]) VALUES('" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + ddlInvNo.SelectedValue + "','" + txtInvDate.Text.Trim() + "','" + txtReceiptNo.Text + "','" + txtReceiptDate.Text.Trim() + "','" + txtEntryDate.Text + "','" + ddlItemCat.SelectedValue + "','" + txtTotAmt.Text + "','" + Session["EId"].ToString() + "','" + DateTime.Now + "','2','3','4','0','0','0','"+ddlVendor.SelectedValue+"','"+txtAddress.Text.Replace("'","''").Trim()+"','"+txtDlvDocNo.Text.Trim()+"','"+txtDlvDate.Text.Trim()+"','"+txtInvGSTAmt.Text+"','"+txtTotalInvAmount.Text+"')";
                            cmd = new SqlCommand(sql, contran);
                            cmd.Transaction = tran;
                            cmd.ExecuteNonQuery();

                            //if (ViewState["_Claim"].ToString().Trim() == "1")
                            //{
                            //    sql = "";
                            //    sql = "UPDATE [tbl_MaterialReceiptDetail] SET [ReceiptNo]='" + txtReceiptNo.Text + "',[ReceiptDate]='" + txtReceiptDate.Text + "',[InvNo]='" + txtInvNo.Text + "',[InvDate]='" + txtInvDate.Text + "',[DocRecNo]='" + txtDlvDocNo.Text + "',[DocRecDate]='" + txtDlvDate.Text + "',[CrNote]='1',[CrNo]='" + txtClaimNo.Text + "',[CrDate]='" + txtClaimDate.Text + "',[CrAmount]='" + txtClaimAmount.Text + "' WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [DocRecNo]='" + Session["EId"].ToString() + "' AND [DocRecDate]='" + txtInvDate.Text + "'";
                            //    cmd = new SqlCommand(sql, contran);
                            //    cmd.Transaction = tran;
                            //    cmd.ExecuteNonQuery();
                            //}
                            //else
                            //{
                            //    sql = "";
                            //    sql = "UPDATE [tbl_MaterialReceiptDetail] SET [ReceiptNo]='" + txtReceiptNo.Text + "',[ReceiptDate]='" + txtReceiptDate.Text + "',[InvNo]='" + txtInvNo.Text + "',[InvDate]='" + txtInvDate.Text + "',[DocRecNo]='" + txtDlvDocNo.Text + "',[DocRecDate]='" + txtDlvDate.Text + "',[CrNote]='0' WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [DocRecNo]='" + Session["EId"].ToString() + "' AND [DocRecDate]='" + txtInvDate.Text + "'";
                            //    cmd = new SqlCommand(sql, contran);
                            //    cmd.Transaction = tran;
                            //    cmd.ExecuteNonQuery();
                            //}

                            tran.Commit();
                            contran.Close();
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Invoice Saved Successfully.');", true);
                        }
                        catch
                        {
                            tran.Rollback();
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Saving...!');", true);
                        }

                    //}
                    //else
                    //{
                    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Invoice Checked By And Verified By Both Are Same, So Couldnot Submited...!');", true);
                    //}
                      DataTable srch = Query.ShowResult.FetchDataTable("SELECT *,[dbo].[udf_Category]([ItemCat]) AS [ItemCatNm] FROM [tbl_Inventory] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [CompId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "'");
                        if (srch != null)
                        {
                            if (srch.Rows.Count > 0)
                            {
                                gvInventory.DataSource = srch;
                                gvInventory.DataBind();
                            }
                            else
                            {
                                gvInventory.DataSource = gvInventory.EmptyDataText;//table;
                                gvInventory.DataBind();
                            }
                            srch.Dispose(); srch.Clear(); srch = null;
                        }
                }
                else
                {
                    //
                }
            }
            else
            {
                //gvnull
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {

        }

        protected void ddlVendor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlVendor.SelectedIndex > 0)
            {
                DataTable srch = Query.ShowResult.FetchDataTable("SELECT [VendorAdd] FROM [tbl_Vendor] WHERE [VendorId]='" + ddlVendor.SelectedValue + "'");
                if (srch != null)
                {
                    if (srch.Rows.Count > 0)
                    {
                        txtAddress.Text = srch.Rows[0]["VendorAdd"].ToString();
                    }
                    else
                    {
                        txtAddress.Text = "";
                    }
                    srch.Dispose(); srch.Clear(); srch = null;
                }
                else
                {
                    txtAddress.Text = "";
                }
                srch = Query.ShowResult.FetchDataTable("SELECT [InvNo] FROM [tbl_Invoice] WHERE [Vendor]='" + ddlVendor.SelectedValue + "' And [CompId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "'");
                int i = 1;
                ddlInvNo.Items.Clear();
                ddlInvNo.Items.Insert(0, new ListItem("---Select---", "0"));
                foreach (DataRow rw in srch.Rows)
                {
                    ddlInvNo.Items.Insert(i, new ListItem(rw["InvNo"].ToString(), rw["InvNo"].ToString()));
                    i++;
                }
            }
            else
            {
                txtAddress.Text = "";
            }
        }

        protected void ddlInvNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlInvNo.SelectedIndex > 0)
            {
                DataTable dtInv = Query.ShowResult.FetchDataTable("SELECT *,Convert(varchar,ReceiptDate,106) ReceiptDateNm,Convert(varchar,InvDate,106) InvDateNm,Convert(varchar,DlvDocDate,106) DlvDocDateNm FROM [tbl_Invoice] WHERE [InvNo]='" + ddlInvNo.SelectedValue + "'");
                if (dtInv != null)
                {
                    if (dtInv.Rows.Count > 0)
                    {
                        txtReceiptNo.Text = dtInv.Rows[0]["ReceiptNo"].ToString();
                        txtReceiptDate.Text = dtInv.Rows[0]["ReceiptDateNm"].ToString();
                        //txtInvNo.Text = dtInv.Rows[0]["InvNo"].ToString();
                        txtInvDate.Text = dtInv.Rows[0]["InvDateNm"].ToString();
                        txtDlvDocNo.Text = dtInv.Rows[0]["DlvDocNo"].ToString();
                        txtDlvDate.Text = dtInv.Rows[0]["DlvDocDateNm"].ToString();
                        txtInvAmt.Text = dtInv.Rows[0]["InvAmt"].ToString();
                        txtInvGSTAmt.Text = dtInv.Rows[0]["InvGstAmt"].ToString();
                        txtTotalInvAmount.Text = dtInv.Rows[0]["TotalInvAmt"].ToString();
                        //txtTotInvAmt.Text = dtInv.Rows[0]["TotalInvAmt"].ToString();
                        ddlVendor.SelectedValue = dtInv.Rows[0]["Vendor"].ToString();
                        txtAddress.Text = dtInv.Rows[0]["Address"].ToString();
                    }
                    dtInv.Dispose(); dtInv.Clear(); dtInv = null;
                }
            }
        }
    }
}