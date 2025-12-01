using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using PayrollDataAccess;
using Data_Access;
namespace IMS.EOD
{
    public partial class AttendanceList : System.Web.UI.Page
    {
        DataTable dtAtten = null, srchAtten = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["VId"] != null)
                {
                    //pnlDuty.Visible = false;
                    Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                    Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [VendorId]='" + Session["VId"].ToString() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                    ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlSite.SelectedValue = Session["SId"].ToString();
                    if (Session["EODDt"] != null)
                    {
                        txtDate.Text = Session["EODDt"].ToString();
                    }

                    txtDate_TextChanged(null, null);

                    PayrollQuery.FillDDNon(ddlInsertShift, "EXEC usp_GetShiftList '" + Session["SId"].ToString() + "'", "ShortName", "ShiftId");
                    ddlInsertShift.Items.Insert(0, new ListItem("---Select---", "0"));

                    PayrollQuery.FillDDNon(ddlEmp, "EXEC usp_GetEmployeeSiteAccess '" + Session["SId"].ToString() + "'", "EmpName", "EmpId");
                    ddlEmp.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlSite.Enabled = false;
                    DisableEnable();
                    DisplayContactInfo();
                    txtDateTo.Text = Session["EODDt"].ToString();
                    txtfromdate.Text = Session["EODDt"].ToString();
                    //pnlDuty.Visible = true;
                    //gvbind();
                }
                else
                {
                    Response.Redirect("../default.aspx");
                }
            }
        }
        private void DisplayContactInfo()
        {
            DataTable dt = Query.ShowResult.FetchDataTable("SELECT ID,Name,Email,MobileNo FROM tbl_contactinfo ORDER BY ID DESC");
            if(dt.Rows.Count>0)
            {
                grdContactInfo.DataSource = dt;
                grdContactInfo.DataBind();
            }
        }
        private void DisableEnable()
        {
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetConsolidateStatus '" + txtDate.Text + "','" + Session["SId"].ToString() + "'");
            if (dtCon.Rows[0][0].ToString() != "0")
            {
                if (Session["mRoleID"].ToString() != "8")
                {
                    form.Style["pointer-events"] = "none";
                }
            }
        }

        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            if (txtDate.Text.Trim() != "" && ddlSite.SelectedIndex > 0)
            {
                string[] datestr = txtDate.Text.Split('-');
                switch (datestr[1].ToString())
                {
                    case "Jan":
                        {
                            datestr[1] = "1";
                            break;
                        }
                    case "Feb":
                        {
                            datestr[1] = "2";
                            break;
                        }
                    case "Mar":
                        {
                            datestr[1] = "3";
                            break;
                        }
                    case "Apr":
                        {
                            datestr[1] = "4";
                            break;
                        }
                    case "May":
                        {
                            datestr[1] = "5";
                            break;
                        }
                    case "Jun":
                        {
                            datestr[1] = "6";
                            break;
                        }
                    case "Jul":
                        {
                            datestr[1] = "7";
                            break;
                        }
                    case "Aug":
                        {
                            datestr[1] = "8";
                            break;
                        }
                    case "Sep":
                        {
                            datestr[1] = "9";
                            break;
                        }
                    case "Oct":
                        {
                            datestr[1] = "10";
                            break;
                        }
                    case "Nov":
                        {
                            datestr[1] = "11";
                            break;
                        }
                    case "Dec":
                        {
                            datestr[1] = "12";
                            break;
                        }
                    default:
                        {
                            break;
                        }
                }
                txtDate.Text = txtDate.Text.Trim().Length == 10 ? "0" + txtDate.Text.Trim() : txtDate.Text.Trim();
                //Session["EODDt"] = txtDate.Text.Trim();
                if (Session["mRoleID"].ToString() == "2" || Session["mRoleID"].ToString() == "8")
                {
                    ddlSite.Enabled = true;
                    dtAtten = PayrollQuery.ShowResult.FetchDataTable("EXEC usp_GetEmployeeListForAttendance_v2'" + ddlSite.SelectedValue + "','" + datestr[2].ToString() + "','" + datestr[1].ToString() + "','" + datestr[0].ToString() + "','" + txtDate.Text + "'");
                    srchAtten = PayrollQuery.ShowResult.FetchDataTable("EXEC usp_GetAddedEmployeeListForAttendance_v2'" + ddlSite.SelectedValue + "','" + datestr[2].ToString() + "','" + datestr[1].ToString() + "','" + datestr[0].ToString() + "','" + txtDate.Text + "'");
                    //dtAtten = PayrollQuery.ShowResult.FetchDataTable("SELECT a.SiteId,a.EmpId,[dbo].[udf_Emp](a.EmpId) EmpName,c.ShiftId,[dbo].[udf_Shift] (c.ShiftId) ShiftName,[dbo].[udf_ShiftTime] (c.ShiftId,'" + ddlSite.SelectedValue + "') ShiftTime,CONVERT(varchar(15),CAST(d.[InTime] AS TIME),100) AS[InTime],CONVERT(varchar(15),CAST(d.[OutTime] AS TIME),100) AS[OutTime],d.TotHrs,d.Remark,'" + txtDate.Text + "' AS AttendanceDate FROM[tblSiteAccess] a INNER JOIN [tbl_Employee] b ON a.SiteId=b.SiteId AND a.EmpId= b.EmpId INNER JOIN (SELECT* FROM [tbl_EmpDutyRosterDetail] WHERE [Year]= '" + datestr[2].ToString() + "' AND[Month]= '" + datestr[1].ToString() + "' AND[Day]= '" + datestr[0].ToString() + "' AND SiteId='" + ddlSite.SelectedValue + "' AND (Add_Employee=0 OR Add_Employee IS NULL)) c ON a.EmpId=c.EmpId LEFT OUTER JOIN(SELECT* FROM [tbl_Attendance] where AttendanceDate = '" + txtDate.Text + "' AND SiteId='" + ddlSite.SelectedValue + "')d ON a.EmpId=d.EmpId WHERE b.RoleId NOT IN('1','3') and b.PayrollStatusID=1 and a.EmpId not in(select empid from tbl_EmpRosterDisable where siteid='" + ddlSite.SelectedValue + "' and  [Year]= '" + datestr[2].ToString() + "' AND[Month]= '" + datestr[1].ToString() + "')");
                    //srchAtten = PayrollQuery.ShowResult.FetchDataTable("SELECT a.SiteId,a.EmpId,[dbo].[udf_Emp](a.EmpId) EmpName,c.ShiftId,[dbo].[udf_Shift] (c.ShiftId) ShiftName,[dbo].[udf_ShiftTime] (c.ShiftId,'" + ddlSite.SelectedValue + "') ShiftTime,CONVERT(varchar(15),CAST(d.[InTime] AS TIME),100) AS[InTime],CONVERT(varchar(15),CAST(d.[OutTime] AS TIME),100) AS[OutTime],d.TotHrs,d.Remark,'" + txtDate.Text + "' AS AttendanceDate FROM[tblSiteAccess] a INNER JOIN [tbl_Employee] b ON a.SiteId=b.SiteId AND a.EmpId= b.EmpId INNER JOIN (SELECT* FROM [tbl_EmpDutyRosterDetail] WHERE [Year]= '" + datestr[2].ToString() + "' AND[Month]= '" + datestr[1].ToString() + "' AND[Day]= '" + datestr[0].ToString() + "' AND SiteId='" + ddlSite.SelectedValue + "' AND Add_Employee=1) c ON a.EmpId=c.EmpId LEFT OUTER JOIN(SELECT* FROM [tbl_Attendance] where AttendanceDate = '" + txtDate.Text + "' AND SiteId='"+ ddlSite.SelectedValue + "')d ON a.EmpId=d.EmpId WHERE b.RoleId NOT IN('1','3') and b.PayrollStatusID=1 and a.EmpId not in(select empid from tbl_EmpRosterDisable where siteid='" + ddlSite.SelectedValue + "' and [Year]= '" + datestr[2].ToString() + "' AND[Month]= '" + datestr[1].ToString() + "')");

                }
                else
                {
                    ddlSite.Enabled = false;
                    dtAtten = PayrollQuery.ShowResult.FetchDataTable("SELECT d.sno,a.SiteId,a.EmpId,[dbo].[udf_Emp](a.EmpId) EmpName,c.ShiftId,[dbo].[udf_Shift] (c.ShiftId) ShiftName,[dbo].[udf_ShiftTime] (c.ShiftId,'" + ddlSite.SelectedValue + "') ShiftTime,CONVERT(varchar(15),CAST(d.[InTime] AS TIME),100) AS[InTime],CONVERT(varchar(15),CAST(d.[OutTime] AS TIME),100) AS[OutTime],d.TotHrs,d.Remark,'" + txtDate.Text + "' AS AttendanceDate,C.ID FROM[tblSiteAccess] a INNER JOIN [tbl_Employee] b ON a.SiteId=b.SiteId AND a.EmpId= b.EmpId INNER JOIN (SELECT* FROM [tbl_EmpDutyRosterDetail] WHERE [Year]= '" + datestr[2].ToString() + "' AND[Month]= '" + datestr[1].ToString() + "' AND[Day]= '" + datestr[0].ToString() + "' AND SiteId='" + ddlSite.SelectedValue + "' AND (Add_Employee=0 OR Add_Employee IS NULL)) c ON a.EmpId=c.EmpId LEFT OUTER JOIN(SELECT* FROM [tbl_Attendance] where AttendanceDate = '" + txtDate.Text + "' AND SiteId='" + ddlSite.SelectedValue + "')d ON a.EmpId=d.EmpId WHERE b.RoleId NOT IN('1','3') AND a.EmpId='" + Session["EId"].ToString() + "' and b.PayrollStatusID=1 and a.EmpId not in(select empid from tbl_EmpRosterDisable where siteid='" + ddlSite.SelectedValue + "' and  [Year]= '" + datestr[2].ToString() + "' AND[Month]= '" + datestr[1].ToString() + "')");
                    srchAtten = PayrollQuery.ShowResult.FetchDataTable("SELECT d.sno,a.SiteId,a.EmpId,[dbo].[udf_Emp](a.EmpId) EmpName,c.ShiftId,[dbo].[udf_Shift] (c.ShiftId) ShiftName,[dbo].[udf_ShiftTime] (c.ShiftId,'" + ddlSite.SelectedValue + "') ShiftTime,CONVERT(varchar(15),CAST(d.[InTime] AS TIME),100) AS[InTime],CONVERT(varchar(15),CAST(d.[OutTime] AS TIME),100) AS[OutTime],d.TotHrs,d.Remark,'" + txtDate.Text + "' AS AttendanceDate FROM[tblSiteAccess] a INNER JOIN [tbl_Employee] b ON a.SiteId=b.SiteId AND a.EmpId= b.EmpId INNER JOIN (SELECT* FROM [tbl_EmpDutyRosterDetail] WHERE [Year]= '" + datestr[2].ToString() + "' AND[Month]= '" + datestr[1].ToString() + "' AND[Day]= '" + datestr[0].ToString() + "' AND SiteId='" + ddlSite.SelectedValue + "' AND Add_Employee=1) c ON a.EmpId=c.EmpId LEFT OUTER JOIN(SELECT* FROM [tbl_Attendance] where AttendanceDate = '" + txtDate.Text + "' AND SiteId='" + ddlSite.SelectedValue + "')d ON a.EmpId=d.EmpId WHERE b.RoleId NOT IN('1','3') AND a.EmpId='" + Session["EId"].ToString() + "' and b.PayrollStatusID=1 and a.EmpId not in(select empid from tbl_EmpRosterDisable where siteid='" + ddlSite.SelectedValue + "' and  [Year]= '" + datestr[2].ToString() + "' AND[Month]= '" + datestr[1].ToString() + "')");
                }
                if (dtAtten != null)
                {
                    if (dtAtten.Rows.Count > 0)
                    {
                        gvAtten.DataSource = dtAtten;
                        gvAtten.DataBind();
                        foreach (GridViewRow rw in gvAtten.Rows)
                        {
                            TextBox txtInTime = (TextBox)rw.FindControl("txtInTime");
                            TextBox txtOutTime = (TextBox)rw.FindControl("txtOutTime");
                        }
                    }
                    else
                    {
                        gvAtten.DataSource = null;
                        gvAtten.DataBind();
                    }

                    dtAtten.Dispose(); dtAtten.Clear(); dtAtten = null;
                }
            }
            else
            {
                gvAtten.DataSource =null;
                gvAtten.DataBind();
            }

            gvNewUser.DataSource = srchAtten;
            gvNewUser.DataBind();
            if (srchAtten != null)
            {
                foreach (GridViewRow rw in gvNewUser.Rows)
                {
                    TextBox txtInTime = (TextBox)rw.FindControl("txtNewUserInTime");
                    TextBox txtOutTime = (TextBox)rw.FindControl("txtNewUserOutTime");

                }
            }
        }
        protected void ddlSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            //txtDate.Text = "";
            txtDate_TextChanged(null, null);
            //gvbind();

        }
        protected void gvNewUser_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("DeleteRow"))
                {
                    GridViewRow oItem = (GridViewRow)((Button)e.CommandSource).NamingContainer;
                    int RowIndex = oItem.RowIndex;
                    GridViewRow row = gvNewUser.Rows[RowIndex];
                    HiddenField hiddenField = (HiddenField)row.FindControl("hdnsno");
                    HiddenField hiddenField1 = (HiddenField)row.FindControl("HiddenField1");
                    string hiddenFieldValue = hiddenField.Value;
                    PayrollQuery.ShowResult.DMLanguage("DELETE FROM tbl_EmpDutyRosterDetail WHERE ID=" + hiddenFieldValue);
                    PayrollQuery.ShowResult.DMLanguage("DELETE FROM tbl_Attendance WHERE SNo=" + hiddenField.Value);
                    txtDate_TextChanged(null, null);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Employee Attendance is Delete Successfully.');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", ex.Message, true);
            }
        }
        protected void gvAtten_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("DeleteRow"))
                {
                    GridViewRow oItem = (GridViewRow)((Button)e.CommandSource).NamingContainer;
                    int RowIndex = oItem.RowIndex;
                    GridViewRow row = gvAtten.Rows[RowIndex];
                    HiddenField hiddenField = (HiddenField)row.FindControl("hdnsno");
                    HiddenField hdiId = (HiddenField)row.FindControl("hdnid");
                    string hiddenFieldValue = hiddenField.Value;
                    PayrollQuery.ShowResult.DMLanguage("DELETE FROM tbl_EmpDutyRosterDetail WHERE ID=" + hdiId.Value);
                    PayrollQuery.ShowResult.DMLanguage("DELETE FROM tbl_Attendance WHERE sno=" + hiddenFieldValue);
                    txtDate_TextChanged(null, null);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Employee Attendance is Delete Successfully.');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", ex.Message, true);
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ddlSite.SelectedIndex > 0 && txtDate.Text.Trim() != "")
            {
                bool _flag = false;
                foreach (GridViewRow rw in gvAtten.Rows)
                {
                    TextBox txtInTime = (TextBox)rw.FindControl("txtInTime");
                    TextBox txtOutTime = (TextBox)rw.FindControl("txtOutTime");
                    TextBox txtHrs = (TextBox)rw.FindControl("txtHrs");
                    string str = txtHrs.Text;
                    Label lblEmp = (Label)rw.FindControl("lblEmp");
                    Label lblShiftNm = (Label)rw.FindControl("lblShiftNm");
                    Label lblShiftTime = (Label)rw.FindControl("lblShiftTime");
                    HiddenField hfEmp = (HiddenField)rw.FindControl("hfEmp");
                    HiddenField hfShiftId = (HiddenField)rw.FindControl("hfShiftId");
                    TextBox txtRemark = (TextBox)rw.FindControl("txtRemark");
                    HiddenField hdnsno = (HiddenField)rw.FindControl("hdnsno");
                    if (txtInTime.Text.Trim() != "" && txtOutTime.Text.Trim() != "")
                    {
                        string[] _txthrs = txtHrs.Text.Trim().Split(':');
                        if (_txthrs.Length == 3 || _txthrs.Length == 2)
                        {
                            txtHrs.Text = _txthrs[0].ToString() + "." + _txthrs[1].ToString();
                        }
                        else if (_txthrs.Length == 1)
                        {
                            txtHrs.Text = _txthrs[0].ToString();
                        }
                        string[] _time = txtHrs.Text.Trim().Split('.');
                        if (_time.Length > 1)
                        {
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error in Saving');", true);
                            return;
                        }

                        DataTable dt = null;
                        int PayrollComp = 0;
                        dt = PayrollQuery.ShowResult.FetchDataTable("SELECT ISNULL(PayrollCompanyId,0)PayrollCompanyId FROM tbl_Employee WHERE EmpId='" + hfEmp.Value + "'"); //("usp_GetAttendanceList '" + hfEmp.Value + "'");
                        if (dt.Rows.Count > 0)
                        {
                            PayrollComp = Convert.ToInt32(dt.Rows[0][0]);
                        }
                        dtAtten = PayrollQuery.ShowResult.FetchDataTable("SELECT [EmpId],[InTime],[OutTime],[TotHrs],Remark FROM [tbl_Attendance] WHERE [CmpId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' AND [AttendanceDate]='" + txtDate.Text + "' AND [EmpId]='" + hfEmp.Value + "'");
                        if (dtAtten != null)
                        {
                            if (dtAtten.Rows.Count > 0)
                            {
                                PayrollQuery.ShowResult.DMLanguage("UPDATE [tbl_Attendance] SET [InTime]='" + txtInTime.Text + "',[OutTime]='" + txtOutTime.Text + "',[TotHrs]='" + txtHrs.Text + "',[THrs]='" + _time[0].ToString() + "',[TMins]='" + _time[1].ToString() + "',Remark='" + txtRemark.Text + "' WHERE [CmpId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' AND [AttendanceDate]='" + txtDate.Text + "' AND [EmpId]='" + hfEmp.Value + "' AND sno='" + hdnsno.Value + "'");
                                _flag = true;
                            }
                            else
                            {
                                PayrollQuery.ShowResult.DMLanguage("INSERT INTO [tbl_Attendance]([CmpId],[SiteId],[AttendanceDate],[EmpId],[ShiftId],[InTime],[OutTime],[TotHrs],[InitBy],[InitDate],[ShiftName],[ShiftTime],[THrs],[TMins],Remark,PayrollCompanyId) VALUES('" + Session["VId"].ToString() + "','" + ddlSite.SelectedValue + "','" + txtDate.Text + "','" + hfEmp.Value + "','" + hfShiftId.Value + "','" + DateTime.Parse(txtInTime.Text).ToString("HH:mm") + "','" + DateTime.Parse(txtOutTime.Text).ToString("HH:mm") + "','" + txtHrs.Text + "','" + Session["EId"].ToString() + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + lblShiftNm.Text + "','" + lblShiftTime.Text + "','" + _time[0].ToString() + "','" + _time[1].ToString() + "','" + txtRemark.Text + "'," + PayrollComp + ")");
                                if (Session["mRoleID"].ToString() == "8")
                                {
                                    PayrollQuery.ShowResult.DMLanguage("EXEC usp_InsertAttendanceAdjustmentBySadmin '" + Session["VId"].ToString() + "','" + ddlSite.SelectedValue + "','" + txtDate.Text + "','" + hfEmp.Value + "','" + hfShiftId.Value + "','" + DateTime.Parse(txtInTime.Text).ToString("HH:mm") + "','" + DateTime.Parse(txtOutTime.Text).ToString("HH:mm") + "','" + txtHrs.Text + "','" + Session["EId"].ToString() + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + lblShiftNm.Text + "','" + lblShiftTime.Text + "','" + _time[0].ToString() + "','" + _time[1].ToString() + "','" + txtRemark.Text + "'," + PayrollComp + "");
                                }
                                _flag = true;
                            }

                            dtAtten.Dispose(); dtAtten.Clear(); dtAtten = null;
                        }
                        rw.Cells[0].BackColor = ColorTranslator.FromHtml("#3AC0F2");
                    }
                }
                foreach (GridViewRow rw in gvNewUser.Rows)
                {
                    TextBox txtInTime = (TextBox)rw.FindControl("txtNewUSerInTime");
                    TextBox txtOutTime = (TextBox)rw.FindControl("txtNewUSerOutTime");
                    TextBox txtHrs = (TextBox)rw.FindControl("txtHrs");
                    string str = txtHrs.Text;
                    Label lblEmp = (Label)rw.FindControl("lblEmp");
                    Label lblShiftNm = (Label)rw.FindControl("lblShiftNm");
                    Label lblShiftTime = (Label)rw.FindControl("lblShiftTime");
                    HiddenField hfEmp = (HiddenField)rw.FindControl("hfEmp");
                    HiddenField hfShiftId = (HiddenField)rw.FindControl("hfShiftId");
                    TextBox txtRemark = (TextBox)rw.FindControl("txtRemark");
                    HiddenField hdnsno = (HiddenField)rw.FindControl("hdnsno");
                    if (txtInTime.Text.Trim() != "" && txtOutTime.Text.Trim() != "")
                    {
                        string[] _txthrs = txtHrs.Text.Trim().Split(':');
                        if (_txthrs.Length == 3 || _txthrs.Length == 2)
                        {
                            txtHrs.Text = _txthrs[0].ToString() + "." + _txthrs[1].ToString();
                        }
                        else if (_txthrs.Length == 1)
                        {
                            txtHrs.Text = _txthrs[0].ToString();
                        }
                        string[] _time = txtHrs.Text.Trim().Split('.');
                        if (_time.Length > 1)
                        {
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error in Saving');", true);
                            return;
                        }

                        DataTable dt = null;
                        int PayrollComp = 0;
                        dt = PayrollQuery.ShowResult.FetchDataTable("SELECT ISNULL(PayrollCompanyId,0)PayrollCompanyId FROM tbl_Employee WHERE EmpId='" + hfEmp.Value + "'"); //("usp_GetAttendanceList '" + hfEmp.Value + "'");
                        if (dt.Rows.Count > 0)
                        {
                            PayrollComp = Convert.ToInt32(dt.Rows[0][0]);
                        }
                        dtAtten = PayrollQuery.ShowResult.FetchDataTable("SELECT [EmpId],[InTime],[OutTime],[TotHrs],Remark FROM [tbl_Attendance] WHERE [CmpId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' AND [AttendanceDate]='" + txtDate.Text + "' AND [EmpId]='" + hfEmp.Value + "' and ShiftId='" + hfShiftId.Value + "'");
                        if (dtAtten != null)
                        {
                            if (dtAtten.Rows.Count > 0)
                            {
                                PayrollQuery.ShowResult.DMLanguage("UPDATE [tbl_Attendance] SET [InTime]='" + txtInTime.Text + "',[OutTime]='" + txtOutTime.Text + "',[TotHrs]='" + txtHrs.Text + "',[THrs]='" + _time[0].ToString() + "',[TMins]='" + _time[1].ToString() + "',Remark='" + txtRemark.Text + "' WHERE [CmpId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' AND [AttendanceDate]='" + txtDate.Text + "' AND [EmpId]='" + hfEmp.Value + "' AND sno='" + hdnsno.Value + "'");
                                _flag = true;
                            }
                            else
                            {
                                PayrollQuery.ShowResult.DMLanguage("INSERT INTO [tbl_Attendance]([CmpId],[SiteId],[AttendanceDate],[EmpId],[ShiftId],[InTime],[OutTime],[TotHrs],[InitBy],[InitDate],[ShiftName],[ShiftTime],[THrs],[TMins],Remark,PayrollCompanyId) VALUES('" + Session["VId"].ToString() + "','" + ddlSite.SelectedValue + "','" + txtDate.Text + "','" + hfEmp.Value + "','" + hfShiftId.Value + "','" + DateTime.Parse(txtInTime.Text).ToString("HH:mm") + "','" + DateTime.Parse(txtOutTime.Text).ToString("HH:mm") + "','" + txtHrs.Text + "','" + Session["EId"].ToString() + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + lblShiftNm.Text + "','" + lblShiftTime.Text + "','" + _time[0].ToString() + "','" + _time[1].ToString() + "','" + txtRemark.Text + "'," + PayrollComp + ")");
                                if (Session["mRoleID"].ToString() == "8")
                                {
                                    PayrollQuery.ShowResult.DMLanguage("EXEC usp_InsertAttendanceAdjustmentBySadmin '" + Session["VId"].ToString() + "','" + ddlSite.SelectedValue + "','" + txtDate.Text + "','" + hfEmp.Value + "','" + hfShiftId.Value + "','" + DateTime.Parse(txtInTime.Text).ToString("HH:mm") + "','" + DateTime.Parse(txtOutTime.Text).ToString("HH:mm") + "','" + txtHrs.Text + "','" + Session["EId"].ToString() + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','" + lblShiftNm.Text + "','" + lblShiftTime.Text + "','" + _time[0].ToString() + "','" + _time[1].ToString() + "','" + txtRemark.Text + "'," + PayrollComp + "");
                                }
                                _flag = true;
                            }
                            int DayfromNew = Convert.ToInt32(Convert.ToDateTime(txtfromdate.Text).Day);
                            int year = Convert.ToInt32((Convert.ToDateTime(txtDate.Text).ToString("yyyy")));
                            int smonth = Convert.ToInt32(Convert.ToDateTime(txtDate.Text).ToString("MM"));
                            PayrollQuery.ShowResult.DMLanguage("UPDATE [tbl_EmpDutyRosterDetail] SET Savedrecord=1 WHERE  [SiteId]='" + ddlSite.SelectedValue + "' and [Year]= " + year + " AND[Month]= " + smonth + " AND[Day]= " + DayfromNew + " and EmpId='" + hfEmp.Value + "'");

                            dtAtten.Dispose(); dtAtten.Clear(); dtAtten = null;
                        }
                        rw.Cells[0].BackColor = ColorTranslator.FromHtml("#3AC0F2");
                    }
                }
                if (_flag)
                {
                    txtDate_TextChanged(null, null);
                    //gvbind();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Employee Attendance is Saved Successfully.');", true);
                }

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Site And Date...!');", true);
            }
        }
        void gvbind()
        {
            if (ddlSite.SelectedIndex > 0 && txtDate.Text.Trim() != "")
            {
                if (Session["mRoleID"].ToString() == "2")
                {
                    dtAtten = PayrollQuery.ShowResult.FetchDataTable("SELECT [dbo].[udf_Emp]([EmpId]) AS [Employee],CONVERT(Varchar(100),AttendanceDate,103)AttendanceDate ,[ShiftName] [Shift],[ShiftTime] [Shift Time],[InTime] [In Time],[OutTime] [Out Time],[TotHrs] [Hours],Remark FROM [tbl_Attendance] WHERE [CmpId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' and AttendanceDate='" + txtDate.Text + "'");
                }
                else
                    dtAtten = PayrollQuery.ShowResult.FetchDataTable("SELECT [dbo].[udf_Emp]([EmpId]) AS [Employee],CONVERT(Varchar(100),AttendanceDate,103)AttendanceDate ,[ShiftName] [Shift],[ShiftTime] [Shift Time],[InTime] [In Time],[OutTime] [Out Time],[TotHrs] [Hours],Remark FROM [tbl_Attendance] WHERE [CmpId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' AND EmpId='" + Session["EId"].ToString() + "' and AttendanceDate='" + txtDate.Text + "'");
                if (dtAtten != null)
                {
                    if (dtAtten.Rows.Count > 0)
                    {
                        gvDetail.DataSource = dtAtten;
                        gvDetail.DataBind();

                    }
                    else
                    {
                        gvDetail.DataSource = gvAtten.EmptyDataText;
                        gvDetail.DataBind();
                    }
                    dtAtten.Dispose(); dtAtten.Clear(); dtAtten = null;
                }
            }
            else
            {
                gvDetail.DataSource = gvAtten.EmptyDataText;
                gvDetail.DataBind();
            }
        }
        protected void txtInTime_TextChanged1(object sender, EventArgs e)
        {
            //TimeSpan duration = DateTime.Parse(endTime).Subtract(DateTime.Parse(startTime));
            TextBox tb = (TextBox)sender;
            GridViewRow gvr = (GridViewRow)tb.Parent.Parent;
            int rowindex = gvr.RowIndex;
            TextBox txtInTime = (TextBox)gvAtten.Rows[rowindex].FindControl("txtInTime");
            TextBox txtOutTime = (TextBox)gvAtten.Rows[rowindex].FindControl("txtOutTime");
            TextBox txtHrs = (TextBox)gvAtten.Rows[rowindex].FindControl("txtHrs");
            string[] strSp1 = txtInTime.Text.Trim().Split(':', ' ');
            string[] strSp2 = txtOutTime.Text.Trim().Split(':', ' ');
            //string _hr = "", _min = "";
            int _hrs = 0, _mins = 0; string[] spTime;
            if ((strSp1[2].ToString().Trim() == "AM" && strSp2[2].ToString().Trim() == "PM") || (strSp1[2].ToString().Trim() == "PM" && strSp2[2].ToString().Trim() == "AM"))
            {
                if (Convert.ToInt32(strSp1[1]) > Convert.ToInt32(strSp2[1]))
                {
                    _mins = (Convert.ToInt32(strSp2[1]) + 60) - Convert.ToInt32(strSp1[1]);
                    _hrs = Convert.ToInt32(strSp2[0]) != 12 ? (Convert.ToInt32(strSp2[0]) + 11) - Convert.ToInt32(strSp1[0]) : (Convert.ToInt32(strSp2[0]) - 1) - Convert.ToInt32(strSp1[0]);
                }
                else
                {
                    _mins = Convert.ToInt32(strSp2[1]) - Convert.ToInt32(strSp1[1]);
                    _hrs = Convert.ToInt32(strSp2[0]) != 12 ? (Convert.ToInt32(strSp2[0]) + 12) - Convert.ToInt32(strSp1[0]) : Convert.ToInt32(strSp2[0]) - Convert.ToInt32(strSp1[0]);

                }
            }
            else if ((strSp1[2].ToString().Trim() == "AM" && strSp2[2].ToString().Trim() == "AM") || (strSp1[2].ToString().Trim() == "PM" && strSp2[2].ToString().Trim() == "PM"))
            {
                if (Convert.ToInt32(strSp1[1]) > Convert.ToInt32(strSp2[1]))
                {
                    _mins = (Convert.ToInt32(strSp2[1]) + 60) - Convert.ToInt32(strSp1[1]);
                    _hrs = (Convert.ToInt32(strSp2[0]) - 1) - Convert.ToInt32(strSp1[0]);
                }
                else
                {
                    _mins = Convert.ToInt32(strSp2[1]) - Convert.ToInt32(strSp1[1]);
                    _hrs = Convert.ToInt32(strSp2[0]) - Convert.ToInt32(strSp1[0]);
                }
            }
            txtHrs.Text = _hrs.ToString() + "." + _mins.ToString("00");
            //TextBox tb = (TextBox)sender;
            //GridViewRow gvr = (GridViewRow)tb.Parent.Parent;
            //int rowindex = gvr.RowIndex;
            //TextBox txtInTime = (TextBox)gvAtten.Rows[rowindex].FindControl("txtInTime");
            //TextBox txtOutTime = (TextBox)gvAtten.Rows[rowindex].FindControl("txtOutTime");
            //TextBox txtHrs = (TextBox)gvAtten.Rows[rowindex].FindControl("txtHrs");
            //string[] strSp1 = txtInTime.Text.Trim().Split(':', ' ');
            //string[] strSp2 = txtOutTime.Text.Trim().Split(':', ' ');
            //string _hr = "", _min = "";
            //if (strSp1[0].ToString().Trim() != "" && strSp1[0].ToString().Trim() != "__" && strSp2[0].ToString().Trim() != "" && strSp2[0].ToString().Trim() != "__" && strSp1[1].ToString().Trim() != "" && strSp1[1].ToString().Trim() != "__" && strSp2[1].ToString().Trim() != "" && strSp2[1].ToString().Trim() != "__")
            //{
            //    if (strSp1[2].ToString().Trim() == "PM" && strSp2[2].ToString().Trim() == "AM")
            //    {
            //        //if (Convert.ToInt32(strSp1[1]) > 0)
            //        //{
            //        if (((60 - Convert.ToInt32(strSp1[1])) + Convert.ToInt32(strSp2[1])) > 59)
            //        {
            //            _hr = (((11 - Convert.ToInt32(strSp1[0])) - Convert.ToInt32(strSp2[0])) + 1).ToString();
            //            _min = (60 - ((60 - Convert.ToInt32(strSp1[1])) - Convert.ToInt32(strSp2[1]))).ToString();
            //            txtHrs.Text = _hr + ":" + _min;
            //        }
            //        else
            //        {
            //            _min = ((60 - Convert.ToInt32(strSp1[1])) - Convert.ToInt32(strSp2[1])).ToString();
            //            _hr = ((11 - Convert.ToInt32(strSp1[0])) - Convert.ToInt32(strSp2[0])).ToString();
            //            txtHrs.Text = _hr + ":" + _min;
            //        }
            //        //}
            //    }
            //    else if (strSp1[2].ToString().Trim() == "AM" && strSp2[2].ToString().Trim() == "PM")
            //    {
            //        //if (Convert.ToInt32(strSp1[1]) > 0)
            //        //{
            //        if (((60 - Convert.ToInt32(strSp1[1])) + Convert.ToInt32(strSp2[1])) > 59)
            //        {
            //            _hr = (((11 - Convert.ToInt32(strSp1[0])) - Convert.ToInt32(strSp2[0])) + 1).ToString();
            //            _min = (60 - ((60 - Convert.ToInt32(strSp1[1])) - Convert.ToInt32(strSp2[1]))).ToString();
            //            txtHrs.Text = _hr + ":" + _min;
            //        }
            //        else
            //        {
            //            _min = ((60 - Convert.ToInt32(strSp1[1])) - Convert.ToInt32(strSp2[1])).ToString();
            //            _hr = ((11 - Convert.ToInt32(strSp1[0])) - Convert.ToInt32(strSp2[0])).ToString();
            //            txtHrs.Text = _hr + ":" + _min;
            //        }
            //        //}
            //    }
            //    else
            //    {
            //        if (strSp1[2].ToString().Trim() == "PM")
            //        {
            //            //strSp1[0] = (Convert.ToInt16(strSp1[0].ToString()) + 12).ToString();
            //            strSp1[0] = (Convert.ToInt16(strSp1[0].ToString())).ToString();
            //        }
            //        if (strSp2[2].ToString().Trim() == "PM")
            //        {
            //            strSp2[0] = (Convert.ToInt16(strSp2[0].ToString())).ToString();
            //        }
            //        try
            //        {
            //            TimeSpan tsp1 = TimeSpan.Parse(strSp1[0] + ":" + strSp1[1]);
            //            TimeSpan tsp2 = TimeSpan.Parse(strSp2[0] + ":" + strSp2[1]);
            //            txtHrs.Text = (tsp2 + tsp1).ToString();
            //        }
            //        catch
            //        {
            //            txtHrs.Text = (0).ToString();
            //        }

            //    }
            //}
        }

        protected void txtInTime_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            GridViewRow gvr = (GridViewRow)tb.Parent.Parent;
            int rowindex = gvr.RowIndex;

            TextBox txtInTime = (TextBox)gvAtten.Rows[rowindex].FindControl("txtInTime");
            TextBox txtOutTime = (TextBox)gvAtten.Rows[rowindex].FindControl("txtOutTime");
            TextBox txtHrs = (TextBox)gvAtten.Rows[rowindex].FindControl("txtHrs");

            if (!string.IsNullOrWhiteSpace(txtInTime.Text) && !string.IsNullOrWhiteSpace(txtOutTime.Text))
            {
                try
                {
                    // Parse using 12-hour format with AM/PM
                    DateTime inTime = DateTime.ParseExact(txtInTime.Text.Trim(), "hh:mm tt", null);
                    DateTime outTime = DateTime.ParseExact(txtOutTime.Text.Trim(), "hh:mm tt", null);

                    // If OutTime < InTime → means it crossed midnight, so add a day
                    if (outTime < inTime)
                    {
                        outTime = outTime.AddDays(1);
                    }

                    TimeSpan diff = outTime - inTime;

                    // Display as Hours.Minutes
                    txtHrs.Text = $"{(int)diff.TotalHours}.{diff.Minutes:00}";
                }
                catch
                {
                    txtHrs.Text = "Invalid Time";
                }
            }
        }


        protected void btnView_Click(object sender, EventArgs e)
        {
            if (txtDate.Text.Trim() != "" && ddlSite.SelectedIndex > 0)
            {
                string[] datestr = txtDate.Text.Split('-');
                switch (datestr[1].ToString())
                {
                    case "Jan":
                        {
                            datestr[1] = "1";
                            break;
                        }
                    case "Feb":
                        {
                            datestr[1] = "2";
                            break;
                        }
                    case "Mar":
                        {
                            datestr[1] = "3";
                            break;
                        }
                    case "Apr":
                        {
                            datestr[1] = "4";
                            break;
                        }
                    case "May":
                        {
                            datestr[1] = "5";
                            break;
                        }
                    case "Jun":
                        {
                            datestr[1] = "6";
                            break;
                        }
                    case "Jul":
                        {
                            datestr[1] = "7";
                            break;
                        }
                    case "Aug":
                        {
                            datestr[1] = "8";
                            break;
                        }
                    case "Sep":
                        {
                            datestr[1] = "9";
                            break;
                        }
                    case "Oct":
                        {
                            datestr[1] = "10";
                            break;
                        }
                    case "Nov":
                        {
                            datestr[1] = "11";
                            break;
                        }
                    case "Dec":
                        {
                            datestr[1] = "12";
                            break;
                        }
                    default:
                        {
                            break;
                        }
                }
                txtDate.Text = txtDate.Text.Trim().Length == 10 ? "0" + txtDate.Text.Trim() : txtDate.Text.Trim();
                //Session["EODDt"] = txtDate.Text.Trim();
                if (Session["mRoleID"].ToString() == "2")
                {
                    ddlSite.Enabled = true;
                    dtAtten = PayrollQuery.ShowResult.FetchDataTable("SELECT a.SiteId,a.EmpId,[dbo].[udf_Emp](a.EmpId) EmpName,c.ShiftId,[dbo].[udf_Shift] (c.ShiftId) ShiftName,[dbo].[udf_ShiftTime] (c.ShiftId,'" + ddlSite.SelectedValue + "') ShiftTime,CONVERT(varchar(15),CAST(d.[InTime] AS TIME),100) AS[InTime],CONVERT(varchar(15),CAST(d.[OutTime] AS TIME),100) AS[OutTime],d.TotHrs,d.Remark,'" + txtDate.Text + "' AS AttendanceDate FROM[tblSiteAccess] a INNER JOIN [tbl_Employee] b ON a.SiteId=b.SiteId AND a.EmpId= b.EmpId LEFT OUTER JOIN (SELECT* FROM [tbl_EmpDutyRosterDetail] WHERE [Year]= '" + datestr[2].ToString() + "' AND[Month]= '" + datestr[1].ToString() + "' AND[Day]= '" + datestr[0].ToString() + "') c ON a.SiteId=c.SiteId AND a.EmpId=c.EmpId LEFT OUTER JOIN(SELECT* FROM [tbl_Attendance] where AttendanceDate = '" + txtDate.Text + "')d ON a.SiteId=d.SiteId AND a.EmpId=d.EmpId WHERE b.RoleId NOT IN('1','3')");
                }
                else
                {
                    ddlSite.Enabled = false;
                    dtAtten = PayrollQuery.ShowResult.FetchDataTable("SELECT a.SiteId,a.EmpId,[dbo].[udf_Emp](a.EmpId) EmpName,c.ShiftId,[dbo].[udf_Shift] (c.ShiftId) ShiftName,[dbo].[udf_ShiftTime] (c.ShiftId,'" + ddlSite.SelectedValue + "') ShiftTime,CONVERT(varchar(15),CAST(d.[InTime] AS TIME),100) AS[InTime],CONVERT(varchar(15),CAST(d.[OutTime] AS TIME),100) AS[OutTime],d.TotHrs,d.Remark,'" + txtDate.Text + "' AS AttendanceDate FROM[tblSiteAccess] a INNER JOIN [tbl_Employee] b ON a.SiteId=b.SiteId AND a.EmpId= b.EmpId LEFT OUTER JOIN (SELECT* FROM [tbl_EmpDutyRosterDetail] WHERE [Year]= '" + datestr[2].ToString() + "' AND[Month]= '" + datestr[1].ToString() + "' AND[Day]= '" + datestr[0].ToString() + "') c ON a.SiteId=c.SiteId AND a.EmpId=c.EmpId LEFT OUTER JOIN(SELECT* FROM [tbl_Attendance] where AttendanceDate = '" + txtDate.Text + "')d ON a.SiteId=d.SiteId AND a.EmpId=d.EmpId WHERE b.RoleId NOT IN('1','3') AND a.EmpId='" + Session["EId"].ToString() + "'");
                }
                if (dtAtten != null)
                {
                    if (dtAtten.Rows.Count > 0)
                    {
                        gvAtten.DataSource = dtAtten;
                        gvAtten.DataBind();
                        foreach (GridViewRow rw in gvAtten.Rows)
                        {
                            TextBox txtInTime = (TextBox)rw.FindControl("txtInTime");
                            TextBox txtOutTime = (TextBox)rw.FindControl("txtOutTime");
                            //txtInTime.BackColor = System.Drawing.Color.LightGreen;
                            //txtInTime.ForeColor = System.Drawing.Color.Green;
                            //txtInTime.Font.Bold = true;
                            //txtOutTime.BackColor = System.Drawing.Color.LightGreen;
                            //txtOutTime.ForeColor = System.Drawing.Color.Green;
                            //txtOutTime.Font.Bold = true;
                        }

                    }
                    else
                    {

                    }
                    dtAtten.Dispose(); dtAtten.Clear(); dtAtten = null;
                }
            }
            else
            {
                gvAtten.DataSource = gvAtten.EmptyDataText;
                gvAtten.DataBind();
            }
        }

        protected void txtOutTime_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            GridViewRow gvr = (GridViewRow)tb.Parent.Parent;
            int rowindex = gvr.RowIndex;

            TextBox txtInTime = (TextBox)gvAtten.Rows[rowindex].FindControl("txtInTime");
            TextBox txtOutTime = (TextBox)gvAtten.Rows[rowindex].FindControl("txtOutTime");
            TextBox txtHrs = (TextBox)gvAtten.Rows[rowindex].FindControl("txtHrs");

            if (!string.IsNullOrWhiteSpace(txtInTime.Text) && !string.IsNullOrWhiteSpace(txtOutTime.Text))
            {
                try
                {
                    // Parse using 12-hour format with AM/PM
                    DateTime inTime = DateTime.ParseExact(txtInTime.Text.Trim(), "hh:mm tt", null);
                    DateTime outTime = DateTime.ParseExact(txtOutTime.Text.Trim(), "hh:mm tt", null);

                    // If OutTime is smaller (like crossing midnight), add a day
                    if (outTime < inTime)
                    {
                        outTime = outTime.AddDays(1);
                    }

                    TimeSpan diff = outTime - inTime;

                    // Store result as hours.minutes
                    txtHrs.Text = $"{(int)diff.TotalHours}.{diff.Minutes:00}";
                }
                catch
                {
                    txtHrs.Text = "Invalid Time";
                }
            }
        }


        protected void txtOutTime_TextChanged1(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            GridViewRow gvr = (GridViewRow)tb.Parent.Parent;
            int rowindex = gvr.RowIndex;
            TextBox txtInTime = (TextBox)gvAtten.Rows[rowindex].FindControl("txtInTime");
            TextBox txtOutTime = (TextBox)gvAtten.Rows[rowindex].FindControl("txtOutTime");
            TextBox txtHrs = (TextBox)gvAtten.Rows[rowindex].FindControl("txtHrs");
            string[] strSp1 = txtInTime.Text.Trim().Split(':', ' ');
            string[] strSp2 = txtOutTime.Text.Trim().Split(':', ' ');
            //string _hr = "", _min = "";
            int _hrs = 0, _mins = 0; string[] spTime;
            if ((strSp1[2].ToString().Trim() == "AM" && strSp2[2].ToString().Trim() == "PM") || (strSp1[2].ToString().Trim() == "PM" && strSp2[2].ToString().Trim() == "AM"))
            {
                if (Convert.ToInt32(strSp1[1]) > Convert.ToInt32(strSp2[1]))
                {
                    _mins = (Convert.ToInt32(strSp2[1]) + 60) - Convert.ToInt32(strSp1[1]);
                    _hrs = Convert.ToInt32(strSp2[0]) != 12 ? (Convert.ToInt32(strSp2[0]) + 11) - Convert.ToInt32(strSp1[0]) : (Convert.ToInt32(strSp2[0]) - 1) - Convert.ToInt32(strSp1[0]);
                }
                else
                {
                    _mins = Convert.ToInt32(strSp2[1]) - Convert.ToInt32(strSp1[1]);
                    _hrs = Convert.ToInt32(strSp2[0]) != 12 ? (Convert.ToInt32(strSp2[0]) + 12) - Convert.ToInt32(strSp1[0]) : Convert.ToInt32(strSp2[0]) - Convert.ToInt32(strSp1[0]);

                }
            }
            else if ((strSp1[2].ToString().Trim() == "AM" && strSp2[2].ToString().Trim() == "AM") || (strSp1[2].ToString().Trim() == "PM" && strSp2[2].ToString().Trim() == "PM"))
            {
                if (Convert.ToInt32(strSp1[1]) > Convert.ToInt32(strSp2[1]))
                {
                    _mins = (Convert.ToInt32(strSp2[1]) + 60) - Convert.ToInt32(strSp1[1]);
                    _hrs = (Convert.ToInt32(strSp2[0]) - 1) - Convert.ToInt32(strSp1[0]);
                }
                else
                {
                    _mins = Convert.ToInt32(strSp2[1]) - Convert.ToInt32(strSp1[1]);
                    _hrs = Convert.ToInt32(strSp2[0]) - Convert.ToInt32(strSp1[0]);
                }
            }
            txtHrs.Text = _hrs.ToString() + "." + _mins.ToString("00");
            //TextBox tb = (TextBox)sender;
            //GridViewRow gvr = (GridViewRow)tb.Parent.Parent;
            //int rowindex = gvr.RowIndex;
            //TextBox txtInTime = (TextBox)gvAtten.Rows[rowindex].FindControl("txtInTime");
            //TextBox txtOutTime = (TextBox)gvAtten.Rows[rowindex].FindControl("txtOutTime");
            //TextBox txtHrs = (TextBox)gvAtten.Rows[rowindex].FindControl("txtHrs");
            //string[] strSp1 = txtInTime.Text.Trim().Split(':', ' ');
            //string[] strSp2 = txtOutTime.Text.Trim().Split(':', ' ');
            //string _hr = "", _min = "";
            //if (strSp1[0].ToString().Trim() != "" && strSp1[0].ToString().Trim() != "__" && strSp2[0].ToString().Trim() != "" && strSp2[0].ToString().Trim() != "__" && strSp1[1].ToString().Trim() != "" && strSp1[1].ToString().Trim() != "__" && strSp2[1].ToString().Trim() != "" && strSp2[1].ToString().Trim() != "__")
            //{
            //    if (strSp1[2].ToString().Trim() == "PM" && strSp2[2].ToString().Trim() == "AM")
            //    {
            //        // if (Convert.ToInt32(strSp1[1]) > 0)
            //        //{
            //        if (((60 - Convert.ToInt32(strSp1[1])) + Convert.ToInt32(strSp2[1])) > 59)
            //        {
            //            _hr = (((11 - Convert.ToInt32(strSp1[0])) - Convert.ToInt32(strSp2[0])) + 1).ToString();
            //            _min = (60 - ((60 - Convert.ToInt32(strSp1[1])) - Convert.ToInt32(strSp2[1]))).ToString();
            //            txtHrs.Text = _hr + ":" + _min;
            //        }
            //        else
            //        {
            //            _min = ((60 - Convert.ToInt32(strSp1[1]))- Convert.ToInt32(strSp2[1])).ToString();
            //            _hr = ((11 - Convert.ToInt32(strSp1[0])) - Convert.ToInt32(strSp2[0])).ToString();
            //            txtHrs.Text = _hr + ":" + _min;
            //        }
            //        //}
            //    }
            //    else if (strSp1[2].ToString().Trim() == "AM" && strSp2[2].ToString().Trim() == "PM")
            //    {
            //        // if (Convert.ToInt32(strSp1[1]) > 0)
            //        //{
            //        if (((60 - Convert.ToInt32(strSp1[1])) + Convert.ToInt32(strSp2[1])) > 59)
            //        {
            //            _hr = (((11 - Convert.ToInt32(strSp1[0])) - Convert.ToInt32(strSp2[0])) + 1).ToString();
            //            _min = (60 - ((60 - Convert.ToInt32(strSp1[1])) - Convert.ToInt32(strSp2[1]))).ToString();
            //            txtHrs.Text = _hr + ":" + _min;
            //        }
            //        else
            //        {
            //            _min = ((60 - Convert.ToInt32(strSp1[1])) - Convert.ToInt32(strSp2[1])).ToString();
            //            _hr = ((11 - Convert.ToInt32(strSp1[0])) - Convert.ToInt32(strSp2[0])).ToString();
            //            txtHrs.Text = _hr + ":" + _min;
            //        }
            //        //}
            //    }
            //    else
            //    {
            //        if (strSp1[2].ToString().Trim() == "PM")
            //        {
            //            //strSp1[0] = (Convert.ToInt16(strSp1[0].ToString()) + 12).ToString();
            //            strSp1[0] = (Convert.ToInt16(strSp1[0].ToString())).ToString();
            //        }
            //        if (strSp2[2].ToString().Trim() == "PM")
            //        {
            //            if (Convert.ToInt16(strSp2[0].ToString()) != 12)
            //            {
            //                //strSp2[0] = (Convert.ToInt16(strSp2[0].ToString()) + 12).ToString();
            //                strSp2[0] = (Convert.ToInt16(strSp2[0].ToString())).ToString();
            //            }
            //        }
            //        try
            //        {
            //            TimeSpan tsp1 = TimeSpan.Parse(strSp1[0] + ":" + strSp1[1]);
            //            TimeSpan tsp2 = TimeSpan.Parse(strSp2[0] + ":" + strSp2[1]);
            //            txtHrs.Text = (tsp2 + tsp1).ToString();
            //        }
            //        catch (Exception ex)
            //        {
            //            txtHrs.Text = (0).ToString();
            //        }
            //    }
            //}
        }

        protected void btnduty_Click(object sender, EventArgs e)
        {
            if (pnlDuty.Visible == false)
            {
                pnlDuty.Visible = true;
                txtDateTo.Text = Session["EODDt"].ToString();
                txtfromdate.Text = Session["EODDt"].ToString();
                txtDateTo.ReadOnly = true;
                txtfromdate.ReadOnly = true;
            }
            else if (pnlDuty.Visible == true)
            {
                pnlDuty.Visible = false;
            }
        }

        protected void btnAllote_Click(object sender, EventArgs e)
        {
            string month = (Convert.ToDateTime(txtDate.Text).ToString("MMM"));
            string entermonth = (Convert.ToDateTime(txtfromdate.Text).ToString("MMM"));
            int year = Convert.ToInt32((Convert.ToDateTime(txtDate.Text).ToString("yyyy")));
            int smonth = Convert.ToInt32(Convert.ToDateTime(txtDate.Text).ToString("MM"));
            bool row = false;
            if (month != entermonth)
            {
                txtDateTo.Text = "";
                txtfromdate.Text = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please enter correct fromDate and todate...!');", true);
            }
            else
            {
                int DayfromNew = Convert.ToInt32(Convert.ToDateTime(txtfromdate.Text).Day);
                int DayTo = Convert.ToInt32(Convert.ToDateTime(txtDateTo.Text).Day);

                for (int Dayfrom = DayfromNew; Dayfrom <= DayTo; Dayfrom++)
                {
                    DateTime dtm = Convert.ToDateTime(txtDateTo.Text);
                    int dm = dtm.Day;
                    //int day = Convert.ToInt32(Convert.ToDateTime(txtDateTo.Text).DayOfWeek);
                    string shiftDate = Dayfrom + "-" + month + "-" + year;
                    row = PayrollQuery.ShowResult.DMLanguage("EXEC usp_InserttEmpDutyRosterDetail 0,'" + Session["VId"].ToString() + "','" + ddlSite.SelectedValue + "','" + ddlEmp.SelectedValue + "'," + year + "," + smonth + "," + Dayfrom + "," + ddlInsertShift.SelectedValue + ",'" + shiftDate + "','" + Session["EId"].ToString() + "','" + ddlSite.SelectedValue + "',1");
                }
                txtDate_TextChanged(null, null);
                if (row == true)
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Employee Added Successfully.');", true);
                else
                { ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Duty Roster Already Exists.');", true); }

            }
        }

        protected void txtNewUserOutTime_TextChanged(object sender, EventArgs e)
        {

            TextBox tb = (TextBox)sender;
            GridViewRow gvr = (GridViewRow)tb.Parent.Parent;
            int rowindex = gvr.RowIndex;
            TextBox txtInTime = (TextBox)gvNewUser.Rows[rowindex].FindControl("txtNewUserInTime");
            TextBox txtOutTime = (TextBox)gvNewUser.Rows[rowindex].FindControl("txtNewUserOutTime");
            TextBox txtHrs = (TextBox)gvNewUser.Rows[rowindex].FindControl("txtHrs");
            string[] strSp1 = txtInTime.Text.Trim().Split(':', ' ');
            string[] strSp2 = txtOutTime.Text.Trim().Split(':', ' ');
            //string _hr = "", _min = "";
            int _hrs = 0, _mins = 0; string[] spTime;
            if (strSp1.Length >= 3 && strSp2.Length >= 3)
            {
                if ((strSp1[2].ToString().Trim() == "AM" && strSp2[2].ToString().Trim() == "PM") || (strSp1[2].ToString().Trim() == "PM" && strSp2[2].ToString().Trim() == "AM"))
                {
                    if (Convert.ToInt32(strSp1[1]) > Convert.ToInt32(strSp2[1]))
                    {
                        _mins = (Convert.ToInt32(strSp2[1]) + 60) - Convert.ToInt32(strSp1[1]);
                        _hrs = Convert.ToInt32(strSp2[0]) != 12 ? (Convert.ToInt32(strSp2[0]) + 11) - Convert.ToInt32(strSp1[0]) : (Convert.ToInt32(strSp2[0]) - 1) - Convert.ToInt32(strSp1[0]);
                    }
                    else
                    {
                        _mins = Convert.ToInt32(strSp2[1]) - Convert.ToInt32(strSp1[1]);
                        _hrs = Convert.ToInt32(strSp2[0]) != 12 ? (Convert.ToInt32(strSp2[0]) + 12) - Convert.ToInt32(strSp1[0]) : Convert.ToInt32(strSp2[0]) - Convert.ToInt32(strSp1[0]);

                    }
                }
                else if ((strSp1[2].ToString().Trim() == "AM" && strSp2[2].ToString().Trim() == "AM") || (strSp1[2].ToString().Trim() == "PM" && strSp2[2].ToString().Trim() == "PM"))
                {
                    if (Convert.ToInt32(strSp1[1]) > Convert.ToInt32(strSp2[1]))
                    {
                        _mins = (Convert.ToInt32(strSp2[1]) + 60) - Convert.ToInt32(strSp1[1]);
                        _hrs = (Convert.ToInt32(strSp2[0]) - 1) - Convert.ToInt32(strSp1[0]);
                    }
                    else
                    {
                        _mins = Convert.ToInt32(strSp2[1]) - Convert.ToInt32(strSp1[1]);
                        _hrs = Convert.ToInt32(strSp2[0]) - Convert.ToInt32(strSp1[0]);
                    }
                }
            }
            txtHrs.Text = _hrs.ToString() + "." + _mins.ToString("00");

            //TextBox tb = (TextBox)sender;
            //GridViewRow gvr = (GridViewRow)tb.Parent.Parent;
            //int rowindex = gvr.RowIndex;
            //TextBox txtInTime = (TextBox)gvNewUser.Rows[rowindex].FindControl("txtNewUserInTime");
            //TextBox txtOutTime = (TextBox)gvNewUser.Rows[rowindex].FindControl("txtNewUserOutTime");
            //TextBox txtHrs = (TextBox)gvNewUser.Rows[rowindex].FindControl("txtHrs");
            //string[] strSp1 = txtInTime.Text.Trim().Split(':', ' ');
            //string[] strSp2 = txtOutTime.Text.Trim().Split(':', ' ');
            //string _hr = "", _min = "";
            //if (strSp1[0].ToString().Trim() != "" && strSp1[0].ToString().Trim() != "__" && strSp2[0].ToString().Trim() != "" && strSp2[0].ToString().Trim() != "__" && strSp1[1].ToString().Trim() != "" && strSp1[1].ToString().Trim() != "__" && strSp2[1].ToString().Trim() != "" && strSp2[1].ToString().Trim() != "__")
            //{
            //    if (strSp1[2].ToString().Trim() == "PM" && strSp2[2].ToString().Trim() == "AM")
            //    {
            //        // if (Convert.ToInt32(strSp1[1]) > 0)
            //        //{
            //        if (((60 - Convert.ToInt32(strSp1[1])) + Convert.ToInt32(strSp2[1])) > 59)
            //        {
            //            _hr = (((11 - Convert.ToInt32(strSp1[0])) + Convert.ToInt32(strSp2[0])) + 1).ToString();
            //            _min = (60 - ((60 - Convert.ToInt32(strSp1[1])) + Convert.ToInt32(strSp2[1]))).ToString();
            //            txtHrs.Text = _hr + ":" + _min;
            //        }
            //        else
            //        {
            //            _min = ((60 - Convert.ToInt32(strSp1[1])) + Convert.ToInt32(strSp2[1])).ToString();
            //            _hr = ((11 - Convert.ToInt32(strSp1[0])) + Convert.ToInt32(strSp2[0])).ToString();
            //            txtHrs.Text = _hr + ":" + _min;
            //        }
            //        //}
            //    }
            //    else if (strSp1[2].ToString().Trim() == "PM" && strSp2[2].ToString().Trim() == "AM")
            //    {
            //        // if (Convert.ToInt32(strSp1[1]) > 0)
            //        //{
            //        if (((60 - Convert.ToInt32(strSp1[1])) + Convert.ToInt32(strSp2[1])) > 59)
            //        {
            //            _hr = (((11 - Convert.ToInt32(strSp1[0])) + Convert.ToInt32(strSp2[0])) + 1).ToString();
            //            _min = (60 - ((60 - Convert.ToInt32(strSp1[1])) + Convert.ToInt32(strSp2[1]))).ToString();
            //            txtHrs.Text = _hr + ":" + _min;
            //        }
            //        else
            //        {
            //            _min = ((60 - Convert.ToInt32(strSp1[1])) + Convert.ToInt32(strSp2[1])).ToString();
            //            _hr = ((11 - Convert.ToInt32(strSp1[0])) + Convert.ToInt32(strSp2[0])).ToString();
            //            txtHrs.Text = _hr + ":" + _min;
            //        }
            //        //}
            //    }
            //    else
            //    {
            //        if (strSp1[2].ToString().Trim() == "PM")
            //        {
            //            strSp1[0] = (Convert.ToInt16(strSp1[0].ToString()) + 12).ToString();
            //        }
            //        if (strSp2[2].ToString().Trim() == "PM")
            //        {
            //            strSp2[0] = (Convert.ToInt16(strSp2[0].ToString()) + 12).ToString();
            //        }
            //        try
            //        {
            //            TimeSpan tsp1 = TimeSpan.Parse(strSp1[0] + ":" + strSp1[1]);
            //            TimeSpan tsp2 = TimeSpan.Parse(strSp2[0] + ":" + strSp2[1]);
            //            txtHrs.Text = (tsp2 - tsp1).ToString();
            //        }
            //        catch
            //        {
            //            txtHrs.Text = (0).ToString();
            //        }

            //    }
            //}
        }
        protected void txtNewUserInTime_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            GridViewRow gvr = (GridViewRow)tb.Parent.Parent;
            int rowindex = gvr.RowIndex;
            TextBox txtInTime = (TextBox)gvNewUser.Rows[rowindex].FindControl("txtNewUserInTime");
            TextBox txtOutTime = (TextBox)gvNewUser.Rows[rowindex].FindControl("txtNewUserOutTime");
            TextBox txtHrs = (TextBox)gvNewUser.Rows[rowindex].FindControl("txtHrs");
            string[] strSp1 = txtInTime.Text.Trim().Split(':', ' ');
            string[] strSp2 = txtOutTime.Text.Trim().Split(':', ' ');
            //string _hr = "", _min = "";
            int _hrs = 0, _mins = 0; string[] spTime;
            if (strSp1.Length >= 3 && strSp2.Length >= 3)
            {
                if ((strSp1[2].ToString().Trim() == "AM" && strSp2[2].ToString().Trim() == "PM") || (strSp1[2].ToString().Trim() == "PM" && strSp2[2].ToString().Trim() == "AM"))
                {
                    if (Convert.ToInt32(strSp1[1]) > Convert.ToInt32(strSp2[1]))
                    {
                        _mins = (Convert.ToInt32(strSp2[1]) + 60) - Convert.ToInt32(strSp1[1]);
                        _hrs = Convert.ToInt32(strSp2[0]) != 12 ? (Convert.ToInt32(strSp2[0]) + 11) - Convert.ToInt32(strSp1[0]) : (Convert.ToInt32(strSp2[0]) - 1) - Convert.ToInt32(strSp1[0]);
                    }
                    else
                    {
                        _mins = Convert.ToInt32(strSp2[1]) - Convert.ToInt32(strSp1[1]);
                        _hrs = Convert.ToInt32(strSp2[0]) != 12 ? (Convert.ToInt32(strSp2[0]) + 12) - Convert.ToInt32(strSp1[0]) : Convert.ToInt32(strSp2[0]) - Convert.ToInt32(strSp1[0]);

                    }
                }
                else if ((strSp1[2].ToString().Trim() == "AM" && strSp2[2].ToString().Trim() == "AM") || (strSp1[2].ToString().Trim() == "PM" && strSp2[2].ToString().Trim() == "PM"))
                {
                    if (Convert.ToInt32(strSp1[1]) > Convert.ToInt32(strSp2[1]))
                    {
                        _mins = (Convert.ToInt32(strSp2[1]) + 60) - Convert.ToInt32(strSp1[1]);
                        _hrs = (Convert.ToInt32(strSp2[0]) - 1) - Convert.ToInt32(strSp1[0]);
                    }
                    else
                    {
                        _mins = Convert.ToInt32(strSp2[1]) - Convert.ToInt32(strSp1[1]);
                        _hrs = Convert.ToInt32(strSp2[0]) - Convert.ToInt32(strSp1[0]);
                    }
                }
            }
            txtHrs.Text = _hrs.ToString() + "." + _mins.ToString("00");
            //TextBox tb = (TextBox)sender;
            //GridViewRow gvr = (GridViewRow)tb.Parent.Parent;
            //int rowindex = gvr.RowIndex;
            //TextBox txtInTime = (TextBox)gvNewUser.Rows[rowindex].FindControl("txtNewUserInTime");
            //TextBox txtOutTime = (TextBox)gvNewUser.Rows[rowindex].FindControl("txtNewUserOutTime");
            //TextBox txtHrs = (TextBox)gvNewUser.Rows[rowindex].FindControl("txtHrs");
            //string[] strSp1 = txtInTime.Text.Trim().Split(':', ' ');
            //string[] strSp2 = txtOutTime.Text.Trim().Split(':', ' ');
            //string _hr = "", _min = "";
            //if (strSp1[0].ToString().Trim() != "" && strSp1[0].ToString().Trim() != "__" && strSp2[0].ToString().Trim() != "" && strSp2[0].ToString().Trim() != "__" && strSp1[1].ToString().Trim() != "" && strSp1[1].ToString().Trim() != "__" && strSp2[1].ToString().Trim() != "" && strSp2[1].ToString().Trim() != "__")
            //{
            //    if (strSp1[2].ToString().Trim() == "PM" && strSp2[2].ToString().Trim() == "AM")
            //    {
            //        if (Convert.ToInt32(strSp1[1]) > 0)
            //        {
            //            if (((60 - Convert.ToInt32(strSp1[1])) + Convert.ToInt32(strSp2[1])) > 59)
            //            {
            //                _hr = (((11 - Convert.ToInt32(strSp1[0])) + Convert.ToInt32(strSp2[0])) + 1).ToString();
            //                _min = (60 - ((60 - Convert.ToInt32(strSp1[1])) + Convert.ToInt32(strSp2[1]))).ToString();
            //                txtHrs.Text = _hr + ":" + _min;
            //            }
            //            else
            //            {
            //                _min = ((60 - Convert.ToInt32(strSp1[1])) + Convert.ToInt32(strSp2[1])).ToString();
            //                _hr = ((11 - Convert.ToInt32(strSp1[0])) + Convert.ToInt32(strSp2[0])).ToString();
            //                txtHrs.Text = _hr + ":" + _min;
            //            }
            //        }
            //    }
            //    else if (strSp1[2].ToString().Trim() == "PM" && strSp2[2].ToString().Trim() == "AM")
            //    {
            //        if (Convert.ToInt32(strSp1[1]) > 0)
            //        {
            //            if (((60 - Convert.ToInt32(strSp1[1])) + Convert.ToInt32(strSp2[1])) > 59)
            //            {
            //                _hr = (((11 - Convert.ToInt32(strSp1[0])) + Convert.ToInt32(strSp2[0])) + 1).ToString();
            //                _min = (60 - ((60 - Convert.ToInt32(strSp1[1])) + Convert.ToInt32(strSp2[1]))).ToString();
            //                txtHrs.Text = _hr + ":" + _min;
            //            }
            //            else
            //            {
            //                _min = ((60 - Convert.ToInt32(strSp1[1])) + Convert.ToInt32(strSp2[1])).ToString();
            //                _hr = ((11 - Convert.ToInt32(strSp1[0])) + Convert.ToInt32(strSp2[0])).ToString();
            //                txtHrs.Text = _hr + ":" + _min;
            //            }
            //        }
            //    }
            //    else
            //    {
            //        if (strSp1[2].ToString().Trim() == "PM")
            //        {
            //            strSp1[0] = (Convert.ToInt16(strSp1[0].ToString()) + 12).ToString();
            //        }
            //        if (strSp2[2].ToString().Trim() == "PM")
            //        {
            //            strSp2[0] = (Convert.ToInt16(strSp2[0].ToString()) + 12).ToString();
            //        }
            //        try
            //        {
            //            TimeSpan tsp1 = TimeSpan.Parse(strSp1[0] + ":" + strSp1[1]);
            //            TimeSpan tsp2 = TimeSpan.Parse(strSp2[0] + ":" + strSp2[1]);
            //            txtHrs.Text = (tsp2 - tsp1).ToString();
            //        }
            //        catch
            //        {
            //            txtHrs.Text = (0).ToString();
            //        }
            //    }
            //}
        }
    }
}