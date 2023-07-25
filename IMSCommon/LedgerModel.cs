
/*
 ****************************************************
 Author: Satyendra Singh
 Created Date: 15-November-2019
 Updated Date: 15-November-2019
 ****************************************************
 */

using System;

namespace IMSCommon
{
    [Serializable]
    public class LedgerModel
    {
        public int LedgerId { get; set; }
        public int VendorId { get; set; }
        public string VendorName { get; set; }
        public int AccountGroupId { get; set; }
        public decimal LedgerOpeningAmount { get; set; }
        public bool IsDebit { get; set; }
        public string AccountGroupName { get; set; }
        public int LedgerAccount { get; set; }
        public string LedgerAccountNameNumber { get; set; }
        public string LedgerAccountName { get; set; }
        public bool IsSystemManaged { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }

        public decimal LedgerDebitOpeningAmount { get; set; }
        public decimal LedgerCreditOpeningAmount { get; set; }
        public int SubAccountGroupId { get; set; }
        public int SubSubAccountGroupId { get; set; }
    }
}
