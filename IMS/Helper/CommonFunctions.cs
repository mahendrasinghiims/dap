
#region [ Namespaces ]

using System.Collections.Generic;
using System.Web.UI.WebControls;

#endregion

/*
 ****************************************************
 Author: Satyendra Singh
 Created Date: 16-November-2019
 Updated Date: 16-November-2019
 ****************************************************
 */

namespace IMS.Helper
{
    public class CommonFunctions
    {

        #region [Bind Drop Down Generic]
        /// <summary>
        /// Common Function - Bind Drop Down Generic
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="tSource"></param>
        /// <param name="dataValueField"></param>
        /// <param name="dataTextField"></param>
        /// <param name="dropDownList"></param>
        public static void BindDropDownGeneric<T>(List<T> tSource, string dataValueField,
                                                                              string dataTextField, DropDownList dropDownList)
        {
            dropDownList.DataSource = tSource;
            dropDownList.DataBind();
            dropDownList.DataValueField = dataValueField;
            dropDownList.DataTextField = dataTextField;
            dropDownList.DataBind();
        }
        #endregion

        #region [Bind Grid View Generic]
        /// <summary>
        /// Common Function - Bind Grid View Generic
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="tSource"></param>
        /// <param name="dataValueField"></param>
        /// <param name="dataTextField"></param>
        /// <param name="dropDownList"></param>
        public static void BindGridViewGeneric<T>(List<T> tSource, GridView gridView)
        { gridView.DataSource = tSource; gridView.DataBind(); }
        #endregion

    }
}