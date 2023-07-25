#region References
using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Web.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
#endregion

namespace IMS.Master
{
    public partial class ApprovalMatrix : System.Web.UI.Page
    {
        #region MyRegion
        protected string StringJavaScriptToWrite, sql, UID;
        SqlDatabase db;
        protected DataSet objPopUpDS;
        protected DataView dv;
        protected IDataReader DataReader = null;
        protected int unique, logNo, cnt, count;
        protected string br_id, namecode, cpCode, cp_code, cpno;
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                if (!Page.IsPostBack)
                {
                    Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                    //  sql = "select empl_cd,fullname from Recr_UserMaster  union select '0','' from  Recr_UserMaster order by fullname";Commented By sandeep on 11112011
                    sql = "SELECT [RoleId],[RoleName] FROM [tbl_Role]  UNION SELECT '0','--Select--' FROM  [tbl_Role] ORDER BY [RoleName]";
                    objPopUpDS = db.ExecuteDataSet(CommandType.Text, sql);
                    if (objPopUpDS.Tables[0].Rows.Count > 0)
                    {
                        cmbUser.DataSource = objPopUpDS.Tables[0];
                        cmbUser.DataTextField = "RoleName";
                        cmbUser.DataValueField = "RoleId";
                        cmbUser.DataBind();
                        drpapproval1.DataSource = objPopUpDS.Tables[0];
                        drpapproval1.DataTextField = "RoleName";
                        drpapproval1.DataValueField = "RoleId";
                        drpapproval1.DataBind();
                        drpapproval2.DataSource = objPopUpDS.Tables[0];
                        drpapproval2.DataTextField = "RoleName";
                        drpapproval2.DataValueField = "RoleId";
                        drpapproval2.DataBind();
                        drpapproval3.DataSource = objPopUpDS.Tables[0];
                        drpapproval3.DataTextField = "RoleName";
                        drpapproval3.DataValueField = "RoleId";
                        drpapproval3.DataBind();
                        drpapproval4.DataSource = objPopUpDS.Tables[0];
                        drpapproval4.DataTextField = "RoleName";
                        drpapproval4.DataValueField = "RoleId";
                        drpapproval4.DataBind();
                        drpapproval5.DataSource = objPopUpDS.Tables[0];
                        drpapproval5.DataTextField = "RoleName";
                        drpapproval5.DataValueField = "RoleId";
                        drpapproval5.DataBind();
                        drpapproval6.DataSource = objPopUpDS.Tables[0];
                        drpapproval6.DataTextField = "RoleName";
                        drpapproval6.DataValueField = "RoleId";
                        drpapproval6.DataBind();

                        drpapproval7.DataSource = objPopUpDS.Tables[0];
                        drpapproval7.DataTextField = "RoleName";
                        drpapproval7.DataValueField = "RoleId";
                        drpapproval7.DataBind();

                        drpapproval8.DataSource = objPopUpDS.Tables[0];
                        drpapproval8.DataTextField = "RoleName";
                        drpapproval8.DataValueField = "RoleId";
                        drpapproval8.DataBind();
                    }
                    objPopUpDS.Dispose();
                    sql = "";
                    sql = "SELECT DISTINCT [COMPONENT_ID],[COMPONENT_NAME] FROM [COMPONENT] WHERE [PARENT_COMPONENT_ID]='0' ORDER BY COMPONENT_NAME";
                    objPopUpDS = db.ExecuteDataSet(CommandType.Text, sql);
                    if (objPopUpDS.Tables[0].Rows.Count > 0)
                    {
                        drpfacilitytype.DataSource = objPopUpDS.Tables[0];
                        drpfacilitytype.DataTextField = "COMPONENT_NAME";
                        drpfacilitytype.DataValueField = "COMPONENT_ID";
                        drpfacilitytype.DataBind();
                        drpfacilitytype.Items.Insert(0,new ListItem("---Select---","0"));
                    }
                    objPopUpDS.Dispose();
                    cmbMenu.Items.Clear();
                    cmbMenu.Items.Insert(0, new ListItem("---Select---", "0"));
                }
            }
            catch
            {
                Response.Buffer = false;
                Response.ClearContent();
                StringJavaScriptToWrite += " <Script Language='JavaScript'> ";
                StringJavaScriptToWrite += " window.close(); ";
                StringJavaScriptToWrite += " </Script> ";
                Response.Write(StringJavaScriptToWrite);
                Response.End();
            }
        }
        
        
        protected void grdSelect_ItemDataBound(object sender, DataGridItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.SelectedItem)
            {
                LinkButton lnk = (LinkButton)e.Item.Cells[0].FindControl("LinkButton1");
                lnk.Text = "Select";
            }
        }
        protected void grdSelect_ItemCommand(object source, DataGridCommandEventArgs e)
        {
            if (e.CommandName.ToString() == "Select")
            {
                txtid.Text = grdSelect.DataKeys[e.Item.ItemIndex].ToString();
                sql = "SELECT * FROM [tbl_EmployeeApproval] WHERE srno='" + grdSelect.DataKeys[e.Item.ItemIndex].ToString() + "'";
                IDataReader rdr = db.ExecuteReader(CommandType.Text, sql);
                //if (userChek.Checked == true)
                // {
                if (rdr.Read())
                {
                    txtfrom.Text = rdr.GetValue(2).ToString().Trim();
                    txtto.Text = rdr.GetValue(3).ToString().Trim();
                    //string s = Convert.ToString(rdr.GetValue(7)).Trim();                 
                    #region MyRegion
                    if (rdr.GetValue(12) == null || Convert.ToString(rdr.GetValue(12)).Trim() == "")
                        drpfacilitytype.SelectedValue = "0";
                    else
                        drpfacilitytype.SelectedValue = (rdr.GetValue(12)).ToString().Trim();
                    if (rdr.GetValue(4) == null || Convert.ToString(rdr.GetValue(4)).Trim() == "")
                        cmbUser.SelectedValue = "0";
                    else
                        cmbUser.SelectedValue = (rdr.GetValue(4)).ToString().Trim();
                    if (rdr.GetValue(5) == null || Convert.ToString(rdr.GetValue(5)).Trim() == "")
                        drpapproval1.SelectedValue = "0";
                    else
                        drpapproval1.SelectedValue = (rdr.GetValue(5)).ToString().Trim();
                    if (rdr.GetValue(6) == null || Convert.ToString(rdr.GetValue(6)).Trim() == "")
                        drpapproval2.SelectedValue = "0";
                    else
                        drpapproval2.SelectedValue = (rdr.GetValue(6)).ToString().Trim();
                    if (rdr.GetValue(7) == null || Convert.ToString(rdr.GetValue(7)).Trim() == "")
                        drpapproval3.SelectedValue = "0";
                    else
                        drpapproval3.SelectedValue = (rdr.GetValue(7)).ToString().Trim();
                    if (rdr.GetValue(8) == null || Convert.ToString(rdr.GetValue(8)).Trim() == "")
                        drpapproval4.SelectedValue = "0";
                    else
                        drpapproval4.SelectedValue = (rdr.GetValue(8)).ToString().Trim();
                    if (rdr.GetValue(9) == null || Convert.ToString(rdr.GetValue(9)).Trim() == "")
                        drpapproval5.SelectedValue = "0";
                    else
                        drpapproval5.SelectedValue = (rdr.GetValue(9)).ToString().Trim();
                    if (rdr.GetValue(10) == null || Convert.ToString(rdr.GetValue(10)).Trim() == "")
                        drpapproval6.SelectedValue = "0";
                    else
                        drpapproval6.SelectedValue = (rdr.GetValue(10)).ToString().Trim();// -1;

                    if (rdr.GetValue(14) == null || Convert.ToString(rdr.GetValue(14)).Trim() == "")
                        drpapproval7.SelectedValue = "0";
                    else
                        drpapproval7.SelectedValue = (rdr.GetValue(14)).ToString().Trim();// -1;

                    if (rdr.GetValue(15) == null || Convert.ToString(rdr.GetValue(15)).Trim() == "")
                        drpapproval8.SelectedValue = "0";
                    else
                        drpapproval8.SelectedValue = (rdr.GetValue(15)).ToString().Trim();// -1;
                    #endregion
                }
                rdr.Close();
                btnsave.Enabled = false;
                btnmodify.Visible = true;
                btndelete.Visible = true;

            }
        }
        protected void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                // user:0, Department:1
                //if (userChek.Checked == true)
                //{
                txtfrom.Text = "0";
                txtto.Text = "0";
                //if (txtfrom.Text.Trim() == "" || txtto.Text.Trim() == "")
                //{
                //    Label8.Visible = true;
                //    Label8.Text = "Please Enter From Amount and To Amount";
                //    return;
                //}
                if (drpfacilitytype.SelectedIndex==0)
                {
                    Label8.Visible = true;
                    Label8.Text = "Please Select Menu...!";
                    return;
                }
                if (cmbMenu.SelectedIndex == 0)
                {
                    Label8.Visible = true;
                    Label8.Text = "Please Select Sub Menu...!";
                    return;
                }
                //string facilitytyp = "";
                //if (drpfacilitytype.SelectedValue.ToString().Trim() == "FSP")
                //    facilitytyp = "FSP";
                //else if (drpfacilitytype.SelectedValue.ToString().Trim() == "NO")
                //    facilitytyp = "NO";
                //else if (drpfacilitytype.SelectedValue.ToString().Trim() == "YH")
                //    facilitytyp = "YH";
                //else
                //    facilitytyp = "CV";
                sql = ""; //double min = 0, max = 0;
                sql = "SELECT MIN(fromAmount),MAX(ToAmount) FROM [tbl_EmployeeApproval] WHERE FORM_NAME='" + cmbMenu.SelectedValue + "' and RequestedID='" + drpfacilitytype.SelectedValue + "' AND UserCode='" + cmbUser.SelectedValue.ToString().Trim() + "'";
                DataReader = db.ExecuteReader(CommandType.Text, sql);
                if (DataReader.Read() && (DataReader.GetValue(0).ToString().Trim()) != "")// && (DataReader.GetValue(1).ToString().Trim()) != "")
                {

                    Label8.Visible = true;
                    Label8.Text = "You Have Already Enter Flow For '"+cmbUser.SelectedItem.Text+"'";
                    //showdetails();

                    //int Sr = 0;
                    //min = Convert.ToDouble(DataReader.GetValue(0));
                    //max = Convert.ToDouble(DataReader.GetValue(1));
                    //DataReader.Close();
                    //if ((Convert.ToDouble(txtfrom.Text.Trim()) >= max) || (Convert.ToDouble(txtfrom.Text.Trim()) <= min) && (Convert.ToDouble(txtto.Text.Trim()) >= max || Convert.ToDouble(txtto.Text.Trim()) <= max))
                    //{
                    //    sql = "";
                    //    sql = "select max(srno) as sr from TBL_EMPLOYEEAPPROVAL ";
                    //    DataReader = db.ExecuteReader(CommandType.Text, sql);
                    //    if (DataReader.Read())
                    //    {
                    //        if (DataReader.GetValue(0) == null || DataReader.GetValue(0).ToString() == "")
                    //            Sr = 0;
                    //        else
                    //            Sr = Convert.ToInt32(DataReader.GetValue(0));
                    //    }
                    //    Sr = Sr + 1;
                    //    sql = "";
                    //    sql = "insert into TBL_EMPLOYEEAPPROVAL values(" + Sr + ",'" + cmbMenu.Text.Trim() + "','" + txtfrom.Text.Trim() + "','" + txtto.Text.Trim() + "','" + cmbUser.SelectedValue.ToString().Trim() + "','" + drpapproval1.SelectedValue.ToString().Trim() + "','" + drpapproval2.SelectedValue.ToString().Trim() + "','" + drpapproval3.SelectedValue.ToString().Trim() + "','" + drpapproval4.SelectedValue.ToString().Trim() + "','" + drpapproval5.SelectedValue.ToString().Trim() + "','" + drpapproval6.SelectedValue.ToString().Trim() + "','0','" + facilitytyp + "','H','" + drpapproval7.SelectedValue.ToString().Trim() + "','" + drpapproval8.SelectedValue.ToString().Trim() + "')";
                    //    if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                    //    {
                    //        Label8.Visible = true;
                    //        Label8.Text = "Sucessfully Saved";
                    //        //showdetails();
                    //    }
                    //}
                    //else
                    //{
                    //    Label8.Visible = true;
                    //    Label8.Text = "Invalid Limit";
                    //}
                }
                else
                {
                    DataReader.Close();
                    sql = ""; int Sr = 0;
                    sql = "SELECT MAX(srno) AS sr FROM [tbl_EmployeeApproval] ";
                    DataReader = db.ExecuteReader(CommandType.Text, sql);
                    if (DataReader.Read())
                    {
                        if (DataReader.GetValue(0) == null || DataReader.GetValue(0).ToString() == "")
                            Sr = 0;
                        else
                            Sr = Convert.ToInt32(DataReader.GetValue(0));
                    }
                    Sr = Sr + 1;
                    sql = "";
                    sql = "INSERT INTO [tbl_EmployeeApproval]([srno],[FORM_NAME],[FromAmount],[TOAmount],[USERCODE],[APP1],[APP2],[APP3],[APP4],[APP5],[APP6],[APPTYPE],[RequestedID],[EMPTYPE],[APP7],[APP8]) VALUES(" + Sr + ",'" + cmbMenu.Text.Trim() + "','0','5000000','" + cmbUser.SelectedValue.ToString().Trim() + "','" + drpapproval1.SelectedValue.ToString().Trim() + "','" + drpapproval2.SelectedValue.ToString().Trim() + "','" + drpapproval3.SelectedValue.ToString().Trim() + "','" + drpapproval4.SelectedValue.ToString().Trim() + "','" + drpapproval5.SelectedValue.ToString().Trim() + "','" + drpapproval6.SelectedValue.ToString().Trim() + "','0','" + drpfacilitytype.SelectedValue + "','H','" + drpapproval7.SelectedValue.ToString().Trim() + "','" + drpapproval8.SelectedValue.ToString().Trim() + "')";
                    if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                    {
                        Label8.Visible = true;
                        Label8.Text = "Sucessfully Saved";
                        showdetails();
                    }
                }
            }
            catch
            {
            }
        }
        protected void btnmodify_Click(object sender, EventArgs e)
        {
            try
            {
                txtfrom.Text = "0"; txtto.Text = "0";
                sql = "UPDATE [tbl_EmployeeApproval] SET form_name='" + cmbMenu.Text.Trim() + "', FromAmount = " + txtfrom.Text + ", Toamount= " + txtto.Text + ",usercode='" + cmbUser.SelectedValue.ToString().Trim() + "',app1='" + drpapproval1.SelectedValue.ToString().Trim() + "',app2='" + drpapproval2.SelectedValue.ToString().Trim() + "',app3='" + drpapproval3.SelectedValue.ToString().Trim() + "',app4='" + drpapproval4.SelectedValue.ToString().Trim() + "',app5='" + drpapproval5.SelectedValue.ToString().Trim() + "',app6='" + drpapproval6.SelectedValue.ToString().Trim() + "',app7='" + drpapproval7.SelectedValue.ToString().Trim() + "',app8='" + drpapproval8.SelectedValue.ToString().Trim() + "' where srno='" + txtid.Text.Trim() + "'";
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    Label8.Visible = true;
                    Label8.Text = "Sucessfully Updated";
                    showdetails();
                }
            }
            catch
            {
            }
        }
        protected void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                sql = "DELETE [tbl_EmployeeApproval] WHERE srno='" + txtid.Text.Trim() + "'";
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    Label8.Visible = true;
                    Label8.Text = "Sucessfully Deleted";
                    showdetails();
                }
            }
            catch
            {
            }
        }
        protected void btnrefresh_Click(object sender, EventArgs e)
        {
            Label8.Visible = false;
            btnsave.Enabled = true;
            btnmodify.Visible = false;
            btndelete.Visible = false;
            grdSelect.Visible = false;
            cmbMenu.Text = "--Select--";
            cmbUser.SelectedValue = "0";
            txtfrom.Text = "0";
            txtto.Text = "0";
            drpapproval1.SelectedValue = "0";
            drpapproval2.SelectedValue = "0";
            drpapproval3.SelectedValue = "0";
            drpapproval4.SelectedValue = "0";
            drpapproval5.SelectedValue = "0";
            drpapproval6.SelectedValue = "0";

        }
        
        protected void drpfacilitytype_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbMenu.Items.Clear();
            if (drpfacilitytype.SelectedIndex > 0)
            {
                sql = "";
                sql = "SELECT DISTINCT [COMPONENT_NAME] FROM [COMPONENT] WHERE [PARENT_COMPONENT_ID]='" + drpfacilitytype.SelectedValue + "' ORDER BY COMPONENT_NAME";
                DataReader = db.ExecuteReader(CommandType.Text, sql);
                while (DataReader.Read())
                {
                    cmbMenu.Items.Add(DataReader.GetValue(0).ToString());
                }
                DataReader.Close();
            }
            cmbMenu.Items.Insert(0, new ListItem("---Select---", "0"));
        }
        private void showdetails()
        {
            //string facilitytyp = "";
            //if (drpfacilitytype.SelectedValue.ToString().Trim() == "FSP")
            //    facilitytyp = "FSP";
            //else if (drpfacilitytype.SelectedValue.ToString().Trim() == "NO")
            //    facilitytyp = "NO";
            //else if (drpfacilitytype.SelectedValue.ToString().Trim() == "YH")
            //    facilitytyp = "YH";
            //else
            //    facilitytyp = "CV";
            //sql = "select * from TBL_EMPLOYEEAPPROVAL where usercode='" + cmbUser.SelectedValue.ToString().Trim() + "' ORDER BY form_name";
            sql = "SELECT *,[dbo].[udf_Menu](RequestedID) AS [RequestedIDNm],[dbo].[udf_Designation](USERCODE) AS [USERCODENm],[dbo].[udf_Designation](APP1) AS [APP1Nm],[dbo].[udf_Designation](APP2) AS [APP2Nm],[dbo].[udf_Designation](APP3) AS [APP3Nm],[dbo].[udf_Designation](APP4) AS [APP4Nm] FROM [tbl_EmployeeApproval] where FORM_NAME = '" + cmbMenu.SelectedValue + "' AND RequestedID='" + drpfacilitytype.SelectedValue + "' ORDER BY form_name";
            objPopUpDS = db.ExecuteDataSet(CommandType.Text, sql);
            if (objPopUpDS.Tables[0].Rows.Count > 0)
            {
                grdSelect.Visible = true;
                grdSelect.DataSource = objPopUpDS.Tables[0];
                grdSelect.DataBind();
            }
            objPopUpDS.Dispose();
        }

        protected void cmbMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            showdetails();
        }
    }
}