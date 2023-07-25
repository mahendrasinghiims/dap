using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    [Serializable]
    public class SettlementVoucherModel
    {
        public List<SettlementVoucherDetailModel> SettlementVoucherDetailModelList { get; set; } = new List<SettlementVoucherDetailModel>();
        public decimal SettlementVoucherId { get; set; }
        public string VoucherNo { get; set; }
        public string SiteId { get; set; }
        public DateTime VoucherDate { get; set; }
        public string StrVoucherDate { get; set; }
        public string CreatedBy { get; set; }
        public string InitiatorComment { get; set; }
        public bool IsSubmitted { get; set; }
        public string App1 { get; set; }
        public string App2 { get; set; }
        public int Status { get; set; }
        public string  FileUrl { get; set; }
    }
}
