using System;
using System.Collections.Generic;
using System.Linq;
using Data_Access;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Payroll
{
    public partial class Attendanceaspx : System.Web.UI.Page
    {
        DataTable dtAtten = null,srchAtten=null;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [VendorId]='" + Session["VId"].ToString() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
            }

        }

        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            if (txtDate.Text.Trim() != "")
            {
                dtAtten = Query.ShowResult.FetchDataTable("SELECT [EmpId],[dbo].[udf_Emp]([EmpId]) AS [EmpName],CONVERT(varchar(15),CAST([InTime] AS TIME),100) AS [InTime],CONVERT(varchar(15),CAST([OutTime] AS TIME),100) AS [OutTime],[TotHrs],[ShiftName],[ShiftId],[ShiftTime] FROM [tbl_Attendance] WHERE [CmpId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' AND [AttendanceDate]='" + txtDate.Text + "'");
                if (dtAtten != null)
                {
                    if (dtAtten.Rows.Count > 0)
                    {
                        gvAtten.DataSource = dtAtten;
                        gvAtten.DataBind();
                        //foreach(GridViewRow rw in gvAtten.Rows)
                        //{
                        //    Label lblShiftTime = (Label)rw.FindControl("lblShiftTime");

                        //}
                    }
                    else
                    {
                        gvAtten.DataSource = Query.ShowResult.FetchDataTable("SELECT [EmpId],[EmpName],'' [InTime],'' [OutTime],'' [TotHrs],'' [ShiftId],'' [ShiftName],'' [ShiftTime] FROM [tbl_Employee] WHERE [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
                        gvAtten.DataBind();
                        srchAtten = Query.ShowResult.FetchDataTable("SELECT a.[EmpId],[dbo].[udf_Emp](a.[EmpId]) AS [EmpName],b.[ShortName] AS [ShiftName],CONVERT(varchar(15),CAST(b.[TimeFrom] AS TIME),100) AS [InTime],CONVERT(varchar(15),CAST(b.[TimeTo] AS TIME),100) AS [OutTime],b.[TotHrs],CONVERT(varchar(15),CAST(b.[TimeFrom] AS TIME),100) AS  [TimeFrom],CONVERT(varchar(15),CAST(b.[TimeTo] AS TIME),100) AS  [TimeTo] FROM [tbl_EmpRosterDetail] a LEFT OUTER JOIN [tbl_ShiftMaster] b ON a.[CompId]=b.[CmpId] AND a.[SiteId]=b.[SiteId] AND a.[ShiftId]=b.[ShiftId] WHERE a.[CompId]='" + Session["VId"].ToString() + "' AND a.[SiteId]='" + ddlSite.SelectedValue + "' AND a.[ShiftDate]='" + txtDate.Text + "'");
                        foreach (GridViewRow rw in gvAtten.Rows)
                        {
                            HiddenField hfEmp = (HiddenField)rw.FindControl("hfEmp");
                            TextBox txtInTime = (TextBox)rw.FindControl("txtInTime");
                            TextBox txtOutTime = (TextBox)rw.FindControl("txtOutTime");
                            TextBox txtHrs = (TextBox)rw.FindControl("txtHrs");
                            Label lblShiftNm = (Label)rw.FindControl("lblShiftNm");
                            Label lblShiftTime = (Label)rw.FindControl("lblShiftTime");
                            foreach (DataRow dtrw in srchAtten.Rows)
                            {
                                if (hfEmp.Value.Trim() == dtrw["EmpId"].ToString().Trim())
                                {
                                    txtInTime.Text = dtrw["InTime"].ToString().Trim();
                                    txtOutTime.Text = dtrw["OutTime"].ToString().Trim();
                                    txtHrs.Text = dtrw["TotHrs"].ToString().Trim();
                                    lblShiftNm.Text = dtrw["ShiftName"].ToString().Trim();
                                    lblShiftTime.Text = dtrw["TimeFrom"].ToString().Trim() + " - " + dtrw["TimeTo"].ToString().Trim();
                                }
                            }
                        }
                    }
                    dtAtten.Dispose(); dtAtten.Clear(); dtAtten = null;
                }
            }

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ddlSite.SelectedIndex > 0 && txtDate.Text.Trim()!="")
            {
                foreach (GridViewRow rw in gvAtten.Rows)
                {
                    TextBox txtInTime = (TextBox)rw.FindControl("txtInTime");
                    TextBox txtOutTime = (TextBox)rw.FindControl("txtOutTime");
                    TextBox txtHrs = (TextBox)rw.FindControl("txtHrs");
                    Label lblEmp = (Label)rw.FindControl("lblEmp");
                    Label lblShiftNm = (Label)rw.FindControl("lblShiftNm");
                    Label lblShiftTime = (Label)rw.FindControl("lblShiftTime");
                    HiddenField hfEmp = (HiddenField)rw.FindControl("hfEmp");
                    HiddenField hfShiftId = (HiddenField)rw.FindControl("hfShiftId");

                    dtAtten = Query.ShowResult.FetchDataTable("SELECT [EmpId],[InTime],[OutTime],[TotHrs] FROM [tbl_Attendance] WHERE [CmpId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' AND [AttendanceDate]='" + txtDate.Text + "' AND [EmpId]='" + hfEmp.Value + "'");
                    if (dtAtten != null)
                    {
                        if (dtAtten.Rows.Count > 0)
                        {
                            Query.ShowResult.DMLanguage("UPDATE [tbl_Attendance] SET [InTime]='" + txtInTime.Text + "',[OutTime]='" + txtOutTime.Text + "',[TotHrs]='" + txtHrs.Text + "' WHERE [CmpId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' AND [AttendanceDate]='" + txtDate.Text + "' AND [EmpId]='"+hfEmp.Value+"'");
                        }
                        else
                        {
                            Query.ShowResult.DMLanguage("INSERT INTO [tbl_Attendance]([CmpId],[SiteId],[AttendanceDate],[EmpId],[ShiftId],[InTime],[OutTime],[TotHrs],[InitBy],[InitDate],[ShiftName],[ShiftTime]) VALUES('" + Session["VId"].ToString() + "','" + ddlSite.SelectedValue + "','" + txtDate.Text + "','" + hfEmp.Value + "','" + hfShiftId.Value + "','" + txtInTime.Text + "','" + txtOutTime.Text + "','" + txtHrs.Text + "','" + Session["EId"].ToString() + "','" + DateTime.Now + "','" + lblShiftNm.Text + "','" + lblShiftTime.Text + "')");
                        }
                        dtAtten.Dispose(); dtAtten.Clear(); dtAtten = null;
                    }
                }
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Employee Attendance is Saved Successfully.');", true);
            }
        }
    }
}