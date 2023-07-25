using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    public class PhoneCardModel
    {
        public PhoneCardModel()
        {
            SalesDocVoucherDetailModelList = new List<PhoneCardSalesDocVoucherDetailModel>();
        }
        public Int64 PK_PhoneCardId { get; set; }
        public string PhoneCard { get; set; }
        public decimal Price { get; set; }
        public decimal ActivationFee { get; set; }
        public decimal GST { get; set; }
        public string CreatedBy { get; set; }
        public string StrCreatedDate { get; set; }
        public decimal PhoneCardSaleVoucherId { get; set; }

        public string PhoneCardSaleVoucherNo { get; set; }
        public string SiteId { get; set; }
        public string StrSessionDate { get; set; }
        public string App1 { get; set; }
        public string App1Comment { get; set; }
        public string App2 { get; set; }
        public string App2Comment { get; set; }
        public string App3 { get; set; }
        public string App3Comment { get; set; }
        public string App4 { get; set; }
        public string App4Comment { get; set; }
        public decimal TotalQuantity { get; set; }
        public decimal TotalAmount { get; set; }
        public List<PhoneCardSalesDocVoucherDetailModel> SalesDocVoucherDetailModelList { get; set; }
        public List<PhoneCardModel> SalesDocVoucherItemList { get; set; }
        public string InitiateComment { get; set; }
    }
    public class PhoneCardSalesDocVoucherDetailModel
    {
        public string PhoneCard { get; set; }
        public decimal Quantity { get; set; }
        public decimal Total { get; set; }
        public decimal Price { get; set; }
        public decimal ActivationFee { get; set; }
        public decimal GST { get; set; }
        public decimal PhoneCardSaleVoucherId { get; set; }
        public Int64 PK_PhoneCardId { get; set; }


        public string App1 { get; set; }
        public string App1Comment { get; set; }
        public string App2 { get; set; }
        public string App2Comment { get; set; }
        public string App3 { get; set; }
        public string App3Comment { get; set; }
        public string PhoneCardSaleVoucherNo { get; set; }
        public string ItemId { get; set; }
        public string SerialNo { get; set; }
    }


}
