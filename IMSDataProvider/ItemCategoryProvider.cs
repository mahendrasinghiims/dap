
#region [ Namespaces ]

using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Linq;

#endregion

namespace IMSDataProvider
{
    public class ItemCategoryProvider
    {
        #region [Generate Category Code]
        /// <summary>
        /// Data Provider: Generate Category Code
        /// </summary>
        /// <returns></returns>
        public string GenerateCategoryCode()
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    string categoryCode = string.Empty;
                    decimal generateCategoryCode = db.Tbl_ItemCategory.Count();
                    if (generateCategoryCode == 0) categoryCode = $"C00001";
                    else categoryCode = "C0000" + (++generateCategoryCode);
                    return categoryCode;
                }
            }
            catch (Exception) { return string.Empty; }
        }
        #endregion

        #region[Save Update Item Category]
        /// <summary>
        /// Data Provider : Save Update Item Category
        /// </summary>
        /// <param name="itemCategoryModel"></param>
        /// <returns></returns>
        public int SaveUpdateItemCategory(ItemCategoryModel itemCategoryModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    bool IsDuplicate = false;
                    Tbl_ItemCategory tblItemCategory = new Tbl_ItemCategory();
                    //Check Duplicate...
                    IsDuplicate = db.Tbl_ItemCategory.Any(cc => cc.ItemCategoryName == itemCategoryModel.ItemCategoryName && cc.ItemCategoryID == itemCategoryModel.ItemCategoryId);
                    if (itemCategoryModel.ItemCategoryId > 0) tblItemCategory = db.Tbl_ItemCategory.Where(cc => cc.ItemCategoryID == itemCategoryModel.ItemCategoryId).FirstOrDefault();
                    if (!IsDuplicate)
                    {
                        if (tblItemCategory != null)
                        {
                            tblItemCategory.ItemCategoryName = itemCategoryModel.ItemCategoryName;
                            tblItemCategory.ItemCategoryCode = itemCategoryModel.ItemCategoryCode;
                            if (itemCategoryModel.ItemCategoryId == 0)
                            {
                                db.Tbl_ItemCategory.AddObject(tblItemCategory);
                            }

                            db.SaveChanges();
                        }
                        return itemCategoryModel.ItemCategoryId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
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

        #region [Get Item Category For Grid]
        /// <summary>
        /// Data Provider- GetItemCategoryForGrid
        /// </summary>
        /// <returns></returns>
        public List<ItemCategoryModel> GetItemCategoryForGrid()
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemCategoryModel> result = db.Tbl_ItemCategory.Where(cc => !cc.IsDeleted).Select(cc => new ItemCategoryModel
                {
                    ItemCategoryId = cc.ItemCategoryID,
                    ItemCategoryCode = cc.ItemCategoryCode,
                    ItemCategoryName = cc.ItemCategoryName
                }).ToList();
                return result;
            }
        }
        #endregion

        #region [Get Item Category For Grid By Id]
        /// <summary>
        /// Data Provider- Get Item Category By Id
        /// </summary>
        /// <returns></returns>
        public ItemCategoryModel GetItemCategoryById(int categoryId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                ItemCategoryModel result = db.Tbl_ItemCategory.Where(cc => !cc.IsDeleted && cc.ItemCategoryID == categoryId).Select(cc => new ItemCategoryModel
                {
                    ItemCategoryId = cc.ItemCategoryID,
                    ItemCategoryCode = cc.ItemCategoryCode,
                    ItemCategoryName = cc.ItemCategoryName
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
        public int DeleteCategory(int categoryId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    bool isUsed = false;
                    Tbl_ItemCategory tblItemCategory = new Tbl_ItemCategory();
                    tbl_Item item = new tbl_Item();
                    tbl_SubCategory subCategory = new tbl_SubCategory();
                    isUsed = db.tbl_SubCategory.Any(cc => cc.ItemCategoryID == categoryId);
                    isUsed = db.tbl_Item.Any(cc => cc.ItemCategoryID == categoryId);
                    tblItemCategory = db.Tbl_ItemCategory.Where(cc => cc.ItemCategoryID == categoryId).FirstOrDefault();

                    if (!isUsed)
                    {
                        if (tblItemCategory != null)
                        {
                            tblItemCategory.IsDeleted = true;
                            // db.Tbl_ItemCategory.DeleteObject(tblItemCategory);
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

        #region[Item Category Ledger Mapping]
        /// <summary>
        /// Data Provider - Item Category Ledger Mapping
        /// </summary>
        /// <param name="itemCategoryId"></param>
        /// <param name="inventoryLedgerId"></param>
        /// <param name="salesLedgerId"></param>
        /// <returns></returns>
        public int ItemCategoryLedgerMapping(int itemCategoryId, int inventoryLedgerId, int salesLedgerId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    Tbl_ItemCategory tblItemCategory = new Tbl_ItemCategory();
                    tblItemCategory = db.Tbl_ItemCategory.Where(cc => cc.ItemCategoryID == itemCategoryId).FirstOrDefault();
                    if (tblItemCategory != null)
                    {
                        tblItemCategory.InventoryLedgerID = inventoryLedgerId;
                        tblItemCategory.SalesLedgerID = salesLedgerId;
                        db.SaveChanges();
                        return (int)ScreenMessageEnum.RecordUpdatedSuccessfully;
                    }
                    return (int)ScreenMessageEnum.SomethingWentWorng;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return (int)ScreenMessageEnum.SomethingWentWorng; }
        }
        #endregion

        #region [Get Item Category For Grid]
        /// <summary>
        /// Data Provider- GetItemCategoryForGrid
        /// </summary>
        /// <returns></returns>
        public List<ItemCategoryModel> GetItemCategoriesForLedgerMapping()
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemCategoryModel> result = db.Tbl_ItemCategory.Where(cc => !cc.IsDeleted).Select(cc => new ItemCategoryModel
                {
                    ItemCategoryId = cc.ItemCategoryID,
                    ItemCategoryCode = cc.ItemCategoryCode,
                    ItemCategoryName = cc.ItemCategoryName,
                    InventoryLedgerId = cc.InventoryLedgerID ?? 0,
                    SalesLedgerId = cc.SalesLedgerID ?? 0
                }).ToList();

                foreach (var item in result)
                {
                    if (item.SalesLedgerId > 0 && item.InventoryLedgerId > 0)
                    {
                        var ledgerInfo = db.Tbl_Ledger.Where(cc => cc.LedgerID == item.SalesLedgerId || cc.LedgerID == item.InventoryLedgerId)
                                                   .Select(cc => new { LedgerId = cc.LedgerID, LedgerName = cc.LedgerAccountName }).ToList();
                        item.InventoryLedgerName = ledgerInfo.Where(cc => cc.LedgerId == item.InventoryLedgerId).Select(cc => cc.LedgerName).FirstOrDefault();
                        item.SalesLedgerName = ledgerInfo.Where(cc => cc.LedgerId == item.SalesLedgerId).Select(cc => cc.LedgerName).FirstOrDefault();
                    }
                    else item.SalesLedgerName = item.InventoryLedgerName = "Not Mapped";
                }
                return result;
            }
        }
        #endregion

    }
}
