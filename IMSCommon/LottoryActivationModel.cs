using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    public class LottoryActivationModel
    {
        public decimal LottoActivationId { get; set; }
        public decimal Pk_ItemId { get; set; }
        public decimal InwardQuantity { get; set; }
        public decimal OutwardQuantity { get; set; }
        public string SiteId { get; set; }
        public string EmployeeId { get; set; }
        public string CreatedBy { get; set; }
        public DateTime ActivationDate { get; set; }
    }
    public class LottoryReturnModel
    {
        public decimal LottoReturnId { get; set; }
        public decimal Pk_ItemId { get; set; }
        public decimal InwardQuantity { get; set; }
        public decimal OutwardQuantity { get; set; }
        public string SiteId { get; set; }
        public string EmployeeId { get; set; }
        public string CreatedBy { get; set; }
        public DateTime ReturnDate { get; set; }
    }
}
