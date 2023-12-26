using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon.Interfaces
{
   public interface ISmokeMargin
    {
        List<ItemModel> GetItemList(int categoryId);
    }
}
