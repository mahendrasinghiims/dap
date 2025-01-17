using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Data.Objects;
using System.Linq;
using PayrollDataAccess;
using System.Data;

namespace IMSDataProvider
{
    public class PhysicalInventoryProvider
    {
        #region [Get Sales Doc Voucher By Item Category]
        /// <summary>
        /// Data Provider - Get Sales Doc Voucher By Item Category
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
                    if (ItemCategoryEnum.Fuel == itemCategory) intialLetter = "PhyInvF";
                    else if (ItemCategoryEnum.Milk == itemCategory) intialLetter = "PhyInvM";
                    else if (ItemCategoryEnum.Lotto == itemCategory) intialLetter = "PhyInvL";
                    else if (ItemCategoryEnum.Tobacco == itemCategory) intialLetter = "PhyInvT";
                    else if (ItemCategoryEnum.Tender == itemCategory) intialLetter = "PhyInvTS";
                    else if (ItemCategoryEnum.Other == itemCategory) intialLetter = "PhyInvO";

                    string voucherNumber = string.Empty;
                    int count = db.tbl_PhysicalInventory.Where(cc => cc.ItemCategoryID == (int)itemCategory && cc.StockPointID == (int)stockPoint).Count();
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

        #region [Get Physical Inventory Voucher By Item Category]
        /// <summary>
        /// Data Provider - Get Physical Inventory Voucher By Item Category
        /// </summary>
        /// <param name="voucherDt"></param>
        /// <param name="itemCategory"></param>
        /// <returns></returns>
        public PhysicalInventoryModel GetPhysicalInventoryVoucher(DateTime voucherDt, int categoryId, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    PhysicalInventoryModel physicalInventoryModel = new PhysicalInventoryModel();
                    Tbl_PhysicalInventoryDetail tbl_physicalInventoryDetail = new Tbl_PhysicalInventoryDetail();
                    // Getting All Items List
                    var itemList = new ProductItemProvider().GetItemListWithInventoryManagedForDropdown(categoryId);

                    // Getting If Any Existing Voucher Is Saved
                    if (categoryId == (int)ItemCategoryEnum.Other)
                    {
                        physicalInventoryModel = db.tbl_PhysicalInventory.Where(cc => EntityFunctions.TruncateTime(cc.PhysicalInventoryDocDate) == voucherDt
                                    && cc.ItemCategoryID == categoryId && cc.SiteId == SiteCode && cc.StockPointID == (int)StockPointEnum.Store).ToList()
                                    .Select(cc => new PhysicalInventoryModel
                                    {
                                        PhysicalInventoryId = cc.PhysicalInventoryID,
                                        PhysicalInventoryDocNo = cc.PhysicalInventoryDocNo,
                                        PhysicalInventoryDocDate = cc.PhysicalInventoryDocDate,
                                        TotalQuantity = cc.TotalQuantity,
                                        CompId = cc.CompId,
                                        SiteId = cc.SiteId,
                                        ItemCategoryId = cc.ItemCategoryID,
                                        CreatedDate = cc.CreatedDate,
                                        CreatedBy = 1,
                                        InitiateComment = cc.InitiateComment,
                                        IsApproved=Convert.ToBoolean(cc.IsApproved),
                                        PhysicalInventoryVoucherDetailModelList = cc.Tbl_PhysicalInventoryDetail
                                                                                                              .Select(dd => new PhysicalInventoryDetailModel
                                                                                                              {
                                                                                                                  Pk_ItemId = dd.Pk_ItemId,
                                                                                                                  Quantity = dd.Quantity,
                                                                                                                  ReturnQuantity = dd.ReturnQuantity,
                                                                                                              }).ToList()
                                    }).FirstOrDefault();
                    }
                    else
                    {
                        physicalInventoryModel = db.tbl_PhysicalInventory.Where(cc => EntityFunctions.TruncateTime(cc.PhysicalInventoryDocDate) == voucherDt
                    && cc.ItemCategoryID == categoryId && cc.SiteId == SiteCode && cc.StockPointID == (int)StockPointEnum.Store).ToList()
                    .Select(cc => new PhysicalInventoryModel
                    {
                        PhysicalInventoryId = cc.PhysicalInventoryID,
                        PhysicalInventoryDocNo = cc.PhysicalInventoryDocNo,
                        PhysicalInventoryDocDate = cc.PhysicalInventoryDocDate,
                        TotalQuantity = cc.TotalQuantity,
                        CompId = cc.CompId,
                        SiteId = cc.SiteId,
                        ItemCategoryId = cc.ItemCategoryID,
                        CreatedDate = cc.CreatedDate,
                        CreatedBy = 1,
                        InitiateComment = cc.InitiateComment,
                        IsApproved = Convert.ToBoolean(cc.IsApproved),
                        PhysicalInventoryVoucherDetailModelList = cc.Tbl_PhysicalInventoryDetail
                                                                                              .Select(dd => new PhysicalInventoryDetailModel
                                                                                              {
                                                                                                  Pk_ItemId = dd.Pk_ItemId,
                                                                                                  Quantity = dd.Quantity,
                                                                                                  ReturnQuantity = dd.ReturnQuantity,
                                                                                              }).ToList()
                    }).FirstOrDefault();
                    }
                    // Initializing With Default Values If No Voucher Found.!!
                    if (physicalInventoryModel == null)
                        physicalInventoryModel = new PhysicalInventoryModel();


                    // Getting All Items With Existing Voucher Values, If Any.
                    foreach (var item in itemList)
                    {
                        ItemModel itemModel = new ItemModel();
                        itemModel.Pk_ItemId = item.Pk_ItemId;
                        itemModel.UOMId = item.UOMId;
                        itemModel.CategoryId = item.ItemCategoryId;
                        itemModel.UOMName = item.UOMName;
                        itemModel.UOMCompoundId = item.UOMCompoundId;
                        itemModel.UOMCompoundValue = item.UOMCompoundValue;
                        itemModel.Brand = item.Brand;
                        itemModel.SubCategoryId = item.SubCategoryId;
                        itemModel.SubSubCategoryId = item.SubSubCategoryId;
                        itemModel.Item = item.Item;
                        itemModel.PackSize = item.PackSize;
                        itemModel.SalePricePerUOM = item.SalePricePerUOM;
                        if (physicalInventoryModel.PhysicalInventoryVoucherDetailModelList.Count > 0)
                        {
                            var vchrDtl = physicalInventoryModel.PhysicalInventoryVoucherDetailModelList.Where(cc => cc.Pk_ItemId == item.Pk_ItemId).FirstOrDefault();
                            if (vchrDtl != null)
                            {
                                if (item.UOMCompoundValue > 0M)
                                {
                                    itemModel.VoucherQuantity = vchrDtl.Quantity / item.UOMCompoundValue;
                                    itemModel.ReturnQuantity = vchrDtl.ReturnQuantity / item.UOMCompoundValue;
                                }
                                else
                                {
                                    itemModel.VoucherQuantity = vchrDtl.Quantity;
                                    itemModel.ReturnQuantity = vchrDtl.ReturnQuantity;
                                }

                            }
                        }
                        DateTime dateTime = voucherDt.AddDays(-1);
                        /***********Physical Inventory Info***********/
                        var itemPhysicalInvetoryInfo = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId
                        && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                        && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();

                        //item.IsEditEnabled = !db.Tbl_PhysicalInventoryDetail.Any(ii => ii.Pk_ItemId == item.Pk_ItemId
                        //&& ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store
                        //&& EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(voucherDt));
                        item.IsEditEnabled = true;
                        /***********Item Inventory Info***********/
                        var itemInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.Store && item.SiteId == SiteCode &&
                         EntityFunctions.TruncateTime(cc.ReferenceDate) <= EntityFunctions.TruncateTime(dateTime)).ToList();

                        var itemInvetoryInfoForOtherInventory = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                        EntityFunctions.TruncateTime(cc.ReferenceDate) <= EntityFunctions.TruncateTime(dateTime)).ToList();

                        var itemInvetoryInfo1 = db.Tbl_ItemInventory.Where(cc => !cc.IsSetteled && cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.Store && cc.SiteId == SiteCode &&
                        EntityFunctions.TruncateTime(cc.OpeningDate) <= EntityFunctions.TruncateTime(voucherDt)).ToList();
                        //var itemOpeningInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.Store &&
                        //EntityFunctions.TruncateTime(cc) <= EntityFunctions.TruncateTime(dateTime)).ToList();
                        /***********Purchase Info***********/
                        var itemPurchaseInvetoryInfo = db.Tbl_ItemInventory
                            .Where(
                            cc => cc.Pk_ItemId == item.Pk_ItemId
                            && cc.StockPointID == (int)StockPointEnum.Store
                            && cc.SiteId == SiteCode
                            && ((categoryId == (int)ItemCategoryEnum.Tobacco
                            || categoryId == (int)ItemCategoryEnum.Lotto) ?
                            (cc.InvoiceDetailID != null) : (cc.InvoiceDetailID != null))
                        && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();
                        /***********Transfer Info***********/
                        var itemTransferredInfo = db.Tbl_ItemInventory
                            .Where(
                            cc => cc.Pk_ItemId == item.Pk_ItemId
                            && cc.StockPointID == (int)StockPointEnum.Store
                            && cc.SiteId == SiteCode
                            && ((categoryId == (int)ItemCategoryEnum.Tobacco
                            || categoryId == (int)ItemCategoryEnum.Lotto) ?
                            (cc.StockTransferVoucherDetailID != null || cc.StockTransferVoucherDetailID != null) : (cc.StockTransferVoucherDetailID != null))
                        && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(voucherDt) && cc.InternalStockTransferDetailID == null).ToList();
                        //***********Sale Info***********/
                        var itemSoldInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                        cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                        var externalStockList = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.Store && cc.SiteId == SiteCode && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(voucherDt) && cc.InternalStockTransferDetailID != null).ToList();
                        if (externalStockList.Count > 0)
                        {
                            //DataTable dt = ERPDAL.ShowResult.FetchDataTable("EXEC usp_GetExternalStockTransferDetail " + externalStockList[0].InternalStockTransferDetailID + ",'" + SiteCode + "'");
                            DataTable dt = ERPDAL.ShowResult.FetchDataTable("EXEC usp_GetExternalStockTransferDetail '" + SiteCode + "'," + item.Pk_ItemId + ",'" + Convert.ToDateTime(voucherDt).ToString("yyyy-MM-dd") + "'");
                            if (dt.Rows.Count > 0)
                            {
                                itemModel.ExternalStockReceivedSite = dt.Rows[0]["ExternalStockReceivedSite"].ToString();
                                itemModel.ExternalStockTransferedSite = dt.Rows[0]["ExternalStockTransferedSite"].ToString();
                            }
                        }
                        if (item.UOMCompoundValue > 0M)
                        {
                            //itemModel.ItemPhysicalQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(ii => ii.Quantity) / item.UOMCompoundValue;
                            itemModel.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity) / item.UOMCompoundValue;// Purchased
                            itemModel.TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity) / item.UOMCompoundValue;//Transferred Quantity
                            itemModel.SoldQuantity = itemSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity) / item.UOMCompoundValue;//Sold
                            //itemModel.ReturnQuantity = itemSoldInvetoryInfo.Sum(ss => ss.ReturnQuantity) / item.UOMCompoundValue;//Sold

                            //if (itemInvetoryInfo.Count > 0)
                            //    itemModel.ItemQuantityForDayBefore = (itemInvetoryInfo.Sum(cc => cc.InwardQuantity) - itemInvetoryInfo.Sum(cc => cc.OutwardQuantity)) / item.UOMCompoundValue;
                            //else
                            //{
                            //    itemModel.ItemQuantityForDayBefore = (itemInvetoryInfo1.Sum(cc => cc.InwardQuantity) - itemInvetoryInfo1.Sum(cc => cc.OutwardQuantity)) / item.UOMCompoundValue;
                            //}
                            //if (itemModel.CategoryId == (int)ItemCategoryEnum.Milk || itemModel.CategoryId == (int)ItemCategoryEnum.Fuel
                            //    || itemModel.CategoryId == (int)ItemCategoryEnum.Other)
                            //{
                            //    itemModel.ItemQuantityForDayBefore = (itemInvetoryInfoForOtherInventory.Sum(cc => cc.InwardQuantity) - itemInvetoryInfoForOtherInventory.Sum(cc => cc.OutwardQuantity)) / item.UOMCompoundValue;
                            //}
                            //itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.PurchasedQuantity) - itemModel.TransferredQuantity;

                            //if (categoryId == (int)ItemCategoryEnum.Tobacco)
                            //    itemModel.BalanceQuantity = (itemModel.ItemPhysicalQuantityForDayBefore + itemModel.PurchasedQuantity) - itemModel.TransferredQuantity;
                            //else
                            //    itemModel.BalanceQuantity = (itemModel.ItemPhysicalQuantityForDayBefore + itemModel.PurchasedQuantity) - itemModel.SoldQuantity;
                            if (itemPhysicalInvetoryInfo.Count > 0)
                                itemModel.ItemQuantityForDayBefore = itemPhysicalInvetoryInfo[0].Quantity / item.UOMCompoundValue;
                            else
                                itemModel.ItemQuantityForDayBefore = 0;
                            //}
                            itemModel.ExternalStockReceived = externalStockList.Sum(es => es.InwardQuantity) / item.UOMCompoundValue;
                            itemModel.ExternalStockTransfered = externalStockList.Sum(et => et.OutwardQuantity) / item.UOMCompoundValue;
                            itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.PurchasedQuantity + itemModel.ExternalStockReceived) - (itemModel.TransferredQuantity + itemModel.ReturnQuantity + itemModel.ExternalStockTransfered);


                        }
                        else
                        {
                            //itemModel.ItemPhysicalQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(ii => ii.Quantity);
                            itemModel.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity); // Purchased
                            itemModel.TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity); //Transferred Quantity
                            itemModel.SoldQuantity = itemSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity); //Sold
                            //itemModel.ItemQuantityForDayBefore = itemInvetoryInfo.Sum(cc => cc.InwardQuantity) - itemInvetoryInfo.Sum(cc => cc.OutwardQuantity);
                            //if (categoryId == (int)ItemCategoryEnum.Tobacco)
                            //    itemModel.BalanceQuantity = (itemModel.ItemPhysicalQuantityForDayBefore + itemModel.PurchasedQuantity) - itemModel.TransferredQuantity;
                            //else
                            //    itemModel.BalanceQuantity = (itemModel.ItemPhysicalQuantityForDayBefore + itemModel.PurchasedQuantity) - itemModel.SoldQuantity;
                            //itemModel.BalanceQuantity = (itemModel.ItemPhysicalQuantityForDayBefore + itemModel.PurchasedQuantity) - itemModel.TransferredQuantity;


                            if (itemPhysicalInvetoryInfo.Count > 0)
                                itemModel.ItemQuantityForDayBefore = itemPhysicalInvetoryInfo[0].Quantity;
                            else
                                itemModel.ItemQuantityForDayBefore = 0;
                            itemModel.ExternalStockReceived = externalStockList.Sum(es => es.InwardQuantity);
                            itemModel.ExternalStockTransfered = externalStockList.Sum(et => et.OutwardQuantity);

                            itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.PurchasedQuantity + itemModel.ExternalStockReceived) - (itemModel.TransferredQuantity + itemModel.ReturnQuantity + itemModel.ExternalStockTransfered);


                        }
                        itemModel.ItemDifferenceQuantityForDayBefore = Math.Abs(itemModel.VoucherQuantity - itemModel.BalanceQuantity);
                        itemModel.IsEditEnabled = item.IsEditEnabled;
                        physicalInventoryModel.PhysicalInventoryVoucherItemList.Add(itemModel);
                    }
                    return physicalInventoryModel;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return new PhysicalInventoryModel();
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
        public PhysicalInventoryModel GetPhysicalInventoryVoucherForeCigFrontOffice(DateTime voucherDt, int categoryId, string Sitecode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    PhysicalInventoryModel physicalInventoryModel = new PhysicalInventoryModel();
                    Tbl_PhysicalInventoryDetail tbl_physicalInventoryDetail = new Tbl_PhysicalInventoryDetail();
                    // Getting All Items List
                    var itemList = new ProductItemProvider().GetItemListWithInventoryManagedForDropdown(categoryId);

                    // Getting If Any Existing Voucher Is Saved
                    physicalInventoryModel = db.tbl_PhysicalInventory.Where(cc => EntityFunctions.TruncateTime(cc.PhysicalInventoryDocDate) == voucherDt && cc.SiteId == Sitecode
                    && cc.ItemCategoryID == categoryId && cc.StockPointID == (int)StockPointEnum.FrontOffice).ToList()
                    .Select(cc => new PhysicalInventoryModel
                    {
                        PhysicalInventoryId = cc.PhysicalInventoryID,
                        PhysicalInventoryDocNo = cc.PhysicalInventoryDocNo,
                        PhysicalInventoryDocDate = cc.PhysicalInventoryDocDate,
                        TotalQuantity = cc.TotalQuantity,
                        CompId = cc.CompId,
                        SiteId = cc.SiteId,
                        ItemCategoryId = cc.ItemCategoryID,
                        CreatedDate = cc.CreatedDate,
                        CreatedBy = 1,
                        InitiateComment = cc.InitiateComment,
                        IsApproved=Convert.ToBoolean(cc.IsApproved),
                        PhysicalInventoryVoucherDetailModelList = cc.Tbl_PhysicalInventoryDetail.Where(dd => dd.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.FrontOffice)
                                                                                              .Select(dd => new PhysicalInventoryDetailModel
                                                                                              {
                                                                                                  Pk_ItemId = dd.Pk_ItemId,
                                                                                                  Quantity = dd.Quantity,
                                                                                                  ReturnQuantity = dd.ReturnQuantity,
                                                                                              }).ToList()
                    }).FirstOrDefault();

                    // Initializing With Default Values If No Voucher Found.!!
                    if (physicalInventoryModel == null)
                        physicalInventoryModel = new PhysicalInventoryModel();


                    // Getting All Items With Existing Voucher Values, If Any.
                    foreach (var item in itemList)
                    {
                        ItemModel itemModel = new ItemModel();
                        itemModel.Pk_ItemId = item.Pk_ItemId;
                        itemModel.UOMId = item.UOMId;
                        itemModel.UOMName = item.UOMName;
                        itemModel.UOMCompoundId = item.UOMCompoundId;
                        itemModel.UOMCompoundValue = item.UOMCompoundValue;
                        itemModel.Brand = item.Brand;
                        itemModel.SubCategoryId = item.SubCategoryId;
                        itemModel.SubSubCategoryId = item.SubSubCategoryId;
                        itemModel.Item = item.Item;
                        itemModel.PackSize = item.PackSize;
                        itemModel.SalePricePerUOM = item.SalePricePerUOM;
                        if (physicalInventoryModel.PhysicalInventoryVoucherDetailModelList.Count > 0)
                        {
                            var vchrDtl = physicalInventoryModel.PhysicalInventoryVoucherDetailModelList.Where(cc => cc.Pk_ItemId == item.Pk_ItemId).FirstOrDefault();
                            if (vchrDtl != null)
                            {
                                itemModel.VoucherQuantity = vchrDtl.Quantity;
                                itemModel.ReturnQuantity = vchrDtl.ReturnQuantity;
                            }
                        }
                        DateTime dateTime = voucherDt.AddDays(-1);
                        /***********Physical Inventory Info***********/
                        var itemPhysicalInvetoryInfo = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId && ii.tbl_PhysicalInventory.SiteId == Sitecode
                        && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.FrontOffice
                        && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) <= EntityFunctions.TruncateTime(dateTime)).ToList();
                        /******************Find Last Day Mustered Qty***********************/
                        var itemPhysicalInvetoryInventory = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId && ii.tbl_PhysicalInventory.SiteId == Sitecode
                        && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.FrontOffice
                        && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();

                        //item.IsEditEnabled = !db.Tbl_PhysicalInventoryDetail.Any(ii => ii.Pk_ItemId == item.Pk_ItemId
                        //&& ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.FrontOffice
                        //&& EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(voucherDt));
                        item.IsEditEnabled = true;
                        /***********Item Inventory Info***********/
                        var itemInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == Sitecode &&
                        EntityFunctions.TruncateTime(cc.ReferenceDate) <= EntityFunctions.TruncateTime(dateTime)).ToList();
                        var itemInvetoryInfo1 = db.Tbl_ItemInventory.Where(cc => !cc.IsSetteled && cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == Sitecode &&
                        EntityFunctions.TruncateTime(cc.OpeningDate) <= EntityFunctions.TruncateTime(voucherDt)).ToList();

                        /***********Transfer Info***********/
                        var itemTransferredInfo = db.Tbl_ItemInventory
                            .Where(
                            cc => cc.Pk_ItemId == item.Pk_ItemId
                            && cc.SiteId == Sitecode
                            && cc.StockPointID == (int)StockPointEnum.FrontOffice
                            && ((categoryId == (int)ItemCategoryEnum.ECigarette) ?
                            (cc.StockTransferVoucherDetailID != null || cc.StockTransferVoucherDetailID != null) : (cc.StockTransferVoucherDetailID != null))
                        && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(voucherDt)).ToList();
                        //***********Sale Info***********/
                        var itemSoldInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == Sitecode &&
                        cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();
                        itemModel.ItemPhysicalQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(ii => ii.Quantity);
                        itemModel.TransferredQuantity = itemTransferredInfo.Sum(ss => ss.InwardQuantity);//Transferred Quantity
                        itemModel.SoldQuantity = itemSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity);//Sold
                        if (itemPhysicalInvetoryInventory.Count > 0)
                        { itemModel.ItemQuantityForDayBefore = itemPhysicalInvetoryInventory[0].Quantity; }
                        else
                            itemModel.ItemQuantityForDayBefore = 0;
                        //itemModel.ItemQuantityForDayBefore = itemInvetoryInfo.Sum(cc => cc.InwardQuantity) - itemInvetoryInfo.Sum(cc => cc.OutwardQuantity);
                        itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.TransferredQuantity) - (itemModel.SoldQuantity + itemModel.ReturnQuantity);
                        //itemModel.ItemDifferenceQuantityForDayBefore = Math.Abs(itemModel.BalanceQuantity - itemModel.VoucherQuantity);ms
                        itemModel.ItemDifferenceQuantityForDayBefore = itemModel.VoucherQuantity - itemModel.BalanceQuantity;
                        itemModel.IsEditEnabled = item.IsEditEnabled;

                        physicalInventoryModel.PhysicalInventoryVoucherItemList.Add(itemModel);
                    }

                    return physicalInventoryModel;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return new PhysicalInventoryModel();
            }

        }
        #endregion

        #region [Save Physical Inventory Voucher]
        /// <summary>
        /// Data Provider - Save Physical Inventory Voucher
        /// </summary>
        /// <param name="physicalInventoryModel"></param>
        /// <param name="itemCategoryId"></param>
        /// <returns></returns>
        public int SavePhysicalInventoryVoucher(PhysicalInventoryModel physicalInventoryModel, int itemCategoryId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    tbl_PhysicalInventory tbl_physicalInventory = new tbl_PhysicalInventory();
                    Tbl_PhysicalInventoryDetail tbl_PhysicalInventoryDetail = new Tbl_PhysicalInventoryDetail();
                    Tbl_ItemInventory tblItemInventory = new Tbl_ItemInventory();
                    tbl_PhysicalInventory tbl_physicalInventoryNew = new tbl_PhysicalInventory();
                    tbl_physicalInventoryNew = db.tbl_PhysicalInventory.Where(cc => cc.SiteId == physicalInventoryModel.SiteId && cc.PhysicalInventoryDocDate == physicalInventoryModel.PhysicalInventoryDocDate && cc.ItemCategoryID == itemCategoryId && cc.StockPointID == physicalInventoryModel.StockPointId).FirstOrDefault();
                    if (tbl_physicalInventoryNew != null)
                    {
                        physicalInventoryModel.PhysicalInventoryId = tbl_physicalInventoryNew.PhysicalInventoryID;
                    }
                    if (physicalInventoryModel.PhysicalInventoryId > 0)
                        tbl_physicalInventory = db.tbl_PhysicalInventory.Where(cc => cc.PhysicalInventoryID == physicalInventoryModel.PhysicalInventoryId).FirstOrDefault();


                    //decimal itemInventoryId = 0M;
                    //itemInventoryId = tblItemInventory.ItemInventoryID;
                    foreach (var itemDetailModel in physicalInventoryModel.PhysicalInventoryVoucherDetailModelList)
                    {
                        tblItemInventory = db.Tbl_ItemInventory.Where(cc => cc.IsSetteled && cc.Pk_ItemId == itemDetailModel.Pk_ItemId
                        && cc.StockPointID == physicalInventoryModel.StockPointId
                        && cc.ReferenceDate == physicalInventoryModel.PhysicalInventoryDocDate).FirstOrDefault();
                        if (tblItemInventory == null)
                            tblItemInventory = new Tbl_ItemInventory();
                        //else
                        //{
                        //    //var salesDocDtlList = db.Tbl_PhysicalInventoryDetail.Where(cc => cc.PhysicalInventoryID == physicalInventoryModel.PhysicalInventoryId).ToList();
                        //    var salesDocDtlList = db.Tbl_ItemInventory.Where(cc => cc.IsSetteled && cc.Pk_ItemId == itemDetailModel.Pk_ItemId && cc.StockPointID == physicalInventoryModel.StockPointId && cc.ReferenceDate == physicalInventoryModel.PhysicalInventoryDocDate).ToList();
                        //    foreach (var salesDocDtl in salesDocDtlList)
                        //    {
                        //        db.Tbl_ItemInventory.DeleteObject(salesDocDtl);
                        //        db.SaveChanges();
                        //    }
                        //}
                        tblItemInventory.IsSetteled = true;
                        tblItemInventory.StockPointID = physicalInventoryModel.StockPointId;
                        tblItemInventory.SiteId = physicalInventoryModel.SiteId;
                        tblItemInventory.Pk_ItemId = itemDetailModel.Pk_ItemId;

                        if (itemDetailModel.DifferenceQuantity > 0M)
                        {
                            tblItemInventory.InwardQuantity = Math.Abs(itemDetailModel.DifferenceQuantity);
                        }
                        else
                        {
                            tblItemInventory.OutwardQuantity = Math.Abs(itemDetailModel.DifferenceQuantity);
                        }
                        tblItemInventory.ReturnQuantity = Math.Abs(itemDetailModel.ReturnQuantity);
                        if (tblItemInventory.ItemInventoryID == 0M && itemDetailModel.DifferenceQuantity != 0M)
                        {
                            tblItemInventory.ReferenceDate = physicalInventoryModel.PhysicalInventoryDocDate;
                            tblItemInventory.CreatedBy = physicalInventoryModel.CreatedBy;
                            tblItemInventory.CreatedDate = DateTime.Now;
                            db.Tbl_ItemInventory.AddObject(tblItemInventory);
                        }
                    }
                    db.SaveChanges();
                    tbl_physicalInventory.PhysicalInventoryDocNo = physicalInventoryModel.PhysicalInventoryDocNo;
                    tbl_physicalInventory.PhysicalInventoryDocDate = physicalInventoryModel.PhysicalInventoryDocDate;
                    tbl_physicalInventory.TotalQuantity = physicalInventoryModel.TotalQuantity;
                    tbl_physicalInventory.CompId = physicalInventoryModel.CompId;
                    tbl_physicalInventory.StockPointID = physicalInventoryModel.StockPointId;
                    tbl_physicalInventory.SiteId = physicalInventoryModel.SiteId;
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
                    tbl_physicalInventory.ItemCategoryID = itemCategoryId;
                    if (physicalInventoryModel.PhysicalInventoryId == 0)
                    {
                        tbl_physicalInventory.CreatedDate = DateTime.Now;
                        tbl_physicalInventory.CreatedBy = 2;
                        db.tbl_PhysicalInventory.AddObject(tbl_physicalInventory);
                    }
                    //if (physicalInventoryModel.PhysicalInventoryId > 0)
                    //{
                    //    // Deleting Existing Records.
                    //    var salesDocDtlList = db.Tbl_PhysicalInventoryDetail.Where(cc => cc.PhysicalInventoryID == physicalInventoryModel.PhysicalInventoryId).ToList();
                    //    foreach (var salesDocDtl in salesDocDtlList)
                    //    {
                    //        db.Tbl_PhysicalInventoryDetail.DeleteObject(salesDocDtl);
                    //        db.SaveChanges();
                    //    }
                    //}
                    if (physicalInventoryModel.Status.ToString() != null)
                    { tbl_physicalInventory.Status = physicalInventoryModel.Status; }
                    //foreach (var salesDocDetailModel in physicalInventoryModel.PhysicalInventoryVoucherDetailModelList)
                    //{
                    //    tbl_PhysicalInventoryDetail = new Tbl_PhysicalInventoryDetail();
                    //    tbl_PhysicalInventoryDetail.tbl_PhysicalInventory = tbl_physicalInventory;
                    //    tbl_PhysicalInventoryDetail.Pk_ItemId = salesDocDetailModel.Pk_ItemId;
                    //    tbl_PhysicalInventoryDetail.Quantity = salesDocDetailModel.Quantity;
                    //    tbl_PhysicalInventoryDetail.DifferenceQuantity = Math.Abs(salesDocDetailModel.DifferenceQuantity);
                    //    tbl_PhysicalInventoryDetail.PhysicalInventoryDocDate = physicalInventoryModel.PhysicalInventoryDocDate;
                    //    tbl_PhysicalInventoryDetail.ReturnQuantity = salesDocDetailModel.ReturnQuantity;
                    //    db.Tbl_PhysicalInventoryDetail.AddObject(tbl_PhysicalInventoryDetail);
                    //}

                    foreach (var salesDocDetailModel in physicalInventoryModel.PhysicalInventoryVoucherDetailModelList)
                    {
                        // Check if the record already exists in the database
                        var existingDetail = db.Tbl_PhysicalInventoryDetail
                            .FirstOrDefault(detail => detail.Pk_ItemId == salesDocDetailModel.Pk_ItemId && detail.PhysicalInventoryID== physicalInventoryModel.PhysicalInventoryId && detail.PhysicalInventoryDocDate== physicalInventoryModel.PhysicalInventoryDocDate);

                        if (existingDetail != null)
                        {
                            // Update the existing record
                            existingDetail.Quantity = salesDocDetailModel.Quantity;
                            existingDetail.DifferenceQuantity = Math.Abs(salesDocDetailModel.DifferenceQuantity);
                            existingDetail.PhysicalInventoryDocDate = physicalInventoryModel.PhysicalInventoryDocDate;
                            existingDetail.ReturnQuantity = salesDocDetailModel.ReturnQuantity;
                        }
                        else
                        {
                            // Insert a new record
                            var newDetail = new Tbl_PhysicalInventoryDetail
                            {
                                tbl_PhysicalInventory = tbl_physicalInventory,
                                Pk_ItemId = salesDocDetailModel.Pk_ItemId,
                                Quantity = salesDocDetailModel.Quantity,
                                DifferenceQuantity = Math.Abs(salesDocDetailModel.DifferenceQuantity),
                                PhysicalInventoryDocDate = physicalInventoryModel.PhysicalInventoryDocDate,
                                ReturnQuantity = salesDocDetailModel.ReturnQuantity
                            };
                            db.Tbl_PhysicalInventoryDetail.AddObject(newDetail);
                        }
                    }

                    // Save changes to the database
                    //db.SaveChanges();


                    db.SaveChanges();
                    return (int)ScreenMessageEnum.RecordSavedSuccessfully;
                }
            }
            catch (Exception ex)
            {
                //throw ex;
                string errorMsg = ex.Message;
                return (int)ScreenMessageEnum.SomethingWentWorng;
            }

        }
        #endregion

        //public List<PhysicalInventoryModel> GetEODReport(DateTime startDate, DateTime endDate, int itemCategoryId, string siteId)
        //{
        //    using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
        //    {
        //        List<PhysicalInventoryModel> lstphysicalInventoryModels = new List<PhysicalInventoryModel>();
        //        PhysicalInventoryModel rowRecord = new PhysicalInventoryModel();
        //        List<ItemModel> lstItems = db.tbl_Item.Where(cc => cc.ItemCategoryID == itemCategoryId).
        //            Select(cc => new ItemModel
        //            {
        //                Pk_ItemId = cc.Pk_ItemId,
        //                Item = cc.Item,
        //            }).ToList();

        //        foreach (var item in lstItems)
        //        {
        //            var previousQuantityList = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.SiteId == siteId
        //            ).Select(cc => new
        //            {
        //                PkItemId = cc.Pk_ItemId,
        //                InwardQuantity = cc.InwardQuantity,
        //                OutwardQuantity = cc.OutwardQuantity,
        //                OpeningDate = cc.OpeningDate
        //            }).ToList();
        //            decimal openingQuantity = previousQuantityList.Sum(cc => cc.InwardQuantity) - previousQuantityList.Sum(cc => cc.OutwardQuantity);
        //            rowRecord.OpeningQuantity = openingQuantity;

        //            var actualQuantityList = db.Tbl_PhysicalInventoryDetail.Where(pp => pp.Pk_ItemId == item.Pk_ItemId &&
        //            pp.tbl_PhysicalInventory.SiteId == siteId).Select(pp => new
        //            {
        //                ActualQuantity = pp.Quantity,
        //            }).ToList();
        //            decimal actualQuantity = actualQuantityList.Sum(aa => aa.ActualQuantity);
        //            rowRecord.ActualQuantity = actualQuantity;
        //            rowRecord.OpeningDifference = rowRecord.ActualQuantity - rowRecord.OpeningQuantity;

        //            var invoicesList = db.Tbl_InvoiceDetail.Where(iv => !iv.IsShortage && iv.Pk_ItemId == item.Pk_ItemId
        //            && iv.tbl_Invoice.SiteId == siteId).ToList()
        //                .Select(iv => new
        //                {
        //                    PurchasedQuantity = iv.Qty,
        //                }).ToList();
        //            decimal purchasedQuantity = invoicesList.Sum(iv => iv.PurchasedQuantity ?? 0M);
        //            rowRecord.PurchasedQuantity = purchasedQuantity;
        //            rowRecord.SubTotalQuantity = rowRecord.ActualQuantity + rowRecord.PurchasedQuantity;

        //            var salesVoucherList = db.Tbl_SalesDocVoucherDetail.Where(ss => ss.Pk_ItemId == item.Pk_ItemId
        //            && ss.Tbl_SalesDocVoucher.SiteId == siteId).ToList()
        //                  .Select(ss => new
        //                  {
        //                      SalesQuantity = ss.Quantity,
        //                      NetAmount = ss.NetAmount,
        //                  }).ToList();
        //            decimal salesQuantity = salesVoucherList.Sum(ss => ss.SalesQuantity);
        //            decimal netAmount = salesVoucherList.Sum(ss => ss.NetAmount);
        //            rowRecord.SalesQuntity = salesQuantity;
        //            rowRecord.NetAmount = netAmount;
        //            rowRecord.ItemName = item.Item;
        //            lstphysicalInventoryModels.Add(rowRecord);
        //            rowRecord = new PhysicalInventoryModel();
        //        }

        //        return lstphysicalInventoryModels;
        //    }
        //}

        public List<PhysicalInventoryModel> GetEODReport(DateTime startDate, DateTime endDate, int itemCategoryId, string siteId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<PhysicalInventoryModel> lstphysicalInventoryModels = new List<PhysicalInventoryModel>();
                PhysicalInventoryModel rowRecord = new PhysicalInventoryModel();
                List<ItemModel> lstItems = db.tbl_Item.Where(cc => cc.ItemCategoryID == itemCategoryId && cc.IsDeleted== false).
                    Select(cc => new ItemModel
                    {
                        Pk_ItemId = cc.Pk_ItemId,
                        Item = cc.Item,
                    }).ToList();

                foreach (var item in lstItems)
                {
                    decimal openingQuantity, purchasedQuantity, soldQuantity, soldAmount = 0M;
                    string itemName = string.Empty;
                    var previousQuantityList = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.SiteId == siteId
                    && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(startDate)).Select(cc => new
                    {
                        PkItemId = cc.Pk_ItemId,
                        InvoiceDetailId = cc.InvoiceDetailID,
                        SalesDocVoucherId = cc.SalesDocDetailID,
                        InwardQuantity = cc.InwardQuantity,
                        OutwardQuantity = cc.OutwardQuantity,
                        SoldAmount = cc.SalesDocDetailID != null ? cc.Tbl_SalesDocVoucherDetail.NetAmount : 0M,
                        ItemName = cc.tbl_Item.Item,
                    }).ToList();
                    openingQuantity = previousQuantityList.Sum(cc => cc.InwardQuantity) - previousQuantityList.Sum(cc => cc.OutwardQuantity);
                    purchasedQuantity = previousQuantityList.Sum(cc => cc.InwardQuantity);
                    soldQuantity = previousQuantityList.Sum(cc => cc.OutwardQuantity);
                    soldAmount = previousQuantityList.Sum(cc => cc.SoldAmount);
                    itemName = previousQuantityList.Select(cc => cc.ItemName).FirstOrDefault();
                    rowRecord.OpeningQuantity = openingQuantity;
                    rowRecord.PurchasedQuantity = purchasedQuantity;
                    rowRecord.SalesQuntity = soldQuantity;
                    rowRecord.NetAmount = soldAmount;
                    rowRecord.ItemName = itemName;
                    var actualQuantityList = db.Tbl_PhysicalInventoryDetail.Where(pp => pp.Pk_ItemId == item.Pk_ItemId &&
                    pp.tbl_PhysicalInventory.SiteId == siteId && EntityFunctions.TruncateTime(pp.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(startDate))
                    .Select(pp => new
                    {
                        ActualQuantity = pp.Quantity,
                        ItemName = pp.tbl_Item.Item,
                    }).ToList();
                    decimal actualQuantity = actualQuantityList.Sum(aa => aa.ActualQuantity);
                    rowRecord.ActualQuantity = actualQuantity;
                    rowRecord.OpeningDifference = rowRecord.ActualQuantity - rowRecord.OpeningQuantity;
                    rowRecord.SubTotalQuantity = rowRecord.ActualQuantity + rowRecord.PurchasedQuantity;
                    rowRecord.ItemName = item.Item;

                    if (previousQuantityList.Count > 0 || actualQuantityList.Count > 0)
                    {
                        lstphysicalInventoryModels.Add(rowRecord);
                    }

                    rowRecord = new PhysicalInventoryModel();
                }
                return lstphysicalInventoryModels;
            }
        }

        public List<ItemModel> GetAllItemListForDayBeforeInventory(DateTime dateTime, int itemCategoryId = 0)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemModel> result = db.tbl_Item.Where(cc => (cc.ItemCategoryID == itemCategoryId || itemCategoryId == 0 && cc.IsDeleted== false))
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
                          SubCategory = cc.SubCategory,
                          SubSubCategory = cc.SubSubCategory,
                          UOM = cc.UOM,
                          VendorId = cc.VendorId,
                          Volume = cc.Volume ?? 0,
                      }).ToList();

                foreach (var item in result)
                {
                    // Getting Item Quantity
                    var itemInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.ReferenceDate <= dateTime).ToList();
                    item.ItemQuantity = itemInvetoryInfo.Sum(cc => cc.InwardQuantity) - itemInvetoryInfo.Sum(cc => cc.OutwardQuantity);
                }
                return result;
            }
        }
        /// <summary>
        /// Bind Physical inventory Other like milk and other
        /// </summary>
        /// <param name="voucherDt"></param>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        public PhysicalInventoryModel GetOtherPhysicalInventoryVoucher(DateTime voucherDt, int categoryId, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    PhysicalInventoryModel physicalInventoryModel = new PhysicalInventoryModel();
                    Tbl_PhysicalInventoryDetail tbl_physicalInventoryDetail = new Tbl_PhysicalInventoryDetail();
                    // Getting All Items List
                    var itemList = new ProductItemProvider().GetItemListWithInventoryManagedForDropdown(categoryId);

                    // Getting If Any Existing Voucher Is Saved
                    if (categoryId == (int)ItemCategoryEnum.Other)
                    {
                        physicalInventoryModel = db.tbl_PhysicalInventory.Where(cc => EntityFunctions.TruncateTime(cc.PhysicalInventoryDocDate) == voucherDt
                                    && cc.ItemCategoryID == categoryId && cc.SiteId == SiteCode && cc.StockPointID == (int)StockPointEnum.FrontOffice).ToList()
                                    .Select(cc => new PhysicalInventoryModel
                                    {
                                        PhysicalInventoryId = cc.PhysicalInventoryID,
                                        PhysicalInventoryDocNo = cc.PhysicalInventoryDocNo,
                                        PhysicalInventoryDocDate = cc.PhysicalInventoryDocDate,
                                        TotalQuantity = cc.TotalQuantity,
                                        CompId = cc.CompId,
                                        SiteId = cc.SiteId,
                                        ItemCategoryId = cc.ItemCategoryID,
                                        CreatedDate = cc.CreatedDate,
                                        CreatedBy = 1,
                                        InitiateComment = cc.InitiateComment,
                                        IsApproved=Convert.ToBoolean(cc.IsApproved),
                                        PhysicalInventoryVoucherDetailModelList = cc.Tbl_PhysicalInventoryDetail
                                                                                                              .Select(dd => new PhysicalInventoryDetailModel
                                                                                                              {
                                                                                                                  Pk_ItemId = dd.Pk_ItemId,
                                                                                                                  Quantity = dd.Quantity,
                                                                                                                  ReturnQuantity = dd.ReturnQuantity,
                                                                                                              }).ToList()
                                    }).FirstOrDefault();
                    }
                    else
                    {
                        physicalInventoryModel = db.tbl_PhysicalInventory.Where(cc => EntityFunctions.TruncateTime(cc.PhysicalInventoryDocDate) == voucherDt
                    && cc.ItemCategoryID == categoryId && cc.SiteId == SiteCode && cc.StockPointID == (int)StockPointEnum.FrontOffice).ToList()
                    .Select(cc => new PhysicalInventoryModel
                    {
                        PhysicalInventoryId = cc.PhysicalInventoryID,
                        PhysicalInventoryDocNo = cc.PhysicalInventoryDocNo,
                        PhysicalInventoryDocDate = cc.PhysicalInventoryDocDate,
                        TotalQuantity = cc.TotalQuantity,
                        CompId = cc.CompId,
                        SiteId = cc.SiteId,
                        ItemCategoryId = cc.ItemCategoryID,
                        CreatedDate = cc.CreatedDate,
                        CreatedBy = 1,
                        IsApproved = Convert.ToBoolean(cc.IsApproved),
                        InitiateComment = cc.InitiateComment,
                        PhysicalInventoryVoucherDetailModelList = cc.Tbl_PhysicalInventoryDetail
                                                                                              .Select(dd => new PhysicalInventoryDetailModel
                                                                                              {
                                                                                                  Pk_ItemId = dd.Pk_ItemId,
                                                                                                  Quantity = dd.Quantity,
                                                                                                  ReturnQuantity = dd.ReturnQuantity,
                                                                                              }).ToList()
                    }).FirstOrDefault();
                    }
                    // Initializing With Default Values If No Voucher Found.!!
                    if (physicalInventoryModel == null)
                        physicalInventoryModel = new PhysicalInventoryModel();


                    // Getting All Items With Existing Voucher Values, If Any.
                    foreach (var item in itemList)
                    {
                        ItemModel itemModel = new ItemModel();
                        itemModel.Pk_ItemId = item.Pk_ItemId;
                        itemModel.UOMId = item.UOMId;
                        itemModel.CategoryId = item.ItemCategoryId;
                        itemModel.UOMName = item.UOMName;
                        itemModel.UOMCompoundId = item.UOMCompoundId;
                        itemModel.UOMCompoundValue = item.UOMCompoundValue;
                        itemModel.Brand = item.Brand;
                        itemModel.SubCategoryId = item.SubCategoryId;
                        itemModel.SubSubCategoryId = item.SubSubCategoryId;
                        itemModel.Item = item.Item;
                        itemModel.PackSize = item.PackSize;
                        itemModel.SalePricePerUOM = item.SalePricePerUOM;
                        if (physicalInventoryModel.PhysicalInventoryVoucherDetailModelList.Count > 0)
                        {
                            var vchrDtl = physicalInventoryModel.PhysicalInventoryVoucherDetailModelList.Where(cc => cc.Pk_ItemId == item.Pk_ItemId).FirstOrDefault();
                            if (vchrDtl != null)
                            {
                                if (item.UOMCompoundValue > 0M)
                                {
                                    itemModel.VoucherQuantity = vchrDtl.Quantity / item.UOMCompoundValue;
                                    itemModel.ReturnQuantity = vchrDtl.ReturnQuantity / item.UOMCompoundValue;
                                }
                                else
                                {
                                    itemModel.VoucherQuantity = vchrDtl.Quantity;
                                    itemModel.ReturnQuantity = vchrDtl.ReturnQuantity;
                                }
                            }
                        }
                        DateTime dateTime = voucherDt.AddDays(-1);
                        /***********Physical Inventory Info***********/
                        var itemPhysicalInvetoryInfo = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId && ii.tbl_PhysicalInventory.SiteId == SiteCode
                        && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.FrontOffice
                        && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();

                        //item.IsEditEnabled = !db.Tbl_PhysicalInventoryDetail.Any(ii => ii.Pk_ItemId == item.Pk_ItemId
                        //&& ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.FrontOffice
                        //&& EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(voucherDt));
                        item.IsEditEnabled = true;
                        /***********Item Inventory Info***********/
                        var itemInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.Store && cc.SiteId == SiteCode &&
                        EntityFunctions.TruncateTime(cc.ReferenceDate) <= EntityFunctions.TruncateTime(dateTime)).ToList();
                        var itemInvetoryInfoForOtherInventory = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                        EntityFunctions.TruncateTime(cc.ReferenceDate) <= EntityFunctions.TruncateTime(dateTime)).ToList();
                        var itemInvetoryInfo1 = db.Tbl_ItemInventory.Where(cc => !cc.IsSetteled && cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.Store && cc.SiteId == SiteCode &&
                        EntityFunctions.TruncateTime(cc.OpeningDate) <= EntityFunctions.TruncateTime(voucherDt)).ToList();
                        //var itemOpeningInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.Store &&
                        //EntityFunctions.TruncateTime(cc) <= EntityFunctions.TruncateTime(dateTime)).ToList();
                        /***********Purchase Info***********/
                        var itemPurchaseInvetoryInfo = db.Tbl_ItemInventory
                            .Where(
                            cc => cc.Pk_ItemId == item.Pk_ItemId
                            && cc.StockPointID == (int)StockPointEnum.FrontOffice
                            && cc.SiteId == SiteCode
                            && ((categoryId == (int)ItemCategoryEnum.Milk
                            || categoryId == (int)ItemCategoryEnum.Tender || categoryId == (int)ItemCategoryEnum.Other) ?
                            (cc.InvoiceDetailID != null) : (cc.InvoiceDetailID != null))
                        && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();
                        /***********Transfer Info***********/
                        var itemTransferredInfo = db.Tbl_ItemInventory
                            .Where(
                            cc => cc.Pk_ItemId == item.Pk_ItemId
                            && cc.StockPointID == (int)StockPointEnum.FrontOffice
                            && cc.SiteId == SiteCode
                            && ((categoryId == (int)ItemCategoryEnum.Milk
                            || categoryId == (int)ItemCategoryEnum.Tender || categoryId == (int)ItemCategoryEnum.Other) ?
                            (cc.StockTransferVoucherDetailID != null || cc.StockTransferVoucherDetailID != null) : (cc.StockTransferVoucherDetailID != null))
                        && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(voucherDt)).ToList();
                        //***********Sale Info***********/
                        var itemSoldInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                        cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                        var externalStockList = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.Store && cc.SiteId == SiteCode && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(voucherDt) && cc.InternalStockTransferDetailID != null).ToList();
                        if (externalStockList.Count > 0)
                        {
                            //DataTable dt = ERPDAL.ShowResult.FetchDataTable("EXEC usp_GetExternalStockTransferDetail " + externalStockList[0].InternalStockTransferDetailID + ",'" + SiteCode + "'");
                            DataTable dt = ERPDAL.ShowResult.FetchDataTable("EXEC usp_GetExternalStockTransferDetail '" + SiteCode + "'," + item.Pk_ItemId + ",'" + Convert.ToDateTime(voucherDt).ToString("yyyy-MM-dd") + "'");
                            if (dt.Rows.Count > 0)
                            {
                                itemModel.ExternalStockReceivedSite = dt.Rows[0]["ExternalStockReceivedSite"].ToString();
                                itemModel.ExternalStockTransferedSite = dt.Rows[0]["ExternalStockTransferedSite"].ToString();
                            }
                        }

                        if (item.UOMCompoundValue > 0M)
                        {
                            //itemModel.ItemPhysicalQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(ii => ii.Quantity) / item.UOMCompoundValue;
                            itemModel.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity) / item.UOMCompoundValue;// Purchased
                            itemModel.TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity) / item.UOMCompoundValue;//Transferred Quantity
                            itemModel.SoldQuantity = itemSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity) / item.UOMCompoundValue;//Sold

                            //itemModel.ReturnQuantity= itemSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity) / item.UOMCompoundValue;//Return Quantity
                            //if (itemInvetoryInfo.Count > 0)
                            //    itemModel.ItemQuantityForDayBefore = (itemInvetoryInfo.Sum(cc => cc.InwardQuantity) - itemInvetoryInfo.Sum(cc => cc.OutwardQuantity)) / item.UOMCompoundValue;
                            //else
                            //{
                            //    itemModel.ItemQuantityForDayBefore = (itemInvetoryInfo1.Sum(cc => cc.InwardQuantity) - itemInvetoryInfo1.Sum(cc => cc.OutwardQuantity)) / item.UOMCompoundValue;
                            //}
                            //if (itemModel.CategoryId == (int)ItemCategoryEnum.Milk || itemModel.CategoryId == (int)ItemCategoryEnum.Fuel
                            //    || itemModel.CategoryId == (int)ItemCategoryEnum.Other)
                            //{
                            //    itemModel.ItemQuantityForDayBefore = (itemInvetoryInfoForOtherInventory.Sum(cc => cc.InwardQuantity) - itemInvetoryInfoForOtherInventory.Sum(cc => cc.OutwardQuantity)) / item.UOMCompoundValue;
                            //}
                            //itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.PurchasedQuantity) - itemModel.TransferredQuantity;
                            itemModel.ExternalStockReceived = externalStockList.Sum(es => es.InwardQuantity) / item.UOMCompoundValue;
                            itemModel.ExternalStockTransfered = externalStockList.Sum(et => et.OutwardQuantity) / item.UOMCompoundValue;                                                                                                     //itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.PurchasedQuantity) - itemModel.TransferredQuantity;
                            if (itemPhysicalInvetoryInfo.Count > 0)
                            {
                                itemModel.ItemQuantityForDayBefore = itemPhysicalInvetoryInfo[0].Quantity / item.UOMCompoundValue;
                            }
                            else
                                itemModel.ItemQuantityForDayBefore = 0;
                            if (categoryId != (int)ItemCategoryEnum.Milk || categoryId != (int)ItemCategoryEnum.Other)
                                itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.PurchasedQuantity + itemModel.ExternalStockReceived) - (itemModel.SoldQuantity + itemModel.ReturnQuantity + itemModel.ExternalStockTransfered);
                            //itemModel.BalanceQuantity = (itemModel.ItemPhysicalQuantityForDayBefore + itemModel.PurchasedQuantity) - itemModel.TransferredQuantity;
                            else
                                itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.PurchasedQuantity + itemModel.ExternalStockReceived) - (itemModel.TransferredQuantity + itemModel.ReturnQuantity + itemModel.ExternalStockTransfered);


                        }
                        else
                        {
                            itemModel.ItemPhysicalQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(ii => ii.Quantity);
                            itemModel.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity);// Purchased
                            itemModel.TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity);//Transferred Quantity
                            itemModel.SoldQuantity = itemSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity);//Sold
                                                                                                        //itemModel.ItemQuantityForDayBefore = itemInvetoryInfo.Sum(cc => cc.InwardQuantity) - itemInvetoryInfo.Sum(cc => cc.OutwardQuantity);
                                                                                                        //if (categoryId == (int)ItemCategoryEnum.Tobacco)
                                                                                                        //    itemModel.BalanceQuantity = (itemModel.ItemPhysicalQuantityForDayBefore + itemModel.PurchasedQuantity) - itemModel.TransferredQuantity;
                                                                                                        //else
                                                                                                        //    itemModel.BalanceQuantity = (itemModel.ItemPhysicalQuantityForDayBefore + itemModel.PurchasedQuantity) - itemModel.SoldQuantity;
                                                                                                        //itemModel.BalanceQuantity = (itemModel.ItemPhysicalQuantityForDayBefore + itemModel.PurchasedQuantity) - itemModel.TransferredQuantity;

                            itemModel.ItemQuantityForDayBefore = itemPhysicalInvetoryInfo[0].Quantity;
                            itemModel.ExternalStockReceived = externalStockList.Sum(es => es.InwardQuantity);
                            itemModel.ExternalStockTransfered = externalStockList.Sum(et => et.OutwardQuantity);
                            itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.PurchasedQuantity + itemModel.ExternalStockReceived) - (itemModel.TransferredQuantity + itemModel.ReturnQuantity + itemModel.ExternalStockTransfered);


                        }

                        itemModel.ItemDifferenceQuantityForDayBefore = itemModel.VoucherQuantity-itemModel.BalanceQuantity;
                        itemModel.IsEditEnabled = item.IsEditEnabled;
                        physicalInventoryModel.PhysicalInventoryVoucherItemList.Add(itemModel);
                    }

                    return physicalInventoryModel;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return new PhysicalInventoryModel();
            }

        }

        public PhysicalInventoryModel GetPhysicalInventoryVoucherTobacco(DateTime voucherDt, int categoryId, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    PhysicalInventoryModel physicalInventoryModel = new PhysicalInventoryModel();
                    Tbl_PhysicalInventoryDetail tbl_physicalInventoryDetail = new Tbl_PhysicalInventoryDetail();
                    // Getting All Items List
                    var itemList = new ProductItemProvider().GetItemListWithInventoryForTobacco(categoryId);

                    // Getting If Any Existing Voucher Is Saved
                    if (categoryId == (int)ItemCategoryEnum.Other)
                    {
                        physicalInventoryModel = db.tbl_PhysicalInventory.Where(cc => EntityFunctions.TruncateTime(cc.PhysicalInventoryDocDate) == voucherDt
                                    && cc.ItemCategoryID == categoryId && cc.SiteId == SiteCode && cc.StockPointID == (int)StockPointEnum.Store).ToList()
                                    .Select(cc => new PhysicalInventoryModel
                                    {
                                        PhysicalInventoryId = cc.PhysicalInventoryID,
                                        PhysicalInventoryDocNo = cc.PhysicalInventoryDocNo,
                                        PhysicalInventoryDocDate = cc.PhysicalInventoryDocDate,
                                        TotalQuantity = cc.TotalQuantity,
                                        CompId = cc.CompId,
                                        SiteId = cc.SiteId,
                                        ItemCategoryId = cc.ItemCategoryID,
                                        CreatedDate = cc.CreatedDate,
                                        CreatedBy = 1,
                                        InitiateComment = cc.InitiateComment,
                                        PhysicalInventoryVoucherDetailModelList = cc.Tbl_PhysicalInventoryDetail
                                                                                                              .Select(dd => new PhysicalInventoryDetailModel
                                                                                                              {
                                                                                                                  Pk_ItemId = dd.Pk_ItemId,
                                                                                                                  Quantity = dd.Quantity,
                                                                                                                  ReturnQuantity = dd.ReturnQuantity,
                                                                                                              }).ToList()
                                    }).FirstOrDefault();
                    }
                    else
                    {
                        physicalInventoryModel = db.tbl_PhysicalInventory.Where(cc => EntityFunctions.TruncateTime(cc.PhysicalInventoryDocDate) == voucherDt
                    && cc.ItemCategoryID == categoryId && cc.SiteId == SiteCode && cc.StockPointID == (int)StockPointEnum.Store).ToList()
                    .Select(cc => new PhysicalInventoryModel
                    {
                        PhysicalInventoryId = cc.PhysicalInventoryID,
                        PhysicalInventoryDocNo = cc.PhysicalInventoryDocNo,
                        PhysicalInventoryDocDate = cc.PhysicalInventoryDocDate,
                        TotalQuantity = cc.TotalQuantity,
                        CompId = cc.CompId,
                        SiteId = cc.SiteId,
                        ItemCategoryId = cc.ItemCategoryID,
                        CreatedDate = cc.CreatedDate,
                        CreatedBy = 1,
                        InitiateComment = cc.InitiateComment,
                        PhysicalInventoryVoucherDetailModelList = cc.Tbl_PhysicalInventoryDetail
                                                                                              .Select(dd => new PhysicalInventoryDetailModel
                                                                                              {
                                                                                                  Pk_ItemId = dd.Pk_ItemId,
                                                                                                  Quantity = dd.Quantity,
                                                                                                  ReturnQuantity = dd.ReturnQuantity,
                                                                                              }).ToList()
                    }).FirstOrDefault();
                    }
                    if (physicalInventoryModel == null)
                        physicalInventoryModel = new PhysicalInventoryModel();
                    foreach (var item in itemList)
                    {
                        ItemModel itemModel = new ItemModel();
                        itemModel.Pk_ItemId = item.Pk_ItemId;
                        itemModel.UOMId = item.UOMId;
                        itemModel.CategoryId = item.ItemCategoryId;
                        itemModel.UOMName = item.UOMName;
                        itemModel.UOMCompoundId = item.UOMCompoundId;
                        itemModel.UOMCompoundValue = item.UOMCompoundValue;
                        itemModel.Brand = item.Brand;
                        itemModel.SubCategoryId = item.SubCategoryId;
                        itemModel.SubSubCategoryId = item.SubSubCategoryId;
                        itemModel.Item = item.Item;
                        itemModel.PackSize = item.PackSize;
                        itemModel.SalePricePerUOM = item.SalePricePerUOM;
                        itemModel.ParentItem = item.ParentItem;
                        if (physicalInventoryModel.PhysicalInventoryVoucherDetailModelList.Count > 0)
                        {
                            var vchrDtl = physicalInventoryModel.PhysicalInventoryVoucherDetailModelList.Where(cc => cc.Pk_ItemId == item.Pk_ItemId).FirstOrDefault();
                            if (vchrDtl != null)
                            {
                                if (item.UOMCompoundValue > 0M)
                                {
                                    itemModel.VoucherQuantity = vchrDtl.Quantity / item.UOMCompoundValue;
                                    itemModel.ReturnQuantity = vchrDtl.ReturnQuantity / item.UOMCompoundValue;
                                }
                                else
                                {
                                    itemModel.VoucherQuantity = vchrDtl.Quantity;
                                    itemModel.ReturnQuantity = vchrDtl.ReturnQuantity;
                                }

                            }
                        }
                        DateTime dateTime = voucherDt.AddDays(-1);
                        /***********Physical Inventory Info***********/
                        var itemPhysicalInvetoryInfo = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId
                        && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                        && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();

                        //item.IsEditEnabled = true;
                        /***********Item Inventory Info***********/
                        //var itemInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.Store && item.SiteId == SiteCode &&
                        // EntityFunctions.TruncateTime(cc.ReferenceDate) <= EntityFunctions.TruncateTime(dateTime)).ToList();

                        //var itemInvetoryInfoForOtherInventory = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                        //EntityFunctions.TruncateTime(cc.ReferenceDate) <= EntityFunctions.TruncateTime(dateTime)).ToList();

                        var itemInvetoryInfo1 = db.Tbl_ItemInventory.Where(cc => !cc.IsSetteled && cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.Store && cc.SiteId == SiteCode &&
                        EntityFunctions.TruncateTime(cc.OpeningDate) <= EntityFunctions.TruncateTime(voucherDt)).ToList();
                        /***********Purchase Info***********/
                        var itemPurchaseInvetoryInfo = db.Tbl_ItemInventory
                            .Where(
                            cc => cc.Pk_ItemId == item.Pk_ItemId
                            && cc.StockPointID == (int)StockPointEnum.Store
                            && cc.SiteId == SiteCode
                            && ((categoryId == (int)ItemCategoryEnum.Tobacco) ?
                            (cc.InvoiceDetailID != null) : (cc.InvoiceDetailID != null))
                        && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();
                        /************************Child Item Purchase Qty********************/
                         var itemPurchaseInvetoryInfoChild = db.Tbl_ItemInventory
                            .Where(
                            cc => cc.Pk_ItemId==item.Pk_ItemId
                            && cc.StockPointID == (int)StockPointEnum.Store
                            && cc.SiteId == SiteCode
                            && ((categoryId == (int)ItemCategoryEnum.Tobacco) ?
                            (cc.InvoiceDetailID != null) : (cc.InvoiceDetailID != null))
                        && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();


                        /***********Transfer Info***********/
                        var itemTransferredInfo = db.Tbl_ItemInventory
                            .Where(
                            cc => cc.Pk_ItemId == item.Pk_ItemId
                            && cc.StockPointID == (int)StockPointEnum.Store
                            && cc.SiteId == SiteCode
                            && ((categoryId == (int)ItemCategoryEnum.Tobacco
                            || categoryId == (int)ItemCategoryEnum.Lotto) ?
                            (cc.StockTransferVoucherDetailID != null || cc.StockTransferVoucherDetailID != null) : (cc.StockTransferVoucherDetailID != null))
                        && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(voucherDt) && cc.InternalStockTransferDetailID == null).ToList();
                        //***********Sale Info***********/
                        var itemSoldInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                        cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                        var externalStockList = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.Store && cc.SiteId == SiteCode && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(voucherDt) && cc.InternalStockTransferDetailID != null).ToList();
                        if (externalStockList.Count > 0)
                        {
                            DataTable dt = ERPDAL.ShowResult.FetchDataTable("EXEC usp_GetExternalStockTransferDetail '" + SiteCode + "'," + item.Pk_ItemId + ",'" + Convert.ToDateTime(voucherDt).ToString("yyyy-MM-dd") + "'");
                            if (dt.Rows.Count > 0)
                            {
                                itemModel.ExternalStockReceivedSite = dt.Rows[0]["ExternalStockReceivedSite"].ToString();
                                itemModel.ExternalStockTransferedSite = dt.Rows[0]["ExternalStockTransferedSite"].ToString();
                            }
                        }
                        if (item.UOMCompoundValue > 0M)
                        {
                            itemModel.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity) / item.UOMCompoundValue;// Purchased
                            itemModel.TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity) / item.UOMCompoundValue;//Transferred Quantity
                            itemModel.SoldQuantity = itemSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity) / item.UOMCompoundValue;//Sold
                            
                            if (itemPhysicalInvetoryInfo.Count > 0)
                                itemModel.ItemQuantityForDayBefore = itemPhysicalInvetoryInfo[0].Quantity / item.UOMCompoundValue;
                            else
                                itemModel.ItemQuantityForDayBefore = 0;
                            itemModel.ExternalStockReceived = externalStockList.Sum(es => es.InwardQuantity) / item.UOMCompoundValue;
                            itemModel.ExternalStockTransfered = externalStockList.Sum(et => et.OutwardQuantity) / item.UOMCompoundValue;
                            itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.PurchasedQuantity + itemModel.ExternalStockReceived) - (itemModel.TransferredQuantity + itemModel.ReturnQuantity + itemModel.ExternalStockTransfered);


                        }
                        else
                        {
                            itemModel.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity); // Purchased
                            itemModel.TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity); //Transferred Quantity
                            itemModel.SoldQuantity = itemSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity); //Sold
                            
                            if (itemPhysicalInvetoryInfo.Count > 0)
                                itemModel.ItemQuantityForDayBefore = itemPhysicalInvetoryInfo[0].Quantity;
                            else
                                itemModel.ItemQuantityForDayBefore = 0;
                            itemModel.ExternalStockReceived = externalStockList.Sum(es => es.InwardQuantity);
                            itemModel.ExternalStockTransfered = externalStockList.Sum(et => et.OutwardQuantity);

                            itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.PurchasedQuantity + itemModel.ExternalStockReceived) - (itemModel.TransferredQuantity + itemModel.ReturnQuantity + itemModel.ExternalStockTransfered);


                        }
                        itemModel.ItemDifferenceQuantityForDayBefore = Math.Abs(itemModel.VoucherQuantity - itemModel.BalanceQuantity);
                        itemModel.IsEditEnabled = item.IsEditEnabled;
                        physicalInventoryModel.PhysicalInventoryVoucherItemList.Add(itemModel);
                    }
                    return physicalInventoryModel;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return new PhysicalInventoryModel();
            }
        }
    }
}
