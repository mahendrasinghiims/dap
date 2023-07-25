using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    [Serializable]
    public class InternalStockTransferDetailModel
    {
        public decimal StockTransferVoucherDetailId { get; set; }
        public decimal StockTransferVoucherId { get; set; }
        public decimal Pk_ItemId { get; set; }
        public string ItemName { get; set; }
        public string UOM { get; set; }
        public decimal ItemQuantity { get; set; }
        public decimal ItemQuantityForSplitValue { get; set; }
        public int UOMId { get; set; }
        public int UOMCompoundId { get; set; }
        public decimal UOMCompoundValue { get; set; }
        public int StockPointId { get; set; }
        public decimal Total { get; set; }
    }
}
