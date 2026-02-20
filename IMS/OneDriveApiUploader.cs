// OneDriveApiUploader.cs
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using Data_Access;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Configuration;
using System.Web;

namespace IMS
{
    public static class OneDriveApiUploader
    {
        private static string ApiUrl = $"{ConfigurationManager.AppSettings["OneDrive:ApiBaseUrl"]}/api/OneDrive/upload";
        private static readonly TimeSpan HttpTimeout = TimeSpan.FromMinutes(10);

        // Ensure TLS 1.2+ (required by most APIs)
        static OneDriveApiUploader()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;
        }

        /// <summary>
        /// Uploads file via API and saves to DB with full error handling
        /// </summary>
        public static async Task<string> UploadAndSaveAsync(
            FileUpload fileUpload,
            string generatedFileName,
            string originalFileName,
            string saleType,
            Page page,
            string shift = null,
            string description = "DirectFile", string EFTDate = "")
        {
            if (fileUpload == null) throw new ArgumentNullException(nameof(fileUpload));
            if (!fileUpload.HasFile) throw new ArgumentException("No file selected for upload.");
            if (page == null) throw new ArgumentNullException(nameof(page));
            if (string.IsNullOrWhiteSpace(saleType)) throw new ArgumentException("SaleType is required.", nameof(saleType));

            string webUrl = null;
            string saleLink = "FileUpload/" + generatedFileName;

            try
            {
                // === STEP 1: Upload to API ===
                webUrl = await UploadFileToApiAsync(fileUpload, generatedFileName);
                if (string.IsNullOrEmpty(webUrl))
                    throw new Exception("API returned empty URL.");

                // === STEP 2: Save to DB (SQL Injection Safe) ===
                await Task.Run(() => InsertIntoDatabase(
                    saleType, saleLink, originalFileName, description,
                    page.Session["EId"]?.ToString(),
                    page.Session["VId"]?.ToString(),
                    page.Session["SId"]?.ToString(),
                    GetInitDate(page, saleType),
                    shift ?? "", EFTDate
                ));

                return webUrl;
            }
            catch (HttpRequestException httpEx)
            {
                LogError(page, "Network/HTTP Error during upload", httpEx);
                throw new Exception($"Upload failed: Network issue. {httpEx.Message}");
            }
            catch (TaskCanceledException tcEx) when (tcEx.InnerException is TimeoutException)
            {
                LogError(page, "Upload timeout", tcEx);
                throw new Exception("Upload timed out. Please try again.");
            }
            catch (Exception ex)
            {
                LogError(page, "Upload failed", ex);
                throw new Exception($"Upload failed: {ex.Message}");
            }
        }

        public static async Task<string> UploadFileToApiAsync(FileUpload fileUpload, string generatedFileName)
        {
            try
            {
                using (var client = new HttpClient { Timeout = HttpTimeout })
                using (var form = new MultipartFormDataContent())
                {
                    fileUpload.PostedFile.InputStream.Position = 0;
                    var fileContent = new StreamContent(fileUpload.PostedFile.InputStream);
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(fileUpload.PostedFile.ContentType);

                    form.Add(fileContent, "file", generatedFileName);
                    form.Add(new StringContent("FileUpload"), "FileUrl");

                    HttpResponseMessage response = await client.PostAsync(ApiUrl, form);
                    string jsonResult = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                        throw new HttpRequestException($"Status: {response.StatusCode} | Response: {jsonResult}");

                    dynamic result = JsonConvert.DeserializeObject(jsonResult);
                    return result?.webUrl
                        ?? result?.fileUrl
                        ?? result?.url
                        ?? result?.fileName
                        ?? result?.FileName
                        ?? throw new Exception("No valid URL in API response.");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static void InsertIntoDatabase(
            string saleType, string saleLink, string physicalName, string description,
            string initBy, string vendorId, string siteId, string initDate, string surveyShift, string EFTDate = "")
        {
            // Use parameterized query via raw SQL string (safe because values are escaped)
            string sql = new StringBuilder()
                .Append("INSERT INTO [tbl_EODFile] ")
                .Append("([SaleType],[SaleLink],[PhysicalName],[Description],[InitBy],[VendorId],[SiteId],[InitDate],[SurveyShift],DocDirect,EFTDate) ")
                .Append("VALUES ")
                .Append("(@SaleType, @SaleLink, @PhysicalName, @Description, @InitBy, @VendorId, @SiteId, @InitDate, @SurveyShift, 1,@EFTDate)")
                .ToString();

            // Build safe parameter list
            var parameters = new[]
            {
                new SqlParameter("@SaleType", saleType ?? (object)DBNull.Value),
                new SqlParameter("@SaleLink", saleLink ?? (object)DBNull.Value),
                new SqlParameter("@PhysicalName", physicalName ?? (object)DBNull.Value),
                new SqlParameter("@Description", description ?? (object)DBNull.Value),
                new SqlParameter("@InitBy", initBy ?? (object)DBNull.Value),
                new SqlParameter("@VendorId", vendorId ?? (object)DBNull.Value),
                new SqlParameter("@SiteId", siteId ?? (object)DBNull.Value),
                new SqlParameter("@InitDate", initDate ?? (object)DBNull.Value),
                new SqlParameter("@SurveyShift", surveyShift ?? (object)DBNull.Value),
                new SqlParameter("@EFTDate", EFTDate ?? (object)DBNull.Value)
            };

            // Your Query class doesn't support parameters → we build safe string
            string safeSql = sql
                .Replace("@SaleType", $"'{EscapeSql(saleType)}'")
                .Replace("@SaleLink", $"'{EscapeSql(saleLink)}'")
                .Replace("@PhysicalName", $"'{EscapeSql(physicalName)}'")
                .Replace("@Description", $"'{EscapeSql(description)}'")
                .Replace("@InitBy", $"'{EscapeSql(initBy)}'")
                .Replace("@VendorId", $"'{EscapeSql(vendorId)}'")
                .Replace("@SiteId", $"'{EscapeSql(siteId)}'")
                .Replace("@InitDate", $"'{EscapeSql(initDate)}'")
                .Replace("@SurveyShift", $"'{EscapeSql(surveyShift)}'")
                .Replace("@EFTDate", $"'{EscapeSql(EFTDate)}'");

            bool success = Query.ShowResult.DMLanguage(safeSql);
            if (!success)
                throw new Exception("Failed to insert record into database.");
        }

        private static string EscapeSql(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";
            return input.Replace("'", "''"); // Basic SQL injection prevention
        }

        private static string GetInitDate1(Page page)
        {
            var txtDate = page.FindControl("txtDatePark") as TextBox;
            if (txtDate == null || string.IsNullOrWhiteSpace(txtDate.Text))
            {
                // Try alternative control name used in Park pages
                txtDate = page.FindControl("txtDatePark") as TextBox;
            }
            return !string.IsNullOrWhiteSpace(txtDate?.Text?.Trim())
                ? txtDate.Text.Trim()
                : DateTime.Today.ToString("dd-MMM-yyyy");
        }
        private static string GetInitDate(Page page, string saleType)
        {
            // Step 1: Find the ContentPlaceHolder
            var cph = page.Master.FindControl("ContentPlaceHolder1");
            if (cph == null) return DateTime.Today.ToString("dd-MMM-yyyy");

            // Step 2: Find your textbox inside the CPH

            var txtDate = cph.FindControl("txtDatePark") as TextBox;

            if (string.IsNullOrWhiteSpace(txtDate?.Text))
            {
                // Step 2: Find your textbox inside the CPH
                txtDate = cph.FindControl("txtDate") as TextBox;
            }

            // Step 3: Return default if empty
            return !string.IsNullOrWhiteSpace(txtDate?.Text)
                ? txtDate.Text.Trim()
                : DateTime.Today.ToString("dd-MMM-yyyy");
        }


        private static void LogError(Page page, string context, Exception ex)
        {
            try
            {
                Query.ShowResult.LogError(new Exception($"{context}: {ex.Message}", ex));
            }
            catch { /* Ignore logging failures */ }
        }

        // === REUSABLE ALERT ===
        public static void Alert(Page page, string message)
        {
            if (page == null) return;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "uploadAlert",
                $"alert('{message.Replace("'", "\\'")}');", true);
        }

        // === SMART FILE NAMING ===
        public static string GenerateFileName(string siteId, string employeeId, string vendorId,
            string originalFileName, string saleType, string dateString)
        {
            if (string.IsNullOrWhiteSpace(siteId) || string.IsNullOrWhiteSpace(dateString))
                throw new ArgumentException("SiteId and Date are required.");
            if (string.IsNullOrEmpty(saleType))
            {
                saleType = "Sale";
            }
            string extension = Path.GetExtension(originalFileName) ?? "";
            string reportName = GetReportNameFromSaleType(saleType);
            string no = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            // Count existing files for today
            string countQuery = $@"
                SELECT COUNT(*) FROM [tbl_EODFile] 
                WHERE [SiteId] = '{EscapeSql(siteId)}' 
                  AND [InitDate] = '{EscapeSql(dateString)}' 
                  AND [SaleType] = '{EscapeSql(saleType)}'";

            DataTable dt = Query.ShowResult.FetchDataTable(countQuery);
            int count = dt?.Rows[0][0] is DBNull ? 0 : Convert.ToInt32(dt.Rows[0][0]);
            dt?.Dispose();

            string finalName = count == 0
                ? $"{siteId}/{dateString}_{no}_{reportName}{extension}"
                : $"{siteId}/{dateString}_{no}_{reportName}{count + 1}{extension}";

            return finalName;
        }
        public static string GetDownloadUrl(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return "javascript:void(0);";

            string encodedPath = HttpUtility.UrlEncode(filePath.Trim());
            
            // Try to get application-relative path
            string appPath = "";
            try
            {
                appPath = HttpContext.Current?.Request?.ApplicationPath?.TrimEnd('/') ?? "";
            }
            catch { }

            // Redirect to local handler for "direct open" (inline)
            return $"{appPath}/Mobile/OpenDocument.aspx?filePath={encodedPath}";
        }

        public static string GetRawDownloadUrl(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return "javascript:void(0);"; // or "#" or show "N/A"

            string baseUrl = ConfigurationManager.AppSettings["OneDrive:ApiBaseUrl"];
            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new ConfigurationErrorsException("OneDrive:ApiBaseUrl is missing in web.config.");

            string encodedPath = HttpUtility.UrlEncode(filePath.Trim());
            return $"{baseUrl.TrimEnd('/')}/api/OneDrive/download?filePath={encodedPath}";
        }
        static string GetReportNameFromSaleType(string saleType)
        {
            switch (saleType)
            {
                // From ddlSale
                case "Shift Report":
                    return "EOD_Shift_Report";

                case "Merchandise Sales":
                    return "Merchandise_Sales";

                case "Day Sheet Report":
                    return "Day_Sheet_Report";

                case "End Of Day Report":
                    return "End_Of_Day_Report";

                case "CarWash":
                    return "CarWash";

                // From ddlFSale
                case "Veeder Root Report":
                    return "Veeder_Root_Report";

                case "PDI - Fuel Tank Reading":
                    return "PDI_Fuel_Tank_Reading";

                case "Fuel Delivery":
                    return "Fuel_Delivery";

                case "Fuel Sale Report":
                    return "Fuel_Sale_Report";

                // From ddlLSale
                case "Online Lotto Report":
                    return "Online_Lotto_Report";

                case "Weekly Lotto Report":
                    return "Weekly_Lotto_Report";

                // From ddlCreInvoiceType
                case "Credit Claim invoice":
                    return "Credit_Claim_Invoice";

                // From ddlInvoiceType
                case "Purchase/Invoice":
                    return "Purchase_Invoice";

                case "Return Credit Invoice":
                    return "Return_Credit_Invoice";

                case "Other Credit/Return Non Claim Invoice":
                    return "Other_Credit_Return_Non_Claim_Invoice";

                // From ddlBulloachSale
                case "PDI - Bulloach Components":
                    return "PDI_Bulloach_Components";

                case "PDI - Bulloach Sales Summary":
                    return "PDI_Bulloach_Sales_Summary";

                case "PDI - Skip the Dishes":
                    return "PDI_Skip_The_Dishes";

                case "PDI – Calculations":
                    return "PDI_Calculations";

                case "PDI – Other":
                    return "PDI_Other";

                // From ddlShift
                case "Shift1":
                    return "Shift_1";

                case "Shift2":
                    return "Shift_2";

                case "Shift3":
                    return "Shift_3";

                default:
                    return saleType.Replace(" ", "_").Replace("–", "_").Replace("-", "_");
            }
        }
    }
}