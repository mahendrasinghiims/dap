using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
   public class TaxModel
    {
        public int TaxId { get; set; }
        public string Name { get; set; }
        public decimal Value { get; set; }
        public string StrValue { get; set; }

        public string StrDate { get; set; }
    }
}
