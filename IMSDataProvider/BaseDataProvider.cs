using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;

namespace IMSDataProvider
{
    public class BaseDataProvider : DbContext
    {

        public BaseDataProvider()
           : base("RetailERPEntitiesPark")
        {
        }

        #region [Just Execute SQL Query]
        /// <summary>
        /// Just Execute SQL Query
        /// </summary>
        /// <param name="sqlQuery"></param>
        /// <param name="sqlParam"></param>
        /// <returns></returns>
        public Int32 JustExecuteSQLQuery(string sqlQuery, SqlParameter[] sqlParam)
        {
            try { return this.Database.ExecuteSqlCommand(sqlQuery, sqlParam); }
            catch (Exception ex) { string errorMsg = ex.Message; throw ex; }
        }
        #endregion

        #region [Execute SQL Query Single]
        /// <summary>
        /// Execute SQL Query Single
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="sqlQuery"></param>
        /// <param name="sqlParam"></param>
        /// <returns></returns>
        public TModel ExecuteSQLQuerySingle<TModel>(string sqlQuery, SqlParameter[] sqlParam) where TModel : class
        {
            try
            {
                return this.Database.SqlQuery<TModel>(sqlQuery, sqlParam).FirstOrDefault();
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; throw ex;
            }
        }
        #endregion

        #region [Execute SQL Query To List]
        /// <summary>
        /// Execute SQL Query To List
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="sqlQuery"></param>
        /// <param name="sqlParam"></param>
        /// <returns></returns>
        public List<TModel> ExecuteSQLQueryToList<TModel>(string sqlQuery, SqlParameter[] sqlParam) where TModel : class
        {
            try
            {
                return this.Database.SqlQuery<TModel>(sqlQuery, sqlParam).ToList();
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; throw ex;
            }
        }
        #endregion

        #region [Execute SQL Query]
        /// <summary>
        /// Execute SQL Query To List
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="sqlQuery"></param>
        /// <returns></returns>
        public List<TModel> ExecuteSQLQueryToList<TModel>(string sqlQuery) where TModel : class
        {
            try
            {
                return this.Database.SqlQuery<TModel>(sqlQuery).ToList();
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; throw ex;
            }
        }
        #endregion

    }
}
