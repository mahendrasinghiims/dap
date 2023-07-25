using IMSDataProvider;

/*#######################################################################
                                                  Author: Satyendra Singh 
  #######################################################################*/

namespace IMS.Helper
{
    public class ScreenMessage
    {

        #region [Get Screen Message By Id]
        public static string GetScreenMessage(int messageId)
        { return new ScreenMessageProvider().GetMessageById(messageId); }
        #endregion
    }
}