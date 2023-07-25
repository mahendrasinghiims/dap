using Data_Access;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

namespace IMS.EOD
{
    public partial class CreditCardExp : System.Web.UI.Page
    {
        DataTable dtCard = new DataTable();
        DataTable dtNo = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["EODDt"].ToString() != string.Empty)
                    txtDate.Text = Session["EODDt"].ToString();
                Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                if (Session["SId"].ToString() != string.Empty)
                    ddlSite.SelectedValue = Session["SId"].ToString();
                dtNo = Query.ShowResult.FetchDataTable("SELECT MAX(SNo)+1 AS SNo FROM [CreditCardExp]");
                if (dtNo != null)
                {
                    if (dtNo.Rows.Count > 0)
                    {
                        txtVNo.Text = "BD" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/" + dtNo.Rows[0]["SNo"].ToString();
                    }
                    else
                    {
                        txtVNo.Text = "BD" + Session["VId"].ToString() + "/" + Session["SId"].ToString() + "/" + DateTime.Now.ToString("yyMMdd") + "/1";
                    }
                    dtNo.Clear();
                    dtNo.Dispose();
                }
                if (ddlSite.SelectedIndex > 0)
                {
                    Query.FillDDNon(ddlCrCard, "SELECT [CrCardNm] FROM [CreditCardMaster] WHERE [SiteId]='" + ddlSite.SelectedValue + "' AND [CardStatus]=1 ORDER BY [CrCardNm]", "CrCardNm", "CrCardNm");
                    ddlCrCard.Items.Insert(0, new ListItem("---Select---", "0"));
                    Query.FillDDNon(ddlVendor, "SELECT [VendorCode],[VendorName] FROM [tbl_Vendor] WHERE [SiteId]='" + ddlSite.SelectedValue + "' ORDER BY [VendorName]", "VendorName", "VendorCode");
                    ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
                }
                else
                {
                    ddlCrCard.Items.Clear();
                    ddlCrCard.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlVendor.Items.Clear();
                    ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
                }
                BindGridview();
                //ddlSite.Enabled = false;
            }
        }
        private void BindGridview()
        {
            dtCard = Query.ShowResult.FetchDataTable("SELECT [SNo],[Company],[dbo].[udf_Site]([SiteId]) AS [SiteId],[SiteId] AS [SiteIds],[VoucherNo],CONVERT(VARCHAR(20),[VoucherDate],106) AS [VoucherDate],CONVERT(VARCHAR(20),[TransDate],106) AS [TransDate],[CrCardNm],[CrCardNo],[dbo].[udf_Vendor]([Vendor]) AS [Vendor],[Vendor] AS [Vendors],[VendorDocNo],[TransAmt],[GST],[PST],[NetAmt],[Particular],[CreateDt],[CardStatus],[ReconcileStatus],[EXPLink] FROM [CreditCardExp] WHERE SIteId='" + ddlSite.SelectedValue + "' ");
            if (dtCard != null)
            {
                gvCrCard.DataSource = dtCard;
                gvCrCard.DataBind();
                //if (Session["mRoleID"] != null)
                //{
                //    if (Session["mRoleID"].ToString() != "5")
                //    {
                //        foreach (GridViewRow rw in GridView1.Rows)
                //        {
                //            Label lblExpDt = (Label)rw.FindControl("lblExpDt");
                //            Label lblSCode = (Label)rw.FindControl("lblSCode");
                //            lblExpDt.Text = "************";
                //            lblSCode.Text = "************";
                //        }
                //    }
                //}

            }
            else
            {
                gvCrCard.DataSource = gvCrCard.EmptyDataText;
                gvCrCard.DataBind();
            }
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            if (txtVNo.Text.Trim() != "" && txtDate.Text.Trim() != "" && txtTransDate.Text.Trim() != "" && ddlCrCard.SelectedIndex > 0 && ddlSite.SelectedIndex > 0 && ddlVendor.SelectedIndex > 0 && txtCrCardNo.Text.Trim() != "" && txtTransAmount.Text.Trim() != "" && txtGST.Text.Trim() != "" && txtPST.Text.Trim() != "" && txtNetAmt.Text.Trim() != "")
            {
                DataTable dts = Query.ShowResult.FetchDataTable("SELECT SNo FROM [CreditCardMaster] WHERE [SiteId]='" + ddlSite.SelectedValue + "' AND [CrCardNm]='" + ddlCrCard.SelectedValue + "' AND [CrCardNo]='" + txtCrCardNo.Text + "'");
                if (dts != null && dts.Rows.Count > 0)
                {
                    string filePath = "";
                    string file = "";
                    string fileName = null;
                    if (flUploadImage != null)
                    {
                        if (flUploadImage.PostedFile != null)
                        {
                            if (flUploadImage.PostedFile.FileName != "" && flUploadImage.PostedFile.FileName != null)
                            {
                                string imgType = flUploadImage.PostedFile.ContentType;
                                string imgName = flUploadImage.PostedFile.FileName.ToString();
                                if (imgName != "" && flUploadImage.PostedFile.FileName != null)
                                {
                                    if (imgType.Trim() == "image/jpeg" || imgType.Trim() == "image/jpg" || imgType.Trim() == "image/pjpeg" || imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || imgType.Trim() == "application/vnd.ms-excel" || imgType.Trim() == "application/pdf")//imgType.Trim() == "application/msword" || imgType.Trim() == "text/plain" || 
                                    {
                                        fileName = flUploadImage.PostedFile.FileName.ToString().Substring(flUploadImage.PostedFile.FileName.ToString().LastIndexOf("\\") + 1);

                                        file = (txtVNo.Text).Replace("/", " ") + "_" + fileName;
                                        filePath = Path.Combine(Server.MapPath("/FileUpload/CPayments/".Trim()), file);
                                        if (File.Exists(filePath))
                                            File.Delete(filePath);
                                        flUploadImage.PostedFile.SaveAs(filePath);
                                    }
                                }
                            }
                        }
                    }
                    if (Query.ShowResult.DMLanguage("INSERT INTO [CreditCardExp] ([Company],[SiteId],[VoucherNo],[VoucherDate],[TransDate],[CrCardNm],[CrCardNo],[Vendor],[VendorDocNo],[TransAmt],[GST],[PST],[NetAmt],[Particular],[CreateDt],[CardStatus],[ReconcileStatus],[CrCardSNo],[EXPLink]) VALUES('" + "V001" + "','" + ddlSite.SelectedValue + "','" + txtVNo.Text + "','" + txtDate.Text + "','" + txtTransDate.Text + "','" + ddlCrCard.SelectedValue + "','" + txtCrCardNo.Text + "','" + ddlVendor.SelectedValue + "','" + txtVDocNo.Text + "','" + txtTransAmount.Text + "','" + txtGST.Text + "','" + txtPST.Text + "','" + txtNetAmt.Text + "','" + txtParticular.Text + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "'," + 0 + "," + 0 + ",'" + dts.Rows[0]["SNo"] + "','" + "CPayments/" + file + "')"))
                    {
                        BindGridview();
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Create Successfully.');", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Mandatory Fields.');", true);
                }
            }
        }
        protected void ddlSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSite.SelectedIndex > 0)
            {
                Query.FillDDNon(ddlCrCard, "SELECT [CrCardNm] FROM [CreditCardMaster] WHERE [SiteId]='" + ddlSite.SelectedValue + "' AND [CardStatus]=1 ORDER BY [CrCardNm]", "CrCardNm", "CrCardNm");
                ddlCrCard.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlVendor, "SELECT [VendorCode],[VendorName] FROM [tbl_Vendor] WHERE [SiteId]='" + ddlSite.SelectedValue + "' ORDER BY [VendorName]", "VendorName", "VendorCode");
                ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
            }
            else
            {
                ddlCrCard.Items.Clear();
                ddlCrCard.Items.Insert(0, new ListItem("---Select---", "0"));
                ddlVendor.Items.Clear();
                ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
                txtCrCardNo.Text = "";
            }
        }

        protected void ddlCrCard_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCrCard.SelectedIndex > 0 && ddlSite.SelectedIndex > 0)
            {
                dtCard = Query.ShowResult.FetchDataTable("SELECT [CrCardNo] FROM [CreditCardMaster] WHERE [SiteId]='" + ddlSite.SelectedValue + "' AND [CrCardNm]='" + ddlCrCard.SelectedValue + "'");
                if (dtCard != null)
                {
                    if (dtCard.Rows.Count > 0)
                    {
                        txtCrCardNo.Text = dtCard.Rows[0]["CrCardNo"].ToString();
                    }
                    else
                    {
                        txtCrCardNo.Text = "";
                    }
                }

            }
            else
            {
                txtCrCardNo.Text = "";
            }
        }

        protected void txtTransAmount_TextChanged(object sender, EventArgs e)
        {
            //double trnsAmt = 0.00,GSTAmts=0.00,PSTAmt=0.00;
            if (txtTransAmount.Text.Trim() == "")
            {
                txtTransAmount.Text = "0.00";
            }
            if (txtGST.Text.Trim() == "")
            {
                txtGST.Text = "0.00";
            }
            if (txtPST.Text.Trim() == "")
            {
                txtPST.Text = "0.00";
            }
            txtNetAmt.Text = (Convert.ToDouble(txtTransAmount.Text) + Convert.ToDouble(txtGST.Text) + Convert.ToDouble(txtPST.Text)).ToString("0.00");
        }

        protected void gvCrCard_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlSite.SelectedValue = (gvCrCard.SelectedRow.FindControl("hfgSite") as HiddenField).Value;
            Query.FillDDNon(ddlVendor, "SELECT [VendorCode],[VendorName] FROM [tbl_Vendor] WHERE [SiteId]='" + ddlSite.SelectedValue + "' ORDER BY [VendorName]", "VendorName", "VendorCode");
            ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlVendor.SelectedValue = (gvCrCard.SelectedRow.FindControl("hfgVendor") as HiddenField).Value;
            hfSNo.Value = (gvCrCard.SelectedRow.FindControl("hfgSNo") as HiddenField).Value;
            txtTransDate.Text = (gvCrCard.SelectedRow.FindControl("lblgTransDate") as Label).Text.Replace(" ", "-");
            Query.FillDDNon(ddlCrCard, "SELECT [CrCardNm],[CrCardNm] AS [crCode] FROM [CreditCardMaster] WHERE [SiteId]='" + ddlSite.SelectedValue + "' ORDER BY [CrCardNm]", "CrCardNm", "crCode");
            ddlCrCard.Items.Insert(0, new ListItem("---Select---", "0"));
            ddlCrCard.SelectedValue = (gvCrCard.SelectedRow.FindControl("hfgcrCard") as HiddenField).Value;
            txtCrCardNo.Text = (gvCrCard.SelectedRow.FindControl("lblgCrCardNo") as Label).Text;
            txtVNo.Text = (gvCrCard.SelectedRow.FindControl("hfgVNo") as HiddenField).Value;
            txtDate.Text = (gvCrCard.SelectedRow.FindControl("hfgVDate") as HiddenField).Value.Replace(" ", "-");
            txtVDocNo.Text = (gvCrCard.SelectedRow.FindControl("lblgDocNo") as Label).Text;
            txtTransAmount.Text = (gvCrCard.SelectedRow.FindControl("lblgAmt") as Label).Text;
            txtGST.Text = (gvCrCard.SelectedRow.FindControl("lblgGst") as Label).Text;
            txtPST.Text = (gvCrCard.SelectedRow.FindControl("lblgPst") as Label).Text;
            txtNetAmt.Text = (gvCrCard.SelectedRow.FindControl("lblgNetAmt") as Label).Text;
            txtParticular.Text = (gvCrCard.SelectedRow.FindControl("lblgParticular") as Label).Text;
            btnCreate.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDelete.Style["display"] = "inline-block";
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtVNo.Text.Trim() != "" && txtDate.Text.Trim() != "" && txtTransDate.Text.Trim() != "" && ddlCrCard.SelectedIndex > 0 && ddlSite.SelectedIndex > 0 && ddlVendor.SelectedIndex > 0 && txtCrCardNo.Text.Trim() != "" && txtTransAmount.Text.Trim() != "" && txtGST.Text.Trim() != "" && txtPST.Text.Trim() != "" && txtNetAmt.Text.Trim() != "")
            {
                if (Query.ShowResult.DMLanguage("DELETE FROM [CreditCardExp] WHERE [SNo]='" + hfSNo.Value + "'"))
                {
                    BindGridview();
                    btnCreate.Style["display"] = "inline-block";
                    btnUpdate.Style["display"] = "none";
                    btnDelete.Style["display"] = "none";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully.');", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Mandatory Fields.');", true);
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtVNo.Text.Trim() != "" && txtDate.Text.Trim() != "" && txtTransDate.Text.Trim() != "" && ddlCrCard.SelectedIndex > 0 && ddlSite.SelectedIndex > 0 && ddlVendor.SelectedIndex > 0 && txtCrCardNo.Text.Trim() != "" && txtTransAmount.Text.Trim() != "" && txtGST.Text.Trim() != "" && txtPST.Text.Trim() != "" && txtNetAmt.Text.Trim() != "")
            {
                if (Query.ShowResult.DMLanguage("UPDATE [CreditCardExp] SET [SiteId]='" + ddlSite.SelectedValue + "',[TransDate]='" + txtTransDate.Text + "',[CrCardNm]='" + ddlCrCard.SelectedValue + "',[CrCardNo]='" + txtCrCardNo.Text + "',[Vendor]='" + ddlVendor.SelectedValue + "',[VendorDocNo]='" + txtVDocNo.Text + "',[TransAmt]='" + txtTransAmount.Text + "',[GST]='" + txtGST.Text + "',[PST]='" + txtPST.Text + "',[NetAmt]='" + txtNetAmt.Text + "',[Particular]='" + txtParticular.Text + "' WHERE [SNo]='" + hfSNo.Value + "'"))
                {
                    BindGridview();
                    btnCreate.Style["display"] = "inline-block";
                    btnUpdate.Style["display"] = "none";
                    btnDelete.Style["display"] = "none";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Update Successfully.');", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Enter Mandatory Fields.');", true);
            }

        }
        //[System.Web.Services.WebMethod]
        //public static string GetAmt(double trnsAmt,double GSTAmt,double PSTAmt)
        //{

        //    Query.ShowResult.DMLanguage("DELETE FROM [CreditCardMaster] WHERE [SNo]='" + eid + "'");
        //    //string[] _employeeId = eid.Split('|');
        //    DataTable dt = new DataTable();
        //    string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
        //    using (SqlConnection con = new SqlConnection(CS))
        //    {
        //        //SqlCommand cmd = new SqlCommand("spGetAllEmployee", con);
        //        //cmd.CommandType = CommandType.StoredProcedure;
        //        con.Open();
        //        StringBuilder strBuilder = new StringBuilder();
        //        strBuilder.Append("SELECT * FROM [CreditCardMaster]");
        //        string sqlQuery = strBuilder.ToString();
        //        using (SqlCommand command = new SqlCommand(sqlQuery, con))
        //        {
        //            SqlDataAdapter da = new SqlDataAdapter(command);
        //            da.Fill(dt);
        //        }
        //    }
        //    JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
        //    List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
        //    Dictionary<string, object> childRow;
        //    foreach (DataRow row in dt.Rows)
        //    {
        //        childRow = new Dictionary<string, object>();
        //        foreach (DataColumn col in dt.Columns)
        //        {
        //            childRow.Add(col.ColumnName.Trim(), row[col].ToString().Trim());
        //        }
        //        parentRow.Add(childRow);
        //    }
        //    return jsSerializer.Serialize(parentRow);
        //}
    }
}