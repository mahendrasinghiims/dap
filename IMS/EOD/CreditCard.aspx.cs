using Data_Access;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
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
                Query.FillDDNon(ddlCompany, "SELECT PayrollCompanyId,PayrollCompanyName  FROM tbl_PayrollCompany", "PayrollCompanyName", "PayrollCompanyId");
                ddlCompany.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlBank, "SELECT [BankId],[BankName] FROM [tbl_Bank] WHERE [SiteId]='" + Session["SId"].ToString() + "' ORDER BY [BankName]", "BankName", "BankName");
                ddlBank.Items.Insert(0, new ListItem("---Select---", "0"));
                if (Session["CId"] != null && Session["SId"] != null)
                {
                    ddlCompany.SelectedValue = Session["CId"].ToString();
                    ddlSite.SelectedValue = Session["SId"].ToString();
                }
                else
                {
                    ddlCompany.SelectedIndex = 0;
                    ddlSite.SelectedIndex = 0;
                }
                BindGridview();
            }
        }
        private void BindGridview()
        {
            ConsoTable = Query.ShowResult.FetchDataTable("SELECT [SNo],[dbo].[udf_Comp]([Companuy]) AS [CompanuyNm],[Companuy],[dbo].[udf_Site]([SiteId]) AS [SiteId],[SiteId] AS [SiteIds],[CrCardNm],[CrCardNo],[Bank],[CreateDt],[ExpDate],[SCode],[CardStatus],[Particular] FROM [CreditCardMaster] WHERE Companuy='" + ddlCompany.SelectedValue + "' AND SiteId='" + ddlSite.SelectedValue + "'");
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
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (ddlCompany.SelectedIndex > 0 && ddlSite.SelectedIndex > 0 && ddlBank.SelectedIndex > 0 && txtCreditNm.Text.Trim() != "" && txtCreditNo.Text.Trim() != "")
            {
                //if (rbActive.Checked)
                //{
                //    if (Query.ShowResult.DMLanguage("INSERT INTO [CreditCardMaster]([Companuy],[SiteId],[CrCardNm],[CrCardNo],[Bank],[CreateDt],[ExpDate],[SCode],[CardStatus],[Particular]) VALUES('" + ddlCompany.SelectedValue + "','" + ddlSite.SelectedValue + "','" + txtCreditNm.Text.Trim() + "','" + txtCreditNo.Text.Trim() + "','" + ddlBank.SelectedValue + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + txtEDate.Text + "','" + txtSecurityNo.Text.Trim() + "',"+1+",'"+txtParticular.Text+"')"))
                //    {
                //        BindGridview();
                //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Create Successfully.');", true);
                //    }
                //    else
                //    {
                //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Submit.');", true);
                //        return;
                //    }
                //}
                //else
                //{
                //    if (Query.ShowResult.DMLanguage("INSERT INTO [CreditCardMaster]([Companuy],[SiteId],[CrCardNm],[CrCardNo],[Bank],[CreateDt],[ExpDate],[SCode],[CardStatus],[Particular]) VALUES('" + ddlCompany.SelectedValue + "','" + ddlSite.SelectedValue + "','" + txtCreditNm.Text.Trim() + "','" + txtCreditNo.Text.Trim() + "','" + ddlBank.SelectedValue + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + txtEDate.Text + "','" + txtSecurityNo.Text.Trim() + "',"+0+",'"+txtParticular.Text+"')"))
                //    {
                //        BindGridview();
                //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Create Successfully.');", true);
                //    }
                //    else
                //    {
                //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Submit.');", true);
                //        return;
                //    }
                //}
                if (Query.ShowResult.DMLanguage("INSERT INTO [CreditCardMaster]([Companuy],[SiteId],[CrCardNm],[CrCardNo],[Bank],[CreateDt],[ExpDate],[SCode],[CardStatus],[Particular]) VALUES('" + ddlCompany.SelectedValue + "','" + ddlSite.SelectedValue + "','" + txtCreditNm.Text.Trim() + "','" + txtCreditNo.Text.Trim() + "','" + ddlBank.SelectedValue + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + txtEDate.Text + "','" + txtSecurityNo.Text.Trim() + "'," + 0 + ",'" + txtParticular.Text + "')"))
                {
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
            ddlCompany.SelectedValue = (GridView1.SelectedRow.FindControl("hfgComp") as HiddenField).Value;
            ddlSite.SelectedValue = (GridView1.SelectedRow.FindControl("hfgSite") as HiddenField).Value;
            Query.FillDDNon(ddlBank, "SELECT [BankId],[BankName] FROM [tbl_Bank] WHERE [SiteId]='" + ddlSite.SelectedValue + "' ORDER BY [BankName]", "BankName", "BankName");
            ddlBank.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlBank.SelectedValue = (GridView1.SelectedRow.FindControl("hfgBank") as HiddenField).Value;
            hfSNo.Value = (GridView1.SelectedRow.FindControl("hfgSNo") as HiddenField).Value;
            string hfStatus = (GridView1.SelectedRow.FindControl("hfgStatus") as HiddenField).Value;
            //if (hfStatus == "1")
            //{
            //    rbActive.Checked = true;
            //    rbInActive.Checked = false;
            //}
            //else
            //{
            //    rbActive.Checked = false;
            //    rbInActive.Checked = true;
            //}                
            txtCreditNm.Text = (GridView1.SelectedRow.FindControl("lblCrCardNm") as Label).Text;
            txtCreditNo.Text = (GridView1.SelectedRow.FindControl("lblCrCardNo") as Label).Text;
            txtEDate.Text = (GridView1.SelectedRow.FindControl("lblExpDt") as Label).Text.Replace(" ", "-");
            txtSecurityNo.Text = (GridView1.SelectedRow.FindControl("lblSCode") as Label).Text;
            txtParticular.Text = (GridView1.SelectedRow.FindControl("lblParticular") as Label).Text;
            disText();
            btnSubmit.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDelete.Style["display"] = "inline-block";

        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (ddlCompany.SelectedIndex > 0 && ddlSite.SelectedIndex > 0 && ddlBank.SelectedIndex > 0 && txtCreditNm.Text.Trim() != "" && txtCreditNo.Text.Trim() != "")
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
            if (ddlCompany.SelectedIndex > 0 && ddlSite.SelectedIndex > 0 && ddlBank.SelectedIndex > 0 && txtCreditNm.Text.Trim() != "" && txtCreditNo.Text.Trim() != "")
            {
                //if (rbActive.Checked)
                //{
                //    Query.ShowResult.DMLanguage("UPDATE [CreditCardMaster] SET [CardStatus]=1,[Particular]='"+txtParticular.Text+"' WHERE [SNo]='" + hfSNo.Value+"'");
                //}
                //else
                //{
                //    Query.ShowResult.DMLanguage("UPDATE [CreditCardMaster] SET [CardStatus]=0,[Particular]='"+txtParticular.Text+"' WHERE [SNo]='" + hfSNo.Value + "'");
                //}
                BindGridview();
                enbText(); clearText();
                btnSubmit.Style["display"] = "inline-block";
                btnUpdate.Style["display"] = "none";
                btnDelete.Style["display"] = "none";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Update Successfully.');", true);

                //DataTable ConsoTable1 = Query.ShowResult.FetchDataTable("SELECT VoucherNo FROM [CreditCardExp] WHERE [CrCardSNo]='" + hfSNo.Value + "'");
                //if (ConsoTable1 != null)
                //{
                //    if (ConsoTable1.Rows.Count > 0)
                //    {
                //        if (rbActive.Checked)
                //        {
                //            Query.ShowResult.DMLanguage("UPDATE [CreditCardMaster] SET [CrCardNm]='" + txtCreditNm.Text + "',[CrCardNo]='" + txtCreditNo.Text + "',[ExpDate]='" + txtEDate.Text + "',[SCode]='" + txtSecurityNo.Text + "',[CardStatus]=1 WHERE [SNo]='" + hfSNo.Value + "'");
                //            BindGridview();
                //            btnSubmit.Style["display"] = "inline-block";
                //            btnUpdate.Style["display"] = "none";
                //            btnDelete.Style["display"] = "none";
                //            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Update Successfully.');", true);
                //        }
                //        else
                //        {
                //            Query.ShowResult.DMLanguage("UPDATE [CreditCardMaster] SET [CrCardNm]='" + txtCreditNm.Text + "',[CrCardNo]='" + txtCreditNo.Text + "',[ExpDate]='" + txtEDate.Text + "',[SCode]='" + txtSecurityNo.Text + "',[CardStatus]=0 WHERE [SNo]='" + hfSNo.Value + "'");

                //            BindGridview();
                //            btnSubmit.Style["display"] = "inline-block";
                //            btnUpdate.Style["display"] = "none";
                //            btnDelete.Style["display"] = "none";
                //            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Update Successfully.');", true);
                //        }
                //    }
                //    else
                //    {
                //        if (rbActive.Checked) {
                //            Query.ShowResult.DMLanguage("UPDATE [CreditCardMaster] SET [ExpDate]='"+txtEDate.Text+"',[SCode]='"+txtSecurityNo.Text+"',[CardStatus]=1");
                //        }
                //        else
                //        {
                //            Query.ShowResult.DMLanguage("UPDATE [CreditCardMaster] SET [ExpDate]='" + txtEDate.Text + "',[SCode]='" + txtSecurityNo.Text + "',[CardStatus]=0");
                //        }
                //        BindGridview();
                //        btnSubmit.Style["display"] = "inline-block";
                //        btnUpdate.Style["display"] = "none";
                //        btnDelete.Style["display"] = "none";
                //        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Update Successfully.');", true);
                //    }
                //    ConsoTable1.Clear();
                //    ConsoTable1.Dispose();
                //}
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Mandatory Fields.');", true);
            }

        }
        //protected void ddlCompany_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (ddlCompany.SelectedIndex > 0)
        //    {

        //    }
        //}
        public void disText()
        {
            ddlCompany.Enabled = false;
            ddlSite.Enabled = false;
            ddlBank.Enabled = false;

            txtCreditNm.ReadOnly = true;
            txtCreditNo.ReadOnly = true;
            txtEDate.ReadOnly = true;
            txtSecurityNo.ReadOnly = true;
        }
        public void enbText()
        {
            ddlCompany.Enabled = true;
            ddlSite.Enabled = true;
            ddlBank.Enabled = true;
            txtCreditNm.ReadOnly = false;
            txtCreditNo.ReadOnly = false;
            txtEDate.ReadOnly = false;
            txtSecurityNo.ReadOnly = false;
        }
        public void clearText()
        {
            ddlBank.SelectedIndex = 0;
            txtCreditNm.Text = "";
            txtCreditNo.Text = "";
            txtEDate.Text = "";
            txtSecurityNo.Text = "";
            //rbActive.Checked = true;
            //rbInActive.Checked = false;
        }

        protected void ddlCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            Query.FillDDNon(ddlSite, "EXEC usp_GetSiteByCompanyID '" + ddlCompany.SelectedValue + "'", "SiteName", "SiteCode");
            ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
        }

        protected void ddlSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGridview();
            Query.FillDDNon(ddlBank, "SELECT [BankId],[BankName] FROM [tbl_Bank] WHERE [SiteId]='" + ddlSite.SelectedValue + "' ORDER BY [BankName]", "BankName", "BankName");
            ddlBank.Items.Insert(0, new ListItem("---Select---", "0"));
        }
    }
}