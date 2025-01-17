using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Data.Objects;
using System.Linq;

namespace IMSDataProvider
{
    public class FrontOfficePhysicalInventoryProvider
    {
        #region [Get Front Office Inventory Doc Voucher By Item Category]
        /// <summary>
        /// Data Provider - Get Front Office Inventory Doc Voucher By Item Category
        /// </summary>
        /// <param name="voucherDt"></param>
        /// <param name="itemCategory"></param>
        /// <returns></returns>
        public string GenerateVoucherNoByItemCategory(string vendorId, string siteid, ItemCategoryEnum itemCategory, StockPointEnum stockPoint)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    string intialLetter = string.Empty;
                    if (ItemCategoryEnum.Fuel == itemCategory) intialLetter = "FrontPhyInvF";
                    else if (ItemCategoryEnum.Milk == itemCategory) intialLetter = "FrontPhyInvM";
                    else if (ItemCategoryEnum.Lotto == itemCategory) intialLetter = "FrontPhyInvL";
                    else if (ItemCategoryEnum.Tobacco == itemCategory) intialLetter = "FrontPhyInvT";
                    else if (ItemCategoryEnum.Tender == itemCategory) intialLetter = "FrontPhyInvTS";
                    else if (ItemCategoryEnum.Other == itemCategory) intialLetter = "FrontPhyInvO";

                    string voucherNumber = string.Empty;
                    int count = db.Tbl_FrontOfficePhysicalInventory.Where(cc => cc.ItemCategoryID == (int)itemCategory && cc.StockPointID == (int)stockPoint).Count();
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

        #region [Save Front Office Physical Inventory Voucher]
        /// <summary>
        /// Data Provider - Save Front Office Physical Inventory Voucher
        /// </summary>
        /// <param name="physicalInventoryModel"></param>
        /// <param name="itemCategoryId"></param>
        /// <returns></returns>
        public int SaveFrontOfficePhysicalInventoryVoucher(FrontOfficePhysicalInventoryModel physicalInventoryModel, int itemCategoryId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    Tbl_FrontOfficePhysicalInventory tbl_physicalInventory = new Tbl_FrontOfficePhysicalInventory();
                    Tbl_FrontOfficePhysicalInventoryDetail tbl_PhysicalInventoryDetail = new Tbl_FrontOfficePhysicalInventoryDetail();
                    Tbl_FrontOfficePhysicalInventory Tbl_FrontOfficePhysicalInventorynew = new Tbl_FrontOfficePhysicalInventory();
                    Tbl_FrontOfficePhysicalInventorynew = db.Tbl_FrontOfficePhysicalInventory.Where(cc => cc.SiteId == physicalInventoryModel.SiteId && cc.PhysicalInventoryDocDate == physicalInventoryModel.PhysicalInventoryDocDate && cc.ItemCategoryID == itemCategoryId && cc.StockPointID == physicalInventoryModel.StockPointId).FirstOrDefault();
                    if (Tbl_FrontOfficePhysicalInventorynew != null)
                    {
                        physicalInventoryModel.FrontOfficePhysicalInventoryId = Tbl_FrontOfficePhysicalInventorynew.FrontOfficePhysicalInventoryID;
                    }
                    if (physicalInventoryModel.FrontOfficePhysicalInventoryId > 0)
                        tbl_physicalInventory = db.Tbl_FrontOfficePhysicalInventory.Where(cc => cc.FrontOfficePhysicalInventoryID == physicalInventoryModel.FrontOfficePhysicalInventoryId).FirstOrDefault();

                    tbl_physicalInventory.PhysicalInventoryDocNo = physicalInventoryModel.FrontOfficePhysicalInventoryDocNo;
                    tbl_physicalInventory.PhysicalInventoryDocDate = physicalInventoryModel.PhysicalInventoryDocDate;
                    tbl_physicalInventory.TotalQuantity = physicalInventoryModel.TotalQuantity;
                    tbl_physicalInventory.CompId = physicalInventoryModel.CompId;
                    tbl_physicalInventory.SiteId = physicalInventoryModel.SiteId;
                    tbl_physicalInventory.StockPointID = physicalInventoryModel.StockPointId;
                    tbl_physicalInventory.InitiateBy = physicalInventoryModel.InitiateBy;
                    tbl_physicalInventory.InitiateComment = physicalInventoryModel.InitiateComment;
                    tbl_physicalInventory.App1 = physicalInventoryModel.App1;
                    if (physicalInventoryModel.App1Date != DateTime.MinValue)
                        tbl_physicalInventory.App1Date = physicalInventoryModel.App1Date;
                    tbl_physicalInventory.App1Comment = physicalInventoryModel.App1Comment;
                    tbl_physicalInventory.App2 = physicalInventoryModel.App2;
                    if (physicalInventoryModel.App2Date != DateTime.MinValue)
                        tbl_physicalInventory.App2Date = physicalInventoryModel.App2Date;
                    tbl_physicalInventory.App2Comment = physicalInventoryModel.App2Comment;
                    tbl_physicalInventory.App3 = physicalInventoryModel.App3;
                    if (physicalInventoryModel.App3Date != DateTime.MinValue)
                        tbl_physicalInventory.App3Date = physicalInventoryModel.App3Date;
                    tbl_physicalInventory.App3Comment = physicalInventoryModel.App3Comment;
                    tbl_physicalInventory.App4 = physicalInventoryModel.App4;
                    if (physicalInventoryModel.App4Date != DateTime.MinValue)
                        tbl_physicalInventory.App4Date = physicalInventoryModel.App4Date;
                    tbl_physicalInventory.App4Comment = physicalInventoryModel.App4Comment;
                    tbl_physicalInventory.App5 = physicalInventoryModel.App5;
                    if (physicalInventoryModel.App5Date != DateTime.MinValue)
                        tbl_physicalInventory.App5Date = physicalInventoryModel.App5Date;
                    tbl_physicalInventory.App5Comment = physicalInventoryModel.App5Comment;

                    tbl_physicalInventory.ItemCategoryID = itemCategoryId;
                    if (physicalInventoryModel.FrontOfficePhysicalInventoryId == 0)
                    {
                        tbl_physicalInventory.CreatedDate = DateTime.Now;
                        tbl_physicalInventory.CreatedBy = 2;
                        db.Tbl_FrontOfficePhysicalInventory.AddObject(tbl_physicalInventory);
                    }
                    //if (physicalInventoryModel.FrontOfficePhysicalInventoryId > 0)
                    //{
                    //    // Deleting Existing Records.
                    //    var physicalInvDocDtlList = db.Tbl_FrontOfficePhysicalInventoryDetail.Where(cc => cc.FrontOfficePhysicalInventoryID == physicalInventoryModel.FrontOfficePhysicalInventoryId).ToList();
                    //    foreach (var phyDocDtl in physicalInvDocDtlList)
                    //    {
                    //        db.Tbl_FrontOfficePhysicalInventoryDetail.DeleteObject(phyDocDtl);
                    //        db.SaveChanges();
                    //    }
                    //}

                    //foreach (var phyDocDetailModel in physicalInventoryModel.FrontOfficePhysicalInventoryVoucherDetailModelList)
                    //{
                    //    tbl_PhysicalInventoryDetail = new Tbl_FrontOfficePhysicalInventoryDetail();
                    //    tbl_PhysicalInventoryDetail.Tbl_FrontOfficePhysicalInventory = tbl_physicalInventory;
                    //    tbl_PhysicalInventoryDetail.ItemSubCategoryID = phyDocDetailModel.ItemSubCategoryId;
                    //    tbl_PhysicalInventoryDetail.Quantity = phyDocDetailModel.Quantity;
                    //    tbl_PhysicalInventoryDetail.DifferenceQuantity = phyDocDetailModel.DifferenceQuantity;
                    //    tbl_PhysicalInventoryDetail.PhysicalInventoryDocDate = physicalInventoryModel.PhysicalInventoryDocDate;
                    //    tbl_PhysicalInventoryDetail.ReturnQuantity = phyDocDetailModel.ReturnQuantity;
                    //    db.Tbl_FrontOfficePhysicalInventoryDetail.AddObject(tbl_PhysicalInventoryDetail);
                    //}
                    foreach (var phyDocDetailModel in physicalInventoryModel.FrontOfficePhysicalInventoryVoucherDetailModelList)
                    {
                        var existingRecord = db.Tbl_FrontOfficePhysicalInventoryDetail
                            .FirstOrDefault(d =>
                                d.FrontOfficePhysicalInventoryID == physicalInventoryModel.FrontOfficePhysicalInventoryId &&
                                d.ItemSubCategoryID == phyDocDetailModel.ItemSubCategoryId);

                        if (existingRecord != null)
                        {
                            // Update the existing record
                            existingRecord.Quantity = phyDocDetailModel.Quantity;
                            existingRecord.DifferenceQuantity = phyDocDetailModel.DifferenceQuantity;
                            existingRecord.PhysicalInventoryDocDate = physicalInventoryModel.PhysicalInventoryDocDate;
                            existingRecord.ReturnQuantity = phyDocDetailModel.ReturnQuantity;
                        }
                        else
                        {
                            // Add a new record
                            var Tbl_FrontOfficePhysicalInventoryDetail = new Tbl_FrontOfficePhysicalInventoryDetail
                            {
                                FrontOfficePhysicalInventoryID = physicalInventoryModel.FrontOfficePhysicalInventoryId, // Set the foreign key
                                ItemSubCategoryID = phyDocDetailModel.ItemSubCategoryId,
                                Quantity = phyDocDetailModel.Quantity,
                                DifferenceQuantity = phyDocDetailModel.DifferenceQuantity,
                                PhysicalInventoryDocDate = physicalInventoryModel.PhysicalInventoryDocDate,
                                ReturnQuantity = phyDocDetailModel.ReturnQuantity
                            };

                            db.Tbl_FrontOfficePhysicalInventoryDetail.AddObject(Tbl_FrontOfficePhysicalInventoryDetail);
                        }
                    }

                    // Save changes to the database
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

        #region [Get Physical Inventory Voucher By Item Category]
        /// <summary>
        /// Data Provider - Get Physical Inventory Voucher By Item Category
        /// </summary>
        /// <param name="voucherDt"></param>
        /// <param name="itemCategory"></param>
        /// <returns></returns>
        public FrontOfficePhysicalInventoryModel GetPhysicalInventoryForFrontEndVoucher(DateTime voucherDt, int categoryId, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    FrontOfficePhysicalInventoryModel physicalInventoryModel = new FrontOfficePhysicalInventoryModel();
                    Tbl_FrontOfficePhysicalInventoryDetail tbl_physicalInventoryDetail = new Tbl_FrontOfficePhysicalInventoryDetail();
                    // Getting All Items List
                    var itemSubCategoryList = new ProductItemProvider().GetItemsSubCategory(categoryId).Distinct();

                    // Getting If Any Existing Voucher Is Saved
                    physicalInventoryModel = db.Tbl_FrontOfficePhysicalInventory.Where(cc => EntityFunctions.TruncateTime(cc.PhysicalInventoryDocDate) == voucherDt
                                                                            && cc.ItemCategoryID == categoryId && cc.SiteId == SiteCode && cc.StockPointID == (int)StockPointEnum.FrontOffice).ToList()
                                                                                          .Select(cc => new FrontOfficePhysicalInventoryModel
                                                                                          {
                                                                                              FrontOfficePhysicalInventoryId = cc.FrontOfficePhysicalInventoryID,
                                                                                              FrontOfficePhysicalInventoryDocNo = cc.PhysicalInventoryDocNo,
                                                                                              PhysicalInventoryDocDate = cc.PhysicalInventoryDocDate,
                                                                                              TotalQuantity = cc.TotalQuantity,
                                                                                              CompId = cc.CompId,
                                                                                              SiteId = cc.SiteId,
                                                                                              ItemCategoryId = cc.ItemCategoryID,
                                                                                              CreatedDate = cc.CreatedDate,
                                                                                              CreatedBy = 1,
                                                                                              InitiateComment=cc.InitiateComment,
                                                                                              IsApproved = cc.IsApproved ?? false,
                                                                                              FrontOfficePhysicalInventoryVoucherDetailModelList = cc.Tbl_FrontOfficePhysicalInventoryDetail
                                                                                              .Select(dd => new FrontOfficePhysicalInventoryDetailModel
                                                                                              {
                                                                                                  ItemSubCategoryId = dd.ItemSubCategoryID,
                                                                                                  Quantity = dd.Quantity,
                                                                                                  DifferenceQuantity = dd.DifferenceQuantity,
                                                                                                  ReturnQuantity = dd.ReturnQuantity,
                                                                                              }).ToList()
                                                                                          }).FirstOrDefault();
                    // Initializing With Default Values If No Voucher Found.!!
                    if (physicalInventoryModel == null)
                        physicalInventoryModel = new FrontOfficePhysicalInventoryModel();

                    // Getting All Items With Existing Voucher Values, If Any.
                    foreach (var itemSubCategory in itemSubCategoryList)
                    {
                        DateTime dateTime = voucherDt.AddDays(-1);
                        DateTime dateTime1 = voucherDt.AddDays(-2);
                        ItemModel itemModel1 = new ItemModel();
                        List<ItemModel> physicalInventoryItemList = new List<ItemModel>();
                        itemModel1.SubCategory = itemSubCategory.SubCategory;
                        itemModel1.SubCategoryId = itemSubCategory.SubCategoryId;
                        var itemList = db.tbl_Item.Where(pp => pp.SubCategoryID == itemSubCategory.SubCategoryId && pp.IsDeleted==false).ToList();
                        foreach (var item in itemList)
                        {
                            ItemModel itemModel = new ItemModel();

                            itemModel.Pk_ItemId = item.Pk_ItemId;
                            itemModel.SubCategoryId = item.SubCategoryID ?? 0;
                            itemModel.Brand = item.Brand;
                            itemModel.Item = item.Item;
                            itemModel.PackSize = item.PackSize;
                            if (physicalInventoryModel.FrontOfficePhysicalInventoryVoucherDetailModelList.Count > 0)
                            {
                                var vchrDtl = physicalInventoryModel.FrontOfficePhysicalInventoryVoucherDetailModelList.Where(cc => cc.ItemSubCategoryId == item.SubCategoryID).FirstOrDefault();
                                if (vchrDtl != null)
                                {
                                    itemModel1.VoucherQuantity = vchrDtl.Quantity;
                                    //itemModel.Difference1 = vchrDtl.DifferenceQuantity;
                                    //itemModel1.ItemDifferenceQuantityForDayBefore = vchrDtl.DifferenceQuantity;
                                    itemModel.ItemPhysicalQuantityForDayBefore = vchrDtl.Quantity;
                                    itemModel1.ReturnQuantity = vchrDtl.ReturnQuantity;
                                }
                            }
                            //Last Day Inventory Detail
                            //var itemInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.Store &&
                            //EntityFunctions.TruncateTime(cc.ReferenceDate) <= EntityFunctions.TruncateTime(dateTime)).ToList();
                            var itemPurchaseInvetoryInfo = db.Tbl_ItemInventory
                                .Where(
                                cc => cc.Pk_ItemId == item.Pk_ItemId
                                && cc.StockPointID == (int)StockPointEnum.FrontOffice
                                && cc.SiteId == SiteCode
                                && ((categoryId == (int)ItemCategoryEnum.Tobacco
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
                            var itemSoldInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.SiteId == SiteCode && cc.StockPointID == (int)StockPointEnum.FrontOffice &&
                            cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();
                            itemModel.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity);// Purchased
                            itemModel.TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity);//Transferred Quantity

                            // itemModel.IsEditEnabled = item.IsEditEnabled;
                            physicalInventoryItemList.Add(itemModel);
                        }
                        var Tbl_SalesDocVoucher = db.DEOSaleDocVouchers.Where(cc => cc.SiteId == SiteCode &&
                           EntityFunctions.TruncateTime(cc.SaleDocDate) == voucherDt).FirstOrDefault();
                        if (Tbl_SalesDocVoucher != null)
                        {
                            var itemSoldInvetoryInfoForTobacco = db.SaleDocDetails.Where(cc => cc.ItemSubCategoryID == itemModel1.SubCategoryId && cc.SaleDocID == Tbl_SalesDocVoucher.SaleDocID &&
                                EntityFunctions.TruncateTime(cc.SaleDocDate) == voucherDt).ToList();
                            if (categoryId == (int)ItemCategoryEnum.Tobacco)
                                itemModel1.SoldQuantity = itemSoldInvetoryInfoForTobacco.Sum(ss => ss.Quantity);//Sold
                            itemModel1.TransferredQuantity = physicalInventoryItemList.Sum(tt => tt.TransferredQuantity);
                            var itemFirstLastSoldInvetoryInfo = db.SaleDocDetails.Where(cc => cc.ItemSubCategoryID == itemModel1.SubCategoryId && cc.SaleDocID == Tbl_SalesDocVoucher.SaleDocID
                                  && EntityFunctions.TruncateTime(cc.SaleDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();
                            itemModel1.SoldQuantityfordiff1 = itemFirstLastSoldInvetoryInfo.Sum(ss => ss.Quantity);//Sold
                            var itemSecondLastSoldInvetoryInfo = db.SaleDocDetails.Where(cc => cc.ItemSubCategoryID == itemModel1.SubCategoryId && cc.SaleDocID == Tbl_SalesDocVoucher.SaleDocID
                              && EntityFunctions.TruncateTime(cc.SaleDocDate) == EntityFunctions.TruncateTime(dateTime1)).ToList();
                            itemModel1.SoldQuantityfordiff2 = itemSecondLastSoldInvetoryInfo.Sum(ss => ss.Quantity);//Sold
                                                                                                                    //itemModel1.SoldQuantity = physicalInventoryItemList.Sum(ss => ss.SoldQuantity);
                        }                                                                              // itemModel1.SoldQuantityfordiff1 = physicalInventoryItemList.Sum(pp => pp.SoldQuantityfordiff1);
                                                                                                       //   itemModel1.SoldQuantityfordiff2 = physicalInventoryItemList.Sum(pp => pp.SoldQuantityfordiff2);
                        else
                        {
                            itemModel1.TransferredQuantity = physicalInventoryItemList.Sum(tt => tt.TransferredQuantity);
                        }
                        var itemPhysicalInvetoryInfo = db.Tbl_FrontOfficePhysicalInventoryDetail.Where(ii => ii.ItemSubCategoryID == itemSubCategory.SubCategoryId && ii.Tbl_FrontOfficePhysicalInventory.SiteId == SiteCode &&
                            EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();
                        var itemPhysicalInvetoryInfo1 = db.Tbl_FrontOfficePhysicalInventoryDetail.Where(ii => ii.ItemSubCategoryID == itemSubCategory.SubCategoryId && ii.Tbl_FrontOfficePhysicalInventory.SiteId == SiteCode &&
                            EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) <= EntityFunctions.TruncateTime(dateTime1)).ToList();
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
                        if (categoryId == (int)ItemCategoryEnum.Tobacco)
                            itemModel1.BalanceQuantity = (itemModel1.ItemQuantityForDayBefore + itemModel1.TransferredQuantity) - (itemModel1.SoldQuantity + itemModel1.ReturnQuantity);
                        //else
                        //    itemModel1.BalanceQuantity = (itemModel1.ItemQuantityForDayBefore + itemModel1.TransferredQuantity) - itemModel1.SoldQuantity;
                        itemModel1.ItemDifferenceQuantityForDayBefore = Math.Abs(itemModel1.VoucherQuantity - itemModel1.BalanceQuantity);
                        //itemModel1.BalanceQuantity = (itemModel1.ItemQuantityForDayBefore + itemModel1.TransferredQuantity) - itemModel1.SoldQuantity;
                        itemModel1.ReturnQuantity = itemModel1.ReturnQuantity;
                        physicalInventoryModel.FrontOfficePhysicalInventoryVoucherItemList.Add(itemModel1);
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

        public List<StockTransferModel> GetTransferredItemsDetail(DateTime voucherDt, string Sitecode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                var itemList = db.tbl_Item.Where(ii => ii.ItemCategoryID == (int)ItemCategoryEnum.Tobacco && ii.IsDeleted==false).ToList();
                List<StockTransferModel> finalList = new List<StockTransferModel>();
                foreach (var item in itemList)
                {
                    var transferredItemsDetails = db.StockTransferVoucherDetails.Where(ss => ss.StockTransferVoucher.StockTransferVoucherDate == voucherDt && ss.Pk_ItemID == item.Pk_ItemId && ss.StockTransferVoucher.SiteId == Sitecode).ToList()
                        .Select(ss => new StockTransferModel
                        {
                            ItemName = item.Item,
                            PackSize = item.PackSize,
                            ItemQuantity = ss.ItemQuantity / Convert.ToDecimal(item.PackSize),
                            Total = ss.ItemQuantity,
                        }).FirstOrDefault();
                    if (transferredItemsDetails != null)
                        finalList.Add(transferredItemsDetails);
                }

                return finalList;
            }
        }
    }
}
