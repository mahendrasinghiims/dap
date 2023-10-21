using System;

namespace IMSCommon
{
    [Serializable]
    public class CashPayoutDetailModel
    {
        public decimal EODCashpayoutDetailId { get; set; }
        public decimal EODCashpayoutId { get; set; }
        public decimal InvoiceId { get; set; }
        public string Item { get; set; }
        public decimal Qty { get; set; }
        public decimal InvoiceAmount { get; set; }
        public decimal InvoiceGST { get; set; }
        public decimal InvoiceTotalAmount { get; set; }
        public string InvoiceNo { get; set; }
        public decimal CashPO { get; set; }
        public string Vendor { get; set; }
        public string InvoiceFileName { get; set; }
        public DateTime TDate { get; set; }
        public decimal StorePurchPO { get; set; }
        public decimal ShortQty { get; set; }
        public decimal AmountPaidByDrawer { get; set; }
        public decimal AmountPaidBySafe { get; set; }

        public string EmployeeName { get; set; }
        public decimal CashPaidAmount { get; set; }
        public string EmployeeCode { get; set; }
        public string CreatedBy { get; set; }
        public DateTime SessionEntryDate { get; set; }
        public decimal EODCashPayoutEmployeeId { get; set; }

        public int EODCashPayoutManagementId { get; set; }
        public string ManagementEmpName { get; set; }
        public decimal ManagementEmpAmount { get; set; }
        public string ManagementEmpCode { get; set; }
        public int PaymentTypeId { get; set; }
        public string PaymentType { get; set; }
        public int EODCashReceivedEmployeeID { get; set; }
    }
    public class CashPayoutReceivedDetailModel
    {
        public decimal EODCashpayoutDetailId { get; set; }
        public decimal EODCashpayoutId { get; set; }
        public decimal InvoiceId { get; set; }
        public string Item { get; set; }
        public decimal Qty { get; set; }
        public decimal InvoiceAmount { get; set; }
        public decimal InvoiceGST { get; set; }
        public decimal InvoiceTotalAmount { get; set; }
        public string InvoiceNo { get; set; }
        public decimal CashPO { get; set; }
        public string Vendor { get; set; }
        public string InvoiceFileName { get; set; }
        public DateTime TDate { get; set; }
        public decimal StorePurchPO { get; set; }
        public decimal ShortQty { get; set; }
        public decimal AmountPaidByDrawer { get; set; }
        public decimal AmountPaidBySafe { get; set; }

        public string EmployeeName { get; set; }
        public decimal CashPaidAmount { get; set; }
        public string EmployeeCode { get; set; }
        public string CreatedBy { get; set; }
        public DateTime SessionEntryDate { get; set; }
        public decimal EODCashPayoutEmployeeId { get; set; }

        public int EODCashPayoutManagementId { get; set; }
        public string ManagementEmpName { get; set; }
        public decimal ManagementEmpAmount { get; set; }
        public string ManagementEmpCode { get; set; }
        public int PaymentTypeId { get; set; }
        public string PaymentType { get; set; }
    }
}
