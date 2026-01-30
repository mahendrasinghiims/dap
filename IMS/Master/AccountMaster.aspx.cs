using Data_Access;
using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Master
{
    public partial class AccountMaster : System.Web.UI.Page
    {
        private string swiftConStr = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadSiteDropdown();
                LoadGrid();
                btnUpdate.Visible = false;
            }
        }

        private void LoadSiteDropdown()
        {
            Query.FillDDNon(ddlSiteId, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY SiteName", "SiteName", "SiteCode");
            ddlSiteId.Items.Insert(0, new ListItem("---Select---", "0"));
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(swiftConStr))
            {
                using (SqlCommand cmd = new SqlCommand("sp_InsertAccountOpeningDetail", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SiteId", ddlSiteId.SelectedValue);
                    cmd.Parameters.AddWithValue("@AccountNo", txtAccountNo.Text);
                    cmd.Parameters.AddWithValue("@AccountOpeningDate", Convert.ToDateTime(txtAccountOpeningDate.Text));
                    cmd.Parameters.AddWithValue("@AccountOpeningBalance", Convert.ToDecimal(txtAccountOpeningBalance.Text));
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            LoadGrid();
            ClearFields();
        }

        protected void gvLedger_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectRow")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                using (SqlConnection conn = new SqlConnection(swiftConStr))
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM tbl_AccountOpeningDetail WHERE ID=@ID", conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", id);
                        conn.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                hdfID.Value = dr["ID"].ToString();
                                ddlSiteId.SelectedValue = dr["SiteId"].ToString();
                                txtAccountNo.Text = dr["AccountNo"].ToString();
                                txtAccountOpeningDate.Text = Convert.ToDateTime(dr["AccountOpeningDate"]).ToString("yyyy-MM-dd");
                                txtAccountOpeningBalance.Text = dr["AccountOpeningBalance"].ToString();
                            }
                        }
                    }
                }

                btnUpdate.Visible = true;
                btnAdd.Visible = false;
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(swiftConStr))
            {
                using (SqlCommand cmd = new SqlCommand("sp_UpdateAccountOpeningDetail", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(hdfID.Value));
                    cmd.Parameters.AddWithValue("@SiteId", ddlSiteId.SelectedValue);
                    cmd.Parameters.AddWithValue("@AccountNo", txtAccountNo.Text);
                    cmd.Parameters.AddWithValue("@AccountOpeningDate", Convert.ToDateTime(txtAccountOpeningDate.Text));
                    cmd.Parameters.AddWithValue("@AccountOpeningBalance", Convert.ToDecimal(txtAccountOpeningBalance.Text));
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            LoadGrid();
            btnAdd.Visible = true;
            btnUpdate.Visible = false;
            ClearFields();
        }

        private void LoadGrid()
        {
            using (SqlConnection conn = new SqlConnection(swiftConStr))
            {
                string query = "SELECT ID,ac.SiteId,AccountNo,AccountOpeningDate,AccountOpeningBalance,SiteName FROM tbl_AccountOpeningDetail ac inner join tbl_site s ON ac.SiteId=s.SiteCode ";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvLedger.DataSource = dt;
                gvLedger.DataBind();
            }
        }

        private void ClearFields()
        {
            ddlSiteId.SelectedIndex = 0;
            txtAccountNo.Text = "";
            txtAccountOpeningDate.Text = "";
            txtAccountOpeningBalance.Text = "";
            hdfID.Value = "";
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // Implement search filtering logic here if required.
        }

        protected void OnTextChanged(object sender, EventArgs e)
        {
            // Placeholder for any additional logic on text change.
        }
    }
}
