using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Data.Objects;
using System.Linq;
using System.Globalization;
namespace IMSDataProvider
{
    public class SubCategoryWiseSaleProvider
    {
        #region [Get Sales Doc Voucher By Item Category]
        /// <summary>
        /// Data Provider - Get Sales Doc Voucher By Item Category
        /// </summary>
        /// <param name="voucherDt"></param>
        /// <param name="itemCategory"></param>
        /// <returns></returns>
        public string GenerateVoucherNoByItemCategory(string vendorId, string siteid, ItemCategoryEnum itemCategory)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    string intialLetter = string.Empty;
                    if (ItemCategoryEnum.Fuel == itemCategory) intialLetter = "F";
                    else if (ItemCategoryEnum.Milk == itemCategory) intialLetter = "M";
                    else if (ItemCategoryEnum.Lotto == itemCategory) intialLetter = "L";
                    else if (ItemCategoryEnum.Tobacco == itemCategory) intialLetter = "T";
                    else if (ItemCategoryEnum.Tender == itemCategory) intialLetter = "TS";
                    else if (ItemCategoryEnum.Other == itemCategory) intialLetter = "O";
                    else if (ItemCategoryEnum.ECigarette == itemCategory) intialLetter = "e-Cig";

                    string voucherNumber = string.Empty;
                    int count = db.DEOSaleDocVouchers.Where(cc => cc.ItemCategoryID == (int)itemCategory).Count();
                    voucherNumber = $"{intialLetter}{vendorId}/{siteid}/{DateTime.Now.ToString("yyMMdd")}/{++count}";
                    return voucherNumber;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return string.Empty;
            }

        }
        #endregion
        #region [Get Items For DEO Sales By Subcategory]
        /// <summary>
        /// Data Provider - Get Items For DEO Sales By Subcategory
        /// </summary>
        /// <param name="voucherDt"></param>
        /// <param name="itemCategory"></param>
        /// <returns></returns>
        public SubCategoryWiseSaleModel GetItemsForDEOSalesBySubcategory(DateTime voucherDt, int categoryId, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    SubCategoryWiseSaleModel physicalInventoryModel = new SubCategoryWiseSaleModel();
                    SaleDocDetail tbl_physicalInventoryDetail = new SaleDocDetail();
                    // Getting All Items List
                    var itemSubCategoryList = new ProductItemProvider().GetItemsSubCategory(categoryId).Distinct();

                    // Getting If Any Existing Voucher Is Saved
                    physicalInventoryModel = db.DEOSaleDocVouchers.Where(cc => EntityFunctions.TruncateTime(cc.SaleDocDate) == voucherDt && cc.SiteId == SiteCode
                                                                            && cc.ItemCategoryID == categoryId && cc.StockPointID == (int)StockPointEnum.FrontOffice).ToList()
                                                                                          .Select(cc => new SubCategoryWiseSaleModel
                                                                                          {
                                                                                              SaleDocId = cc.SaleDocID,
                                                                                              SaleDocNo = cc.SaleDocNo,
                                                                                              SaleDocDate = cc.SaleDocDate,
                                                                                              TotalQuantity = cc.TotalQuantity,
                                                                                              CompId = cc.CompId,
                                                                                              SiteId = cc.SiteId,
                                                                                              ItemCategoryId = cc.ItemCategoryID,
                                                                                              CreatedDate = cc.CreatedDate,
                                                                                              CreatedBy = 1,
                                                                                              App1Comment = cc.App1Comment,
                                                                                              IsApproved=Convert.ToBoolean(cc.IsApproved),
                                                                                              SaleVoucherDetailModelList = cc.SaleDocDetails
                                                                                              .Select(dd => new SubCategorySaleDocDetailModel
                                                                                              {
                                                                                                  ItemSubCategoryId = dd.ItemSubCategoryID,
                                                                                                  Quantity = dd.Quantity,
                                                                                                  NetAmount = dd.SoldAmount ?? 0M,

                                                                                              }).ToList()
                                                                                          }).FirstOrDefault();
                    // Initializing With Default Values If No Voucher Found.!!
                    if (physicalInventoryModel == null)
                        physicalInventoryModel = new SubCategoryWiseSaleModel();

                    // Getting All Items With Existing Voucher Values, If Any.
                    foreach (var itemSubCategory in itemSubCategoryList)
                    {
                        DateTime dateTime = voucherDt.AddDays(-1);
                        DateTime dateTime1 = voucherDt.AddDays(-2);
                        ItemModel itemModel1 = new ItemModel();
                        List<ItemModel> physicalInventoryItemList = new List<ItemModel>();
                        itemModel1.SubCategory = itemSubCategory.SubCategory;
                        itemModel1.SubCategoryId = itemSubCategory.SubCategoryId;
                        var itemList = db.tbl_Item.Where(pp => pp.SubCategoryID == itemSubCategory.SubCategoryId && pp.IsDeleted == false).ToList();
                        foreach (var item in itemList)
                        {
                            ItemModel itemModel = new ItemModel();

                            itemModel.Pk_ItemId = item.Pk_ItemId;
                            itemModel.Brand = item.Brand;
                            itemModel.Item = item.Item;
                            itemModel.PackSize = item.PackSize;
                            if (physicalInventoryModel.SaleVoucherDetailModelList.Count > 0)
                            {
                                var vchrDtl = physicalInventoryModel.SaleVoucherDetailModelList.Where(cc => cc.ItemSubCategoryId == item.SubCategoryID).FirstOrDefault();
                                if (vchrDtl != null)
                                {
                                    itemModel1.VoucherQuantity = vchrDtl.Quantity;
                                    //itemModel.Difference1 = vchrDtl.DifferenceQuantity;
                                    //itemModel1.ItemDifferenceQuantityForDayBefore = vchrDtl.DifferenceQuantity;
                                    itemModel.ItemPhysicalQuantityForDayBefore = vchrDtl.Quantity;
                                    itemModel1.VoucherNetAmount = vchrDtl.NetAmount;

                                }
                            }
                            //Last Day Inventory Detail
                            //var itemInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.Store &&
                            //EntityFunctions.TruncateTime(cc.ReferenceDate) <= EntityFunctions.TruncateTime(dateTime)).ToList();
                            var itemPurchaseInvetoryInfo = db.Tbl_ItemInventory
                                .Where(
                                cc => cc.Pk_ItemId == item.Pk_ItemId
                                && cc.StockPointID == (int)StockPointEnum.FrontOffice
                                && ((categoryId == (int)ItemCategoryEnum.Tobacco
                                && cc.SiteId == SiteCode
                                || categoryId == (int)ItemCategoryEnum.Lotto) ?
                                (cc.InvoiceDetailID != null) : (cc.InvoiceDetailID != null))
                            && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                            var itemTransferredInfo = db.Tbl_ItemInventory
                                .Where(
                                cc => cc.Pk_ItemId == item.Pk_ItemId
                                && cc.StockPointID == (int)StockPointEnum.Store
                                && cc.SiteId == SiteCode
                                && ((categoryId == (int)ItemCategoryEnum.Tobacco
                                || categoryId == (int)ItemCategoryEnum.Lotto) ?
                                (cc.StockTransferVoucherDetailID != null || cc.StockTransferVoucherDetailID != null) : (cc.StockTransferVoucherDetailID != null))
                            && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                            // Sold Quantity Of EOD
                            var itemSoldInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                            cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();
                            itemModel.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity);// Purchased
                            itemModel.TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity);//Transferred Quantity
                            itemModel.SoldQuantity = itemSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity);//Sold
                            var itemFirstLastSoldInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                              cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(dateTime)).ToList();
                            itemModel.SoldQuantityfordiff1 = itemFirstLastSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity);//Sold
                            var itemSecondLastSoldInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                           cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(dateTime1)).ToList();
                            itemModel.SoldQuantityfordiff2 = itemSecondLastSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity);//Sold
                            if (categoryId == (int)ItemCategoryEnum.Tobacco)
                                itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.PurchasedQuantity) - itemModel.TransferredQuantity;
                            else
                                itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.PurchasedQuantity) - itemModel.SoldQuantity;
                            itemModel.ItemDifferenceQuantityForDayBefore = Math.Abs(itemModel.BalanceQuantity - itemModel.VoucherQuantity);
                            // itemModel.IsEditEnabled = item.IsEditEnabled;
                            physicalInventoryItemList.Add(itemModel);
                        }
                        itemModel1.TransferredQuantity = physicalInventoryItemList.Sum(tt => tt.TransferredQuantity);
                        itemModel1.SoldQuantity = physicalInventoryItemList.Sum(ss => ss.SoldQuantity);
                        itemModel1.SoldQuantityfordiff1 = physicalInventoryItemList.Sum(pp => pp.SoldQuantityfordiff1);
                        itemModel1.SoldQuantityfordiff2 = physicalInventoryItemList.Sum(pp => pp.SoldQuantityfordiff2);

                        var itemPhysicalInvetoryInfo = (from c in db.Tbl_FrontOfficePhysicalInventory
                                                        join e in db.Tbl_FrontOfficePhysicalInventoryDetail
                                         on c.FrontOfficePhysicalInventoryID equals e.FrontOfficePhysicalInventoryID
                                                        where (c.SiteId == SiteCode && e.ItemSubCategoryID == itemSubCategory.SubCategoryId 
                                                        && EntityFunctions.TruncateTime(e.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime))
                                                        select new
                                                        {
                                                            FrontOfficePhysicalInventoryDetailID = e.FrontOfficePhysicalInventoryDetailID,
                                                            FrontOfficePhysicalInventoryID = e.FrontOfficePhysicalInventoryID,
                                                            ItemSubCategoryID = e.ItemSubCategoryID,
                                                            Quantity = e.Quantity,
                                                            DifferenceQuantity = e.DifferenceQuantity,
                                                            PhysicalInventoryDocDate = e.PhysicalInventoryDocDate,
                                                            ReturnQuantity = e.ReturnQuantity
                                                        }).ToList();
                        var itemPhysicalInvetoryInfo1 = (from c in db.Tbl_FrontOfficePhysicalInventory
                                                         join e in db.Tbl_FrontOfficePhysicalInventoryDetail
                                       on c.FrontOfficePhysicalInventoryID equals e.FrontOfficePhysicalInventoryID
                                                         where (c.SiteId == SiteCode && e.ItemSubCategoryID == itemSubCategory.SubCategoryId && EntityFunctions.TruncateTime(e.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime))
                                                         select new
                                                         {
                                                             FrontOfficePhysicalInventoryDetailID = e.FrontOfficePhysicalInventoryDetailID,
                                                             FrontOfficePhysicalInventoryID = e.FrontOfficePhysicalInventoryID,
                                                             ItemSubCategoryID = e.ItemSubCategoryID,
                                                             Quantity = e.Quantity,
                                                             DifferenceQuantity = e.DifferenceQuantity,
                                                             PhysicalInventoryDocDate = e.PhysicalInventoryDocDate,
                                                             ReturnQuantity = e.ReturnQuantity
                                                         }).ToList();

                        //var itemPhysicalInvetoryInfo = db.Tbl_FrontOfficePhysicalInventoryDetail.Where(ii => ii.ItemSubCategoryID == itemSubCategory.SubCategoryId &&
                        //    EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();
                        //var itemPhysicalInvetoryInfo1 = db.Tbl_FrontOfficePhysicalInventoryDetail.Where(ii => ii.ItemSubCategoryID == itemSubCategory.SubCategoryId &&
                        //    EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) <= EntityFunctions.TruncateTime(dateTime1)).ToList();
                        //itemModel1.ItemQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(ii => ii.Quantity) + itemModel1.TransferredQuantity; for new logic
                        itemModel1.ItemQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(ii => ii.Quantity);
                        itemModel1.Difference1 = itemPhysicalInvetoryInfo.Sum(ii => ii.DifferenceQuantity);
                        itemModel1.Difference2 = itemPhysicalInvetoryInfo1.Sum(ii => ii.DifferenceQuantity);
                        if (itemModel1.Difference1 < 0)
                            itemModel1.Difference1 = itemModel1.Difference1 * (-1) - itemModel1.SoldQuantityfordiff1;
                        else
                            itemModel1.Difference1 = itemModel1.Difference1 - itemModel1.SoldQuantityfordiff1;
                        if (itemModel1.Difference2 < 0)
                            itemModel1.Difference2 = itemModel1.Difference2 * (-1) - itemModel1.SoldQuantityfordiff2;
                        else
                            itemModel1.Difference2 = itemModel1.Difference2 - itemModel1.SoldQuantityfordiff2;
                        itemModel1.BalanceQuantity = (itemModel1.ItemQuantityForDayBefore + itemModel1.TransferredQuantity) - itemModel1.VoucherQuantity; //itemModel1.SoldQuantity;

                        physicalInventoryModel.SaleVoucherItemList.Add(itemModel1);
                    }
                    return physicalInventoryModel;
                }
            }
            catch (Exception ex)
            {
                throw ex;
                //string errorMsg = ex.Message;
                //return new FrontOfficePhysicalInventoryModel();
            }

        }
        #endregion

        #region [Save Sale Doc Voucher]
        /// <summary>
        /// Data Provider - Save Front Office Physical Inventory Voucher
        /// </summary>
        /// <param name="physicalInventoryModel"></param>
        /// <param name="itemCategoryId"></param>
        /// <returns></returns>
        public int SaveSaleDocVoucherBySubcategory(SubCategoryWiseSaleModel physicalInventoryModel, int itemCategoryId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    DEOSaleDocVoucher tbl_physicalInventory = new DEOSaleDocVoucher();
                    SaleDocDetail tbl_PhysicalInventoryDetail = new SaleDocDetail();
                    DEOSaleDocVoucher tbl_physicalInventoryNew = new DEOSaleDocVoucher();
                    tbl_physicalInventoryNew = db.DEOSaleDocVouchers.Where(cc => cc.SiteId == physicalInventoryModel.SiteId && cc.SaleDocDate == physicalInventoryModel.SaleDocDate && cc.ItemCategoryID == itemCategoryId).FirstOrDefault();
                    if (tbl_physicalInventoryNew != null)
                    {
                        physicalInventoryModel.SaleDocId = tbl_physicalInventoryNew.SaleDocID;
                    }
                    tbl_physicalInventory.Status = physicalInventoryModel.Status;
                    if (physicalInventoryModel.SaleDocId > 0)
                        tbl_physicalInventory = db.DEOSaleDocVouchers.Where(cc => cc.SaleDocID == physicalInventoryModel.SaleDocId).FirstOrDefault();

                    tbl_physicalInventory.SaleDocNo = physicalInventoryModel.SaleDocNo;

                    if (physicalInventoryModel.TotalQuantity > 0M)
                        tbl_physicalInventory.TotalQuantity = physicalInventoryModel.TotalQuantity;
                    if (physicalInventoryModel.TotalAmount > 0M)
                        tbl_physicalInventory.TotalAmount = physicalInventoryModel.TotalAmount;
                    tbl_physicalInventory.CompId = physicalInventoryModel.CompId;
                    tbl_physicalInventory.SiteId = physicalInventoryModel.SiteId;
                    tbl_physicalInventory.StockPointID = physicalInventoryModel.StockPointId;
                    if (physicalInventoryModel.App1 != null)
                        tbl_physicalInventory.App1 = physicalInventoryModel.App1;
                    if (physicalInventoryModel.App1Date != DateTime.MinValue)
                        tbl_physicalInventory.App1Date = physicalInventoryModel.App1Date;
                    tbl_physicalInventory.App1Comment = physicalInventoryModel.App1Comment;
                    if (physicalInventoryModel.App2 != null)
                        tbl_physicalInventory.App2 = physicalInventoryModel.App2;
                    if (physicalInventoryModel.App2Date != DateTime.MinValue)
                        tbl_physicalInventory.App2Date = physicalInventoryModel.App2Date;
                    tbl_physicalInventory.App2Comment = physicalInventoryModel.App2Comment;
                    if (physicalInventoryModel.App3 != null)
                        tbl_physicalInventory.App3 = physicalInventoryModel.App3;
                    if (physicalInventoryModel.App3Date != DateTime.MinValue)
                        tbl_physicalInventory.App3Date = physicalInventoryModel.App3Date;
                    tbl_physicalInventory.App3Comment = physicalInventoryModel.App3Comment;
                    if (physicalInventoryModel.App4 != null)
                        tbl_physicalInventory.App4 = physicalInventoryModel.App4;
                    if (physicalInventoryModel.App4Date != DateTime.MinValue)
                        tbl_physicalInventory.App4Date = physicalInventoryModel.App4Date;
                    tbl_physicalInventory.App4Comment = physicalInventoryModel.App4Comment;
                    if (physicalInventoryModel.App5 != null)
                        tbl_physicalInventory.App5 = physicalInventoryModel.App5;
                    if (physicalInventoryModel.App5Date != DateTime.MinValue)
                        tbl_physicalInventory.App5Date = physicalInventoryModel.App5Date;
                    tbl_physicalInventory.App5Comment = physicalInventoryModel.App5Comment;
                    tbl_physicalInventory.PrintComment = physicalInventoryModel.PrintComment;
                    tbl_physicalInventory.ItemCategoryID = itemCategoryId;
                    tbl_physicalInventory.InitiateComment = physicalInventoryModel.InitiateComment;
                    if (physicalInventoryModel.SaleDocId == 0)
                    {
                        tbl_physicalInventory.SaleDocDate = physicalInventoryModel.SaleDocDate;
                        tbl_physicalInventory.StrSaleDocDate = physicalInventoryModel.StrSaleDocVoucherDate;
                        tbl_physicalInventory.CreatedDate = DateTime.Now;
                        tbl_physicalInventory.InitiateBy = physicalInventoryModel.InitiateBy;
                        tbl_physicalInventory.CreatedBy = 2;
                        db.DEOSaleDocVouchers.AddObject(tbl_physicalInventory);
                    }
                    if (physicalInventoryModel.SaleDocId > 0)
                    {
                        // Deleting Existing Records.
                        var physicalInvDocDtlList = db.SaleDocDetails.Where(cc => cc.SaleDocID == physicalInventoryModel.SaleDocId).ToList();
                        foreach (var phyDocDtl in physicalInvDocDtlList)
                        {
                            db.SaleDocDetails.DeleteObject(phyDocDtl);
                            db.SaveChanges();
                        }
                    }
                    foreach (var phyDocDetailModel in physicalInventoryModel.SaleVoucherDetailModelList)
                    {
                        tbl_PhysicalInventoryDetail = new SaleDocDetail();
                        tbl_PhysicalInventoryDetail.DEOSaleDocVoucher = tbl_physicalInventory;
                        tbl_PhysicalInventoryDetail.ItemSubCategoryID = phyDocDetailModel.ItemSubCategoryId;
                        tbl_PhysicalInventoryDetail.Quantity = phyDocDetailModel.Quantity;
                        tbl_PhysicalInventoryDetail.SoldAmount = phyDocDetailModel.NetAmount;
                        tbl_PhysicalInventoryDetail.SaleDocDate = physicalInventoryModel.SaleDocDate;
                        db.SaleDocDetails.AddObject(tbl_PhysicalInventoryDetail);
                    }
                    db.SaveChanges();
                    return (int)ScreenMessageEnum.RecordSavedSuccessfully;
                }
            }
            catch (Exception ex)
            {
                throw ex;
                //string errorMsg = ex.Message;
                //return (int)ScreenMessageEnum.SomethingWentWorng;
            }

        }
        #endregion
    }
}
