
/*
 ****************************************************
 Author: Satyendra Singh
 Created Date: 15-November-2019
 Updated Date: 15-November-2019
 ****************************************************
 */

namespace IMSCommon
{
    public class AccountGroupModel
    {
        public int AccountGroupId { get; set; }
        public int ParentGroupId { get; set; }
        public string ParentGroupName { get; set; }
        public int AccountGroupTypeId { get; set; }
        public string AccountGroupTypeName { get; set; }
        public string AccountGroupName { get; set; }
        public bool IsActive { get; set; }
        public bool IsSystemManaged { get; set; }
        public int CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
    }
}
