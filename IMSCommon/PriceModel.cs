using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
   public class PriceModel
    {
        public int PriceMasterId { get; set; }
        public decimal Pk_ItemId { get; set; }
        public decimal PurchasePricePerPack { get; set; }
        public decimal PurchasePricePerUOM { get; set; }
        public decimal Discount { get; set; }
        public decimal SalePrice { get; set; }
        public decimal SalePricePerUOM { get; set; }
    }
}
