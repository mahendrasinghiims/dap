using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSDataProvider
{
    public class SubSubAccountGroupDataProvider
    {
        #region [Generate Sub Sub Category Code]
        /// <summary>
        /// Data Provider: Generate Sub Sub Category Code
        /// </summary>
        /// <returns></returns>
        public string GenerateSubSubCategoryCode()
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    string subSubCategoryCode = string.Empty;
                    decimal generateSubSubCategoryCode = db.tbl_SubSubCategory.Count();
                    if (generateSubSubCategoryCode == 0) subSubCategoryCode = $"SSC00001";
                    else subSubCategoryCode = "SSC0000" + (++generateSubSubCategoryCode);
                    return subSubCategoryCode;
                }
            }
            catch (Exception) { return string.Empty; }
        }
        #endregion

        #region [Get Item Sub Category For Dropdown By CategoryId]
        /// <summary>
        /// Data Provider- Get Item SubCategory By CategoryId
        /// </summary>
        /// <param name="itemCategoryId"></param>
        /// <returns></returns>
        public List<AccountGroupMasterModel> GetItemSubCategoryByCategoryId(int AccountGroupTypeID)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<AccountGroupMasterModel> result = db.Tbl_SubAccountGroupType.Where(cc => !cc.IsDeleted && cc.AccountGroupTypeID == AccountGroupTypeID).Select(cc => new AccountGroupMasterModel
                {
                    SubAccountGroupTypeID = cc.SubAccountGroupTypeID,
                    SubAccountGroupTypeName = cc.SubAccountGroupTypeName
                }).ToList();
                return result;
            }
        }
        public List<AccountGroupMasterModel> GetItemSubSubCategoryByCategoryId(int SubAccountGroupTypeID)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<AccountGroupMasterModel> result = db.Tbl_SubSubAccountGroupType.Where(cc => !cc.IsDeleted && cc.SubAccountGroupTypeID == SubAccountGroupTypeID).Select(cc => new AccountGroupMasterModel
                {
                    AccountGroupTypeID = cc.Tbl_SubAccountGroupType.AccountGroupTypeID ?? 0,
                    AccountGroupTypeName = cc.Tbl_SubAccountGroupType.Tbl_AccountGroupType.AccountGroupTypeName,
                    SubAccountGroupTypeID = cc.SubAccountGroupTypeID ?? 0,
                    SubAccountGroupTypeName = cc.Tbl_SubAccountGroupType.SubAccountGroupTypeName,
                    SubSubAccountGroupTypeID = cc.SubSubAccountGroupTypeID,
                    SubSubAccountGroupTypeName = cc.SubSubAccountGroupTypeName,
                }).ToList();
                return result;
            }
        }
        #endregion

        #region[Save Update Sub Category]
        /// <summary>
        /// Data Provider : Save Update Sub Category
        /// </summary>
        /// <param name="itemCategoryModel"></param>
        /// <returns></returns>
        public int SaveUpdateSubSubCategory(AccountGroupMasterModel objAccountGroupMasterModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    bool IsDuplicate = false;
                    Tbl_SubSubAccountGroupType TblSubSubAccountGroupType = new Tbl_SubSubAccountGroupType();
                    //Check Duplicate...
                    IsDuplicate = db.Tbl_SubSubAccountGroupType.Any(cc => cc.SubSubAccountGroupTypeName == objAccountGroupMasterModel.SubSubAccountGroupTypeName && cc.SubSubAccountGroupTypeID == objAccountGroupMasterModel.SubSubAccountGroupTypeID);
                    if (objAccountGroupMasterModel.SubSubAccountGroupTypeID > 0) TblSubSubAccountGroupType = db.Tbl_SubSubAccountGroupType.Where(cc => cc.SubSubAccountGroupTypeID == objAccountGroupMasterModel.SubSubAccountGroupTypeID).FirstOrDefault();
                    if (!IsDuplicate)
                    {
                        if (TblSubSubAccountGroupType != null)
                        {
                            TblSubSubAccountGroupType.SubAccountGroupTypeID = objAccountGroupMasterModel.SubAccountGroupTypeID;

                            TblSubSubAccountGroupType.SubSubAccountGroupTypeName = objAccountGroupMasterModel.SubSubAccountGroupTypeName;
                            if (objAccountGroupMasterModel.SubSubAccountGroupTypeID == 0)
                            {
                                db.Tbl_SubSubAccountGroupType.AddObject(TblSubSubAccountGroupType);
                            }

                            db.SaveChanges();
                        }
                        return objAccountGroupMasterModel.SubSubAccountGroupTypeID > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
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

        #region [Get Sub Sub Category For Grid]
        /// <summary>
        /// Data Provider- Get Sub Sub Category For Grid
        /// </summary>
        /// <returns></returns>
        public List<AccountGroupMasterModel> GetSubSubCategoryForGrid()
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<AccountGroupMasterModel> result = db.Tbl_SubSubAccountGroupType.Where(cc => !cc.IsDeleted).Select(cc => new AccountGroupMasterModel
                {
                    AccountGroupTypeID = cc.Tbl_SubAccountGroupType.AccountGroupTypeID ?? 0,
                    AccountGroupTypeName = cc.Tbl_SubAccountGroupType.Tbl_AccountGroupType.AccountGroupTypeName,
                    SubAccountGroupTypeID = cc.SubAccountGroupTypeID ?? 0,
                    SubAccountGroupTypeName = cc.Tbl_SubAccountGroupType.SubAccountGroupTypeName,
                    SubSubAccountGroupTypeID = cc.SubSubAccountGroupTypeID,
                    SubSubAccountGroupTypeName = cc.SubSubAccountGroupTypeName,
                }).ToList();
                return result;
            }
        }
        #endregion

        #region [Get Sub Sub Category For Grid By Id]
        /// <summary> 
        /// Data Provider- Get Sub Category For Grid By Id
        /// </summary>
        /// <returns></returns>
        public AccountGroupMasterModel GetSubSubCategoryById(int SubSubAccountGroupTypeID)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                AccountGroupMasterModel result = db.Tbl_SubSubAccountGroupType.Where(cc => !cc.IsDeleted && cc.SubSubAccountGroupTypeID == SubSubAccountGroupTypeID).Select(cc => new AccountGroupMasterModel
                {
                    AccountGroupTypeID = cc.Tbl_SubAccountGroupType.AccountGroupTypeID ?? 0,
                    AccountGroupTypeName = cc.Tbl_SubAccountGroupType.Tbl_AccountGroupType.AccountGroupTypeName,
                    SubAccountGroupTypeID = cc.SubAccountGroupTypeID ?? 0,
                    SubAccountGroupTypeName = cc.Tbl_SubAccountGroupType.SubAccountGroupTypeName,
                    SubSubAccountGroupTypeID = cc.SubSubAccountGroupTypeID,
                    SubSubAccountGroupTypeName = cc.SubSubAccountGroupTypeName,
                }).FirstOrDefault();
                return result;
            }
        }
        #endregion        

        #region [Delete Category]
        /// <summary>
        /// Data Provider - Delete Category
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        public int DeleteSubSubCategory(int subCategoryId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    bool isUsed = false;
                    tbl_Item item = new tbl_Item();
                    isUsed = db.tbl_Item.Any(cc => cc.SubSubCategoryId == subCategoryId);
                    tbl_SubSubCategory tblSubCategory = new tbl_SubSubCategory();
                    tblSubCategory = db.tbl_SubSubCategory.Where(cc => cc.SubSubCategoryId == subCategoryId).FirstOrDefault();

                    if (!isUsed)
                    {
                        if (tblSubCategory != null)
                        {
                            tblSubCategory.IsDeleted = true;
                            //db.tbl_SubCategory.DeleteObject(tblSubCategory);
                            db.SaveChanges();
                        }
                        return (int)ScreenMessageEnum.RecordDeletedSuccessfully;
                    }
                    else return (int)ScreenMessageEnum.CannotDeleteRecordRecordIsInUse;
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
