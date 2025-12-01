using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace IMS.Mobile
{
    public partial class CreditCardUploadFile : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["SNO"] != null)
                {
                    txtSno.Text = Request.QueryString["SNO"];
                    BindGrid();
                }
                else
                {
                    Response.Redirect("CreditCardVoucher.aspx");
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string fileName = null;
            string file = null;
            string filePath = null;

            try
            {
                if (flUploadImage != null && flUploadImage.HasFile)
                {
                    string imgType = flUploadImage.PostedFile.ContentType;
                    string imgName = Path.GetFileName(flUploadImage.PostedFile.FileName);

                    if (!string.IsNullOrEmpty(imgName))
                    {
                        // Allowed file types
                        if (imgType == "image/jpeg" || imgType == "image/jpg" || imgType == "image/pjpeg" ||
                            imgType == "application/msword" || imgType == "text/plain" ||
                            imgType == "application/vnd.ms-excel" || imgType == "application/pdf")
                        {
                            //  Build safe file name (Credit Card SNO + original name)
                            file = (txtSno.Text).Replace("/", " ") + "_" + imgName;

                            //  Save to FileUpload/CPayments folder
                            string uploadFolder = Server.MapPath("~/FileUpload/CPayments/");
                            if (!Directory.Exists(uploadFolder))
                                Directory.CreateDirectory(uploadFolder);

                            filePath = Path.Combine(uploadFolder, file);

                            if (File.Exists(filePath))
                                File.Delete(filePath);

                            flUploadImage.SaveAs(filePath);
                            fileName = file;
                        }
                        else
                        {
                            lblInvalidUser.Text = "Invalid file type. Please upload PDF, Word, Excel, or Image.";
                            return;
                        }
                    }
                }

                // Insert into database if file uploaded
                if (!string.IsNullOrEmpty(fileName))
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        string query = "INSERT INTO CreditCardExpFile (CreditCardExpSNO, ExpLink) VALUES (@SNO, @ExpLink)";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@SNO", txtSno.Text);
                        cmd.Parameters.AddWithValue("@ExpLink", fileName);
                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }

                    lblInvalidUser.ForeColor = System.Drawing.Color.Green;
                    lblInvalidUser.Text = "File uploaded and saved successfully!";
                    BindGrid();
                }
                else
                {
                    lblInvalidUser.Text = "Please select a valid file to upload.";
                }
            }
            catch (Exception ex)
            {
                lblInvalidUser.ForeColor = System.Drawing.Color.Red;
                lblInvalidUser.Text = "Error: " + ex.Message;
            }
        }

        private void BindGrid()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                if (Request.QueryString["SNO"] != null)
                {
                    DataTable dt = new DataTable();
                    using (SqlCommand cmd2 = new SqlCommand("SELECT * FROM CreditCardExpFile WHERE CreditCardExpSNO = @SNO", con))
                    {
                        cmd2.Parameters.AddWithValue("@SNO", Request.QueryString["SNO"]);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd2))
                        {
                            da.Fill(dt);
                        }
                    }                    
                    gvCrCard.DataSource = dt;
                    gvCrCard.DataBind();
                }
            }
        }

        // Row delete event for GridView (optional)
        protected void gvCrCard_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvCrCard.DataKeys[e.RowIndex].Value);

            string fileName = "";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT ExpLink FROM CreditCardExpFile WHERE ID=@ID", con);
                cmd.Parameters.AddWithValue("@ID", id);
                con.Open();
                fileName = Convert.ToString(cmd.ExecuteScalar());
                con.Close();
            }

            // Delete record
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM CreditCardExpFile WHERE ID=@ID", con);
                cmd.Parameters.AddWithValue("@ID", id);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            // Delete file from server
            if (!string.IsNullOrEmpty(fileName))
            {
                string filePath = Server.MapPath("~/FileUpload/CPayments/" + fileName);
                if (File.Exists(filePath))
                    File.Delete(filePath);
            }

            BindGrid();
        }        
        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.RemoveAll();
            Session.Abandon();
            Response.Redirect("default.aspx");
        }
    }
}
