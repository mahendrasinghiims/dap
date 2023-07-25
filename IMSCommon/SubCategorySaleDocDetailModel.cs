using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
   public class SubCategorySaleDocDetailModel
    {
        public decimal SaleDocDetailId { get; set; }
        public decimal SaleDocId { get; set; }
        public int ItemSubCategoryId { get; set; }
        public decimal Quantity { get; set; }
        public DateTime SaleDocDate { get; set; }
        public decimal NetAmount { get; set; }
    }
}
