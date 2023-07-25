using System;

namespace IMSCommon
{
    [Serializable]
    public class InvoiceDetailModel
    {
        public decimal InvoiceDetailId { get; set; }
        public decimal InvoiceId { get; set; }
        public DateTime EntryDate { get; set; }
        public decimal Pk_ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal OrderedQunatity { get; set; }
        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }
        public decimal GST { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsShortage { get; set; }
        public string UOM { get; set; }
        public int UOMId { get; set; }
        public string UOMName { get; set; }
        public string UOMValue { get; set; }
        public decimal UOMCompoundValue { get; set; }
        public decimal RecievedQty { get; set; }
        public decimal DifferenceQty { get; set; }
        public decimal ClaimedAmount { get; set; }
        public decimal ClaimedGST { get; set; }
        public decimal ClaimedTotalAmount { get; set; }
        public string ClaimNo { get; set; }
        public DateTime ClaimDate { get; set; }

        public string ItemCategoryName { get; set; }
        public int ParentItem { get; set; }

    }
}
