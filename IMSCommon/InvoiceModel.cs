using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    public class InvoiceModel
    {
        /// <summary>
        /// Class Constructor
        /// </summary>
        public InvoiceModel()
        {
            InvoiceModelList = new List<InvoiceDetailModel>();
        }
        // Public Properties
        public List<InvoiceDetailModel> InvoiceModelList { get; set; }
        public decimal InvoiceId { get; set; }
        public decimal SNo { get; set; }
        public string CompanyId { get; set; }
        public string SiteId { get; set; }
        public string ReceiptNo { get; set; }
        public string InvoiceFileName { get; set; }
        public DateTime ReceiptDate { get; set; }
        public string StrReceiptDate { get; set; }
        public string PONo { get; set; }
        public DateTime PODate { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string StrInvoiceDate { get; set; }
        public string DeliveryDocumentNo { get; set; }
        public DateTime DeliveryDocumentDate { get; set; }
        public int VendorId { get; set; }
        public string Vendor { get; set; }
        public string Address { get; set; }
        public string InitiateBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime ?InitiateDate { get; set; }
        public string InitiateComment { get; set; }
        public string App1 { get; set; }
        public DateTime App1Date { get; set; }
        public string App1Comment { get; set; }
        public string App2 { get; set; }
        public DateTime App2Date { get; set; }
        public string App2Comment { get; set; }
        public string App3 { get; set; }
        public DateTime App3Date { get; set; }
        public string App3Comment { get; set; }
        public string App4 { get; set; }
        public DateTime App4Date { get; set; }
        public string App4Comment { get; set; }
        public string App5 { get; set; }
        public DateTime App5Date { get; set; }
        public string App5Comment { get; set; }
        public string PrintComment { get; set; }
        public int Status { get; set; }
        public string StrStatus { get; set; }
        public DateTime PrintDate { get; set; }
        public string ClaimFormNo { get; set; }
        public string CheckedBy { get; set; }
        public string VerifiedBy { get; set; }
        public decimal InvoiceAmount { get; set; }
        public decimal InvoiceGstAmount { get; set; }
        public decimal InvoicePstAmount { get; set; }
        public decimal InvoiceTotalAmount { get; set; }
        public DateTime SessionEntryDate { get; set; }
        public bool IsCashPaid { get; set; }
        public decimal AmountPaidByDrawer { get; set; }
        public decimal AmountPaidBySafe { get; set; }
        public decimal StorePurchPO { get; set; }
        public int AuditStatus { get; set; }
        public bool IsApproved { get; set; }
        public string EODFileID { get; set; }
        public int CreatedBy { get; set; }
        public string GeneralComment { get; set; }
    }
}