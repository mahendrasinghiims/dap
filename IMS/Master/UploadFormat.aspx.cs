using Data_Access;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Master
{
    public partial class UploadFormat : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["mRoleID"] != null)
                    BindGrid();
                else
                    Response.Redirect("../default.aspx");
            }
        }

        private void BindGrid()
        {
            DataTable dt = Query.ShowResult.FetchDataTable("SELECT UploadID, UploadFormat FROM tbl_UploadFormat ORDER BY UploadFormat");
            if (dt != null && dt.Rows.Count > 0)
            {
                gvUploadFormat.DataSource = dt;
                gvUploadFormat.DataBind();
            }
            else
            {
                gvUploadFormat.DataSource = null;
                gvUploadFormat.DataBind();
            }
            txtUploadFormat.Text = "";
            hfUploadID.Value = "";
            btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }

        private bool TryGetFormat(out string sqlName)
        {
            sqlName = "";
            string raw = txtUploadFormat.Text.Trim();
            if (raw == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Enter Upload Format.');", true);
                return false;
            }
            if (raw.Length > 50)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Upload Format cannot be more than 50 characters.');", true);
                return false;
            }
            sqlName = raw.Replace("'", "''");
            return true;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryGetFormat(out string name))
                return;

            DataTable dup = Query.ShowResult.FetchDataTable("SELECT UploadID FROM tbl_UploadFormat WHERE UploadFormat='" + name + "'");
            if (dup != null && dup.Rows.Count > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Upload Format already exists.');", true);
                return;
            }

            if (Query.ShowResult.DMLanguage("INSERT INTO tbl_UploadFormat (UploadFormat) VALUES ('" + name + "')"))
            {
                BindGrid();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Saved Successfully.');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Saving.');", true);
            }
        }

        protected void gvUploadFormat_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Select")
                return;

            int rowIndex = Convert.ToInt32(e.CommandArgument);
            Label lblUploadID = (Label)gvUploadFormat.Rows[rowIndex].FindControl("lblUploadID");
            Label lblUploadFormat = (Label)gvUploadFormat.Rows[rowIndex].FindControl("lblUploadFormat");
            hfUploadID.Value = lblUploadID.Text;
            txtUploadFormat.Text = lblUploadFormat.Text;
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(hfUploadID.Value, out int uploadId))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Select a record to update.');", true);
                return;
            }
            if (!TryGetFormat(out string name))
                return;

            DataTable dup = Query.ShowResult.FetchDataTable("SELECT UploadID FROM tbl_UploadFormat WHERE UploadFormat='" + name + "' AND UploadID<>" + uploadId);
            if (dup != null && dup.Rows.Count > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Upload Format already exists.');", true);
                return;
            }

            if (Query.ShowResult.DMLanguage("UPDATE tbl_UploadFormat SET UploadFormat='" + name + "' WHERE UploadID=" + uploadId))
            {
                BindGrid();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Updated Successfully.');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Updating.');", true);
            }
        }

        protected void btnDel_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(hfUploadID.Value, out int uploadId))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Select a record to delete.');", true);
                return;
            }

            DataTable used = Query.ShowResult.FetchDataTable("SELECT TOP 1 SNo FROM CreditCardMaster WHERE UploadID=" + uploadId);
            if (used != null && used.Rows.Count > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('This format is used on a credit card and cannot be deleted.');", true);
                return;
            }

            if (Query.ShowResult.DMLanguage("DELETE FROM tbl_UploadFormat WHERE UploadID=" + uploadId))
            {
                BindGrid();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Deleted Successfully.');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Deleting.');", true);
            }
        }
    }
}
