using System;
using System.Collections.Generic;

namespace IMSCommon
{
    [Serializable]
    public class OtherModel
    {
        public OtherModel()
        {
            SalesDocVoucherDetailModelList = new List<OtherModel>();
        }
        // Public Properties
        public List<OtherModel> SalesDocVoucherDetailModelList { get; set; }
        public decimal CardActivationId { get; set; }
        public string ItemName { get; set; }
        public decimal ActivationAmount { get; set; }
        public DateTime ActivationDate { get; set; }
        public string StrSessionDate { get; set; }
        public string SiteCode { get; set; }
        public string SiteName { get; set; }
        public string EmployeeId { get; set; }
        public decimal PkItemId { get; set; }
        public decimal ActivationFee { get; set; }
        public string PkItemName { get; set; }
        public decimal SoldAmount { get; set; }
        public decimal CardSaleDocVoucherId { get; set; }
        public string CardSaleDocVoucher { get; set; }
        public DateTime VoucherDate { get; set; }
        public decimal CardSaleDocVoucherDetailId { get; set; }
        public decimal TotalAmount { get; set; }
        public string CompId { get; set; }
    }
}
