using System;

/*
 ****************************************************
 Author: Satyendra Singh
 Created Date: 01-December-2019
 Updated Date: 01-December-2019
 ****************************************************
 */

namespace IMSCommon
{
    public class CashBookReportModel
    {
        public DateTime TransactionDate { get; set; }
        public string StrTransactionDate { get; set; }
        public string Particulars { get; set; }
        public string VoucherNo { get; set; }
        public int VoucherTypeId { get; set; }
        public string VoucherType { get; set; }
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
        public decimal BalanceAmount { get; set; }
        public decimal BalanceQuantity { get; set; }
        public decimal InwardQunatity { get; set; }
        public decimal OutwardQunatity { get; set; }

        public string StrInwardQunatity { get; set; }
        public string StrOutwardQunatity { get; set; }

        public string StrDebitAmount { get; set; }
        public string StrCreditAmount { get; set; }
        public string StrBalanceAmount { get; set; }
        public string StrBalanceQuantity { get; set; }
        public decimal LedgerTransactionID { get; set; }
    }
}
