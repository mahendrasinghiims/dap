using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    public class ConsolidateModel
    {
        public decimal ConsolidateFileId { get; set; }
        public string CompId { get; set; }
        public string SiteId { get; set; }
        public string SaleDocId { get; set; }
        public string SaleDate { get; set; }
        public string EODReconsolidation { get; set; }
        public string FuelSale { get; set; }
        public string TobaccoSale { get; set; }
        public string LottoSale { get; set; }
        public string MilkSale { get; set; }
        public string WWFSale { get; set; }
        public string GiftSale { get; set; }
        public string PhoneSale { get; set; }
        public string PurchaseSale { get; set; }
        public string BankSale { get; set; }
        public string MiscSale { get; set; }
        public decimal VendorPayout { get; set; }
        public decimal LottoPayout { get; set; }
        public decimal CashPaid { get; set; }
        public decimal CashReceived { get; set; }
        public decimal CashPayoutId { get; set; }
        public decimal BankdropId { get; set; }
        public decimal AvailBankDrop { get; set; }
        public decimal ActualBankDrop { get; set; }
        public string InitiateBy { get; set; }
        public DateTime InitiateDate { get; set; }
        public string InitiateComment { get; set; }
        public string App1 { get; set; }
        public DateTime App1Date { get; set; }
        public string App1Comment { get; set; }
        public string App2 { get; set; }
        public DateTime App2Date { get; set; }
        public string App2Comment { get; set; }
        public string App3 { get; set; }
        public DateTime App3Date { get; set; }
        public string App3Comment { get; set; }
        public string App4 { get; set; }
        public DateTime App4Date { get; set; }
        public string App4Comment { get; set; }
        public string App5 { get; set; }
        public DateTime App5Date { get; set; }
        public string App5Comment { get; set; }
        public string PrintComment { get; set; }
        public int Status { get; set; }
        public DateTime PrintDate { get; set; }
        public decimal StorePurchasePO { get; set; }
        public decimal ThirdPartyEmpPO { get; set; }
        public decimal MgtPO { get; set; }

        public decimal FuelSaleAmount { get; set; }
        public decimal MerchandiseAmount { get; set; }
        public decimal GrandTotal { get; set; }
        public string StrInitDate { get; set; }
        public DateTime SaleDocDate { get; set; }
        public decimal GrandTotalCashPaid { get; set; }
        public decimal GiftCertificateUSDollar { get; set; }
        public decimal CashShortAddedChange { get; set; }
        public decimal CashPayoutFromDrawer { get; set; }

        public string TobbacoB { get; set; }
        public string TobbacoF { get; set; }
        public string E_CigFront { get; set; }
        public string E_CigBack { get; set; }
        public string MilkPhy { get; set; }
        public string WWFInv { get; set; }
        public string LottoBack { get; set; }
        public string LottoFront { get; set; }
    }
}
