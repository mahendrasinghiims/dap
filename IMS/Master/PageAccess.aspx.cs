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
    public partial class PageAccess : System.Web.UI.Page
    {
        #region MyRegion
        protected string StringJavaScriptToWrite, sql, UID;
        protected Button btn;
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
                    if (Session["EId"] != null)
                    {
                        try
                        {
                            btn = new Button();
                            sql = "SELECT RoleId AS [DesignationId],RoleName AS[DesignationName] FROM tbl_Role UNION SELECT '0' [DesignationId],'---Select---' [DesignationName] FROM [tbl_Designation] ORDER BY DesignationName";
                            objPopUpDS = db.ExecuteDataSet(CommandType.Text, sql);
                            if (objPopUpDS.Tables[0].Rows.Count > 0)
                            {
                                cmbUser.DataSource = objPopUpDS.Tables[0];
                                cmbUser.DataTextField = "DesignationName";
                                cmbUser.DataValueField = "DesignationId";
                                cmbUser.DataBind();
                            }
                            objPopUpDS.Dispose();
                            sql = "SELECT DISTINCT component_Name,component_id FROM [COMPONENT] WHERE parent_component_id=0 ORDER BY component_Name";
                            objPopUpDS = db.ExecuteDataSet(CommandType.Text, sql);
                            if (objPopUpDS.Tables[0].Rows.Count > 0)
                            {
                                cmbMenu.DataSource = objPopUpDS.Tables[0];
                                cmbMenu.DataTextField = "component_Name";
                                cmbMenu.DataValueField = "component_id";
                                cmbMenu.DataBind();
                                cmbMenu.Items.Insert(0, new ListItem("---Select---", "0"));
                            }
                            objPopUpDS.Dispose();
                            Session["index"] = "1";

                            //sql = "select distinct villagecode,villagename from tbl_villagemaster order by villagename";
                            //objPopUpDS = db.ExecuteDataSet(CommandType.Text, sql);
                            //if (objPopUpDS.Tables[0].Rows.Count > 0)
                            //{
                            //    drpvillagemaster.DataSource = objPopUpDS.Tables[0];
                            //    drpvillagemaster.DataTextField = "villagename";
                            //    drpvillagemaster.DataValueField = "villagecode";
                            //    drpvillagemaster.DataBind();
                            //}
                            //objPopUpDS.Dispose();

                        }
                        catch
                        {
                            //StringJavaScriptToWrite += " <Script Language='JavaScript'> ";
                            //StringJavaScriptToWrite += " window.close(); ";
                            //StringJavaScriptToWrite += " </Script> ";
                            //Response.Write(StringJavaScriptToWrite);
                            //Response.End();
                        } 
                    }
                    else { Response.Redirect("../default.aspx"); }
                }
            }
            catch
            {
                //Response.Buffer = false;
                //Response.ClearContent();

                //StringJavaScriptToWrite += " <Script Language='JavaScript'> ";
                //StringJavaScriptToWrite += " window.close(); ";
                //StringJavaScriptToWrite += " </Script> ";
                //Response.Write(StringJavaScriptToWrite);
                //Response.End();
            }
        }
        protected void cmbMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            showdetails();
        }
        private void showdetails()
        {
            Label7.Text = "";
            if (Session["index"].ToString() == "1")
            {
                sql = "SELECT DISTINCT component_id,component_Name FROM [COMPONENT] WHERE parent_component_id=" + cmbMenu.SelectedValue.ToString().Trim() + " ORDER BY component_id";
                objPopUpDS = db.ExecuteDataSet(CommandType.Text, sql);
                if (objPopUpDS.Tables[0].Rows.Count > 0)
                {
                    grdSelect.Visible = true;
                    grdSelect.DataSource = objPopUpDS.Tables[0];
                    grdSelect.DataBind();
                }
                objPopUpDS.Dispose();
            }
        }
        protected void btnClose_Click(object sender, EventArgs e)
        {
            //Response.Write("<script language=javascript>");
            //Response.Write("var sUrl = window.opener.location.href;var strHash;");
            //Response.Write(" if(sUrl.indexOf('#')>=0){");
            //Response.Write("sUrl = sUrl.substring(0,(sUrl.length)-1);}");
            //Response.Write("window.opener.location.href=sUrl;");
            //Response.Write("window.close()");
            //Response.Write("</script>");
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            int i, subMenu;
            string dgIDs = "";
            i = 0; subMenu = 0;
            if (cmbMenu.SelectedValue.ToString().Trim() == "8")
            {
                sql = "DELETE FROM [ROLE_PRIVILEGE] WHERE role_id='" + cmbUser.SelectedValue.ToString() + "' and component_id=" + cmbMenu.SelectedValue.ToString().Trim();
                db.ExecuteNonQuery(CommandType.Text, sql);
                sql = "INSERT INTO [ROLE_PRIVILEGE] VALUES('T','" + cmbMenu.SelectedValue.ToString().Trim() + "','1,2,4','" + cmbUser.SelectedValue.ToString() + "','1')";
                db.ExecuteNonQuery(CommandType.Text, sql);
                Label7.Visible = true;
                Label7.Text = "Information is Saved";
                return;
            }
            if (chkState() == true && chkAccess.Checked == true)
            {
                try
                {
                    sql = "DELETE FROM [ROLE_PRIVILEGE] WHERE role_id='" + cmbUser.SelectedValue.ToString() + "' and component_id=" + cmbMenu.SelectedValue.ToString().Trim();
                    db.ExecuteNonQuery(CommandType.Text, sql);
                    sql = "INSERT INTO [ROLE_PRIVILEGE] VALUES('T','" + cmbMenu.SelectedValue.ToString().Trim() + "','1,2,4','" + cmbUser.SelectedValue.ToString() + "','" + cmbMenu.SelectedValue.ToString().Trim() + "')";
                    db.ExecuteNonQuery(CommandType.Text, sql);
                    //if (cmbMenu.SelectedValue.ToString().Trim() == "1")
                    //{
                    foreach (DataGridItem dg in grdSelect.Items)
                    {
                        CheckBox deleteChkBxItem = (CheckBox)dg.FindControl("chk_dept");
                        CheckBox deleteChkBxItem1 = (CheckBox)dg.FindControl("Read");
                        CheckBox deleteChkBxItem2 = (CheckBox)dg.FindControl("Add");
                        CheckBox deleteChkBxItem3 = (CheckBox)dg.FindControl("Modify");
                        CheckBox deleteChkBxItem4 = (CheckBox)dg.FindControl("Delete");
                        CheckBox deleteChkBxItem5 = (CheckBox)dg.FindControl("Export");
                        CheckBox deleteChkBxItem6 = (CheckBox)dg.FindControl("Print");
                        if (deleteChkBxItem.Checked)
                        {
                            dgIDs = ((Label)dg.FindControl("StoreID")).Text.ToString();
                            subMenu = Convert.ToInt32(dgIDs);
                            sql = "SELECT * FROM [ROLE_PRIVILEGE] WHERE role_id ='" + cmbUser.SelectedValue.ToString() + "' and component_id='" + subMenu + "'";
                            //sql = "select * from UserWise_MenuAccess where UserId='" + cmbUser.SelectedValue.ToString() + "' and Menu_Code='" + cmbMenu.SelectedValue.ToString() + "' and SubMenu_Code=" + subMenu;
                            DataReader = db.ExecuteReader(CommandType.Text, sql);
                            if (DataReader.Read())
                            {
                                //sql = "insert into Tbl_UserLog(User_Id,Log_Date,Log_Time,Menu,Sub_Menu,Log_Action) values('" + Session["mUid"].ToString() + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToLongTimeString() + "','System','User Access','M')";
                                //db.ExecuteNonQuery(CommandType.Text, sql);
                                //sql = "update role_privilege set Export=" + Convert.ToInt32(deleteChkBxItem5.Checked) + ",prints=" + Convert.ToInt32(deleteChkBxItem6.Checked) + ",Read_Flag=" + Convert.ToInt32(deleteChkBxItem1.Checked) + ",Add_Flag=" + Convert.ToInt32(deleteChkBxItem2.Checked) + ",Modify_Flag=" + Convert.ToInt32(deleteChkBxItem3.Checked) + ",Delete_Flag=" + Convert.ToInt32(deleteChkBxItem4.Checked) + ",Access_Flag=" + Convert.ToInt32(chkAccess.Checked) + ",SubMenuAcc_Flag=" + Convert.ToInt32(chkSubMenuAccess.Checked) + " where UserId='" + cmbUser.SelectedValue.ToString() + "' and Menu_Code='" + cmbMenu.SelectedValue.ToString() + "' and SubMenu_Code=" + subMenu;
                            }
                            else
                            {
                                //sql = "insert into Tbl_UserLog(User_Id,Log_Date,Log_Time,Menu,Sub_Menu,Log_Action) values('" + Session["mUid"].ToString() + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToLongTimeString() + "','System','User Access','A')";
                                //db.ExecuteNonQuery(CommandType.Text, sql);
                                //sql = "insert into role_privilege values('T'," + cmbUser.SelectedValue.ToString() + "','" + cmbMenu.SelectedValue.ToString() + "','" + subMenu + "'," + Convert.ToInt32(deleteChkBxItem1.Checked) + "," + Convert.ToInt32(deleteChkBxItem2.Checked) + "," + Convert.ToInt32(deleteChkBxItem3.Checked) + "," + Convert.ToInt32(deleteChkBxItem4.Checked) + "," + Convert.ToInt32(chkAccess.Checked) + "," + Convert.ToInt32(chkSubMenuAccess.Checked) + "," + Convert.ToInt32(deleteChkBxItem5.Checked) + "," + Convert.ToInt32(deleteChkBxItem6.Checked) + ")";
                                sql = "INSERT INTO [ROLE_PRIVILEGE] VALUES('T','" + subMenu + "','1,2,4','" + cmbUser.SelectedValue.ToString() + "','" + cmbMenu.SelectedValue.ToString().Trim() + "')";
                                db.ExecuteNonQuery(CommandType.Text, sql);
                                DataReader.Close();
                            }
                        }
                        else
                        {
                            dgIDs = ((Label)dg.FindControl("StoreID")).Text.ToString();
                            subMenu = Convert.ToInt32(dgIDs);
                            //sql = "select * from UserWise_MenuAccess where UserId='" + cmbUser.SelectedValue.ToString() + "' and Menu_Code='" + cmbMenu.SelectedValue.ToString() + "' and SubMenu_Code=" + subMenu;
                            sql = "SELECT * FROM [ROLE_PRIVILEGE] WHERE role_id ='" + cmbUser.SelectedValue.ToString() + "' and component_id='" + subMenu + "'";
                            DataReader = db.ExecuteReader(CommandType.Text, sql);
                            if (DataReader.Read())
                            {
                                //sql = "insert into Tbl_UserLog(User_Id,Log_Date,Log_Time,Menu,Sub_Menu,Log_Action) values('" + Session["mUid"].ToString() + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToLongTimeString() + "','System','User Access','D')";
                                //db.ExecuteNonQuery(CommandType.Text, sql);
                                sql = "DELETE FROM [ROLE_PRIVILEGE] WHERE role_id='" + cmbUser.SelectedValue.ToString() + "' and component_id=" + subMenu;
                                db.ExecuteNonQuery(CommandType.Text, sql);
                            }
                            DataReader.Close();
                        }
                    }

                    Label7.Text = "Information is Saved";
                    //refreshList();
                }
                catch
                {
                    Label7.Text = "Error in Information Saving";
                }
            }
            else
            {
                sql = "DELETE FROM [ROLE_PRIVILEGE] WHERE role_id='" + cmbUser.SelectedValue.ToString() + "' and parent_component_id=" + cmbMenu.SelectedValue.ToString().Trim();
                db.ExecuteNonQuery(CommandType.Text, sql);
            }
        }
        //private int getValue(int index)
        //{
        //    int code = 0;
            
        //    return code;
        //}
        //private string getValue1(int index)
        //{
        //    string code = "";
        //    sql = "select SubMenu_name from MenuMaster where SubMenu_code=" + index + " and Menu_Code=" + cmbMenu.SelectedValue.ToString();
        //    DataReader = db.ExecuteReader(CommandType.Text, sql);
        //    if (DataReader.Read())
        //    {
        //        code = DataReader.GetValue(0).ToString();
        //        DataReader.Close();
        //    }
        //    return code;
        //}
        private Boolean chkState()
        {
            bool BxsChkd = false;
            //if (cmbMenu.SelectedValue.ToString().Trim() == "4")
            //{
            foreach (DataGridItem dg in grdSelect.Items)
            {
                CheckBox deleteChkBxItem = (CheckBox)dg.FindControl("chk_dept");
                if (deleteChkBxItem.Checked)
                {
                    BxsChkd = true;
                }
            }
            //}        
            return BxsChkd;
        }
        //private void refreshList()
        //{
        //    cmbMenu.SelectedValue = "0";
        //    chkAccess.Checked = true;
        //    cmbUser.DataSource = null;
        //    sql = "select empl_cd,fullname from Recr_UserMaster  union select '0','' from  Recr_UserMaster order by fullname";
        //    objPopUpDS = db.ExecuteDataSet(CommandType.Text, sql);
        //    if (objPopUpDS.Tables[0].Rows.Count > 0)
        //    {
        //        cmbUser.DataSource = objPopUpDS.Tables[0];
        //        cmbUser.DataTextField = "fullname";
        //        cmbUser.DataValueField = "empl_cd";
        //        cmbUser.DataBind();
        //    }
        //    objPopUpDS.Dispose();
        //}

        
        //protected void chkSubMenuAccess_CheckedChanged(object sender, EventArgs e)
        //{
        //}

        protected void cmbUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            int cnt;
            string submenu = "";
            string dgIDs = "";
            Label7.Text = "";
            showdetails();

            sql = "SELECT component_id FROM [ROLE_PRIVILEGE] WHERE (role_Id ='" + cmbUser.SelectedValue.ToString() + "' ) and parent_component_id='" + cmbMenu.SelectedValue.ToString().Trim() + "' ORDER BY component_id";
            //sql = "SELECT submenu_code FROM UserWise_MenuAccess WHERE (UserId ='" + cmbUser.SelectedValue.ToString() + "' ) AND (Menu_Code =2) ORDER BY SubMenu_Code";
            DataReader = db.ExecuteReader(CommandType.Text, sql);
            if (DataReader.Read())
            {
                sql = "SELECT * FROM [ROLE_PRIVILEGE] where (role_id ='" + cmbUser.SelectedValue.ToString() + "' ) AND (parent_component_id =" + Convert.ToInt32(cmbMenu.SelectedValue) + ") and component_id<>parent_component_id ORDER BY component_id";
                //sql = "SELECT * FROM UserWise_MenuAccess WHERE (UserId =" + cmbUser.SelectedValue.ToString() + " ) AND (Menu_Code =" + Convert.ToInt32(cmbMenu.SelectedValue) + ") ORDER BY SubMenu_Code";
                objPopUpDS = db.ExecuteDataSet(CommandType.Text, sql);
                dv = objPopUpDS.Tables[0].DefaultView;
                for (cnt = 0; cnt <= dv.Count - 1; cnt++)
                {
                    foreach (DataGridItem dg in grdSelect.Items)
                    {
                        CheckBox deleteChkBxItem = (CheckBox)dg.FindControl("chk_dept");
                        dgIDs = ((Label)dg.FindControl("StoreID")).Text.ToString();
                        if (Convert.ToInt32(dgIDs) == Convert.ToInt32(dv[cnt].Row[2]))
                        {
                            deleteChkBxItem.Checked = true;
                            CheckBox deleteChkBxItem1 = (CheckBox)dg.FindControl("Read");

                            deleteChkBxItem1.Checked = true;

                        }
                    }
                }
                objPopUpDS.Dispose();
                dv.Dispose();
            }
            DataReader.Close();

        }
        //protected void drpvillagemaster_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    sql = "select empl_cd,fullname from Recr_UserMaster where Villagecode='" + drpvillagemaster.SelectedValue.ToString().Trim() + "'  union select '0','' from  Recr_UserMaster order by fullname";
        //    objPopUpDS = db.ExecuteDataSet(CommandType.Text, sql);
        //    if (objPopUpDS.Tables[0].Rows.Count > 0)
        //    {
        //        cmbUser.DataSource = objPopUpDS.Tables[0];
        //        cmbUser.DataTextField = "fullname";
        //        cmbUser.DataValueField = "empl_cd";
        //        cmbUser.DataBind();
        //    }
        //    objPopUpDS.Dispose();
        //}
    }

}