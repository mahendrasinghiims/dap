using Data_Access;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class CreditCard : System.Web.UI.Page
    {
        DataTable ConsoTable = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //Query.FillDDNon(ddlCompany, "SELECT PayrollCompanyId,PayrollCompanyName  FROM tbl_PayrollCompany", "PayrollCompanyName", "PayrollCompanyId");
                //ddlCompany.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlBank, "SELECT [BankId],[BankName] FROM [tbl_CreditCardBank] ORDER BY [BankName]", "BankName", "BankId");
                ddlBank.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlformat, "SELECT UploadID,UploadFormat FROM tbl_UploadFormat ORDER BY UploadFormat", "UploadFormat", "UploadID");
                ddlformat.Items.Insert(0, new ListItem("---Select---", "0"));
                //Query.FillDDNon(ddlSite, "EXEC usp_GetSiteByCompanyID '0'", "SiteName", "SiteCode");
                //ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));


                //if (Session["CId"] != null && Session["SId"] != null)
                //{
                //    //ddlCompany.SelectedValue = Session["CId"].ToString();
                //    ddlSite.SelectedValue = Session["SId"].ToString();
                //}
                //else
                //{
                //    //ddlCompany.SelectedIndex = 0;
                //    ddlSite.SelectedIndex = 0;
                //}
                bindSite();
                BindGridview();
            }
        }
        private void bindSite()
        {
            DataTable siteData = Query.ShowResult.FetchDataTable("EXEC usp_GetSiteByCompanyID '0'");
            chkSiteList.DataSource = siteData;
            chkSiteList.DataTextField = "SiteName";
            chkSiteList.DataValueField = "SiteCode";
            chkSiteList.DataBind();
        }
        private void BindGridview()
        {
            int status = 0;
            string siteCode = "";
            if (rbActive.Checked)
            {
                status = 1;
            }
            if (rbInActive.Checked)
            {
                status = 0;
            }
            //if (ddlSite.SelectedValue == "0")
            //{
            //    ConsoTable = Query.ShowResult.FetchDataTable("SELECT [SNo],[dbo].[udf_Comp]([Companuy]) AS [CompanuyNm],[Companuy],[dbo].[udf_Site]([SiteId]) AS [SiteId],[SiteId] AS [SiteIds],[CrCardNm],[CrCardNo],[Bank],[CreateDt],[ExpDate],[SCode],CASE WHEN [CardStatus]=0 then 'InActive' ELSE 'Active' END CardStatus,[Particular] FROM [CreditCardMaster] WHERE CardStatus='" + status + "'");
            //}
            //else
            //{
                ConsoTable = Query.ShowResult.FetchDataTable("SELECT CM.[SNo],[dbo].[udf_Comp](CM.[Companuy]) AS [CompanuyNm],CM.[Companuy],[dbo].[udf_Site](CM.[SiteId]) AS [SiteId],CM.[SiteId] AS [SiteIds],CM.[CrCardNm],CM.[CrCardNo],CM.[Bank],CM.[CreateDt],CM.[ExpDate],CM.[SCode],CASE WHEN CM.[CardStatus]=0 then 'InActive' ELSE 'Active' END CardStatus,CM.[Particular],ISNULL(CM.[UploadID],0) AS [UploadID],ISNULL(UF.[UploadFormat],'') AS [UploadFormat] FROM [CreditCardMaster] CM LEFT JOIN [tbl_UploadFormat] UF ON CM.[UploadID]=UF.[UploadID] WHERE CM.CardStatus='" + status + "'");
            //}
            if (ConsoTable != null && ConsoTable.Rows.Count > 0)
            {
                GridView1.DataSource = ConsoTable;
                GridView1.DataBind();
                if (Session["mRoleID"] != null)
                {
                    if (Session["mRoleID"].ToString() != "5")
                    {
                        foreach (GridViewRow rw in GridView1.Rows)
                        {
                            Label lblCrCardStatus = (Label)rw.FindControl("lblCrCardStatus");
                            HiddenField hfgStatus = (HiddenField)rw.FindControl("hfgStatus");
                            Label lblExpDt = (Label)rw.FindControl("lblExpDt");
                            Label lblSCode = (Label)rw.FindControl("lblSCode");
                            lblExpDt.Text = "************";
                            lblSCode.Text = "************";
                            if (hfgStatus.Value == "1")
                            {
                                lblCrCardStatus.Text = "Active";
                            }
                            else
                            {
                                lblCrCardStatus.Text = "Inactive";
                            }
                        }
                    }
                }

            }
            else
            {
                GridView1.DataSource = GridView1.EmptyDataText;
                GridView1.DataBind();
            }
        }
        private void FillSite(string creditCardNo)
        {
            // Get all site mappings for the given credit card number
            ConsoTable = Query.ShowResult.FetchDataTable("SELECT SiteId FROM tbl_SiteCreditCardMapping WHERE CreditCardNo = '" + creditCardNo + "'");

            if (ConsoTable != null && ConsoTable.Rows.Count > 0)
            {
                // Loop through all items in the checkbox list
                foreach (ListItem item in chkSiteList.Items)
                {
                    // Set checked = true if the item's value (SiteId) exists in the fetched mapping table
                    DataRow[] matchedRows = ConsoTable.Select("SiteId = '" + item.Value + "'");
                    item.Selected = matchedRows.Length > 0;
                }
            }
            else
            {
                // If no mapping found, make sure no item is selected
                foreach (ListItem item in chkSiteList.Items)
                {
                    item.Selected = false;
                }
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (ddlBank.SelectedIndex > 0 && txtCreditNm.Text.Trim() != "" && txtCreditNo.Text.Trim() != "")
            {
                int status = 0;
                if (rbActive.Checked)
                {
                    status = 1;
                }
                if (rbInActive.Checked)
                {
                    status = 0;
                }
                if (Query.ShowResult.DMLanguage("INSERT INTO [CreditCardMaster]([SiteId],[CrCardNm],[CrCardNo],[Bank],[CreateDt],[ExpDate],[SCode],[CardStatus],[Particular],[UploadID]) " +
                    "VALUES('0','" + txtCreditNm.Text.Trim() + "','" + txtCreditNo.Text.Trim() + "','" + ddlBank.SelectedValue + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + txtEDate.Text + "','" + txtSecurityNo.Text.Trim() + "'," + status + ",'" + txtParticular.Text + "'," + SelectedUploadId() + ")"))
                {
                    foreach (ListItem item in chkSiteList.Items)
                    {
                        if (item.Selected)
                            Query.ShowResult.DMLanguage("INSERT INTO tbl_SiteCreditCardMapping (CreditCardNo, SiteId) VALUES ('" + txtCreditNo.Text + "', '" + item.Value + "')");

                    }
                    bindSite();
                    BindGridview();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Create Successfully.');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Submit.');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Mandatory Fields.');", true);
            }
        }

        [System.Web.Services.WebMethod]
        public static string DelCrCard(string eid)
        {
            DataTable ConsoTable1 = Query.ShowResult.FetchDataTable("SELECT VoucherNo FROM [CreditCardExp] WHERE [CrCardSNo]='" + eid + "'");
            if (ConsoTable1 != null)
            {
                if (ConsoTable1.Rows.Count > 0)
                {

                }
                else
                {
                    Query.ShowResult.DMLanguage("DELETE FROM [CreditCardMaster] WHERE [SNo]='" + eid + "'");
                }
                ConsoTable1.Clear();
                ConsoTable1.Dispose();
            }
            //CrCardSNo
            //string[] _employeeId = eid.Split('|');
            DataTable dt = new DataTable();
            string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(CS))
            {
                //SqlCommand cmd = new SqlCommand("spGetAllEmployee", con);
                //cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                StringBuilder strBuilder = new StringBuilder();
                strBuilder.Append("SELECT * FROM [CreditCardMaster]");
                string sqlQuery = strBuilder.ToString();
                using (SqlCommand command = new SqlCommand(sqlQuery, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    da.Fill(dt);
                }
            }
            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            Dictionary<string, object> childRow;
            foreach (DataRow row in dt.Rows)
            {
                childRow = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    childRow.Add(col.ColumnName.Trim(), row[col].ToString().Trim());
                }
                parentRow.Add(childRow);
            }
            return jsSerializer.Serialize(parentRow);
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //ddlSite.SelectedValue = (GridView1.SelectedRow.FindControl("hfgSite") as HiddenField).Value;
            Query.FillDDNon(ddlBank, "SELECT [BankId],[BankName] FROM [tbl_CreditCardBank] ORDER BY [BankName]", "BankName", "BankId");
            ddlBank.Items.Insert(0, new ListItem("---Select---", "0"));
            hfSNo.Value = (GridView1.SelectedRow.FindControl("hfgSNo") as HiddenField).Value;
            string hfStatus = (GridView1.SelectedRow.FindControl("hfgStatus") as HiddenField).Value;
            if (hfStatus == "Active")
            {
                rbActive.Checked = true;
                rbInActive.Checked = false;
            }
            else
            {
                rbActive.Checked = false;
                rbInActive.Checked = true;
            }
            txtCreditNm.Text = (GridView1.SelectedRow.FindControl("lblCrCardNm") as Label).Text;
            txtCreditNo.Text = (GridView1.SelectedRow.FindControl("lblCrCardNo") as Label).Text;
            string dateText = (GridView1.SelectedRow.FindControl("hfgExpDt") as HiddenField)?.Value;
            if (string.IsNullOrWhiteSpace(dateText))
                dateText = (GridView1.SelectedRow.FindControl("lblExpDt") as Label)?.Text;
            txtSecurityNo.Text = (GridView1.SelectedRow.FindControl("lblSCode") as Label).Text;
            txtParticular.Text = (GridView1.SelectedRow.FindControl("lblParticular") as Label).Text;
            txtEDate.Text = TryParseExpiryDate(dateText, out DateTime expDate)
                ? expDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture)
                : string.Empty;
            disText();
            FillSite(txtCreditNo.Text);
            string bankValue = (GridView1.SelectedRow.FindControl("hfgBank") as HiddenField)?.Value;

            if (!string.IsNullOrEmpty(bankValue) &&
                ddlBank.Items.FindByValue(bankValue) != null)
            {
                ddlBank.SelectedValue = bankValue;
            }
            else
            {
                // Handle invalid value
                ddlBank.SelectedIndex = 0; // Optional
            }
            string uploadValue = (GridView1.SelectedRow.FindControl("hfgUploadID") as HiddenField)?.Value;
            if (!string.IsNullOrEmpty(uploadValue) &&
                ddlformat.Items.FindByValue(uploadValue) != null)
            {
                ddlformat.SelectedValue = uploadValue;
            }
            else
            {
                ddlformat.SelectedIndex = 0;
            }
            //ddlBank.SelectedValue = (GridView1.SelectedRow.FindControl("hfgBank") as HiddenField).Value;
            btnSubmit.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDelete.Style["display"] = "inline-block";

        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if ( ddlBank.SelectedIndex > 0 && txtCreditNm.Text.Trim() != "" && txtCreditNo.Text.Trim() != "")
            {
                DataTable ConsoTable1 = Query.ShowResult.FetchDataTable("SELECT VoucherNo FROM [CreditCardExp] WHERE [CrCardSNo]='" + hfSNo.Value + "'");
                if (ConsoTable1 != null)
                {
                    if (ConsoTable1.Rows.Count > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Records Are Found In Credit Card Expense, So Couldnot Be Deleted...!');", true);
                    }
                    else
                    {
                        Query.ShowResult.DMLanguage("DELETE FROM [CreditCardMaster] WHERE [SNo]='" + hfSNo.Value + "'");
                        Query.ShowResult.DMLanguage("DELETE FROM [tbl_SiteCreditCardMapping] WHERE [CreditCardNo]='" + txtCreditNo.Text + "'");
                        BindGridview();
                        enbText(); clearText();
                        btnSubmit.Style["display"] = "inline-block";
                        btnUpdate.Style["display"] = "none";
                        btnDelete.Style["display"] = "none";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully.');", true);
                    }
                    ConsoTable1.Clear();
                    ConsoTable1.Dispose();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Mandatory Fields.');", true);
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (ddlBank.SelectedIndex > 0 && txtCreditNm.Text.Trim() != "" && txtCreditNo.Text.Trim() != "")
            {
                string expDateSql = "NULL";
                if (!string.IsNullOrWhiteSpace(txtEDate.Text))
                {
                    if (!TryParseExpiryDate(txtEDate.Text, out DateTime expDate))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter a valid expiry date.');", true);
                        return;
                    }
                    expDateSql = "'" + expDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "'";
                }
                if (rbActive.Checked)
                {
                    Query.ShowResult.DMLanguage("UPDATE [CreditCardMaster] SET [CardStatus]=1,[Particular]='" + txtParticular.Text + "',ExpDate=" + expDateSql + ",Bank='" +ddlBank.SelectedValue+"',UploadID=" + SelectedUploadId() + " WHERE [SNo]='" + hfSNo.Value + "'");
                }
                else
                {
                    Query.ShowResult.DMLanguage("UPDATE [CreditCardMaster] SET [CardStatus]=0,[Particular]='" + txtParticular.Text + "',ExpDate=" + expDateSql + ",Bank='" + ddlBank.SelectedValue + "',UploadID=" + SelectedUploadId() + " WHERE [SNo]='" + hfSNo.Value + "'");
                }
                Query.ShowResult.DMLanguage("DELETE FROM [tbl_SiteCreditCardMapping] WHERE [CreditCardNo]='" + txtCreditNo.Text + "'");
                foreach (ListItem item in chkSiteList.Items)
                {
                    if (item.Selected)
                        Query.ShowResult.DMLanguage("INSERT INTO tbl_SiteCreditCardMapping (CreditCardNo, SiteId) VALUES ('" + txtCreditNo.Text + "', '" + item.Value + "')");

                }
                bindSite();
                BindGridview();
                enbText(); clearText();
                btnSubmit.Style["display"] = "inline-block";
                btnUpdate.Style["display"] = "none";
                btnDelete.Style["display"] = "none";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Update Successfully.');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Mandatory Fields.');", true);
            }
        }
        public void disText()
        {
            //ddlCompany.Enabled = false;
            //ddlSite.Enabled = false;
            //ddlBank.Enabled = false;

            txtCreditNm.ReadOnly = true;
            txtCreditNo.ReadOnly = true;
            //txtEDate.ReadOnly = true;
            //txtSecurityNo.ReadOnly = true;
        }
        public void enbText()
        {
            //ddlCompany.Enabled = true;
            //ddlSite.Enabled = true;
            //ddlBank.Enabled = true;
            //txtCreditNm.ReadOnly = false;
            //txtCreditNo.ReadOnly = false;
            //txtEDate.ReadOnly = false;
            //txtSecurityNo.ReadOnly = false;
        }
        public void clearText()
        {
            ddlBank.SelectedIndex = 0;
            if (ddlformat.Items.Count > 0)
                ddlformat.SelectedIndex = 0;
            txtCreditNm.Text = "";
            txtCreditNo.Text = "";
            txtEDate.Text = "";
            txtSecurityNo.Text = "";
            rbActive.Checked = true;
            rbInActive.Checked = false;
            bindSite();
        }

        //protected void ddlCompany_SelectedIndexChanged(object sender, EventArgs e)
        //{

        //    DataTable siteData = Query.ShowResult.FetchDataTable("EXEC usp_GetSiteByCompanyID '" + ddlCompany.SelectedValue + "'");
        //    chkSiteList.DataSource = siteData;
        //    chkSiteList.DataTextField = "SiteName";
        //    chkSiteList.DataValueField = "SiteCode";
        //    chkSiteList.DataBind();
        //    BindGridview();
        //}

        //protected void ddlSite_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    BindGridview();
        //    Query.FillDDNon(ddlBank, "SELECT [BankId],[BankName] FROM [tbl_CreditCardBank] where siteid='" + ddlSite.SelectedValue + "' ORDER BY [BankName]", "BankName", "BankId");
        //    ddlBank.Items.Insert(0, new ListItem("---Select---", "0"));
        //}


        protected void rbActive_CheckedChanged(object sender, EventArgs e)
        {
            BindGridview();
        }

        protected void rbInActive_CheckedChanged(object sender, EventArgs e)
        {
            BindGridview();
        }

        private string SelectedUploadId()
        {
            if (ddlformat.SelectedIndex > 0 && int.TryParse(ddlformat.SelectedValue, out int uploadId))
                return uploadId.ToString();
            return "0";
        }

        private static readonly string[] ExpiryDateFormats =
        {
            "dd-MMM-yyyy",
            "d-MMM-yyyy",
            "dd-MMMM-yyyy",
            "d-MMMM-yyyy",
            "dd/MM/yyyy",
            "d/M/yyyy",
            "dd-MM-yyyy",
            "d-M-yyyy",
            "MM/dd/yyyy",
            "M/d/yyyy",
            "yyyy-MM-dd",
            "yyyy/MM/dd",
            "dd/MM/yyyy HH:mm:ss",
            "dd/MM/yyyy hh:mm:ss tt",
            "dd/MM/yyyy h:mm:ss tt",
            "dd-MM-yyyy HH:mm:ss",
            "dd-MM-yyyy hh:mm:ss tt",
            "dd-MM-yyyy h:mm:ss tt",
            "M/d/yyyy h:mm:ss tt",
            "M/d/yyyy hh:mm:ss tt",
            "MM/dd/yyyy h:mm:ss tt",
            "MM/dd/yyyy hh:mm:ss tt",
            "yyyy-MM-dd HH:mm:ss",
            "yyyy-MM-dd hh:mm:ss tt",
            "dd MMM yyyy",
            "d MMM yyyy",
            "dd MMM yyyy HH:mm:ss",
            "dd MMM yyyy hh:mm:ss tt"
        };

        private static bool TryParseExpiryDate(string raw, out DateTime date)
        {
            date = default(DateTime);
            if (string.IsNullOrWhiteSpace(raw) || raw.IndexOf('*') >= 0)
                return false;

            string trimmed = raw.Trim();
            if (DateTime.TryParseExact(trimmed, ExpiryDateFormats, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out date))
                return true;
            if (DateTime.TryParseExact(trimmed, ExpiryDateFormats, CultureInfo.CurrentCulture, DateTimeStyles.AllowWhiteSpaces, out date))
                return true;
            if (DateTime.TryParse(trimmed, CultureInfo.CurrentCulture, DateTimeStyles.AllowWhiteSpaces, out date))
                return true;
            return DateTime.TryParse(trimmed, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out date);
        }
    }
}