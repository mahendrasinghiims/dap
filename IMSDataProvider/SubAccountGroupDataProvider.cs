using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace IMSDataProvider
{
    public class SubAccountGroupDataProvider
    {
        #region [Generate Sub Category Code]
        /// <summary>
        /// Data Provider: Generate Sub Category Code
        /// </summary>
        /// <returns></returns>
        public string GenerateSubCategoryCode()
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    string subCategoryCode = string.Empty;
                    decimal generateSubCategoryCode = db.tbl_SubCategory.Count();
                    if (generateSubCategoryCode == 0) subCategoryCode = $"SC00001";
                    else subCategoryCode = "SC0000" + (++generateSubCategoryCode);
                    return subCategoryCode;
                }
            }
            catch (Exception) { return string.Empty; }
        }
        #endregion

        #region[Save Update Sub Category]
        /// <summary>
        /// Data Provider : Save Update Sub Category
        /// </summary>
        /// <param name="itemCategoryModel"></param>
        /// <returns></returns>
        public int SaveUpdateSubCategory(AccountGroupMasterModel objSubAccountGroupModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    bool IsDuplicate = false;
                    Tbl_SubAccountGroupType TblSubAccountGroupType = new Tbl_SubAccountGroupType();
                    //Check Duplicate...
                    IsDuplicate = db.Tbl_SubAccountGroupType.Any(cc => cc.SubAccountGroupTypeName == TblSubAccountGroupType.SubAccountGroupTypeName && cc.AccountGroupTypeID == objSubAccountGroupModel.AccountGroupTypeID);
                    if (TblSubAccountGroupType.SubAccountGroupTypeID > 0) TblSubAccountGroupType = db.Tbl_SubAccountGroupType.Where(cc => cc.SubAccountGroupTypeID == TblSubAccountGroupType.SubAccountGroupTypeID).FirstOrDefault();
                    if (!IsDuplicate)
                    {
                        if (TblSubAccountGroupType != null)
                        {
                            TblSubAccountGroupType.AccountGroupTypeID = objSubAccountGroupModel.AccountGroupTypeID;
                            TblSubAccountGroupType.SubAccountGroupTypeName = objSubAccountGroupModel.SubAccountGroupTypeName;
                            TblSubAccountGroupType.SubAccountGroupTypeID = objSubAccountGroupModel.SubAccountGroupTypeID;
                            if (objSubAccountGroupModel.SubAccountGroupTypeID == 0)
                            {
                                db.Tbl_SubAccountGroupType.AddObject(TblSubAccountGroupType);
                            }

                            db.SaveChanges();
                        }
                        return objSubAccountGroupModel.SubAccountGroupTypeID > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
                    }
                    else
                    {
                        // Returns already exists message code
                        return (int)ScreenMessageEnum.RecordAlreadyExists;
                    }

                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return 0;
            }
        }
        #endregion

        #region [Get Sub Category For Grid]
        /// <summary>
        /// Data Provider- Get Sub Category For Grid
        /// </summary>
        /// <returns></returns>
        public List<AccountGroupMasterModel> GetSubCategoryForGrid(int GroupId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<AccountGroupMasterModel> result = db.Tbl_SubAccountGroupType.Where(cc => !cc.IsDeleted && cc.Tbl_AccountGroupType.AccountGroupTypeID == GroupId|| cc.Tbl_AccountGroupType.AccountGroupTypeID==0).Select(cc => new AccountGroupMasterModel
                {
                    AccountGroupTypeID = cc.AccountGroupTypeID ?? 0,
                    AccountGroupTypeName = cc.Tbl_AccountGroupType.AccountGroupTypeName,
                    SubAccountGroupTypeID = cc.SubAccountGroupTypeID,
                    SubAccountGroupTypeName = cc.SubAccountGroupTypeName
                }).ToList();
                return result;
            }
        }
        #endregion

        #region [Get Sub Category For Grid]
        /// <summary>
        /// Data Provider- Get Sub Category For Grid
        /// </summary>
        /// <returns></returns>
        public AccountGroupMasterModel GetSubCategoryById(int SubAccountGroupTypeID)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                AccountGroupMasterModel result = db.Tbl_SubAccountGroupType.Where(cc => !cc.IsDeleted && cc.SubAccountGroupTypeID == SubAccountGroupTypeID).Select(cc => new AccountGroupMasterModel
                {
                    AccountGroupTypeID = cc.AccountGroupTypeID ?? 0,
                    AccountGroupTypeName = cc.Tbl_AccountGroupType.AccountGroupTypeName,
                    SubAccountGroupTypeID = cc.SubAccountGroupTypeID,
                    SubAccountGroupTypeName = cc.SubAccountGroupTypeName,
                }).FirstOrDefault();
                return result;
            }
        }
        #endregion

        #region [Delete Sub Category]
        /// <summary>
        /// Data Provider - Delete Category
        /// </summary>
        /// <param name="subCategoryId"></param>
        /// <returns></returns>
        public int DeleteSubCategory(int SubAccountGroupTypeID)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    bool isUsed = false;
                    //tbl_SubCategory tblSubCategory = new tbl_SubCategory();
                    //tbl_Item item = new tbl_Item();
                    Tbl_SubAccountGroupType TblSubAccountGroupType = new Tbl_SubAccountGroupType();
                    isUsed = db.Tbl_SubAccountGroupType.Any(cc => cc.SubAccountGroupTypeID == SubAccountGroupTypeID);

                    TblSubAccountGroupType = db.Tbl_SubAccountGroupType.Where(cc => cc.SubAccountGroupTypeID == SubAccountGroupTypeID).FirstOrDefault();

                    int msgCode = 0;
                    if (TblSubAccountGroupType != null)
                    {
                        if (!db.tbl_Item.Any(cc => cc.SubCategoryID == SubAccountGroupTypeID) && !db.tbl_SubSubCategory.Any(cc => cc.SubCategoryID == SubAccountGroupTypeID))
                        {
                            TblSubAccountGroupType.IsDeleted = true;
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
    }
}
