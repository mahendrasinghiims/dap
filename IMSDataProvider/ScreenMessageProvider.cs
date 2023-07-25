
#region [ Namespaces ]

using IMSEntityModel;
using System;
using System.Linq;

#endregion

/*#######################################################################
                                                  Author: Satyendra Singh 
  #######################################################################*/

namespace IMSDataProvider
{
    public class ScreenMessageProvider
    {

        #region [Get Screen Message By Id]
        /// <summary>
        /// Data Provider - Get Screen Message By Id
        /// </summary>
        /// <param name="msgId"></param>
        /// <returns></returns>
        public string GetMessageById(int msgId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    string screenMessage = db.Messages.Where(cc => cc.MessageID == msgId)
                                                         .Select(cc => cc.MessageType.MessageType1 + ": " + cc.Message1).FirstOrDefault();
                    return string.IsNullOrEmpty(screenMessage) ? "Error: Error retriving Message" : screenMessage;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return "Error: Oops, something went worng";
            }
        }
        #endregion

    }
}
