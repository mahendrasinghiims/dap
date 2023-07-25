using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IMSCommon;
using IMSEntityModel;

namespace IMSDataProvider
{
    public class PriceProvider
    {
        public decimal GetItemId()
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal pk_ItemId = db.tbl_Item.Select(cc => cc.Pk_ItemId).LastOrDefault();
                return pk_ItemId;
            }
        }
    }
}
