using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    public class SubSubAccountGroupModel
    {
        public int SubAccountGroupTypeID { get; set; }
        public int SubSubAccountGroupTypeID { get; set; }
        public string SubSubAccountGroupTypeName { get; set; }
        public Boolean IsDeleted { get; set; }
    }
}
