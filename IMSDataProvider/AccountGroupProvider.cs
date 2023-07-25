
#region [ Namespaces ]

using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Linq;

#endregion

/*
 ****************************************************
 Author: Satyendra Singh
 Created Date: 15-November-2019
 Updated Date: 15-November-2019
 ****************************************************
 */

namespace IMSDataProvider
{
    public class AccountGroupProvider
    {

        #region [Save Update Account Group]
        /// <summary>
        /// Data Provider - Save Update Account Group
        /// </summary>
        /// <param name="accountGroupModel"></param>
        /// <returns></returns>
        public int SaveUpdateAccountGroup(AccountGroupModel accountGroupModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    Tbl_AccountGroup tblAccountGroup = new Tbl_AccountGroup();
                    if (accountGroupModel.AccountGroupId > 0)
                        tblAccountGroup = db.Tbl_AccountGroup.Where(cc => cc.AccountGroupID == accountGroupModel.AccountGroupId).FirstOrDefault();
                    if (tblAccountGroup != null)
                    {

                        tblAccountGroup.AccountGroupTypeID = accountGroupModel.AccountGroupTypeId;
                        tblAccountGroup.AccountGroupName = accountGroupModel.AccountGroupName;
                        if (accountGroupModel.ParentGroupId > 0)
                            tblAccountGroup.ParentGroupID = accountGroupModel.ParentGroupId;
                        tblAccountGroup.IsActive = true;
                        tblAccountGroup.IsSystemManaged = false;
                        tblAccountGroup.UpdatedBy = accountGroupModel.ParentGroupId;
                        tblAccountGroup.UpdatedDate = DateTime.Now;
                        if (accountGroupModel.AccountGroupId == 0)
                        {
                            tblAccountGroup.CreatedBy = accountGroupModel.CreatedBy;
                            tblAccountGroup.CreatedDate = DateTime.Now;
                            db.Tbl_AccountGroup.AddObject(tblAccountGroup);
                        }
                    }
                    db.SaveChanges();
                    return accountGroupModel.AccountGroupId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully
                                                                          : (int)ScreenMessageEnum.RecordSavedSuccessfully;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return (int)ScreenMessageEnum.SomethingWentWorng; }
        }
        #endregion

        #region [Get All Account Group]
        /// <summary>
        /// Data Provider - Get All Account Group
        /// </summary>
        /// <param name="searchParam"></param>
        /// <returns></returns>
        public List<AccountGroupModel> GetAllAccountGroup(string searchParam)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<AccountGroupModel> lstAccountGroup = db.Tbl_AccountGroup
                                          .Where(cc => !cc.IsDeleted && (cc.AccountGroupName.StartsWith(searchParam) || string.IsNullOrEmpty(searchParam))
                                          )
                                          .Select(cc => new AccountGroupModel
                                          {
                                              AccountGroupId = cc.AccountGroupID,
                                              ParentGroupId = cc.ParentGroupID ?? 0,
                                              //ParentGroupName = cc.ParentGroupID != null ?
                                              //                                 cc.Tbl_AccountGroup.AccountGroupName : string.Empty,
                                              AccountGroupTypeId = cc.AccountGroupTypeID,
                                              AccountGroupTypeName = cc.Tbl_AccountGroupType.AccountGroupTypeName,
                                              AccountGroupName = cc.AccountGroupName,
                                              IsActive = cc.IsActive,
                                              IsSystemManaged = cc.IsSystemManaged,
                                              CreatedBy = cc.CreatedBy,
                                              CreatedDate = cc.CreatedDate,
                                          }).OrderByDescending(cc => cc.AccountGroupId).ToList();
                    return lstAccountGroup;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<AccountGroupModel>(); }
        }
        #endregion

        #region [Delete Account Group]
        /// <summary>
        /// Data Provider - Delete Account Group
        /// </summary>
        /// <param name="accountGroupId"></param>
        /// <param name="deletedById"></param>
        /// <returns></returns>
        public int DeleteAccountGroup(int accountGroupId, int deletedById)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    Tbl_AccountGroup Tbl_AccountGroup = new Tbl_AccountGroup();
                    Tbl_AccountGroup = db.Tbl_AccountGroup.Where(cc => cc.AccountGroupID == accountGroupId).FirstOrDefault();
                    int msgCode = 0;
                    if (Tbl_AccountGroup != null)
                    {
                        if (!db.Tbl_Ledger.Any(cc => cc.AccountGroupID == accountGroupId))
                        {
                            Tbl_AccountGroup.IsDeleted = true;
                            Tbl_AccountGroup.DeletedBy = deletedById;
                            Tbl_AccountGroup.DeletedDate = DateTime.Now;
                            db.SaveChanges();
                            msgCode = (int)ScreenMessageEnum.RecordDeletedSuccessfully;
                        }
                        else
                            msgCode = (int)ScreenMessageEnum.CannotDeleteRecordRecordIsInUse;
                    }
                    return msgCode;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return (int)ScreenMessageEnum.SomethingWentWorng;
            }

        }
        #endregion

        #region [Get All Account Groups]
        /// <summary>
        /// Data Provider - Get All Account Groups
        /// </summary>
        /// <returns></returns>
        public List<AccountGroupTypeModel> GetAllAccountGroupTypes()
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<AccountGroupTypeModel> lstAccountGroupType = db.Tbl_AccountGroupType
                                          .Where(cc => cc.AccountGroupTypeID != 5 && !cc.IsDeleted)
                                          .Select(cc => new AccountGroupTypeModel
                                          {
                                              AccountGroupTypeId = cc.AccountGroupTypeID,
                                              AccountGroupTypeName = cc.AccountGroupTypeName
                                          }).ToList();
                    return lstAccountGroupType;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<AccountGroupTypeModel>(); }
        }
        #endregion

    }
}
