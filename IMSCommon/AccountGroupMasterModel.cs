using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    public class AccountGroupMasterModel
    {
        public int AccountGroupTypeID { get; set; }
        public string AccountGroupTypeName { get; set; }
        public Boolean IsDeleted { get; set; }


        public int SubAccountGroupTypeID { get; set; }
        public string SubAccountGroupTypeName { get; set; }


        public int SubSubAccountGroupTypeID { get; set; }
        public string SubSubAccountGroupTypeName { get; set; }

    }
}
