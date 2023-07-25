using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Data_Access;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using PayrollDataAccess;
namespace IMS.Inventory
{
    public partial class InvoiceReceipt : System.Web.UI.Page
    {
        DataTable dtBlank = null; SqlConnection contran; SqlCommand cmd;
        String sql; IDataReader DataReader = null; SqlDatabase db;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                PayrollQuery.FillDDNon(ddlCheckedBy, "SELECT [EmpId],[EmpName] FROM [tbl_Employee] WHERE [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' ORDER BY [EmpName]", "EmpName", "EmpId");
                ddlCheckedBy.Items.Insert(0, new ListItem("---Select---", "0"));
                PayrollQuery.FillDDNon(ddlVerifiedBy, "SELECT [EmpId],[EmpName] FROM [tbl_Employee] WHERE [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' ORDER BY [EmpName]", "EmpName", "EmpId");
                ddlVerifiedBy.Items.Insert(0, new ListItem("---Select---", "0"));

                //Query.FillDDNon(ddlVendor, "SELECT [VendorId],[VendorName] FROM [tbl_Vendor] WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' ORDER BY [VendorName]", "VendorName", "VendorId");
                //ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
                dtBlank = MakeNamesTable();
                dtBlank.Rows.Add(1, "", "", "", "", "", "");
                gvVendorItem.DataSource = dtBlank;
                gvVendorItem.DataBind();
                gvbind();
            }

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (ViewState["maketable"] == null)
            {
                //DataTable dtitem = new DataTable();
                dtBlank = MakeNamesTable();
                ViewState["maketable"] = dtBlank;
            }
            //double dCashPO = 0.00, dCashPOStore = 0.00;
            dtBlank = (DataTable)ViewState["maketable"];
            TextBox txtInvNo = (TextBox)gvVendorItem.FooterRow.FindControl("txtInvNo");
            TextBox txtInvDate = (TextBox)gvVendorItem.FooterRow.FindControl("txtInvDate");
            TextBox txtItem = (TextBox)gvVendorItem.FooterRow.FindControl("txtItem");
            TextBox txtQty = (TextBox)gvVendorItem.FooterRow.FindControl("txtQty");
            TextBox txtAmt = (TextBox)gvVendorItem.FooterRow.FindControl("txtAmt");
            TextBox txtGST = (TextBox)gvVendorItem.FooterRow.FindControl("txtGST");
            TextBox txtFShortQty = (TextBox)gvVendorItem.FooterRow.FindControl("txtFShortQty");
            //TextBox txtCashPO = (TextBox)gvVendorItem.FooterRow.FindControl("txtCashPO");
            //TextBox txtStorePurchPO = (TextBox)gvVendorItem.FooterRow.FindControl("txtStorePurchPO");
            DropDownList ddlVendorGv = (DropDownList)gvVendorItem.FooterRow.FindControl("ddlVendorGv");
            DropDownList ddlInvType = (DropDownList)gvVendorItem.FooterRow.FindControl("ddlInvType");
            if (txtInvNo.Text.Trim() != "" && txtAmt.Text.Trim() != "" && ddlVendorGv.SelectedIndex > 0)
            {
                if (txtGST.Text.Trim() == "") txtGST.Text = "0.00";
                if (txtFShortQty.Text.Trim() == "") txtFShortQty.Text = "0.00";
                //if (txtCashPO.Text.Trim() == "") txtCashPO.Text = "0.00";
                //if (txtStorePurchPO.Text.Trim() == "") txtStorePurchPO.Text = "0.00";
                //((Convert.ToDouble(txtQty.Text) * Convert.ToDouble(txtAmt.Text)) + Convert.ToDouble(txtGST.Text))- Convert.ToDouble(txtCashPO.Text)
                dtBlank.Rows.Add(1, txtInvNo.Text, txtInvDate.Text.Trim(), txtItem.Text.Trim().Replace("'", "''"), txtQty.Text, txtAmt.Text, txtGST.Text, ((Convert.ToDouble(txtQty.Text) * Convert.ToDouble(txtAmt.Text)) + Convert.ToDouble(txtGST.Text)).ToString("0.00"), "0.00", ddlVendorGv.SelectedValue, ddlInvType.SelectedValue, "0.00", txtFShortQty.Text.Trim());
                ViewState["maketable"] = dtBlank;
                gvVendorItem.DataSource = dtBlank;
                gvVendorItem.DataBind();
                //foreach (GridViewRow rw in gvVendorItem.Rows)
                //{
                //    Label lblCashPO = (Label)rw.FindControl("lblCashPO");
                //    Label lblInvType = (Label)rw.FindControl("lblInvType");
                //    Label lblStorePurchPO = (Label)rw.FindControl("lblStorePurchPO");
                //    if (lblCashPO.Text.Trim() == "") lblCashPO.Text = "0.00";
                //    if (lblStorePurchPO.Text.Trim() == "") lblStorePurchPO.Text = "0.00";

                //    dCashPOStore += Convert.ToDouble(lblStorePurchPO.Text.Trim());

                //    dCashPO += Convert.ToDouble(lblCashPO.Text.Trim());

                //}
                //txtCashPayOutTill.Text = dCashPO.ToString("0.00");
                //txtCashPaidToSP.Text = dCashPOStore.ToString("0.00");
                //TotPayOut();
                //TotCashpaid();
            }
        }
        protected void txtGST_TextChanged(object sender, EventArgs e)
        {
            grdCal();
        }

        protected void txtAmt_TextChanged(object sender, EventArgs e)
        {
            grdCal();
        }
        protected void txtQty_TextChanged(object sender, EventArgs e)
        {
            grdCal();
        }
        
        void grdCal()
        {
            TextBox txtQty = (TextBox)gvVendorItem.FooterRow.FindControl("txtQty");
            TextBox txtAmt = (TextBox)gvVendorItem.FooterRow.FindControl("txtAmt");
            TextBox txtGST = (TextBox)gvVendorItem.FooterRow.FindControl("txtGST");
            Label lblGTotal = (Label)gvVendorItem.FooterRow.FindControl("lblGTotal");
            //TextBox txtCashPO = (TextBox)gvVendorItem.FooterRow.FindControl("txtCashPO");
            //TextBox txtStorePurchPO = (TextBox)gvVendorItem.FooterRow.FindControl("txtStorePurchPO");
            if (txtAmt.Text.Trim() == "") txtAmt.Text = "0.00";
            if (txtGST.Text.Trim() == "") txtGST.Text = "0.00";
            if (txtQty.Text.Trim() == "") txtQty.Text = "0.00";
            //if (txtCashPO.Text.Trim() == "") txtCashPO.Text = "0.00";
            //if (txtStorePurchPO.Text.Trim() == "") txtStorePurchPO.Text = "0.00";
            lblGTotal.Text = ((Convert.ToDouble(txtQty.Text) * Convert.ToDouble(txtAmt.Text)) + Convert.ToDouble(txtGST.Text)).ToString("0.00");
            //txtStorePurchPO.Text = ((Convert.ToDouble(txtAmt.Text) + Convert.ToDouble(txtGST.Text)) - Convert.ToDouble(txtCashPO.Text)).ToString("0.00");
        }

        private DataTable MakeNamesTable()
        {

            DataTable namesTable = new DataTable("Names");

            DataColumn SNo = new DataColumn();
            SNo.DataType = System.Type.GetType("System.Int32");
            SNo.ColumnName = "SNo";
            namesTable.Columns.Add(SNo);

            DataColumn InvNo = new DataColumn();
            InvNo.DataType = System.Type.GetType("System.String");
            InvNo.ColumnName = "InvNo";
            namesTable.Columns.Add(InvNo);

            DataColumn InvDate = new DataColumn();
            InvDate.DataType = System.Type.GetType("System.String");
            InvDate.ColumnName = "InvDate";
            namesTable.Columns.Add(InvDate);

            DataColumn Item = new DataColumn();
            Item.DataType = System.Type.GetType("System.String");
            Item.ColumnName = "Item";
            namesTable.Columns.Add(Item);

            DataColumn Qty = new DataColumn();
            Qty.DataType = System.Type.GetType("System.String");
            Qty.ColumnName = "Qty";
            namesTable.Columns.Add(Qty);
            //namesTable.Columns["BudgetHeadid"].Unique = true;

            DataColumn Amount = new DataColumn();
            Amount.DataType = System.Type.GetType("System.String");
            Amount.ColumnName = "Amount";
            namesTable.Columns.Add(Amount);

            DataColumn GST = new DataColumn();
            GST.DataType = System.Type.GetType("System.String");
            GST.ColumnName = "GST";
            namesTable.Columns.Add(GST);

            DataColumn Total = new DataColumn();
            Total.DataType = System.Type.GetType("System.String");
            Total.ColumnName = "TotalAmt";
            namesTable.Columns.Add(Total);

            DataColumn CashPO = new DataColumn();
            CashPO.DataType = System.Type.GetType("System.String");
            CashPO.ColumnName = "CashPO";
            namesTable.Columns.Add(CashPO);

            DataColumn Vendor = new DataColumn();
            Vendor.DataType = System.Type.GetType("System.String");
            Vendor.ColumnName = "Vendor";
            namesTable.Columns.Add(Vendor);

            DataColumn SaleType = new DataColumn();
            SaleType.DataType = System.Type.GetType("System.String");
            SaleType.ColumnName = "SaleType";
            namesTable.Columns.Add(SaleType);

            DataColumn StorePurchPO = new DataColumn();
            StorePurchPO.DataType = System.Type.GetType("System.String");
            StorePurchPO.ColumnName = "StorePurchPO";
            namesTable.Columns.Add(StorePurchPO);

            DataColumn ShortQty = new DataColumn();
            ShortQty.DataType = System.Type.GetType("System.String");
            ShortQty.ColumnName = "ShortQty";
            namesTable.Columns.Add(ShortQty);

            DataColumn srno = new DataColumn();
            srno.DataType = System.Type.GetType("System.Int32");
            srno.ColumnName = "srno";
            srno.AutoIncrement = true;
            srno.AutoIncrementSeed = 1;
            srno.AutoIncrementStep = 1;
            namesTable.Columns.Add(srno);

            return namesTable;
        }


        protected void gvVendorItem_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                double dCashPO = 0.00, dCashPOStore = 0.00;
                dtBlank = (DataTable)ViewState["maketable"];
                Label lblInvNo = (Label)gvVendorItem.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblInvNo");
                Label lblItem = (Label)gvVendorItem.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblItem");
                Label lblAmt = (Label)gvVendorItem.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblAmt");
                for (int i = dtBlank.Rows.Count - 1; i >= 0; i--)
                {
                    DataRow dr = dtBlank.Rows[i];
                    if (dr["InvNo"].ToString().Trim() == lblInvNo.Text && dr["Item"].ToString().Trim() == lblItem.Text && dr["Amount"].ToString().Trim() == lblAmt.Text)
                        dr.Delete();
                }
                dtBlank.AcceptChanges();
                ViewState["maketable"] = dtBlank;
                //gvbind();
                if (dtBlank != null)
                {
                    if (dtBlank.Rows.Count == 0)
                    {
                        dtBlank = MakeNamesTable();
                        dtBlank.Rows.Add(1, "", "", "", "", "", "");
                    }
                }
                else
                {
                    dtBlank = MakeNamesTable();
                    dtBlank.Rows.Add(1, "", "", "", "", "", "");
                }
                gvVendorItem.DataSource = dtBlank;
                gvVendorItem.DataBind();
                //foreach (GridViewRow rw in gvVendorItem.Rows)
                //{
                //    Label lblCashPO = (Label)rw.FindControl("lblCashPO");
                //    Label lblInvType = (Label)rw.FindControl("lblInvType");
                //    Label lblStorePurchPO = (Label)rw.FindControl("lblStorePurchPO");
                //    if (lblCashPO.Text.Trim() == "") lblCashPO.Text = "0.00";
                //    if (lblStorePurchPO.Text.Trim() == "") lblStorePurchPO.Text = "0.00";
                //    dCashPOStore += Convert.ToDouble(lblStorePurchPO.Text.Trim());
                //    dCashPO += Convert.ToDouble(lblCashPO.Text.Trim());

                //}
                //txtCashPayOutTill.Text = dCashPO.ToString("0.00");
                //txtCashPaidToSP.Text = dCashPOStore.ToString("0.00");
                //TotPayOut();
                //TotCashpaid();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Deleted Successfully');", true);
            }
            catch
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deleting...!');", true);
            }
        }

        protected void gvVendorItem_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                DropDownList ddlVendorGv = (e.Row.FindControl("ddlVendorGv") as DropDownList);
                Query.FillDDNon(ddlVendorGv, "SELECT [VendorId],[VendorName] FROM [tbl_Vendor] WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + Session["SId"].ToString() + "' ORDER BY [VendorName]", "VendorName", "VendorId");
                ddlVendorGv.Items.Insert(0, new ListItem("---Select---", "0"));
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
        protected void gvInv_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            Label lblInvFName = (Label)gvInv.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblInvFName");
            string sql = "";
            sql = "DELETE FROM [tbl_EODFile] WHERE [SaleType]='Purchase/invoice' AND [SaleLink]='" + lblInvFName.Text + "' AND [InitBy]='" + Session["EId"] + "'";
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully');", true);
                //DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Purchase/invoice'");
                //if (srch != null)
                //{
                    gvbind();                    
                //    srch.Dispose(); srch.Clear(); srch = null;
                //}
                //else
                //{
                //    dtBlank = MakeNamesTable();
                //    dtBlank.Rows.Add(1, "", "", "", "", "", "");
                //    gvInv.DataSource = dtBlank;
                //    gvInv.DataBind();
                //}
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deletion');", true);
                return;
            }

        }
        protected void btnInvAttach_Click(object sender, EventArgs e)
        {
            FileUpload fu = (FileUpload)gvInv.FooterRow.FindControl("fuInv");
            TextBox txtDesc = (TextBox)gvInv.FooterRow.FindControl("txtInvDesc");
            if (fu != null)
            {
                string filePath = null;
                string file = "";
                string fileName = null;
                if (fu.PostedFile != null)
                {
                    if (fu.PostedFile.FileName != "" && fu.PostedFile.FileName != null)
                    {
                        string imgType = fu.PostedFile.ContentType;
                        string imgName = fu.PostedFile.FileName.ToString();
                        if (imgName != "" && fu.PostedFile.FileName != null)
                        {
                            if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                            {
                                fileName = fu.PostedFile.FileName.ToString().Substring(fu.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);
                                DataTable srchdt = Query.ShowResult.FetchDataTable("SELECT [SaleLink] FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Purchase/invoice'");
                                if (srchdt != null)
                                {
                                    if (srchdt.Rows.Count == 0)
                                    {
                                        file = txtDate.Text.Trim() + "_Purchases_Invoices" + Path.GetExtension(fileName);
                                    }
                                    else
                                    {
                                        file = txtDate.Text.Trim() + "_Purchases_Invoices" + (srchdt.Rows.Count + 1) + Path.GetExtension(fileName);
                                    }
                                    srchdt.Dispose(); srchdt.Clear(); srchdt = null;
                                }
                                //file = "INVSL" + DateTime.Now.ToString("yyMMddhhmmss") + "_" + fileName;
                                filePath = Path.Combine(Server.MapPath("/FileUpload/".Trim()), file);
                                if (File.Exists(filePath))
                                    File.Delete(filePath);
                                fu.PostedFile.SaveAs(filePath);
                                Query.ShowResult.DMLanguage("INSERT INTO [tbl_EODFile]([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate]) VALUES('Purchase/invoice','" + file + "','" + imgName + "','" + txtDesc.Text.Trim().Replace("'", "''") + "','" + Session["EId"].ToString() + "','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + txtDate.Text + "')");
                                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Purchase/invoice'");
                                if (srch != null)
                                {
                                    gvInv.DataSource = srch;
                                    gvInv.DataBind();
                                    srch.Dispose(); srch.Clear(); srch = null;
                                }
                                //lblMsg.Text = "File Attached!!";
                                Session["imagename"] = file;
                            }
                        }
                    }
                }
            }
            else
            {
                //lblMsg.Text = "Please Browse the File...!";
            }
        }

        void gvbind()
        {
            DataTable srch = null;
            DataTable table;
            table = MakeNamesTableAttach();
            DataRow row;
            row = table.NewRow();
            row["SaleLink"] = "";
            row["PhysicalName"] = "";
            row["Description"] = "";
            row["SaleType"] = "";
            table.Rows.Add(row);

            srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [InitBy]='" + Session["EId"].ToString() + "' And [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Purchase/invoice'");
            if (srch != null)
            {
                if (srch.Rows.Count > 0)
                {
                    gvInv.DataSource = srch;
                    gvInv.DataBind();
                }
                else
                {
                    gvInv.DataSource = table;
                    gvInv.DataBind();
                }
                srch.Dispose(); srch.Clear(); srch = null;
            }
        }
        private DataTable MakeNamesTableAttach()
        {
            DataTable namesTable = new DataTable("Names");

            DataColumn SaleLink = new DataColumn();
            SaleLink.DataType = System.Type.GetType("System.String");
            SaleLink.ColumnName = "SaleLink";
            namesTable.Columns.Add(SaleLink);

            DataColumn PhysicalName = new DataColumn();
            PhysicalName.DataType = System.Type.GetType("System.String");
            PhysicalName.ColumnName = "PhysicalName";
            namesTable.Columns.Add(PhysicalName);

            DataColumn Description = new DataColumn();
            Description.DataType = System.Type.GetType("System.String");
            Description.ColumnName = "Description";
            namesTable.Columns.Add(Description);
            //namesTable.Columns["BudgetHeadid"].Unique = true;


            DataColumn SaleType = new DataColumn();
            SaleType.DataType = System.Type.GetType("System.String");
            SaleType.ColumnName = "SaleType";
            namesTable.Columns.Add(SaleType);

            DataColumn SurveyShift = new DataColumn();
            SurveyShift.DataType = System.Type.GetType("System.String");
            SurveyShift.ColumnName = "SurveyShift";
            namesTable.Columns.Add(SurveyShift);

            DataColumn srno = new DataColumn();
            srno.DataType = System.Type.GetType("System.Int32");
            srno.ColumnName = "srno";
            srno.AutoIncrement = true;
            srno.AutoIncrementSeed = 1;
            srno.AutoIncrementStep = 1;
            namesTable.Columns.Add(srno);


            return namesTable;
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (gvVendorItem != null)
            {
                if (gvVendorItem.Rows.Count > 0)
                {
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Invoice Details...!');", true);
                    return;
                }
                if (gvInv.Rows.Count > 0)
                {
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Attach the Document...!');", true);
                    return;
                }
                if (txtDate.Text.Trim() != "" && txtDlvDocNo.Text.Trim() != "" && txtDlvDate.Text.Trim() != "" && ddlCheckedBy.SelectedIndex > 0 && ddlVerifiedBy.SelectedIndex > 0)
                {
                    contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                    contran.Open();
                    SqlTransaction tran = contran.BeginTransaction("mytran");
                    try
                    {

                        sql = "";
                        sql = "INSERT INTO [tbl_EODCashOut]([SaleDocId],[SaleDocDate],[InvNo],[InvDate],[Vendor],[SaleType],[PayBy],[CashPaid],[PayOut],[InitiateBy],[InitiateDate],[InitiateComment],[App1],[App2],[App3],[App4],[App5],[Status],[CompId],[SiteId],[CheckedBy],[VerifiedBy]) VALUES('" + txtDlvDocNo.Text + "','" + txtDlvDate.Text.Trim() + "','" + txtDlvDocNo.Text + "','" + txtDlvDate.Text + "','','CP_Direct','','0','0','" + Session["EId"].ToString() + "','" + DateTime.Now + "','','2','3','4','0','0','0','" + Session["VId"].ToString() + "','" + Session["SId"].ToString() + "','" + ddlCheckedBy.SelectedValue + "','" + ddlVerifiedBy.SelectedValue + "')";
                        cmd = new SqlCommand(sql, contran);
                        cmd.Transaction = tran;
                        cmd.ExecuteNonQuery();
                        foreach(GridViewRow rw in gvVendorItem.Rows)
                        {
                            Label lblVendorGv=(Label)rw.FindControl("lblVendorGv");
                            Label lblInvNo=(Label)rw.FindControl("lblInvNo");
                            Label lblInvDate=(Label)rw.FindControl("lblInvDate");
                            Label lblInvType=(Label)rw.FindControl("lblInvType");
                            Label lblQty=(Label)rw.FindControl("lblQty");
                            Label lblAmt=(Label)rw.FindControl("lblAmt");
                            Label lblGST=(Label)rw.FindControl("lblGST");
                            Label lblTotal=(Label)rw.FindControl("lblTotal");
                            Label lblShortQty=(Label)rw.FindControl("lblShortQty");

                        sql = "";
                        sql = "INSERT INTO [tbl_EODCashPayoutdetail]([SaleDocId],[SaleDocDate],[SaleType],[Item],[Qty],[Amount],[GST],[InvNo],[CashPO],[Vendor],[TDate],[InvDate],[ShortQty]) VALUES('" + txtDlvDocNo.Text + "','" + txtDlvDate.Text.Trim() + "','CP_Direct','','" + lblQty.Text + "','" + lblAmt.Text + "','" + lblGST.Text + "','" + lblInvNo.Text + "','0','" + lblVendorGv.Text + "','" + DateTime.Now + "','" + lblInvDate.Text + "','" + lblShortQty.Text + "')";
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
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Document Date,Verified By And Checked By...!');", true);
                    return;
                }
            }
            else
            {
                //gv NULL
            }
        }
    }
}