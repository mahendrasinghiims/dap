using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    public class SubAccountGroupModel
    {
        public int SubAccountGroupTypeID { get; set; }
        public int AccountGroupTypeID { get; set; }
        public string SubAccountGroupTypeName { get; set; }
        public Boolean IsDeleted { get; set; }
    }
}
