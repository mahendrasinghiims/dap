
#region [ Namespaces ]

using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Linq;

#endregion

namespace IMSDataProvider
{
    public class ProductItemProvider
    {
        #region [Generate ItemCode]
        /// <summary>
        /// Data Provider: Generate Item Code
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public string GenerateItemCode(string str, int itemCategoryId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    string itemCode = string.Empty;
                    decimal generateItemCode = db.tbl_Item.Where(cc => cc.ItemCategoryID == itemCategoryId && cc.IsDeleted == false).Count();
                    if (generateItemCode == 0) itemCode = $"{str}1";
                    else itemCode = str + (++generateItemCode);
                    return itemCode;
                }
            }
            catch (Exception) { return string.Empty; }
        }
        #endregion

        #region [Get Item Category For Dropdown]
        /// <summary>
        /// Data Provider- GetItemCategoryForDropdown
        /// </summary>
        /// <returns></returns>
        public static List<ItemCategoryModel> GetItemCategoryForDropdown()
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

        #region [Get Item Sub Category List]
        /// <summary>
        /// Data Provider- GetItemSubCategoryList
        /// </summary>
        /// <returns></returns>
        public List<ItemCategoryModel> GetItemSubCategoryList(string categoryName)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemCategoryModel> result = db.tbl_SubCategory.Where(cc => cc.Tbl_ItemCategory.ItemCategoryName.Contains(categoryName) || string.IsNullOrEmpty(categoryName))
                    .Select(cc => new ItemCategoryModel
                    {
                        ItemSubCategoryId = cc.SubCategoryID,
                        ItemSubCategoryName = cc.SubCategoryName,
                        ItemCategoryId = cc.ItemCategoryID,
                        ItemCategoryName = cc.Tbl_ItemCategory.ItemCategoryName,
                    }).ToList();
                return result;
            }
        }
        #endregion

        #region[Save Update Product Item]
        /// <summary>
        /// Save Update Product Item
        /// </summary>
        /// <param name="productitem"></param>
        /// <returns></returns>
        public static int SaveUpdateProductItem(ItemModel productitem)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    tbl_Item product = new tbl_Item();
                    PriceMaster priceMaster = new PriceMaster();
                    if (productitem.Pk_ItemId > 0)
                    {
                        product = db.tbl_Item.Where(cc => cc.Pk_ItemId == productitem.Pk_ItemId).FirstOrDefault();//&& cc.IsDeleted == false
                        var PMaster = db.PriceMasters.Where(cc => cc.Pk_ItemId == productitem.Pk_ItemId).ToList();
                        foreach (var salesDocDtl in PMaster)
                        {
                            db.PriceMasters.DeleteObject(salesDocDtl);
                        }
                        db.SaveChanges();
                    }
                    if (product != null)
                    {
                        product.Brand = productitem.Brand;
                        product.Category = productitem.Category;
                        product.ItemCategoryID = productitem.CategoryId;
                        product.Discount = productitem.Discount;
                        product.Item = productitem.Item;
                        product.IsManagedInInventory = productitem.IsManagdInInventory;
                        product.ItemDescript = productitem.ItemDescript;
                        product.ItemId = productitem.ItemId;
                        product.PackSize = productitem.PackSize;
                        product.PurchasePricePerPack = productitem.PurchasePricePerPack;
                        product.PurchasePricePerUOM = productitem.PurchasePricePerUOM;
                        product.SalePrice = productitem.SalePrice;
                        product.SalePricePerUOM = productitem.SalePricePerUOM;
                        product.SiteId = productitem.SiteId;
                        product.Commission = productitem.CommissionRate;
                        product.StockPointID = productitem.StockPointId;
                        product.SNo = productitem.SNo;
                        if (productitem.SubCategoryId > 0) product.SubCategoryID = productitem.SubCategoryId;
                        if (productitem.SubSubCategoryId > 0) product.SubSubCategoryId = productitem.SubSubCategoryId;
                        product.SubCategory = productitem.SubCategory;
                        product.SubSubCategory = productitem.SubSubCategory;
                        product.UOM = productitem.UOM;
                        product.UOMID = productitem.UOMId;
                        product.VendorId = productitem.VendorId;
                        product.Volume = productitem.Volume;
                        product.UpdatedDate = DateTime.Now;
                        product.GST = productitem.GST;
                        product.ActivationFee = productitem.ActivationFee;
                        product.ParentItem = productitem.ParentItem;
                        product.IsDeleted = productitem.IsDeleted;
                        if(product.DeletedDate!=null)
                        {
                            product.DeletedDate = System.DateTime.Now;
                        }
                        else
                        { product.DeletedDate = null; }
                        if (productitem.Pk_ItemId == 0)
                        { product.CreatedDate = DateTime.Now; db.tbl_Item.AddObject(product); }
                        var priceMasterinfo = db.PriceMasters.Where(cc => cc.Pk_ItemId == productitem.Pk_ItemId).OrderByDescending(cc => cc.PriceMasterID).FirstOrDefault();
                        if (priceMasterinfo == null)
                            priceMasterinfo = new PriceMaster();
                        if (priceMasterinfo.Pk_ItemId != productitem.Pk_ItemId)
                        {
                            priceMaster.tbl_Item = product;
                            priceMaster.SalePrice = productitem.SalePrice;
                            priceMaster.SalePricePerUOM = productitem.SalePricePerUOM;
                            priceMaster.PurchasePricePerPack = productitem.PurchasePricePerPack;
                            priceMaster.PurchasePricePerUOM = productitem.PurchasePricePerUOM;
                            priceMaster.Discount = productitem.Discount;
                            priceMaster.UpdatedDate = DateTime.Now;

                            priceMaster.CreatedDate = DateTime.Now;
                            db.PriceMasters.AddObject(priceMaster);
                        }
                        db.SaveChanges();
                    }
                    return productitem.Pk_ItemId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return 0;
            }
        }
        #endregion

        #region [Get ItemPrimaryId By ItemName]
        /// <summary>
        /// Data Provider- GetItemPrimaryIdByItemName
        /// </summary>
        /// <param name="itemName"></param>
        /// <returns></returns>
        public decimal GetItemPrimaryIdByItemName(string itemName)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal pk_ItemId = db.tbl_Item.Where(cc => cc.Item == itemName && cc.IsDeleted == false).Select(cc => cc.Pk_ItemId).FirstOrDefault();
                return pk_ItemId;
            }
        }
        #endregion

        #region [Get Item List]
        /// <summary>
        /// Data Provider- GetItemList
        /// </summary>
        /// <param name="searchParameter"></param>
        /// <returns></returns>
        public static List<ItemModel> GetItemList(ItemModel searchParameter)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemModel> result = db.tbl_Item.Where(cc => !cc.IsDeleted
                      && (cc.Tbl_ItemCategory.ItemCategoryName.Contains(searchParameter.ItemCategoryName) || string.IsNullOrEmpty(searchParameter.ItemCategoryName))
                      && (cc.tbl_SubCategory.SubCategoryName.Equals(searchParameter.SubCategory) || (searchParameter.SubCategoryId == 0))
                      && (cc.SubSubCategory.Contains(searchParameter.SubSubCategory) || string.IsNullOrEmpty(searchParameter.SubSubCategory)))
                      .Select(cc => new ItemModel
                      {
                          Pk_ItemId = cc.Pk_ItemId,
                          Item = cc.Item,
                          ItemDescript = cc.ItemDescript,
                          ItemId = cc.ItemId,
                          Brand = cc.Brand,
                          CommissionRate = cc.Commission,
                          CategoryId = cc.ItemCategoryID,
                          Category = cc.Tbl_ItemCategory.ItemCategoryName,
                          CreatedDate = cc.CreatedDate,
                          Discount = cc.Discount ?? 0,
                          PackSize = cc.PackSize,
                          PurchasePricePerPack = cc.PurchasePricePerPack ?? 0,
                          PurchasePricePerUOM = cc.PurchasePricePerUOM ?? 0,
                          SalePrice = cc.SalePrice ?? 0,
                          SalePricePerUOM = cc.SalePricePerUOM ?? 0,
                          SiteId = cc.SiteId,
                          StockPointId = cc.StockPointID ?? 0,
                          SubCategoryId = cc.SubCategoryID ?? 0,
                          SubCategory = cc.SubCategoryID != null ? cc.tbl_SubCategory.SubCategoryName : "N/A",
                          SubSubCategoryId = cc.SubSubCategoryId ?? 0,
                          SubSubCategory = cc.SubSubCategoryId != null ? cc.tbl_SubSubCategory.SubSubCategoryName : "N/A",
                          UOM = cc.UOM,
                          UOMId = cc.UOMID ?? 0,
                          UOMName = cc.UOMID != null ? cc.tbl_UOMMaster.UOMName : "NA",
                          VendorId = cc.VendorId,
                          Volume = cc.Volume ?? 0,
                          PriceMasterId = cc.PriceMasters.Select(pp => pp.PriceMasterID).FirstOrDefault()
                      }).ToList();
                return result;
            }
        }
        #endregion

        #region [Delete Item]
        /// <summary>
        /// Data Provider - Delete Item
        /// </summary>
        /// <param name="pk_itemId"></param>
        /// <returns></returns>
        public static int DeleteItem(decimal pk_itemId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    //Tbl_SalesDocVoucherDetail 
                    tbl_Item item = new tbl_Item();
                    PriceMaster priceMaster = new PriceMaster();
                    bool result = false;
                    item = db.tbl_Item.SingleOrDefault(cc => cc.Pk_ItemId == pk_itemId);
                    priceMaster = db.PriceMasters.SingleOrDefault(cc => cc.Pk_ItemId == pk_itemId);

                    bool IsUsed = db.Tbl_SalesDocVoucherDetail.Any(cc => cc.Pk_ItemId == item.Pk_ItemId);
                    if (!IsUsed)
                    {
                        if (item != null)
                        {
                            item.IsDeleted = true;
                            item.DeletedDate = DateTime.Now;
                        }
                        if (priceMaster != null)
                        {
                            priceMaster.IsDeleted = true;
                            priceMaster.DeletedDate = DateTime.Now;
                        }
                        result = db.SaveChanges() > 0 ? true : false;
                        return (int)ScreenMessageEnum.RecordDeletedSuccessfully;
                    }
                    else return (int)ScreenMessageEnum.CannotDeleteRecordRecordIsInUse;
                }
            }
            catch (Exception) { return (int)ScreenMessageEnum.SomethingWentWorng; }
        }
        #endregion

        #region [Get Item List With Inventory Managed For Dropdown]
        /// <summary>
        /// Data Provider- GetItemListWithInventoryManagedForDropdown
        /// </summary>
        /// <returns></returns>
        public List<ItemModel> GetItemListWithInventoryManagedForDropdown(int itemCategoryId, int itemSubCategoryId = 0)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemModel> result = db.tbl_Item.Where(cc => !cc.IsDeleted && cc.IsManagedInInventory && cc.ParentItem == 0
                && (cc.ItemCategoryID == itemCategoryId || itemCategoryId == 0) &&
                (cc.tbl_SubCategory.SubCategoryID == itemSubCategoryId || itemSubCategoryId == 0))
                      .Select(cc => new ItemModel
                      {
                          Pk_ItemId = cc.Pk_ItemId,
                          Item = cc.Item,
                          ItemDescript = cc.ItemDescript,
                          ItemId = cc.ItemId,
                          Brand = cc.Brand,
                          CommissionRate = cc.Commission,
                          ItemCategoryId = cc.ItemCategoryID,
                          Category = cc.Category,
                          CreatedDate = cc.CreatedDate,
                          Discount = cc.Discount ?? 0,
                          PackSize = cc.PackSize,
                          SubCategoryId = cc.SubCategoryID ?? 0,
                          SubSubCategoryId = cc.SubSubCategoryId ?? 0,
                          PurchasePricePerPack = cc.PurchasePricePerPack ?? 0,
                          PurchasePricePerUOM = cc.PurchasePricePerUOM ?? 0,
                          SalePrice = cc.SalePrice ?? 0,
                          SalePricePerUOM = cc.SalePricePerUOM ?? 0,
                          SiteId = cc.SiteId,
                          StockPointId = cc.StockPointID ?? 0,
                          SubCategory = cc.SubCategory,
                          SubSubCategory = cc.SubSubCategory,
                          UOM = cc.UOM,
                          UOMId = cc.UOMID ?? 0,
                          UOMCompoundId = cc.tbl_UOMMaster.UOMCompoundID ?? 0,
                          UOMCompoundValue = cc.tbl_UOMMaster.UOMCompoundValue ?? 0M,
                          UOMName = cc.tbl_UOMMaster.UOMName,
                          VendorId = cc.VendorId,
                          Volume = cc.Volume ?? 0,
                          DisplayOrder = cc.DisplayOrder ?? 0,
                          PriceMasterId = cc.PriceMasters.Select(pp => pp.PriceMasterID).FirstOrDefault()
                      }).OrderByDescending(cc => cc.Brand).ToList();
                return result;
            }
        }
        public List<ItemModel> GetItemListWithInventoryManagedForDropdownInvoice(int itemCategoryId, int itemSubCategoryId = 0)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemModel> result = db.tbl_Item.Where(cc => !cc.IsDeleted && cc.IsManagedInInventory
                && (cc.ItemCategoryID == itemCategoryId || itemCategoryId == 0) &&
                (cc.tbl_SubCategory.SubCategoryID == itemSubCategoryId || itemSubCategoryId == 0))
                      .Select(cc => new ItemModel
                      {
                          Pk_ItemId = cc.Pk_ItemId,
                          Item = cc.Item,
                          ItemDescript = cc.ItemDescript,
                          ItemId = cc.ItemId,
                          Brand = cc.Brand,
                          CommissionRate = cc.Commission,
                          ItemCategoryId = cc.ItemCategoryID,
                          Category = cc.Category,
                          CreatedDate = cc.CreatedDate,
                          Discount = cc.Discount ?? 0,
                          PackSize = cc.PackSize,
                          SubCategoryId = cc.SubCategoryID ?? 0,
                          SubSubCategoryId = cc.SubSubCategoryId ?? 0,
                          PurchasePricePerPack = cc.PurchasePricePerPack ?? 0,
                          PurchasePricePerUOM = cc.PurchasePricePerUOM ?? 0,
                          SalePrice = cc.SalePrice ?? 0,
                          SalePricePerUOM = cc.SalePricePerUOM ?? 0,
                          SiteId = cc.SiteId,
                          StockPointId = cc.StockPointID ?? 0,
                          SubCategory = cc.SubCategory,
                          SubSubCategory = cc.SubSubCategory,
                          UOM = cc.UOM,
                          UOMId = cc.UOMID ?? 0,
                          UOMCompoundId = cc.tbl_UOMMaster.UOMCompoundID ?? 0,
                          UOMCompoundValue = cc.tbl_UOMMaster.UOMCompoundValue ?? 0M,
                          UOMName = cc.tbl_UOMMaster.UOMName,
                          VendorId = cc.VendorId,
                          Volume = cc.Volume ?? 0,
                          DisplayOrder = cc.DisplayOrder ?? 0,
                          PriceMasterId = cc.PriceMasters.Select(pp => pp.PriceMasterID).FirstOrDefault()
                      }).ToList();
                return result;
            }
        }
        #endregion

        #region [Get Item List With Inventory Managed For Dropdown]
        /// <summary>
        /// Data Provider- GetItemListWithInventoryManagedForDropdown
        /// </summary>
        /// <returns></returns>
        public List<ItemModel> GetItemsSubCategory(int itemCategoryId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemModel> result = db.tbl_SubCategory.Where(cc => !cc.IsDeleted && cc.ItemCategoryID == itemCategoryId || itemCategoryId == 0)
                      .Select(cc => new ItemModel
                      {

                          SubCategoryId = cc.SubCategoryID,
                          SubCategory = cc.SubCategoryName,
                      }).ToList();
                return result;
            }
        }
        #endregion

        #region [Get Item List Inventory Not Managed For Dropdown]
        /// <summary>
        /// Data Provider- Get Item List Inventory Not Managed For Dropdown
        /// </summary>
        /// <returns></returns>
        public List<ItemModel> GetItemListInventoryNotManagedForDropdown(int itemCategoryId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemModel> result = db.tbl_Item.Where(cc => !cc.IsManagedInInventory && cc.ItemCategoryID == itemCategoryId)
                      .Select(cc => new ItemModel
                      {
                          Pk_ItemId = cc.Pk_ItemId,
                          Item = cc.Item,
                          ItemDescript = cc.ItemDescript,
                          ItemId = cc.ItemId,
                          CommissionRate = cc.Commission,
                          Brand = cc.Brand,
                          Category = cc.Category,
                          CreatedDate = cc.CreatedDate,
                          Discount = cc.Discount ?? 0,
                          PackSize = cc.PackSize,
                          PurchasePricePerPack = cc.PurchasePricePerPack ?? 0,
                          PurchasePricePerUOM = cc.PurchasePricePerUOM ?? 0,
                          SalePrice = cc.SalePrice ?? 0,
                          SalePricePerUOM = cc.SalePricePerUOM ?? 0,
                          SiteId = cc.SiteId,
                          StockPointId = cc.StockPointID ?? 0,
                          SubCategory = cc.SubCategory,
                          SubSubCategory = cc.SubSubCategory,
                          UOM = cc.UOM,
                          UOMId = cc.UOMID ?? 0,
                          VendorId = cc.VendorId,
                          Volume = cc.Volume ?? 0,
                          PriceMasterId = cc.PriceMasters.Select(pp => pp.PriceMasterID).FirstOrDefault()
                      }).ToList();
                return result;
            }
        }
        #endregion

        #region [Get UOM ByItem ID]
        /// <summary>
        /// Data Provider- Get UOM By pk_ItemId
        /// </summary>
        /// <param name="pk_ItemId"></param>
        /// <returns></returns>
        public string GetUOMByItemId(decimal pk_ItemId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                string unitOfMeasurement = db.tbl_Item.Where(cc => cc.Pk_ItemId == pk_ItemId && cc.IsDeleted == false)
                    .Select(cc => cc.tbl_UOMMaster.UOMName).FirstOrDefault();
                return unitOfMeasurement;
            }
        }
        #endregion

        #region [Get UOM By PK_ItemId]
        /// <summary>
        /// Data Provider- Get UOM By pk_ItemId
        /// </summary>
        /// <param name="pk_ItemId"></param>
        /// <returns></returns>
        public List<UOMModel> GetUOMByPKItemId(decimal pk_ItemId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                int uomId = 0;
                uomId = db.tbl_Item.Where(cc => cc.Pk_ItemId == pk_ItemId && cc.IsDeleted == false).Select(cc => cc.UOMID ?? 0).FirstOrDefault();
                List<UOMModel> result = db.tbl_Item.Where(cc => cc.Pk_ItemId == pk_ItemId && cc.IsDeleted == false)
                    .Select(cc => new UOMModel
                    {
                        UOMId = cc.UOMID ?? 0,
                        UOMName = cc.tbl_UOMMaster.UOMName,
                        PurchasePricePerPack = cc.PurchasePricePerPack,
                    }).ToList();
                //List<UOMModel> result = db.tbl_UOMMaster.Where(uu => uu.UOMID == uomId || uu.UOMCompoundID == uomId).ToList()
                //        .Select(uu => new UOMModel
                //        {
                //            UOMName = uu.UOMName,
                //            UOMId = uu.UOMID,
                //        }).ToList();
                return result;
            }
        }
        #endregion

        #region [Get Brand List By CategoryId]
        /// <summary>
        /// Data Provider- Get Brand List By CategoryId
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        public static List<ItemModel> GetBrandListByCategoryId(int categoryId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemModel> result = db.tbl_Item.Where(cc => cc.ItemCategoryID == categoryId && cc.IsDeleted == false).Select(cc => new ItemModel
                {
                    Brand = cc.Brand,
                }).ToList();
                return result;
            }
        }
        #endregion

        #region [Get Item By Item Id]
        /// <summary>
        /// Data Provider- Get Item By Item Id
        /// </summary>
        /// <param name="pkItemId"></param>
        /// <returns></returns>
        public ItemModel GetItemByItemId(decimal pkItemId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                ItemModel result = db.tbl_Item.Where(cc => cc.Pk_ItemId == pkItemId) //&& cc.IsDeleted == false
                      .Select(cc => new ItemModel
                      {
                          Pk_ItemId = cc.Pk_ItemId,
                          Item = cc.Item,
                          ItemDescript = cc.ItemDescript,
                          ItemId = cc.ItemId,
                          Brand = cc.Brand,
                          Category = cc.Category,
                          CategoryId = cc.ItemCategoryID,
                          CreatedDate = cc.CreatedDate,
                          Discount = cc.Discount ?? 0,
                          PackSize = cc.PackSize,
                          PurchasePricePerPack = cc.PurchasePricePerPack ?? 0,
                          PurchasePricePerUOM = cc.PurchasePricePerUOM ?? 0,
                          SalePrice = cc.SalePrice ?? 0,
                          SalePricePerUOM = cc.SalePricePerUOM ?? 0,
                          SiteId = cc.SiteId,
                          SubCategoryId = cc.SubCategoryID ?? 0,
                          SubCategory = cc.SubCategory,
                          SubSubCategory = cc.SubSubCategory,
                          UOM = cc.UOM,
                          UOMId = cc.UOMID ?? 0,
                          VendorId = cc.VendorId,
                          Volume = cc.Volume ?? 0,
                          GST = cc.GST ?? 0,
                          ActivationFee = cc.ActivationFee ?? 0,
                          ParentItem = cc.ParentItem ?? 0,
                          IsDeleted = cc.IsDeleted,
                          PriceMasterId = cc.PriceMasters.Select(pp => pp.PriceMasterID).FirstOrDefault()
                      }).FirstOrDefault();
                return result;
            }
        }
        #endregion

        #region [Get Item List With Inventory Managed For Dropdown]
        /// <summary>
        /// Data Provider- GetItemListWithInventoryManagedForDropdown
        /// </summary>
        /// <returns></returns>
        public List<ItemModel> GetAllItems(int itemCategoryId = 0)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemModel> result = db.tbl_Item.Where(cc => (cc.ItemCategoryID == itemCategoryId || itemCategoryId == 0 && cc.IsDeleted == false))
                      .Select(cc => new ItemModel
                      {
                          Pk_ItemId = cc.Pk_ItemId,
                          Item = cc.Item,
                          ItemDescript = cc.ItemDescript,
                          ItemId = cc.ItemId,
                          Brand = cc.Brand,
                          ItemCategoryId = cc.ItemCategoryID,
                          Category = cc.Category,
                          CreatedDate = cc.CreatedDate,
                          Discount = cc.Discount ?? 0,
                          PackSize = cc.PackSize,
                          SubCategoryId = cc.SubCategoryID ?? 0,
                          SubSubCategoryId = cc.SubSubCategoryId ?? 0,
                          PurchasePricePerPack = cc.PurchasePricePerPack ?? 0,
                          PurchasePricePerUOM = cc.PurchasePricePerUOM ?? 0,
                          SalePrice = cc.SalePrice ?? 0,
                          SalePricePerUOM = cc.SalePricePerUOM ?? 0,
                          SiteId = cc.SiteId,
                          StockPointId = cc.StockPointID ?? 0,
                          SubCategory = cc.SubCategory,
                          SubSubCategory = cc.SubSubCategory,
                          UOM = cc.UOM,
                          UOMId = cc.UOMID ?? 0,
                          VendorId = cc.VendorId,
                          Volume = cc.Volume ?? 0,
                          PriceMasterId = cc.PriceMasters.Select(pp => pp.PriceMasterID).FirstOrDefault()
                      }).ToList();

                foreach (var item in result)
                {
                    // Getting Item Quantity
                    var itemInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId).ToList();
                    item.ItemQuantity = itemInvetoryInfo.Sum(cc => cc.InwardQuantity) - itemInvetoryInfo.Sum(cc => cc.OutwardQuantity);
                }
                return result;
            }
        }
        #endregion

        #region [Get Item Sub Category By Category Id]
        /// <summary>
        /// Data Provider - Get Item Sub Category By Category Id
        /// </summary>
        /// <param name="itemCategoryId"></param>
        /// <returns></returns>
        public List<ItemCategoryModel> GetItemSubCategoryByCategoryId(int itemCategoryId = 0)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemCategoryModel> result = db.tbl_SubCategory.Where(cc => !cc.IsDeleted && cc.ItemCategoryID == itemCategoryId || itemCategoryId == 0)
                    .Select(cc => new ItemCategoryModel
                    {
                        ItemSubCategoryId = cc.SubCategoryID,
                        ItemSubCategoryName = cc.SubCategoryName,
                        ItemCategoryId = cc.ItemCategoryID,
                        ItemCategoryName = cc.Tbl_ItemCategory.ItemCategoryName,
                    }).ToList();
                return result;
            }
        }
        #endregion

        #region[Save Product Item Opening Quantity]
        /// <summary>
        /// Save Product Item Opening Quantity
        /// </summary>
        /// <param name="lstProductitem"></param>
        /// <returns></returns>
        public int SaveProductItemOpeningQuantity(List<ItemModel> lstProductitem, string siteId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    tbl_ItemOpeningVoucher tblItemOpeningVoucher = new tbl_ItemOpeningVoucher();
                    Tbl_ItemInventory tblItemInventory = new Tbl_ItemInventory();
                    foreach (var item in lstProductitem)
                    {
                        if (!db.Tbl_ItemInventory.Any(cc => cc.Pk_ItemId == item.Pk_ItemId))
                        {
                            tblItemInventory = new Tbl_ItemInventory();
                            tblItemInventory.Pk_ItemId = item.Pk_ItemId;
                            tblItemInventory.InwardQuantity = item.ItemQuantity;
                            tblItemInventory.OutwardQuantity = 0;
                            tblItemInventory.SiteId = siteId;
                            tblItemInventory.StockPointID = item.StockPointId;
                            tblItemInventory.OpeningDate = item.OpeningDate;
                            tblItemInventory.ReferenceDate = item.OpeningDate;
                            tblItemInventory.CreatedDate = DateTime.Now;
                            tblItemInventory.IsStockTransfer = false;
                            tblItemInventory.CreatedBy = 1;
                            db.Tbl_ItemInventory.AddObject(tblItemInventory);


                            tblItemOpeningVoucher = new tbl_ItemOpeningVoucher();
                            tblItemOpeningVoucher.Pk_ItemId = item.Pk_ItemId;
                            tblItemOpeningVoucher.UOMID = item.UOMId;
                            tblItemOpeningVoucher.UOMValue = item.UOMValue;
                            tblItemOpeningVoucher.InwardQuantity = item.ItemQuantity;
                            tblItemOpeningVoucher.OutwardQuantity = 0;
                            if (item.UOMCompoundValue > 0M)
                                tblItemOpeningVoucher.UOMCompoundValue = item.UOMCompoundValue;
                            tblItemOpeningVoucher.SiteId = siteId;
                            tblItemOpeningVoucher.StockPointID = item.StockPointId;
                            tblItemOpeningVoucher.OpeningDate = tblItemOpeningVoucher.CreatedDate = DateTime.Now;
                            tblItemOpeningVoucher.ReferenceDate = DateTime.Now;
                            tblItemOpeningVoucher.CreatedBy = 1;
                            db.tbl_ItemOpeningVoucher.AddObject(tblItemOpeningVoucher);
                        }
                    }
                    db.SaveChanges();
                }
                return (int)ScreenMessageEnum.RecordSavedSuccessfully;
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return (int)ScreenMessageEnum.SomethingWentWorng; }
        }
        #endregion

        #region [Get All Items For Opening]
        /// <summary>
        /// Data Provider- Get All Items For Opening Screen
        /// </summary>
        /// <returns></returns>
        public List<ItemModel> GetAllItemsForOpening(int itemCategoryId = 0)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemModel> result = db.tbl_Item.Where(cc => (cc.ItemCategoryID == itemCategoryId || itemCategoryId == 0 && cc.IsDeleted == false)).ToList()
                      .Select(cc => new ItemModel
                      {
                          Pk_ItemId = cc.Pk_ItemId,
                          Item = cc.Item,
                          ItemDescript = cc.ItemDescript,
                          ItemId = cc.ItemId,
                          Brand = cc.Brand,
                          CommissionRate = cc.Commission,
                          ItemCategoryId = cc.ItemCategoryID,
                          Category = cc.Category,
                          CreatedDate = cc.CreatedDate,
                          Discount = cc.Discount ?? 0,
                          PackSize = cc.PackSize,
                          SubCategoryId = cc.SubCategoryID ?? 0,
                          SubSubCategoryId = cc.SubSubCategoryId ?? 0,
                          PurchasePricePerPack = cc.PurchasePricePerPack ?? 0,
                          PurchasePricePerUOM = cc.PurchasePricePerUOM ?? 0,
                          SalePrice = cc.SalePrice ?? 0,
                          SalePricePerUOM = cc.SalePricePerUOM ?? 0,
                          SiteId = cc.SiteId,
                          StockPointId = cc.StockPointID ?? 0,
                          StockPointName = cc.StockPoint.StockPointName,
                          SubCategory = cc.SubCategory,
                          SubSubCategory = cc.SubSubCategory,
                          // UOM = cc.UOM,
                          UOMId = cc.UOMID ?? 0,
                          UOMCompoundValue = cc.tbl_UOMMaster.UOMCompoundValue ?? 0M,
                          UOMValue = "one " + cc.tbl_UOMMaster.UOMName + " = " + cc.tbl_UOMMaster.UOMCompoundValue,
                          UOMName = cc.tbl_UOMMaster.UOMName,
                          VendorId = cc.VendorId,
                          Volume = cc.Volume ?? 0,
                          PriceMasterId = cc.PriceMasters.Select(pp => pp.PriceMasterID).FirstOrDefault(),

                      }).ToList();

                foreach (var item in result)
                {
                    // Getting Item Quantity
                    var itemOpeningInfo = db.tbl_ItemOpeningVoucher.Where(cc => cc.Pk_ItemId == item.Pk_ItemId);
                    //item.UOMCompoundValue = itemOpeningInfo.Select(cc => cc.UOMCompoundValue ?? 0M).FirstOrDefault();
                    item.UOMCompoundValue = item.UOMCompoundValue;
                    decimal itemQty = 0M;
                    itemQty = itemOpeningInfo.Select(cc => cc.InwardQuantity).FirstOrDefault();
                    if (item.UOMCompoundValue > 0M)
                    {
                        item.ItemQuantity = itemQty / item.UOMCompoundValue;
                    }
                    else
                    {
                        item.ItemQuantity = itemQty;
                    }
                    //  item.UOMId = itemOpeningInfo.Select(cc => cc.UOMID ?? 0).FirstOrDefault();
                    // item.UOMValue = itemOpeningInfo.Select(cc => cc.UOMValue != null ? cc.UOMValue : "N/A").FirstOrDefault();
                    //item.UOMList = db.tbl_UOMMaster.Where(uu => uu.UOMID == item.UOMId || uu.UOMCompoundID == item.UOMId).ToList()
                    //    .Select(uu => new UOMModel
                    //    {
                    //        UOMName = uu.UOMName,
                    //        UOMId = uu.UOMID,
                    //    }).ToList();
                }
                return result;
            }
        }
        #endregion

        public List<ItemModel> GetItemListWithInventoryForTobacco(int itemCategoryId, int itemSubCategoryId = 0)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemModel> result = db.tbl_Item.Where(cc => !cc.IsDeleted && cc.IsManagedInInventory && cc.ParentItem == 0
                && (cc.ItemCategoryID == itemCategoryId || itemCategoryId == 0) &&
                (cc.tbl_SubCategory.SubCategoryID == itemSubCategoryId || itemSubCategoryId == 0))
                      .Select(cc => new ItemModel
                      {
                          Pk_ItemId = cc.Pk_ItemId,
                          Item = cc.Item,
                          ItemDescript = cc.ItemDescript,
                          ItemId = cc.ItemId,
                          Brand = cc.Brand,
                          CommissionRate = cc.Commission,
                          ItemCategoryId = cc.ItemCategoryID,
                          Category = cc.Category,
                          CreatedDate = cc.CreatedDate,
                          Discount = cc.Discount ?? 0,
                          PackSize = cc.PackSize,
                          SubCategoryId = cc.SubCategoryID ?? 0,
                          SubSubCategoryId = cc.SubSubCategoryId ?? 0,
                          PurchasePricePerPack = cc.PurchasePricePerPack ?? 0,
                          PurchasePricePerUOM = cc.PurchasePricePerUOM ?? 0,
                          SalePrice = cc.SalePrice ?? 0,
                          SalePricePerUOM = cc.SalePricePerUOM ?? 0,
                          SiteId = cc.SiteId,
                          StockPointId = cc.StockPointID ?? 0,
                          SubCategory = cc.SubCategory,
                          SubSubCategory = cc.SubSubCategory,
                          UOM = cc.UOM,
                          UOMId = cc.UOMID ?? 0,
                          UOMCompoundId = cc.tbl_UOMMaster.UOMCompoundID ?? 0,
                          UOMCompoundValue = cc.tbl_UOMMaster.UOMCompoundValue ?? 0M,
                          UOMName = cc.tbl_UOMMaster.UOMName,
                          VendorId = cc.VendorId,
                          Volume = cc.Volume ?? 0,
                          DisplayOrder = cc.DisplayOrder ?? 0,
                          PriceMasterId = cc.PriceMasters.Select(pp => pp.PriceMasterID).FirstOrDefault()
                      }).OrderByDescending(cc => cc.Item).ToList();
                return result;
            }
        }
    }
}
