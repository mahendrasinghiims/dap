using Data_Access;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class UploadCreditCard : System.Web.UI.Page
    {
        private SqlDatabase db;
        DataTable CSVTable = new DataTable();
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                ddlSite.SelectedValue = Session["SId"].ToString();
                Query.FillDDNon(ddlBank, "SELECT [BankId],[BankName] FROM [tbl_Bank] WHERE [SiteId]='" + Session["SId"].ToString() + "' ORDER BY [BankName]", "BankName", "BankName");
                ddlBank.Items.Insert(0, new ListItem("---Select---", "0"));
                if (Session["SId"] != null)
                {
                    Query.FillDDNon(ddlType, "SELECT [CrCardNm] FROM [CreditCardMaster] WHERE [SiteId]='" + ddlSite.SelectedValue + "' ORDER BY [CrCardNm]", "CrCardNm", "CrCardNm");
                    ddlType.Items.Insert(0, new ListItem("---Select---", "0"));
                }
                else
                {
                    Query.FillDDNon(ddlType, "SELECT [CrCardNm] FROM [CreditCardMaster] ORDER BY [CrCardNm]", "CrCardNm", "CrCardNm");
                    ddlType.Items.Insert(0, new ListItem("---Select---", "0"));
                }
                BindGridview();
            }
        }
        private void BindGridview()
        {
            string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            using (SqlConnection con = new SqlConnection(CS))
            {
                SqlCommand cmd;
                //if (ddlType.SelectedIndex == 1)
                //{
                //    cmd = new SqlCommand("sp_GetBankTrans", con);
                //    cmd.CommandType = CommandType.StoredProcedure;
                //    cmd.Parameters.AddWithValue("@TYPE_NAME", SqlDbType.VarChar).Value = "BDropInv";
                //}
                //else if (ddlType.SelectedIndex == 2)
                //{
                cmd = new SqlCommand("sp_GetCreditCard", con);
                cmd.CommandType = CommandType.StoredProcedure;
                string[] typeCard = ddlType.SelectedItem.Text.Split('_');
                typeCard[0] = typeCard[0].ToString().Replace("CIB", "CIBC").Replace("WAL", "Wallmart");
                cmd.Parameters.AddWithValue("@TYPE_NAME", SqlDbType.VarChar).Value = typeCard[0].ToString().Trim();
                cmd.Parameters.AddWithValue("@FromDate", SqlDbType.VarChar).Value = txtDate.Text.Trim();
                cmd.Parameters.AddWithValue("@ToDate", SqlDbType.VarChar).Value = txtToDate.Text.Trim();
                cmd.Parameters.AddWithValue("@SiteId", SqlDbType.VarChar).Value = ddlSite.SelectedIndex;
                //}
                //else
                //{
                //    cmd = new SqlCommand("sp_GetBankTrans", con);
                //    cmd.CommandType = CommandType.StoredProcedure;
                //    cmd.Parameters.AddWithValue("@TYPE_NAME", SqlDbType.VarChar).Value = "B";
                //}
                con.Open();
                GridView1.DataSource = cmd.ExecuteReader();
                GridView1.DataBind();
            }
        }
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = "";
                if (ddlBank.SelectedIndex > 0 && txtDate.Text.Trim() != "" && txtToDate.Text.Trim() != "" && ddlType.SelectedIndex > 0 && ddlSite.SelectedIndex > 0)
                {
                    if (FileUpload1.PostedFile != null)
                    {
                        int flag = 0;
                        string FileName = Path.GetFileName(FileUpload1.PostedFile.FileName);
                        string RandomName = DateTime.Now.ToFileTime().ToString();
                        string Extension = Path.GetExtension(FileUpload1.PostedFile.FileName);
                        string FolderPath = "~/FileUpload/BankDetail/";

                        string FilePath = string.Concat(Server.MapPath(FolderPath + RandomName + FileName));

                        string[] filenames = Directory.GetFiles(Server.MapPath("~/FileUpload/BankDetail/"));

                        if (filenames.Length > 0)
                        {
                            foreach (string filename in filenames)
                            {
                                if (FilePath == filename)
                                {

                                    flag = 1;
                                    break;
                                }
                            }

                            if (flag == 0)
                            {
                                FileUpload1.PostedFile.SaveAs(FilePath);
                                string[] typeCard = ddlType.SelectedItem.Text.Split('_');
                                if (typeCard[0].ToString().Trim() == "ATB")//ATB
                                {
                                    ReadCSVFileofCrCard(FilePath);
                                }
                                else if (typeCard[0].ToString().Trim() == "CIB")//CIBC
                                {
                                    ReadCSVFileofCrCard2(FilePath);
                                }
                                else if (typeCard[0].ToString().Trim() == "PC")//PC
                                {
                                    ReadCSVFileofCrCard3(FilePath);
                                }
                                else if (typeCard[0].ToString().Trim() == "RBC")//RBC
                                {
                                    ReadCSVFileofCrCard4(FilePath);
                                }
                                else if (typeCard[0].ToString().Trim() == "WAL")//Wallmart
                                {
                                    ReadCSVFileofCrCard5(FilePath);
                                }
                                else if (typeCard[0].ToString().Trim() == "AMEX")//AMEX
                                {
                                    ReadCSVFileofCrCard6(FilePath);
                                }
                                else if (typeCard[0].ToString().Trim() == "TD")//TD
                                {
                                    ReadCSVFileofCrCard7(FilePath);
                                }
                                else if (typeCard[0].ToString().Trim() == "Servus")//Servus
                                {
                                    ReadCSVFileofCrCard8(FilePath);
                                }

                            }

                        }
                        else
                        {
                            FileUpload1.PostedFile.SaveAs(FilePath);
                            ReadCSVFileofCrCard(FilePath);
                        }
                    }
                    else
                    {
                        lblMessage.Text = "Select a File Then Try To Import...!";
                    }
                }
                else
                {
                    lblMessage.Text = "Please Select Bank And Date Range...!";
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Text = "";
                if (ddlBank.SelectedIndex > 0 && ddlType.SelectedIndex > 0)
                {
                    string[] strCC = ddlType.SelectedValue.Split('_');
                    strCC[0] = strCC[0].ToString().Trim() == "CIB" ? "CIBC" : (strCC[0].ToString().Trim() == "WAL" ? "Wallmart" : strCC[0].ToString().Trim());
                    if (Query.ShowResult.DMLanguage("DELETE FROM [CreditCard] WHERE [SiteId]='" + ddlSite.SelectedValue + "' AND [Bank]='" + ddlBank.SelectedItem + "' AND [TransactionType]='" + strCC[0].ToString() + "'"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Records Deleted Successfully.');", true);
                        BindGridview();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Records Could Not Be Deleted...!');", true);
                    }
                }
                else
                {
                    lblMessage.Text = "Please Select Credit Card And Bank...!";
                }
            }
            catch (Exception ex)
            {
                BindGridview();
            }
        }
        public void ReadCSVFile(string fileName)
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[11] { new DataColumn("TransactionDate", typeof(string)),
                    new DataColumn("BDebit", typeof(double)),
                    new DataColumn("BCredit", typeof(double)),
                    new DataColumn("BCheque", typeof(string)),
        new DataColumn("Description", typeof(string)),
        new DataColumn("VendorDesc",typeof(string)),
        new DataColumn("SiteId",typeof(string)),
        new DataColumn("Bank",typeof(string)),
        new DataColumn("FromDt",typeof(string)),
        new DataColumn("ToDt",typeof(string)),
        new DataColumn("CreateDt",typeof(string)) });
                string csvData = File.ReadAllText(fileName);

                //Execute a loop over the rows.
                foreach (string row in csvData.Split('\n'))
                {
                    if (!string.IsNullOrEmpty(row))
                    {
                        dt.Rows.Add();
                        int i = 0;

                        //Execute a loop over the columns.
                        foreach (string cell in row.Split(','))
                        {
                            try
                            {
                                if (Convert.ToDouble(cell) > 0 && i == 1)
                                {
                                    dt.Rows[dt.Rows.Count - 1][i] = 0;
                                    i++;
                                    dt.Rows[dt.Rows.Count - 1][i] = cell;
                                    i++;
                                }
                                else
                                {
                                    dt.Rows[dt.Rows.Count - 1][i] = Convert.ToDouble(cell) * (-1);
                                    i++;
                                    if (i != 4)
                                    {
                                        dt.Rows[dt.Rows.Count - 1][i] = 0;
                                        i++;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                dt.Rows[dt.Rows.Count - 1][i] = cell;
                                i++;
                            }
                        }
                    }
                }
                string[] strDate, strDate2;
                //string dtConvert;
                foreach (DataRow rw in dt.Rows)
                {
                    strDate = rw["TransactionDate"].ToString().Split('/');
                    if (strDate.Length == 3)
                    {
                        if (strDate[2].Length == 2)
                            strDate[2] = "20" + strDate[2].ToString();
                        if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")))
                        {
                            Query.ShowResult.DMLanguage("INSERT INTO [BankTrans]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt]) VALUES('" + Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + rw["BCheque"].ToString() + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "')");
                        }
                    }
                    else
                    {
                        strDate2 = rw["TransactionDate"].ToString().Split('-');
                        if (strDate2.Length == 3)
                        {
                            if (strDate2[2].Length == 2)
                                strDate2[2] = "20" + strDate2[2].ToString();
                            if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy")))
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [BankTrans]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt]) VALUES('" + Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + rw["BCheque"].ToString() + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "')");
                            }
                        }
                        else
                        {
                            Query.ShowResult.DMLanguage("INSERT INTO [BankTrans]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt]) VALUES('" + Convert.ToDateTime(rw["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString().Replace("-", "") + "','" + rw["BCredit"].ToString() + "','" + rw["BCheque"].ToString() + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "')");
                        }
                    }
                }
                //Bind the DataTable.
                BindGridview();
                //GridView1.DataSource = dt;
                //GridView1.DataBind();


            }
            catch (Exception ex) { }
        }
        public void ReadCSVFileofCrCard(string fileName)
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[15] { new DataColumn("TransactionDate", typeof(string)),
                    new DataColumn("AccountRtn", typeof(string)),
                    new DataColumn("AccountNo", typeof(string)),
                    new DataColumn("TransactionType", typeof(string)),
                    new DataColumn("BDebit", typeof(double)),
                    new DataColumn("BCredit", typeof(double)),
                    new DataColumn("Description", typeof(string)),
                    new DataColumn("BankRefNo", typeof(string)),
                    new DataColumn("BCheque", typeof(string)),
        new DataColumn("VendorDesc",typeof(string)),
        new DataColumn("SiteId",typeof(string)),
        new DataColumn("Bank",typeof(string)),
        new DataColumn("FromDt",typeof(string)),
        new DataColumn("ToDt",typeof(string)),
        new DataColumn("CreateDt",typeof(string)) });
                string csvData = File.ReadAllText(fileName);

                //Execute a loop over the rows.
                int cr_card = 0;
                foreach (string row in csvData.Split('\n'))
                {
                    if (!string.IsNullOrEmpty(row))
                    {
                        dt.Rows.Add();
                        int i = 0;
                        Regex regx = new Regex(",(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");
                        if (cr_card != 0)
                        {
                            //Execute a loop over the columns.
                            foreach (string cell in regx.Split(row))
                            {
                                try
                                {
                                    if (i == 4 || i == 5)//Convert.ToDouble(cell) > 0 &&
                                    {
                                        if (cell.Trim() == "")
                                            dt.Rows[dt.Rows.Count - 1][i] = 0;
                                        else
                                            dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "");
                                        i++;
                                        //dt.Rows[dt.Rows.Count - 1][i] = cell;
                                        //i++;
                                    }
                                    else
                                    {
                                        dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "");
                                        i++;
                                        //if (i != 4)
                                        //{
                                        //    dt.Rows[dt.Rows.Count - 1][i] = 0;
                                        //    i++;
                                        //}
                                    }
                                }
                                catch (Exception ex)
                                {
                                    dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "");
                                    i++;
                                }
                            }
                        }
                        cr_card = 1;
                    }
                }
                string[] strDate, strDate2;
                //string dtConvert;
                cr_card = 0;
                foreach (DataRow rw in dt.Rows)
                {
                    if (cr_card != 0)
                    {
                        strDate = rw["TransactionDate"].ToString().Split('/');
                        if (strDate.Length == 3)
                        {
                            if (strDate[2].Length == 2)
                                strDate[2] = "20" + strDate[2].ToString();
                            if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")))
                            {
                                string str = "INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + rw["BCheque"].ToString() + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + rw["AccountRtn"].ToString() + "','" + rw["AccountNo"].ToString() + "','" + "ATB" + "','','" + rw["BankRefNo"].ToString() + "','" + "0" + "'";
                                Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + rw["BCheque"].ToString() + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + rw["AccountRtn"].ToString() + "','" + rw["AccountNo"].ToString() + "','" + "ATB" + "','','" + rw["BankRefNo"].ToString() + "','" + "0" + "')");
                            }
                        }
                        else
                        {
                            strDate2 = rw["TransactionDate"].ToString().Split('-');
                            if (strDate2.Length == 3)
                            {
                                if (strDate2[2].Length == 2)
                                    strDate2[2] = "20" + strDate2[2].ToString();
                                if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy")))
                                {
                                    Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + rw["BCheque"].ToString() + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + rw["AccountRtn"].ToString() + "','" + rw["AccountNo"].ToString() + "','" + "ATB" + "','','" + rw["BankRefNo"].ToString() + "','" + "0" + "')");
                                }
                            }
                            else
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(rw["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString().Replace("-", "") + "','" + rw["BCredit"].ToString() + "','" + rw["BCheque"].ToString() + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + rw["AccountRtn"].ToString() + "','" + rw["AccountNo"].ToString() + "','" + "ATB" + "','','" + rw["BankRefNo"].ToString() + "','" + "0" + "')");
                            }
                        }
                    }
                    cr_card = 1;
                }
                //Bind the DataTable.
                BindGridview();
                //GridView1.DataSource = dt;
                //GridView1.DataBind();


            }
            catch (Exception ex) { }
        }
        public void ReadCSVFileofCrCard2(string fileName)
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[10] { new DataColumn("TransactionDate", typeof(string)),
                    new DataColumn("Description", typeof(string)),
                    //new DataColumn("TransactionType", typeof(string)),
                    //new DataColumn("CustomerRefNo", typeof(string)),
                    new DataColumn("BDebit", typeof(double)),
                    new DataColumn("BCredit", typeof(double)),
                    new DataColumn("AccountNo", typeof(string)),
                    //new DataColumn("Description", typeof(string)),
                    //new DataColumn("BankRefNo", typeof(string)),
                    //new DataColumn("BCheque", typeof(string)),
        //new DataColumn("VendorDesc",typeof(string)),
        new DataColumn("SiteId",typeof(string)),
        new DataColumn("Bank",typeof(string)),
        new DataColumn("FromDt",typeof(string)),
        new DataColumn("ToDt",typeof(string)),
        new DataColumn("CreateDt",typeof(string)) });
                string csvData = File.ReadAllText(fileName);

                //Execute a loop over the rows.
                int cr_card = 0;
                foreach (string row in csvData.Split('\n'))
                {
                    if (!string.IsNullOrEmpty(row))
                    {
                        dt.Rows.Add();
                        int i = 0;
                        Regex regx = new Regex(",(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");
                        if (cr_card != 0)
                        {
                            //Execute a loop over the columns.
                            foreach (string cell in regx.Split(row))
                            {
                                try
                                {
                                    if (i == 2 || i == 3)//Convert.ToDouble(cell) > 0 &&
                                    {
                                        if (cell.Trim() == "")
                                            dt.Rows[dt.Rows.Count - 1][i] = 0;
                                        else
                                            dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "");
                                        i++;
                                        //dt.Rows[dt.Rows.Count - 1][i] = cell;
                                        //i++;
                                    }
                                    else
                                    {
                                        dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "");
                                        i++;
                                        //if (i != 4)
                                        //{
                                        //    dt.Rows[dt.Rows.Count - 1][i] = 0;
                                        //    i++;
                                        //}
                                    }
                                }
                                catch (Exception ex)
                                {
                                    dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "");
                                    i++;
                                }
                            }
                        }
                        cr_card = 1;
                    }
                }
                string[] strDate, strDate2;
                //string dtConvert;
                cr_card = 0;
                foreach (DataRow rw in dt.Rows)
                {
                    if (cr_card != 0)
                    {
                        strDate = rw["TransactionDate"].ToString().Split('/');
                        if (strDate.Length == 3)
                        {
                            if (strDate[2].Length == 2)
                                strDate[2] = "20" + strDate[2].ToString();
                            if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")))
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + "" + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + "" + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + rw["AccountNo"].ToString() + "','" + "CIBC" + "','" + "" + "','" + "" + "','" + "0" + "')");
                            }
                        }
                        else
                        {
                            strDate2 = rw["TransactionDate"].ToString().Split('-');
                            if (strDate2.Length == 3)
                            {
                                if (strDate2[2].Length == 2)
                                    strDate2[2] = "20" + strDate2[2].ToString();
                                if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy")))
                                {
                                    Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + "" + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + "" + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + rw["AccountNo"].ToString() + "','" + "CIBC" + "','" + "" + "','" + "" + "','" + "0" + "')");
                                }
                            }
                            else
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(rw["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + "" + "','" + rw["BDebit"].ToString().Replace("-", "") + "','" + rw["BCredit"].ToString() + "','" + "" + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + rw["AccountNo"].ToString() + "','" + "CIBC" + "','" + "" + "','" + "" + "','" + "0" + "')");
                            }
                        }
                    }
                    cr_card = 1;
                }

                BindGridview();


            }
            catch (Exception ex) { }
        }
        public void ReadCSVFileofCrCard3(string fileName)
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[12] { new DataColumn("Description", typeof(string)),
                    new DataColumn("TransactionType", typeof(string)),
                    new DataColumn("VendorDesc",typeof(string)),
                    new DataColumn("TransactionDate", typeof(string)),
                    new DataColumn("time", typeof(string)),
                    new DataColumn("BDebit", typeof(double)),
                   // new DataColumn("AccountNo", typeof(string)),
                    
                    //new DataColumn("CustomerRefNo", typeof(string)),
                    //new DataColumn("BDebit", typeof(double)),
                    new DataColumn("BCredit", typeof(double)),
                    
                    //new DataColumn("BankRefNo", typeof(string)),
                    //new DataColumn("BCheque", typeof(string)),
        new DataColumn("SiteId",typeof(string)),
        new DataColumn("Bank",typeof(string)),
        new DataColumn("FromDt",typeof(string)),
        new DataColumn("ToDt",typeof(string)),
        new DataColumn("CreateDt",typeof(string)) });
                string csvData = File.ReadAllText(fileName);

                //Execute a loop over the rows.
                int cr_card = 0;
                foreach (string row in csvData.Split('\n'))
                {
                    if (!string.IsNullOrEmpty(row))
                    {
                        dt.Rows.Add();
                        int i = 0;
                        Regex regx = new Regex(",(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");
                        if (cr_card != 0)
                        {
                            //Execute a loop over the columns.
                            foreach (string cell in regx.Split(row))
                            {
                                try
                                {
                                    if (i == 5)
                                    {
                                        if (cell.Contains("-"))
                                        {
                                            dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "").Replace("$", "");
                                            i++;
                                            dt.Rows[dt.Rows.Count - 1][i] = 0;
                                            i++;
                                        }
                                        else
                                        {
                                            dt.Rows[dt.Rows.Count - 1][i] = 0;
                                            i++;
                                            dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "").Replace("$", "");
                                            i++;
                                        }
                                    }
                                    else
                                    {
                                        dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "");
                                        i++;
                                        if (i == 6)
                                        {
                                            dt.Rows[dt.Rows.Count - 1][i] = 0;
                                            i++;
                                        }
                                    }
                                    //if (i == 5 || i == 6)//Convert.ToDouble(cell) > 0 &&
                                    //{
                                    //    if (cell.Trim() == "")
                                    //        dt.Rows[dt.Rows.Count - 1][i] = 0;
                                    //    else
                                    //        dt.Rows[dt.Rows.Count - 1][i] = cell;
                                    //    i++;
                                    //    //dt.Rows[dt.Rows.Count - 1][i] = cell;
                                    //    //i++;
                                    //}
                                    //else
                                    //{
                                    //    dt.Rows[dt.Rows.Count - 1][i] = cell;
                                    //    i++;
                                    //    //if (i != 4)
                                    //    //{
                                    //    //    dt.Rows[dt.Rows.Count - 1][i] = 0;
                                    //    //    i++;
                                    //    //}
                                    //}
                                }
                                catch (Exception ex)
                                {
                                    dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "");
                                    i++;
                                }
                            }
                        }
                        cr_card = 1;
                    }
                }
                string[] strDate, strDate2;
                //string dtConvert;
                cr_card = 0;
                foreach (DataRow rw in dt.Rows)
                {
                    if (cr_card != 0)
                    {
                        strDate = rw["TransactionDate"].ToString().Split('/');
                        if (strDate.Length == 3)
                        {
                            if (strDate[2].Length == 2)
                                strDate[2] = "20" + strDate[2].ToString();
                            if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")))
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + "" + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + "" + "','" + "PC" + "','" + "" + "','" + "" + "','" + "0" + "')");
                            }
                        }
                        else
                        {
                            strDate2 = rw["TransactionDate"].ToString().Split('-');
                            if (strDate2.Length == 3)
                            {
                                if (strDate2[2].Length == 2)
                                    strDate2[2] = "20" + strDate2[2].ToString();
                                if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy")))
                                {
                                    Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + "" + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + "" + "','" + "PC" + "','" + "" + "','" + "" + "','" + "0" + "')");
                                }
                            }
                            else
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(rw["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString().Replace("-", "") + "','" + rw["BCredit"].ToString() + "','" + "" + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + "" + "','" + "PC" + "','" + "" + "','" + "" + "','" + "0" + "')");
                            }
                        }
                    }
                    cr_card = 1;
                }
                //Bind the DataTable.
                BindGridview();
                //GridView1.DataSource = dt;
                //GridView1.DataBind();


            }
            catch (Exception ex) { }
        }
        public void ReadCSVFileofCrCard4(string fileName)
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[14] { new DataColumn("TransactionType", typeof(string)),
                    new DataColumn("AccountNo", typeof(string)),
                    new DataColumn("TransactionDate", typeof(string)),
                    new DataColumn("BCheque", typeof(string)),
                    new DataColumn("Description", typeof(string)),
                    new DataColumn("Description2", typeof(string)),

                    new DataColumn("BDebit", typeof(double)),
                    new DataColumn("BCredit", typeof(double)),
                    new DataColumn("USD", typeof(string)),
                    //new DataColumn("BCredit", typeof(double)),
                    //new DataColumn("BankRefNo", typeof(string)),
        //new DataColumn("VendorDesc",typeof(string)),
        new DataColumn("SiteId",typeof(string)),
        new DataColumn("Bank",typeof(string)),
        new DataColumn("FromDt",typeof(string)),
        new DataColumn("ToDt",typeof(string)),
        new DataColumn("CreateDt",typeof(string)) });
                string csvData = File.ReadAllText(fileName);

                //Execute a loop over the rows.
                int cr_card = 0;
                foreach (string row in csvData.Split('\n'))
                {
                    if (!string.IsNullOrEmpty(row))
                    {
                        dt.Rows.Add();
                        int i = 0;
                        Regex regx = new Regex(",(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");
                        if (cr_card != 0)
                        {
                            //Execute a loop over the columns.
                            foreach (string cell in regx.Split(row))
                            {
                                try
                                {
                                    if (i == 6)
                                    {
                                        if (cell.Contains("-"))
                                        {
                                            dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "").Replace("$", ""); ;
                                            i++;
                                            dt.Rows[dt.Rows.Count - 1][i] = 0;
                                            i++;
                                        }
                                        else
                                        {
                                            dt.Rows[dt.Rows.Count - 1][i] = 0;
                                            i++;
                                            dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "").Replace("$", "");
                                            i++;
                                        }
                                    }
                                    else
                                    {
                                        dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "").Replace("$", "");
                                        i++;
                                        if (i == 7)
                                        {
                                            dt.Rows[dt.Rows.Count - 1][i] = 0;
                                            i++;
                                        }
                                    }
                                    //if (i == 5 || i == 6)//Convert.ToDouble(cell) > 0 &&
                                    //{
                                    //    if (cell.Trim() == "")
                                    //        dt.Rows[dt.Rows.Count - 1][i] = 0;
                                    //    else
                                    //        dt.Rows[dt.Rows.Count - 1][i] = cell;
                                    //    i++;
                                    //    //dt.Rows[dt.Rows.Count - 1][i] = cell;
                                    //    //i++;
                                    //}
                                    //else
                                    //{
                                    //    dt.Rows[dt.Rows.Count - 1][i] = cell;
                                    //    i++;
                                    //    //if (i != 4)
                                    //    //{
                                    //    //    dt.Rows[dt.Rows.Count - 1][i] = 0;
                                    //    //    i++;
                                    //    //}
                                    //}
                                }
                                catch (Exception ex)
                                {
                                    dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "");
                                    i++;
                                }
                            }
                        }
                        cr_card = 1;
                    }
                }
                string[] strDate, strDate2;
                //string dtConvert;
                cr_card = 0;
                foreach (DataRow rw in dt.Rows)
                {
                    if (cr_card != 0)
                    {
                        strDate = rw["TransactionDate"].ToString().Split('/');
                        if (strDate.Length == 3)
                        {
                            if (strDate[2].Length == 2)
                                strDate[2] = "20" + strDate[2].ToString();
                            if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")))
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + "" + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + rw["BCheque"].ToString() + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + rw["AccountNo"].ToString() + "','" + "RBC" + "','" + "" + "','" + "" + "','" + "0" + "')");
                            }
                        }
                        else
                        {
                            strDate2 = rw["TransactionDate"].ToString().Split('-');
                            if (strDate2.Length == 3)
                            {
                                if (strDate2[2].Length == 2)
                                    strDate2[2] = "20" + strDate2[2].ToString();
                                if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy")))
                                {
                                    Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + "" + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + rw["BCheque"].ToString() + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + rw["AccountNo"].ToString() + "','" + "RBC" + "','" + "" + "','" + "" + "','" + "0" + "')");
                                }
                            }
                            else
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(rw["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + "" + "','" + rw["BDebit"].ToString().Replace("-", "") + "','" + rw["BCredit"].ToString() + "','" + rw["BCheque"].ToString() + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + rw["AccountNo"].ToString() + "','" + "RBC" + "','" + "" + "','" + "" + "','" + "0" + "')");
                            }
                        }
                    }
                    cr_card = 1;
                }
                //Bind the DataTable.
                BindGridview();
                //GridView1.DataSource = dt;
                //GridView1.DataBind();


            }
            catch (Exception ex) { }
        }
        public void ReadCSVFileofCrCard5(string fileName)
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[20] { new DataColumn("TransactionDate", typeof(string)),
                    new DataColumn("PostedDate", typeof(string)),
                    new DataColumn("BankRefNo", typeof(string)),
                    new DataColumn("TransactionType", typeof(string)),
                    new DataColumn("Status", typeof(string)),
                    new DataColumn("AccountNo", typeof(string)),
                    new DataColumn("Description", typeof(string)),
                    new DataColumn("VendorDesc",typeof(string)),
                    new DataColumn("MarchantCity",typeof(string)),
                    new DataColumn("MarchantState",typeof(string)),
                    new DataColumn("MarchantCountry",typeof(string)),
                    new DataColumn("MarchantPostalCode",typeof(string)),
                    new DataColumn("BDebit", typeof(double)),
                    new DataColumn("BCredit", typeof(double)),
                    new DataColumn("Reward", typeof(string)),
                   // new DataColumn("Description", typeof(string)),
                    //new DataColumn("BCheque", typeof(string)),
        new DataColumn("SiteId",typeof(string)),
        new DataColumn("Bank",typeof(string)),
        new DataColumn("FromDt",typeof(string)),
        new DataColumn("ToDt",typeof(string)),
        new DataColumn("CreateDt",typeof(string)) });
                string csvData = File.ReadAllText(fileName);

                //Execute a loop over the rows.
                int cr_card = 0;
                foreach (string row in csvData.Split('\n'))
                {
                    if (!string.IsNullOrEmpty(row))
                    {
                        dt.Rows.Add();
                        int i = 0;
                        Regex regx = new Regex(",(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");
                        if (cr_card != 0)
                        {
                            //Execute a loop over the columns.
                            foreach (string cell in regx.Split(row)) // row.Split(','))
                            {
                                try
                                {
                                    if (i == 12)
                                    {
                                        if (cell.Contains("-"))
                                        {
                                            dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "").Replace("$", "");
                                            i++;
                                            dt.Rows[dt.Rows.Count - 1][i] = 0;
                                            i++;
                                        }
                                        else
                                        {
                                            dt.Rows[dt.Rows.Count - 1][i] = 0;
                                            i++;
                                            dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "").Replace("$", "");
                                            i++;
                                        }
                                    }
                                    else
                                    {
                                        dt.Rows[dt.Rows.Count - 1][i] = cell;
                                        i++;

                                    }
                                    //if (i == 5 || i == 6)//Convert.ToDouble(cell) > 0 &&
                                    //{
                                    //    if (cell.Trim() == "")
                                    //        dt.Rows[dt.Rows.Count - 1][i] = 0;
                                    //    else
                                    //        dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "").Replace("$","");
                                    //    i++;
                                    //    //dt.Rows[dt.Rows.Count - 1][i] = cell;
                                    //    //i++;
                                    //}
                                    //else
                                    //{
                                    //    dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "");
                                    //    i++;
                                    //    //if (i != 4)
                                    //    //{
                                    //    //    dt.Rows[dt.Rows.Count - 1][i] = 0;
                                    //    //    i++;
                                    //    //}
                                    //}
                                }
                                catch (Exception ex)
                                {
                                    dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "");
                                    i++;
                                }
                            }
                        }
                        cr_card = 1;
                    }
                }
                string[] strDate, strDate2;
                //string dtConvert;
                cr_card = 0;
                foreach (DataRow rw in dt.Rows)
                {
                    if (cr_card != 0)
                    {
                        strDate = rw["TransactionDate"].ToString().Split('/');
                        if (strDate.Length == 3)
                        {
                            if (strDate[2].Length == 2)
                                strDate[2] = "20" + strDate[2].ToString();
                            if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")))
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + "" + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + rw["AccountNo"].ToString() + "','" + "Wallmart" + "','" + "" + "','" + rw["BankRefNo"].ToString() + "','" + "0" + "')");
                            }
                        }
                        else
                        {
                            strDate2 = rw["TransactionDate"].ToString().Split('-');
                            if (strDate2.Length == 3)
                            {
                                if (strDate2[2].Length == 2)
                                    strDate2[2] = "20" + strDate2[2].ToString();
                                if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy")))
                                {
                                    Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + "" + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + rw["AccountNo"].ToString() + "','" + "Wallmart" + "','" + "" + "','" + rw["BankRefNo"].ToString() + "','" + "0" + "')");
                                }
                            }
                            else
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(rw["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString().Replace("-", "") + "','" + rw["BCredit"].ToString() + "','" + "" + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + rw["AccountNo"].ToString() + "','" + "Wallmart" + "','" + "" + "','" + rw["BankRefNo"].ToString() + "','" + "0" + "')");
                            }
                        }
                    }
                    cr_card = 1;
                }
                //Bind the DataTable.
                BindGridview();
                //GridView1.DataSource = dt;
                //GridView1.DataBind();


            }
            catch (Exception ex) { }
        }
        public void ReadCSVFileofCrCard6(string fileName)
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[20] { new DataColumn("TransactionDate", typeof(string)),
                    new DataColumn("PostedDate", typeof(string)),
                    new DataColumn("Description", typeof(string)),
                    new DataColumn("BankRefNo", typeof(string)),
                    new DataColumn("TransactionType", typeof(string)),
                    new DataColumn("Status", typeof(string)),
                    new DataColumn("AccountNo", typeof(string)),
                    new DataColumn("VendorDesc",typeof(string)),
                    new DataColumn("MarchantCity",typeof(string)),
                    new DataColumn("MarchantState",typeof(string)),
                    new DataColumn("MarchantCountry",typeof(string)),
                    new DataColumn("MarchantPostalCode",typeof(string)),
                    new DataColumn("BDebit", typeof(double)),
                    new DataColumn("BCredit", typeof(double)),
                    new DataColumn("Reward", typeof(string)),
                    new DataColumn("SiteId",typeof(string)),
                    new DataColumn("Bank",typeof(string)),
                    new DataColumn("FromDt",typeof(string)),
                    new DataColumn("ToDt",typeof(string)),
                    new DataColumn("CreateDt",typeof(string)) });
                string csvData = File.ReadAllText(fileName);

                //Execute a loop over the rows.
                int cr_card = 0;
                foreach (string row in csvData.Split('\n'))
                {
                    if (!string.IsNullOrEmpty(row))
                    {
                        dt.Rows.Add();
                        int i = 0;
                        Regex regx = new Regex(",(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");
                        if (cr_card != 0)
                        {
                            //Execute a loop over the columns.
                            foreach (string cell in regx.Split(row)) // row.Split(','))
                            {
                                try
                                {
                                    if (i == 3)
                                    {
                                        if (cell.Contains("-"))
                                        {
                                            dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "").Replace("$", "");
                                            i++;
                                            dt.Rows[dt.Rows.Count - 1][i] = 0;
                                            i++;
                                        }
                                        else
                                        {
                                            dt.Rows[dt.Rows.Count - 1][i] = 0;
                                            i++;
                                            dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "").Replace("$", "");
                                            i++;
                                        }
                                    }
                                    else
                                    {
                                        dt.Rows[dt.Rows.Count - 1][i] = cell;
                                        i++;

                                    }

                                }
                                catch (Exception ex)
                                {
                                    dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "");
                                    i++;
                                }
                            }
                        }
                        cr_card = 1;
                    }
                }
                string[] strDate, strDate2;
                //string dtConvert;
                cr_card = 0;
                foreach (DataRow rw in dt.Rows)
                {
                    if (cr_card != 0)
                    {
                        strDate = rw["TransactionDate"].ToString().Split('/');
                        if (strDate.Length == 3)
                        {
                            if (strDate[2].Length == 2)
                                strDate[2] = "20" + strDate[2].ToString();
                            if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")))
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + "" + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + rw["AccountNo"].ToString() + "','" + "AMEX" + "','" + "" + "','" + rw["BankRefNo"].ToString() + "','" + "0" + "')");
                            }
                        }
                        else
                        {
                            strDate2 = rw["TransactionDate"].ToString().Split('-');
                            if (strDate2.Length == 3)
                            {
                                if (strDate2[2].Length == 2)
                                    strDate2[2] = "20" + strDate2[2].ToString();
                                if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy")))
                                {
                                    Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + "" + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + rw["AccountNo"].ToString() + "','" + "AMEX" + "','" + "" + "','" + rw["BankRefNo"].ToString() + "','" + "0" + "')");
                                }
                            }
                            else
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(rw["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString().Replace("-", "") + "','" + rw["BCredit"].ToString() + "','" + "" + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + rw["AccountNo"].ToString() + "','" + "AMEX" + "','" + "" + "','" + rw["BankRefNo"].ToString() + "','" + "0" + "')");
                            }
                        }
                    }
                    cr_card = 1;
                }
                BindGridview();

            }
            catch (Exception ex) { }
        }
        public void ReadCSVFileofCrCard7(string fileName)
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[21] { new DataColumn("TransactionDate", typeof(string)),
                    new DataColumn("Description", typeof(string)),
                    new DataColumn("BDebit", typeof(double)),
                    new DataColumn("data", typeof(double)),
                    new DataColumn("BCredit", typeof(double)),
                    new DataColumn("PostedDate", typeof(string)),
                    new DataColumn("BankRefNo", typeof(string)),
                    new DataColumn("TransactionType", typeof(string)),
                    new DataColumn("Status", typeof(string)),
                    new DataColumn("AccountNo", typeof(string)),
                    new DataColumn("VendorDesc",typeof(string)),
                    new DataColumn("MarchantCity",typeof(string)),
                    new DataColumn("MarchantState",typeof(string)),
                    new DataColumn("MarchantCountry",typeof(string)),
                    new DataColumn("MarchantPostalCode",typeof(string)),
                    new DataColumn("Reward", typeof(string)),
                    new DataColumn("SiteId",typeof(string)),
                    new DataColumn("Bank",typeof(string)),
                    new DataColumn("FromDt",typeof(string)),
                    new DataColumn("ToDt",typeof(string)),
                    new DataColumn("CreateDt",typeof(string)) });
                string csvData = File.ReadAllText(fileName);

                //Execute a loop over the rows.
                int cr_card = 0;
                foreach (string row in csvData.Split('\n'))
                {
                    if (!string.IsNullOrEmpty(row))
                    {
                        dt.Rows.Add();
                        int i = 0;
                        Regex regx = new Regex(",(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");
                        //if (cr_card != 0)
                        //{
                        //Execute a loop over the columns.
                        foreach (string cell in regx.Split(row)) // row.Split(','))
                        {
                            try
                            {
                                if (i == 2 || i == 3 || i == 4)
                                {
                                    if (!string.IsNullOrEmpty(cell))
                                    {
                                        dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "").Replace("$", "");
                                        i++;
                                        //dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "").Replace("$", "");
                                        //i++;
                                        //dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "").Replace("$", "");
                                        //i++;
                                    }
                                    else
                                        i++;
                                }
                                else
                                {
                                    dt.Rows[dt.Rows.Count - 1][i] = cell;
                                    i++;

                                }
                            }
                            catch (Exception ex)
                            {
                                dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "");
                                i++;
                            }
                        }
                        //}
                        //cr_card = 1;
                    }
                }
                string[] strDate, strDate2;
                //string dtConvert;
                cr_card = 0;
                foreach (DataRow rw in dt.Rows)
                {
                    //if (cr_card != 0)
                    //{
                        strDate = rw["TransactionDate"].ToString().Split('/');
                        if (strDate.Length == 3)
                        {
                            if (strDate[2].Length == 2)
                                strDate[2] = "20" + strDate[2].ToString();
                            if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")))
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + "" + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + rw["AccountNo"].ToString() + "','" + "TD" + "','" + "" + "','" + rw["BankRefNo"].ToString() + "','" + "0" + "')");
                            }
                        }
                        else
                        {
                            strDate2 = rw["TransactionDate"].ToString().Split('-');
                            if (strDate2.Length == 3)
                            {
                                if (strDate2[2].Length == 2)
                                    strDate2[2] = "20" + strDate2[2].ToString();
                                if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy")))
                                {
                                    Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + "" + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + rw["AccountNo"].ToString() + "','" + "TD" + "','" + "" + "','" + rw["BankRefNo"].ToString() + "','" + "0" + "')");
                                }
                            }
                            else
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(rw["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString().Replace("-", "") + "','" + rw["BCredit"].ToString() + "','" + "" + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + rw["AccountNo"].ToString() + "','" + "TD" + "','" + "" + "','" + rw["BankRefNo"].ToString() + "','" + "0" + "')");
                            }
                        }
                    //}
                    //cr_card = 1;
                }
                BindGridview();
            }
            catch (Exception ex) { }
        }
        public void ReadCSVFileofCrCard8(string fileName)
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[20] {
                    new DataColumn("AccountNo", typeof(string)),
                    new DataColumn("VendorDesc",typeof(string)),
                    new DataColumn("TransactionDate", typeof(string)),
                    new DataColumn("PostedDate", typeof(string)),
                    new DataColumn("TransactionType", typeof(string)),
                    new DataColumn("BankRefNo", typeof(string)),
                    new DataColumn("Status", typeof(string)),                   
                    new DataColumn("MarchantCity",typeof(string)),
                    new DataColumn("MarchantState",typeof(string)),
                    new DataColumn("BDebit", typeof(string)),
                    new DataColumn("BCredit", typeof(string)),
                    new DataColumn("MarchantCountry",typeof(string)),
                    new DataColumn("MarchantPostalCode",typeof(string)),
                    new DataColumn("Description", typeof(string)),
                    new DataColumn("Reward", typeof(string)),
                    new DataColumn("SiteId",typeof(string)),
                    new DataColumn("Bank",typeof(string)),
                    new DataColumn("FromDt",typeof(string)),
                    new DataColumn("ToDt",typeof(string)),
                    new DataColumn("CreateDt",typeof(string)) });
                string csvData = File.ReadAllText(fileName);

                //Execute a loop over the rows.
                int cr_card = 0;
                foreach (string row in csvData.Split('\n'))
                {
                    if (!string.IsNullOrEmpty(row))
                    {
                        dt.Rows.Add();
                        int i = 0;
                        Regex regx = new Regex(",(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))");
                        if (cr_card != 0)
                        {
                            //Execute a loop over the columns.
                            foreach (string cell in regx.Split(row)) // row.Split(','))
                            {
                                try
                                {
                                    if (i == 9)
                                    {
                                        if (cell.Contains("-"))
                                        {
                                            dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "").Replace("$", "").Replace("(","").Replace(")","");
                                            i++;
                                            dt.Rows[dt.Rows.Count - 1][i] = 0;
                                            i++;
                                        }
                                        else
                                        {
                                            if (!string.IsNullOrEmpty(cell))
                                            {
                                                dt.Rows[dt.Rows.Count - 1][i] = 0;
                                                i++;
                                                dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "").Replace("$", "").Replace("(", "").Replace(")", "");
                                                i++;
                                            }
                                            else i++;
                                        }
                                    }
                                    else
                                    {
                                        if (!string.IsNullOrEmpty(cell))
                                        {
                                            dt.Rows[dt.Rows.Count - 1][i] = cell;
                                            
                                        }
                                        i++;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    dt.Rows[dt.Rows.Count - 1][i] = cell.Replace("\"", "");
                                    i++;
                                }
                            }
                        }
                        cr_card = 1;
                    }
                }
                string[] strDate, strDate2;
                //string dtConvert;
                cr_card = 0;
                foreach (DataRow rw in dt.Rows)
                {
                    if (cr_card > 1)
                    {
                        strDate = rw["TransactionDate"].ToString().Split('/');
                        if (strDate.Length == 3)
                        {
                            if (strDate[2].Length == 2)
                                strDate[2] = "20" + strDate[2].ToString();
                            if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy")))
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(strDate[1].ToString() + "-" + strDate[0].ToString() + "-" + strDate[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + "" + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + rw["AccountNo"].ToString() + "','" + "Servus" + "','" + "" + "','" + rw["BankRefNo"].ToString() + "','" + "0" + "')");
                            }
                        }
                        else
                        {
                            strDate2 = rw["TransactionDate"].ToString().Split('-');
                            if (strDate2.Length == 3)
                            {
                                if (strDate2[2].Length == 2)
                                    strDate2[2] = "20" + strDate2[2].ToString();
                                if (Convert.ToDateTime(txtDate.Text) <= Convert.ToDateTime(Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy")) && Convert.ToDateTime(txtToDate.Text) >= Convert.ToDateTime(Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy")))
                                {
                                    Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(strDate2[1].ToString() + "-" + strDate2[0].ToString() + "-" + strDate2[2].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString() + "','" + rw["BCredit"].ToString() + "','" + "" + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + rw["AccountNo"].ToString() + "','" + "Servus" + "','" + "" + "','" + rw["BankRefNo"].ToString() + "','" + "0" + "')");
                                }
                            }
                            else
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [CreditCard]([TransactionDate],[Description],[VendorDesc],[BDebit],[BCredit],[BCheque],[SiteId],[Bank],[FromDt],[ToDt],[CreateDt],[AccountRtn],[AccountNo],[TransactionType],[CustomerRefNo],[BankRefNo],[CrStatus]) VALUES('" + Convert.ToDateTime(rw["TransactionDate"].ToString()).ToString("dd-MMM-yyyy") + "','" + rw["Description"].ToString() + "','" + rw["VendorDesc"].ToString() + "','" + rw["BDebit"].ToString().Replace("-", "") + "','" + rw["BCredit"].ToString() + "','" + "" + "','" + ddlSite.SelectedValue + "','" + ddlBank.SelectedItem + "','" + Convert.ToDateTime(txtDate.Text).ToString("dd-MMM-yyyy") + "','" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + "" + "','" + rw["AccountNo"].ToString() + "','" + "Servus" + "','" + "" + "','" + rw["BankRefNo"].ToString() + "','" + "0" + "')");
                            }
                        }
                    }
                    cr_card ++;
                }
                BindGridview();
            }
            catch (Exception ex) { }
        }

        protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSite.SelectedIndex > 0 && ddlType.SelectedIndex > 0)
            {
                Query.FillDDNon(ddlBank, "SELECT [Bank] FROM [CreditCardMaster] WHERE [SiteId]='" + Session["SId"].ToString() + "' AND [CrCardNm]='" + ddlType.SelectedValue + "' ORDER BY [Bank]", "Bank", "Bank");
                ddlBank.Items.Insert(0, new ListItem("---Select---", "0"));
                BindGridview();
            }
        }
    }
}