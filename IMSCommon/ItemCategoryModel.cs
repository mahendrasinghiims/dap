using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    public class ItemCategoryModel
    {
        public int ItemCategoryId { get; set; }
        public string ItemCategoryName { get; set; }
        public string ItemCategoryCode { get; set; }


        public int ItemSubCategoryId { get; set; }
        public string ItemSubCategoryName { get; set; }
        public string ItemSubCategoryCode { get; set; }

        // Sub Sub Category
        public int SubSubCategoryId { get; set; }
        public string SubSubCategoryCode { get; set; }
        public string SubSubCategoryName { get; set; }

        public int InventoryLedgerId { get; set; }
        public string InventoryLedgerName { get; set; }
        public int SalesLedgerId { get; set; }
        public string SalesLedgerName { get; set; }
    }
}
