using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Data_Access;
using System.Data;
using System.Web.UI;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;


namespace IMS.Inventory
{
    public partial class MaterialReceiptPay : System.Web.UI.Page
    {
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;//IDataReader
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                Query.FillDDNon(ddlCategory, "SELECT [CategoryId],[CategoryName] FROM [tbl_Category] ORDER BY [CategoryName]", "CategoryName", "CategoryId");
                ddlCategory.Items.Insert(0, new ListItem("---Select---", "0"));
                //Query.FillDDNon(ddlItem, "SELECT [ItemId],[Item] FROM [tbl_Item] ORDER BY [Item]", "Item", "ItemId");
                ddlItem.Items.Insert(0, new ListItem("---Select---", "0"));
                //Query.FillDDNon(ddlBrand, "SELECT DISTINCT [Brand] FROM [tbl_Item] ORDER BY [Brand]", "Brand", "Brand");
                ddlBrand.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlCheckedBy, "SELECT [EmpId],[EmpName] FROM [tbl_Employee] WHERE [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' ORDER BY [EmpName]", "EmpName", "EmpId");
                ddlCheckedBy.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlVerifiedBy, "SELECT [EmpId],[EmpName] FROM [tbl_Employee] WHERE [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' ORDER BY [EmpName]", "EmpName", "EmpId");
                ddlVerifiedBy.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlVendor, "SELECT [VendorId],[VendorName] FROM [tbl_Vendor] ORDER BY [VendorName]", "VendorName", "VendorId");
                ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
                btnSubmit.Style["display"] = "inline-block";
                gvbind();

            }
        }
        void gvbind()
        {
            sql = "";
            sql = "SELECT MAX(SNo)+1 AS DId FROM [tbl_MaterialReceipt]";
            if (DataReader != null) DataReader.Close();
            DataReader = db.ExecuteReader(CommandType.Text, sql);
            if (DataReader.Read())
            {
                if (DataReader[0].ToString().Trim() != "")
                {
                    txtReceiptNo.Text = "INV" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/" + DataReader[0].ToString();
                }
                else
                {
                    txtReceiptNo.Text = "INV" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/1";
                }
                DataReader.Close();
            }
            else
            {
                txtReceiptNo.Text = "INV" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/1";
            }
            if (DataReader != null)
            {
                DataReader.Close();
            }
            DataTable srch = null;
            DataTable table;
            table = MakeNamesTable();
            DataRow row;
            row = table.NewRow();
            row["Item"] = "";
            row["Brand"] = "";
            row["QtyOrder"] = "";
            row["QtyReceive"] = "";
            row["QtyDiff"] = "";
            table.Rows.Add(row);
            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_MaterialReceiptDetail] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [CompId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + DateTime.Now.ToString("dd-MMM-yyyy") + "'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    gvReceipt.DataSource = srch;
                    gvReceipt.DataBind();
                }
                else
                {
                    gvReceipt.DataSource = table;
                    gvReceipt.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
        }
        protected void txtInvDate_TextChanged(object sender, EventArgs e)
        {
            DataTable dtMDetail = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_MaterialReceiptDetail] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [CompId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' AND [InvDate]='" + txtInvDate.Text + "'");
            gvInvPay.DataSource = dtMDetail;
            gvInvPay.DataBind();
            gvbind();
        }
        protected void txtInvNo_TextChanged(object sender, EventArgs e)
        {
            DataTable dtMDetail = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_MaterialReceiptDetail] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [CompId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' AND [InvNo]='" + txtInvNo.Text.Trim() + "'");
            gvInvPay.DataSource = dtMDetail;
            gvInvPay.DataBind();
            gvbind();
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
            }
            else
            {
                txtAddress.Text = "";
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
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Detail of Invoice...!');", true);
                    return;
                }

                if (txtReceiptNo.Text.Trim() != "" && txtReceiptDate.Text.Trim() != "" && txtInvNo.Text.Trim() != "" && txtInvDate.Text.Trim() != "" && ddlVendor.SelectedIndex > 0 && ddlCheckedBy.SelectedIndex > 0 && ddlVerifiedBy.SelectedIndex > 0)
                {
                    if (ddlCheckedBy.SelectedValue != ddlVerifiedBy.SelectedValue)
                    {
                        if (ViewState["_Claim"].ToString().Trim() == "1")
                        {
                            if (txtClaimNo.Text.Trim() != "" && txtClaimDate.Text.Trim() != "" && txtClaimAmount.Text.Trim() != "")
                            {
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Claim No, Claim Date and Claim Amount...!');", true);
                                return;
                            }
                        }
                        //Query.ShowResult.DMLanguage();
                        contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                        contran.Open();
                        SqlTransaction tran = contran.BeginTransaction("mytran");
                        try
                        {
                            sql = "";
                            sql = "INSERT INTO [tbl_MaterialReceipt]([CompId],[SiteId],[ReceiptNo],[ReceiptDate],[InvNo],[InvDate],[DlvDocNo],[DlvDocDate],[Vendor],[Address],[InitiateBy],[InitiateDate],[InitiateComment],[App1],[App2],[App3],[App4],[App5],[Status],[ClaimFormNo],[CheckedBy],[VerifiedBy]) VALUES('" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtReceiptNo.Text + "','" + txtReceiptDate.Text.Trim() + "','" + txtInvNo.Text + "','" + txtInvDate.Text + "','" + txtDlvDocNo.Text + "','" + txtDlvDate.Text + "','" + ddlVendor.SelectedValue + "','" + txtAddress.Text.Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + DateTime.Now + "','','2','3','4','0','0','0','" + txtClaimNo.Text + "','" + ddlCheckedBy.SelectedValue + "','" + ddlVerifiedBy.SelectedValue + "')";
                            cmd = new SqlCommand(sql, contran);
                            cmd.Transaction = tran;
                            cmd.ExecuteNonQuery();

                            if (ViewState["_Claim"].ToString().Trim() == "1")
                            {
                                sql = "";
                                sql = "UPDATE [tbl_MaterialReceiptDetail] SET [ReceiptNo]='" + txtReceiptNo.Text + "',[ReceiptDate]='" + txtReceiptDate.Text + "',[InvNo]='" + txtInvNo.Text + "',[InvDate]='" + txtInvDate.Text + "',[DocRecNo]='" + txtDlvDocNo.Text + "',[DocRecDate]='" + txtDlvDate.Text + "',[CrNote]='1',[CrNo]='" + txtClaimNo.Text + "',[CrDate]='" + txtClaimDate.Text + "',[CrAmount]='" + txtClaimAmount.Text + "' WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [DocRecNo]='" + Session["EId"].ToString() + "' AND [DocRecDate]='" + txtInvDate.Text + "'";
                                cmd = new SqlCommand(sql, contran);
                                cmd.Transaction = tran;
                                cmd.ExecuteNonQuery();
                            }
                            else
                            {
                                sql = "";
                                sql = "UPDATE [tbl_MaterialReceiptDetail] SET [ReceiptNo]='" + txtReceiptNo.Text + "',[ReceiptDate]='" + txtReceiptDate.Text + "',[InvNo]='" + txtInvNo.Text + "',[InvDate]='" + txtInvDate.Text + "',[DocRecNo]='" + txtDlvDocNo.Text + "',[DocRecDate]='" + txtDlvDate.Text + "',[CrNote]='0' WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' AND [DocRecNo]='" + Session["EId"].ToString() + "' AND [DocRecDate]='" + txtInvDate.Text + "'";
                                cmd = new SqlCommand(sql, contran);
                                cmd.Transaction = tran;
                                cmd.ExecuteNonQuery();
                            }

                            tran.Commit();
                            contran.Close();
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Invoice Saved Successfully.');", true);
                        }
                        catch
                        {
                            tran.Rollback();
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Saving...!');", true);
                        }

                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Invoice Checked By And Verified By Both Are Same, So Couldnot Submited...!');", true);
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

        protected void btnApproved_Click(object sender, EventArgs e)
        {

        }

        protected void btnReturn_Click(object sender, EventArgs e)
        {

        }
        private DataTable MakeNamesTable()
        {
            DataTable namesTable = new DataTable("Names");

            DataColumn Item = new DataColumn();
            Item.DataType = System.Type.GetType("System.String");
            Item.ColumnName = "Item";
            namesTable.Columns.Add(Item);

            DataColumn Brand = new DataColumn();
            Brand.DataType = System.Type.GetType("System.String");
            Brand.ColumnName = "Brand";
            namesTable.Columns.Add(Brand);

            DataColumn QtyOrder = new DataColumn();
            QtyOrder.DataType = System.Type.GetType("System.String");
            QtyOrder.ColumnName = "QtyOrder";
            namesTable.Columns.Add(QtyOrder);
            //namesTable.Columns["BudgetHeadid"].Unique = true;


            DataColumn QtyReceive = new DataColumn();
            QtyReceive.DataType = System.Type.GetType("System.String");
            QtyReceive.ColumnName = "QtyReceive";
            namesTable.Columns.Add(QtyReceive);

            DataColumn QtyDiff = new DataColumn();
            QtyDiff.DataType = System.Type.GetType("System.String");
            QtyDiff.ColumnName = "QtyDiff";
            namesTable.Columns.Add(QtyDiff);

            DataColumn srno = new DataColumn();
            srno.DataType = System.Type.GetType("System.Int32");
            srno.ColumnName = "srno";
            srno.AutoIncrement = true;
            srno.AutoIncrementSeed = 1;
            srno.AutoIncrementStep = 1;
            namesTable.Columns.Add(srno);

            return namesTable;
        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCategory.SelectedIndex > 0)
            {
                Query.FillDDNon(ddlItem, "SELECT [ItemId],[Item] FROM [tbl_Item] WHERE [Category]='" + ddlCategory.SelectedValue + "' ORDER BY [Item]", "Item", "ItemId");
                ddlItem.Items.Insert(0, new ListItem("---Select---", "0"));
                //Query.FillDDNon(ddlBrand, "SELECT DISTINCT [Brand] FROM [tbl_Item] WHERE [Category]='" + ddlCategory.SelectedValue + "' ORDER BY [Brand]", "Brand", "Brand");
                //ddlBrand.Items.Insert(0, new ListItem("---Select---", "0"));
            }
            else
            {
                Query.FillDDNon(ddlItem, "SELECT [ItemId],[Item] FROM [tbl_Item] ORDER BY [Item]", "Item", "ItemId");
                ddlItem.Items.Insert(0, new ListItem("---Select---", "0"));
                //Query.FillDDNon(ddlBrand, "SELECT DISTINCT [Brand] FROM [tbl_Item] ORDER BY [Brand]", "Brand", "Brand");
                ddlBrand.Items.Clear();
                ddlBrand.Items.Insert(0, new ListItem("---Select---", "0"));
            }
        }

        protected void ddlItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCategory.SelectedIndex > 0)
            {
                Query.FillDDNon(ddlBrand, "SELECT DISTINCT [Brand] FROM [tbl_Item] WHERE [Category]='" + ddlCategory.SelectedValue + "' AND [ItemId]='" + ddlItem.SelectedValue + "' ORDER BY [Brand]", "Brand", "Brand");
                ddlBrand.Items.Insert(0, new ListItem("---Select---", "0"));
            }
            else
            {
                Query.FillDDNon(ddlBrand, "SELECT DISTINCT [Brand] FROM [tbl_Item] WHERE [Category]='" + ddlCategory.SelectedValue + "' ORDER BY [Brand]", "Brand", "Brand");
                ddlBrand.Items.Insert(0, new ListItem("---Select---", "0"));
            }

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtInvNo.Text.Trim() != "" && txtInvNo.Text.Trim() != "" && txtInvNo.Text.Trim() != "" && txtInvNo.Text.Trim() != "" && txtInvNo.Text.Trim() != "" && txtInvNo.Text.Trim() != "" && txtInvNo.Text.Trim() != "" && txtInvNo.Text.Trim() != "")
            {
                Query.ShowResult.DMLanguage("INSERT INTO [tbl_MaterialReceiptDetail]([CompId],[SiteId],[ReceiptNo],[ReceiptDate],[InvNo],[InvDate],[DocRecNo],[DocRecDate],[Category],[SubCategory],[SubSubCategory],[Item],[Brand],[QtyOrder],[Rate],[Amount],[QtyReceive],[QtyDiff],[CrNote],[CrNo],[CrDate],[CrAmount],[ReceiptAmount]) VALUES('" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "',NULL,NULL,NULL,NULL,'" + Session["EId"].ToString() + "','" + txtInvDate.Text + "','" + ddlCategory.SelectedValue + "','','','" + ddlItem.SelectedValue + "','" + ddlBrand.SelectedValue + "','" + txtQtyOrder.Text + "','" + txtRate.Text + "','" + txtAmount.Text + "','" + txtQtyRec.Text + "','" + txtDiff.Text + "','" + "1" + "',NULL,NULL,NULL,NULL)");
                gvbindRec();
            }
        }

        protected void txtQtyOrder_TextChanged(object sender, EventArgs e)
        {
            txtAmount.Text = (Convert.ToDouble(txtQtyOrder.Text.Trim() != "" ? txtQtyOrder.Text : "0.000") * Convert.ToDouble(txtRate.Text.Trim() != "" ? txtRate.Text : "0.000")).ToString("0.000");
            txtDiff.Text = (Convert.ToDouble(txtQtyOrder.Text.Trim() != "" ? txtQtyOrder.Text : "0.000") - Convert.ToDouble(txtQtyRec.Text.Trim() != "" ? txtQtyRec.Text : "0.000")).ToString("0.000");
        }

        protected void txtRate_TextChanged(object sender, EventArgs e)
        {
            txtAmount.Text = (Convert.ToDouble(txtQtyOrder.Text.Trim() != "" ? txtQtyOrder.Text : "0.000") * Convert.ToDouble(txtRate.Text.Trim() != "" ? txtRate.Text : "0.000")).ToString("0.000");
        }

        protected void txtQtyRec_TextChanged(object sender, EventArgs e)
        {
            txtDiff.Text = (Convert.ToDouble(txtQtyOrder.Text.Trim() != "" ? txtQtyOrder.Text : "0.000") - Convert.ToDouble(txtQtyRec.Text.Trim() != "" ? txtQtyRec.Text : "0.000")).ToString("0.000");
        }
        void gvbindRec()
        {
            DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_MaterialReceiptDetail] WHERE [DocRecNo]='" + Session["EId"].ToString() + "' And [CompId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [DocRecDate]='" + DateTime.Now.ToString("dd-MMM-yyyy") + "'");
            if (srch != null)
            {
                gvReceipt.DataSource = srch;
                gvReceipt.DataBind();
                Label lblQtyOrdergF = (Label)gvReceipt.FooterRow.FindControl("lblQtyOrdergF");
                Label lblQtyReceivegF = (Label)gvReceipt.FooterRow.FindControl("lblQtyReceivegF");
                Label lblQtyDiffgF = (Label)gvReceipt.FooterRow.FindControl("lblQtyDiffgF");
                lblQtyOrdergF.Text = lblQtyOrdergF.Text.Trim() != "" ? lblQtyOrdergF.Text : "0.000";
                lblQtyReceivegF.Text = lblQtyReceivegF.Text.Trim() != "" ? lblQtyReceivegF.Text : "0.000";
                lblQtyDiffgF.Text = lblQtyDiffgF.Text.Trim() != "" ? lblQtyDiffgF.Text : "0.000";
                foreach (GridViewRow rw in gvReceipt.Rows)
                {
                    Label lblQtyOrderg = (Label)rw.FindControl("lblQtyOrderg");
                    Label lblQtyReceiveg = (Label)rw.FindControl("lblQtyReceiveg");
                    Label lblQtyDiffg = (Label)rw.FindControl("lblQtyDiffg");
                    lblQtyOrdergF.Text = (Convert.ToDouble(lblQtyOrdergF.Text) + Convert.ToDouble(lblQtyOrderg.Text.Trim() != "" ? lblQtyOrderg.Text : "0.000")).ToString("0.000");
                    lblQtyReceivegF.Text = (Convert.ToDouble(lblQtyReceivegF.Text) + Convert.ToDouble(lblQtyReceiveg.Text.Trim() != "" ? lblQtyReceiveg.Text : "0.000")).ToString("0.000");
                    lblQtyDiffgF.Text = (Convert.ToDouble(lblQtyDiffgF.Text) + Convert.ToDouble(lblQtyDiffg.Text.Trim() != "" ? lblQtyDiffg.Text : "0.000")).ToString("0.000");
                }
                if (Convert.ToDouble(lblQtyDiffgF.Text) > 0)
                {
                    ViewState["_Claim"] = "1";
                    pnlPopUp.Style["display"] = "inline-block";
                }
                else
                {
                    ViewState["_Claim"] = "0";
                    pnlPopUp.Style["display"] = "none";
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
        }
    }
}