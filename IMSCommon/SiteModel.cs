using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    public class SiteModel
    {
        public int SiteId { get; set; }
        public int SNo { get; set; }
        public int PetroBrandId { get; set; }
        public string VendorId { get; set; }
        public string SiteCode { get; set; }
        public string SiteCodebyVendor { get; set; }
        public string SiteName { get; set; }
        public string SiteAdd { get; set; }
        public int SiteCountry { get; set; }
        public int SiteState { get; set; }
        public int SiteCity { get; set; }
        public string SitePin { get; set; }
        public string ContactNo { get; set; }
        public string EmailId { get; set; }
        public string SSVR { get; set; }
        public string DEO { get; set; }
    }
}
