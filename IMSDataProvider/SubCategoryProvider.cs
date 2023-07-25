using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace IMSDataProvider
{
    public class SubCategoryProvider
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
        public int SaveUpdateSubCategory(ItemCategoryModel itemCategoryModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    bool IsDuplicate = false;
                    tbl_SubCategory tblsubCategory = new tbl_SubCategory();
                    //Check Duplicate...
                    IsDuplicate = db.tbl_SubCategory.Any(cc => cc.SubCategoryName == itemCategoryModel.ItemSubCategoryName && cc.SubCategoryID == itemCategoryModel.ItemSubCategoryId);
                    if (itemCategoryModel.ItemSubCategoryId > 0) tblsubCategory = db.tbl_SubCategory.Where(cc => cc.SubCategoryID == itemCategoryModel.ItemSubCategoryId).FirstOrDefault();
                    if (!IsDuplicate)
                    {
                        if (tblsubCategory != null)
                        {
                            tblsubCategory.ItemCategoryID = itemCategoryModel.ItemCategoryId;

                            tblsubCategory.SubCategoryCode = itemCategoryModel.ItemSubCategoryCode;
                            tblsubCategory.SubCategoryName = itemCategoryModel.ItemSubCategoryName;
                            if (itemCategoryModel.ItemSubCategoryId == 0)
                            {
                                db.tbl_SubCategory.AddObject(tblsubCategory);
                            }

                            db.SaveChanges();
                        }
                        return itemCategoryModel.ItemSubCategoryId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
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
        public List<ItemCategoryModel> GetSubCategoryForGrid()
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemCategoryModel> result = db.tbl_SubCategory.Where(cc => !cc.IsDeleted).Select(cc => new ItemCategoryModel
                {
                    ItemCategoryId = cc.ItemCategoryID,
                    ItemCategoryName = cc.Tbl_ItemCategory.ItemCategoryName,
                    ItemSubCategoryId = cc.SubCategoryID,
                    ItemSubCategoryCode = cc.SubCategoryCode,
                    ItemSubCategoryName = cc.SubCategoryName,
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
        public ItemCategoryModel GetSubCategoryById(int subCategoryId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                ItemCategoryModel result = db.tbl_SubCategory.Where(cc => !cc.IsDeleted && cc.SubCategoryID == subCategoryId).Select(cc => new ItemCategoryModel
                {
                    ItemCategoryId = cc.ItemCategoryID,
                    ItemCategoryName = cc.Tbl_ItemCategory.ItemCategoryName,
                    ItemSubCategoryId = cc.SubCategoryID,
                    ItemSubCategoryCode = cc.SubCategoryCode,
                    ItemSubCategoryName = cc.SubCategoryName,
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
        public int DeleteSubCategory(int subCategoryId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    bool isUsed = false;
                    tbl_SubCategory tblSubCategory = new tbl_SubCategory();
                    tbl_Item item = new tbl_Item();
                    tbl_SubCategory subCategory = new tbl_SubCategory();
                    isUsed = db.tbl_SubSubCategory.Any(cc => cc.SubCategoryID == subCategoryId);

                    tblSubCategory = db.tbl_SubCategory.Where(cc => cc.SubCategoryID == subCategoryId).FirstOrDefault();

                    int msgCode = 0;
                    if (tblSubCategory != null)
                    {
                        if (!db.tbl_Item.Any(cc => cc.SubCategoryID == subCategoryId) && !db.tbl_SubSubCategory.Any(cc => cc.SubCategoryID == subCategoryId))
                        {
                            tblSubCategory.IsDeleted = true;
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
