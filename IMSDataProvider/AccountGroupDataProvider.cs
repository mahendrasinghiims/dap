using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace IMSDataProvider
{
    public class AccountGroupDataProvider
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
        /// <param name="AccountGroupMasterModel"></param>
        /// <returns></returns>
        public int SaveUpdateItemCategory(AccountGroupMasterModel AccountGroupMasterModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    bool IsDuplicate = false;
                    Tbl_AccountGroupType Tbl_AccountGroupType = new Tbl_AccountGroupType();
                    //Check Duplicate...
                    IsDuplicate = db.Tbl_AccountGroupType.Any(cc => cc.AccountGroupTypeName == AccountGroupMasterModel.AccountGroupTypeName && cc.AccountGroupTypeID == AccountGroupMasterModel.AccountGroupTypeID);
                    if (AccountGroupMasterModel.AccountGroupTypeID > 0) Tbl_AccountGroupType = db.Tbl_AccountGroupType.Where(cc => cc.AccountGroupTypeID == AccountGroupMasterModel.AccountGroupTypeID).FirstOrDefault();
                    if (!IsDuplicate)
                    {
                        if (Tbl_AccountGroupType != null)
                        {
                            Tbl_AccountGroupType.AccountGroupTypeName = AccountGroupMasterModel.AccountGroupTypeName;
                            if (AccountGroupMasterModel.AccountGroupTypeID == 0)
                            {
                                db.Tbl_AccountGroupType.AddObject(Tbl_AccountGroupType);
                            }

                            db.SaveChanges();
                        }
                        return AccountGroupMasterModel.AccountGroupTypeID > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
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
        public List<AccountGroupMasterModel> GetItemCategoryForGrid()
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<AccountGroupMasterModel> result = db.Tbl_AccountGroupType.Where(cc => !cc.IsDeleted).Select(cc => new AccountGroupMasterModel
                {
                    AccountGroupTypeID = cc.AccountGroupTypeID,
                    AccountGroupTypeName = cc.AccountGroupTypeName,
                    IsDeleted = cc.IsDeleted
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
        public AccountGroupMasterModel GetItemCategoryById(int AccountGroupTypeID)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                AccountGroupMasterModel result = db.Tbl_AccountGroupType.Where(cc => !cc.IsDeleted && cc.AccountGroupTypeID == AccountGroupTypeID).Select(cc => new AccountGroupMasterModel
                {
                    AccountGroupTypeID = cc.AccountGroupTypeID,
                    AccountGroupTypeName = cc.AccountGroupTypeName,
                    IsDeleted = cc.IsDeleted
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
        public int DeleteCategory(int AccountGroupTypeID)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    bool isUsed = false;
                    Tbl_AccountGroupType TblAccountGroupType = new Tbl_AccountGroupType();
                    //tbl_SubCategory subCategory = new tbl_SubCategory();
                    //isUsed = db.tbl_SubCategory.Any(cc => cc.ItemCategoryID == categoryId);
                    //isUsed = db.tbl_Item.Any(cc => cc.ItemCategoryID == categoryId);
                    TblAccountGroupType = db.Tbl_AccountGroupType.Where(cc => cc.AccountGroupTypeID == AccountGroupTypeID).FirstOrDefault();

                    if (!isUsed)
                    {
                        if (TblAccountGroupType != null)
                        {
                            TblAccountGroupType.IsDeleted = true;
                            //db.Tbl_ItemCategory.DeleteObject(TblAccountGroupType);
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
        public List<AccountGroupMasterModel> GetItemCategoriesForLedgerMapping()
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<AccountGroupMasterModel> result = db.Tbl_AccountGroupType.Where(cc => !cc.IsDeleted).Select(cc => new AccountGroupMasterModel
                {
                    AccountGroupTypeID = cc.AccountGroupTypeID,
                    AccountGroupTypeName = cc.AccountGroupTypeName,
                    IsDeleted = cc.IsDeleted
                }).ToList();

                //foreach (var item in result)
                //{
                //    if (item.SalesLedgerId > 0 && item.InventoryLedgerId > 0)
                //    {
                //        var ledgerInfo = db.Tbl_Ledger.Where(cc => cc.LedgerID == item.SalesLedgerId || cc.LedgerID == item.InventoryLedgerId)
                //                                   .Select(cc => new { LedgerId = cc.LedgerID, LedgerName = cc.LedgerAccountName }).ToList();
                //        item.InventoryLedgerName = ledgerInfo.Where(cc => cc.LedgerId == item.InventoryLedgerId).Select(cc => cc.LedgerName).FirstOrDefault();
                //        item.SalesLedgerName = ledgerInfo.Where(cc => cc.LedgerId == item.SalesLedgerId).Select(cc => cc.LedgerName).FirstOrDefault();
                //    }
                //    else item.SalesLedgerName = item.InventoryLedgerName = "Not Mapped";
                //}
                return result;
            }
        }
        #endregion
    }
}
