using System;

/*#######################################################################
       [ TIMES ANGLE ]
  Author: Rupam Singh
  Created Date: 07-April-2020
  Updated Date: 07-April-2020
  #######################################################################*/

namespace IMSCommon
{
    [Serializable]
    public class UOMModel
    {
        public int UOMId { get; set; }
        public int UOMCompoundId { get; set; }
        public decimal UOMCompoundValue { get; set; }
        public decimal UOMValue { get; set; }
        public string UOMName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public int StartIndex { get; set; }
        public int PageSize { get; set; }
        public string SearchKeyword { get; set; }
        public string ActiveStatus { get; set; }
        public string StrIsCompound { get; set; }
        public string StrUOMCompoundValue { get; set; }
        public string TypeOfUnit { get; set; }
        public decimal? SalePricePerUOM { get; set; }
        public decimal? PurchasePricePerPack { get; set; }
    }
}
