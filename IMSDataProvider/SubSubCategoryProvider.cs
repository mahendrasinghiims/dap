using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSDataProvider
{
   public class SubSubCategoryProvider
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
        public List<ItemCategoryModel> GetItemSubCategoryByCategoryId(int itemCategoryId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemCategoryModel> result = db.tbl_SubCategory.Where(cc => !cc.IsDeleted && cc.ItemCategoryID==itemCategoryId).Select(cc => new ItemCategoryModel
                {
                    ItemSubCategoryId = cc.SubCategoryID,
                    ItemSubCategoryName = cc.SubCategoryName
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
        public int SaveUpdateSubSubCategory(ItemCategoryModel itemCategoryModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    bool IsDuplicate = false;
                    tbl_SubSubCategory tblsubSubCategory = new tbl_SubSubCategory();
                    //Check Duplicate...
                    IsDuplicate = db.tbl_SubSubCategory.Any(cc => cc.SubSubCategoryName == itemCategoryModel.SubSubCategoryName && cc.SubSubCategoryId == itemCategoryModel.SubSubCategoryId);
                    if (itemCategoryModel.SubSubCategoryId > 0) tblsubSubCategory = db.tbl_SubSubCategory.Where(cc => cc.SubSubCategoryId == itemCategoryModel.SubSubCategoryId).FirstOrDefault();
                    if (!IsDuplicate)
                    {
                        if (tblsubSubCategory != null)
                        {
                            tblsubSubCategory.SubCategoryID = itemCategoryModel.ItemSubCategoryId;

                            tblsubSubCategory.SubSubCategoryCode = itemCategoryModel.SubSubCategoryCode;
                            tblsubSubCategory.SubSubCategoryName = itemCategoryModel.SubSubCategoryName;
                            if (itemCategoryModel.SubSubCategoryId == 0)
                            {
                                db.tbl_SubSubCategory.AddObject(tblsubSubCategory);
                            }

                            db.SaveChanges();
                        }
                        return itemCategoryModel.SubSubCategoryId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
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
        public List<ItemCategoryModel> GetSubSubCategoryForGrid()
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemCategoryModel> result = db.tbl_SubSubCategory.Where(cc => !cc.IsDeleted).Select(cc => new ItemCategoryModel
                {
                    ItemCategoryId = cc.tbl_SubCategory.ItemCategoryID,
                    ItemCategoryName = cc.tbl_SubCategory.Tbl_ItemCategory.ItemCategoryName,
                    ItemSubCategoryId = cc.SubCategoryID,
                    ItemSubCategoryName = cc.tbl_SubCategory.SubCategoryName,
                    SubSubCategoryId = cc.SubSubCategoryId,
                    SubSubCategoryCode = cc.SubSubCategoryCode,
                    SubSubCategoryName = cc.SubSubCategoryName,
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
        public ItemCategoryModel GetSubSubCategoryById(int subSubCategoryId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                ItemCategoryModel result = db.tbl_SubSubCategory.Where(cc => !cc.IsDeleted && cc.SubSubCategoryId == subSubCategoryId).Select(cc => new ItemCategoryModel
                {
                    ItemCategoryId=cc.tbl_SubCategory.ItemCategoryID,
                    ItemCategoryName=cc.tbl_SubCategory.Tbl_ItemCategory.ItemCategoryName,
                    ItemSubCategoryId = cc.SubCategoryID,
                    ItemSubCategoryName = cc.tbl_SubCategory.SubCategoryName,
                    SubSubCategoryId = cc.SubSubCategoryId,
                    SubSubCategoryCode = cc.SubSubCategoryCode,
                    SubSubCategoryName = cc.SubSubCategoryName,
                }).FirstOrDefault();
                return result;
            }
        }
        #endregion

        //#region [Delete Sub Sub Category]
        ///// <summary>
        ///// Data Provider - Delete Category
        ///// </summary>
        ///// <param name="subCategoryId"></param>
        ///// <returns></returns>
        //public int DeleteSubSubCategory(int subCategoryId)
        //{
        //    try
        //    {
        //        using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
        //        {
                   
        //            tbl_SubSubCategory tblSubCategory = new tbl_SubSubCategory();
                   
        //            tblSubCategory = db.tbl_SubSubCategory.Where(cc => cc.SubSubCategoryId == subCategoryId).FirstOrDefault();

        //                if (tblSubCategory != null)
        //                {
        //                    tblSubCategory.IsDeleted = true;
        //                    //db.tbl_SubCategory.DeleteObject(tblSubCategory);
        //                    db.SaveChanges();
        //                }
        //                return (int)ScreenMessageEnum.RecordDeletedSuccessfully;
                   
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        string errorMsg = ex.Message;
        //        return (int)ScreenMessageEnum.SomethingWentWorng;
        //    }

        //}
        //#endregion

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
