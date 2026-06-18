
#region [ Namespaces ]

using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Data.Objects;
using System.Linq;
using PayrollDataAccess;
using System.Data;
#endregion

/*
 ****************************************************
 Author: Mahendra Singh
 Created Date: 13-October-2019
 Updated Date: 09-November-2019
 ****************************************************
 */

namespace IMSDataProvider
{
    public class SalesDocProvider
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
                    int count = db.Tbl_SalesDocVoucher.Where(cc => cc.ItemCategoryID == (int)itemCategory).Count();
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

        #region [Get Sales Doc Voucher By Item Category]
        /// <summary>
        /// Data Provider - Get Sales Doc Voucher By Item Category
        /// </summary>
        /// <param name="voucherDt"></param>
        /// <param name="itemCategory"></param>
        /// <returns></returns>
        public SalesDocVoucherModel GetSalesDocVoucher(string voucherDt, ItemCategoryEnum itemCategory, string SiteId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    SalesDocVoucherModel salesDocVoucherModel = new SalesDocVoucherModel();
                    Tbl_SalesDocVoucherDetail tbl_SalesDocVoucherDetail = new Tbl_SalesDocVoucherDetail();
                    List<Tbl_ItemInventory> itemInventoryList = new List<Tbl_ItemInventory>();
                    Tbl_OnlineLottoSale tbl_OnlineLottoSale = new Tbl_OnlineLottoSale();
                    tbl_PhysicalInventory tbl_PhysicalInventory = new tbl_PhysicalInventory();
                    Tbl_PhysicalInventoryDetail Tbl_PhysicalInventoryDetail = new Tbl_PhysicalInventoryDetail();
                    // Getting All Items List
                    var itemList = new ProductItemProvider().GetItemListWithInventoryManagedForDropdown((int)itemCategory);
                    itemInventoryList = db.Tbl_ItemInventory.Where(ii => ii.SiteId == SiteId).ToList();
                    // Getting If Any Existing Voucher Is Saved
                    salesDocVoucherModel = db.Tbl_SalesDocVoucher.Where(cc => cc.StrSaleDocDate == voucherDt && cc.ItemCategoryID == (int)itemCategory && cc.SiteId == SiteId).ToList()
                                                                                          .Select(cc => new SalesDocVoucherModel
                                                                                          {
                                                                                              SalesDocId = cc.SalesDocID,
                                                                                              IsTransactionPosted = cc.IsTransactionPosted,
                                                                                              SaleDocNo = cc.SaleDocNo,
                                                                                              SaleDocDate = cc.SaleDocDate,
                                                                                              TotalAmount = cc.TotalAmount,
                                                                                              CompId = cc.CompId,
                                                                                              SiteId = cc.SiteId,
                                                                                              ItemCategoryId = cc.ItemCategoryID,
                                                                                              CreatedDate = cc.CreatedDate,
                                                                                              CreatedBy = 1,
                                                                                              Discount = cc.Discount,
                                                                                              Tax = cc.Tax,
                                                                                              Status = cc.Status ?? 0,
                                                                                              OverShort = cc.OverShort,
                                                                                              ContainerDeposite = cc.ContainerDeposite,
                                                                                              TotalLotteryPayout = cc.TotalLotteryPayout,
                                                                                              TotalSafeDrop = cc.TotalSafeDrop,
                                                                                              TotalVendorPayout = cc.TotalVendorPayout,
                                                                                              App1Comment = cc.App1Comment,
                                                                                              App1 = cc.App1,
                                                                                              IsApproved = Convert.ToBoolean(cc.IsApproved),
                                                                                              SalesDocVoucherDetailModelList = cc.Tbl_SalesDocVoucherDetail
                                                                                              .Select(dd => new SalesDocVoucherDetailModel
                                                                                              {
                                                                                                  Pk_ItemId = dd.Pk_ItemId,
                                                                                                  UnitPrice = dd.UnitPrice,
                                                                                                  Quantity = dd.Quantity,
                                                                                                  NetAmount = dd.NetAmount,
                                                                                                  VendorPayout = dd.VendorPayout,
                                                                                                  LotteryPayout = dd.LotteryPayout,
                                                                                                  SafeDrop = dd.SafeDrop,
                                                                                                  UsedOutsideQuantity = dd.UsedOutside,
                                                                                                  AdjustQty = Convert.ToDecimal(dd.AdjustQty),
                                                                                                  ExpiredQty = Convert.ToDecimal(dd.ExpiredQty),
                                                                                              }).OrderByDescending(dd => dd.DisplayOrder).ToList(),

                                                                                          }).OrderByDescending(cc => cc.DisplayOrder).FirstOrDefault();

                    // Initializing With Default Values If No Voucher Found.!!
                    if (salesDocVoucherModel == null)
                        salesDocVoucherModel = new SalesDocVoucherModel();


                    // Getting All Items With Existing Voucher Values, If Any.
                    foreach (var item in itemList)
                    {
                        ItemModel itemModel = new ItemModel();
                        itemModel.Pk_ItemId = item.Pk_ItemId;
                        itemModel.Brand = item.Brand;
                        itemModel.SubCategoryId = item.SubCategoryId;
                        itemModel.SubSubCategoryId = item.SubSubCategoryId;
                        itemModel.Item = item.Item;
                        itemModel.PackSize = item.PackSize;
                        itemModel.SalePricePerUOM = item.SalePricePerUOM;
                        itemModel.SalePrice = item.SalePrice;
                        itemModel.ItemCategoryId = item.ItemCategoryId;
                        //itemModel.VoucherUnitPrice = item.VoucherUnitPrice;
                        itemModel.DisplayOrder = item.DisplayOrder;
                        itemModel.VoucherUnitPrice = item.PurchasePricePerUOM;
                        if (salesDocVoucherModel.SalesDocVoucherDetailModelList.Count > 0)
                        {
                            var vchrDtl = salesDocVoucherModel.SalesDocVoucherDetailModelList.Where(cc => cc.Pk_ItemId == item.Pk_ItemId).FirstOrDefault();
                            if (vchrDtl != null)
                            {
                                itemModel.VoucherQuantity = vchrDtl.Quantity;
                                itemModel.VoucherUnitPrice = vchrDtl.UnitPrice;
                                itemModel.VoucherNetAmount = vchrDtl.NetAmount;
                                itemModel.VoucherVendorPayout = vchrDtl.VendorPayout;
                                itemModel.VoucherSafeDrop = vchrDtl.SafeDrop;
                                itemModel.VoucherLotteryPayout = vchrDtl.LotteryPayout;
                                itemModel.UsedOutsideQuantity = vchrDtl.UsedOutsideQuantity;
                                itemModel.AdjustQty = vchrDtl.AdjustQty;
                                itemModel.UsedOutSideAmount = decimal.Round((vchrDtl.UnitPrice) * (vchrDtl.UsedOutsideQuantity), 2, MidpointRounding.AwayFromZero);
                                itemModel.BalanceStockAmount = 0;
                                itemModel.SoldQtyAmt = 0;
                                itemModel.ExpiredQty = vchrDtl.ExpiredQty;

                            }
                        }
                        int Itemcat = ((int)itemCategory);
                        if (Itemcat == 3)
                        {
                            DataTable dt = ERPDAL.ShowResult.FetchDataTable("EXEC usp_GetExpiredQty '" + SiteId + "','" + voucherDt + "','" + item.Pk_ItemId + "'");
                            if (dt.Rows.Count > 0)
                            {
                                itemModel.ExpiredQty = Convert.ToInt32(dt.Rows[0][0]);
                            }
                        }

                        DateTime date = Convert.ToDateTime(voucherDt);
                        var FuelInvoiceEntry = db.tbl_FuelInvoiceEntry.Where(cc => cc.Pk_ItemId == itemModel.Pk_ItemId && cc.EntryDate == date && cc.SiteID == SiteId).ToList();
                        var phy = db.tbl_PhysicalInventory.Where(cc => cc.ItemCategoryID == itemModel.ItemCategoryId && cc.StockPointID == 2 && cc.PhysicalInventoryDocDate == date && cc.SiteId == SiteId).ToList();
                        if (phy.Count > 0)
                        {
                            decimal PhysicalId = phy[0].PhysicalInventoryID;
                            var physicaldetails = db.Tbl_PhysicalInventoryDetail.Where(cc => cc.PhysicalInventoryID == PhysicalId && cc.Pk_ItemId == itemModel.Pk_ItemId && cc.PhysicalInventoryDocDate == date).ToList();

                            if (physicaldetails.Count > 0)
                                itemModel.StockInHand = physicaldetails[0].Quantity;
                            else
                                itemModel.StockInHand = 0;
                        }
                        else
                            itemModel.StockInHand = 0;
                        itemModel.InwardQuantity = itemInventoryList.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.ReferenceDate == date).ToList().Sum(cc => cc.InwardQuantity);
                        itemModel.OutwardQuantity = itemInventoryList.Where(cc => cc.IsSetteled = true && cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.ReferenceDate == date).ToList().Sum(cc => cc.OutwardQuantity);
                        //itemModel.StockInHand = itemModel.InwardQuantity - itemModel.OutwardQuantity;

                        //itemModel.VoucherQuantity = itemModel.OutwardQuantity;
                        if (FuelInvoiceEntry.Count > 0)
                        {
                            itemModel.PurchaseQty = Convert.ToDecimal(FuelInvoiceEntry.Sum(pp => pp.ItemNeVolume));
                        }
                        else
                            itemModel.PurchaseQty = 0;
                        itemModel.BalanceQuantity = (itemModel.StockInHand + itemModel.PurchaseQty) - (itemModel.VoucherQuantity + itemModel.AdjustQty + itemModel.ExpiredQty);
                        itemModel.BalanceStockAmount = decimal.Round((itemModel.BalanceQuantity) * (itemModel.VoucherUnitPrice), 2, MidpointRounding.AwayFromZero);
                        //itemModel.AdjustQty = 0;

                        salesDocVoucherModel.SalesDocVoucherItemList.Add(itemModel);
                    }
                    return salesDocVoucherModel;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return new SalesDocVoucherModel();
            }

        }
        #endregion

        #region [Get Sales Doc Voucher By Item Category For Tender]
        /// <summary>
        /// Data Provider - Get Sales Doc Voucher By Item Category
        /// </summary>
        /// <param name="voucherDt"></param>
        /// <param name="itemCategory"></param>
        /// <returns></returns>
        public SalesDocVoucherModel GetSalesDocVoucherForTender(DateTime voucherDt, ItemCategoryEnum itemCategory, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    SalesDocVoucherModel salesDocVoucherModel = new SalesDocVoucherModel();
                    Tbl_SalesDocVoucherDetail tbl_SalesDocVoucherDetail = new Tbl_SalesDocVoucherDetail();
                    List<Tbl_ItemInventory> itemInventoryList = new List<Tbl_ItemInventory>();

                    // Getting All Items List
                    var itemList = new ProductItemProvider().GetItemListInventoryNotManagedForDropdown((int)itemCategory);
                    itemInventoryList = db.Tbl_ItemInventory.ToList();
                    // Getting If Any Existing Voucher Is Saved
                    salesDocVoucherModel = db.Tbl_SalesDocVoucher.Where(cc => EntityFunctions.TruncateTime(cc.SaleDocDate) == voucherDt && cc.SiteId == SiteCode && cc.ItemCategoryID == (int)itemCategory).ToList()
                                                                                          .Select(cc => new SalesDocVoucherModel
                                                                                          {
                                                                                              SalesDocId = cc.SalesDocID,
                                                                                              IsTransactionPosted = cc.IsTransactionPosted,
                                                                                              SaleDocNo = cc.SaleDocNo,
                                                                                              SaleDocDate = cc.SaleDocDate,
                                                                                              TotalAmount = cc.TotalAmount,
                                                                                              CompId = cc.CompId,
                                                                                              SiteId = cc.SiteId,
                                                                                              ItemCategoryId = cc.ItemCategoryID,
                                                                                              CreatedDate = cc.CreatedDate,
                                                                                              CreatedBy = 1,
                                                                                              Discount = cc.Discount,
                                                                                              Tax = cc.Tax,
                                                                                              Status = cc.Status ?? 0,
                                                                                              OverShort = cc.OverShort,
                                                                                              ContainerDeposite = cc.ContainerDeposite,
                                                                                              TotalLotteryPayout = cc.TotalLotteryPayout,
                                                                                              TotalSafeDrop = cc.TotalSafeDrop,
                                                                                              TotalVendorPayout = cc.TotalVendorPayout,
                                                                                              App1Comment = cc.App1Comment,
                                                                                              App1 = cc.App1,
                                                                                              SalesDocVoucherDetailModelList = cc.Tbl_SalesDocVoucherDetail
                                                                                              .Select(dd => new SalesDocVoucherDetailModel
                                                                                              {
                                                                                                  Pk_ItemId = dd.Pk_ItemId,
                                                                                                  UnitPrice = dd.UnitPrice,
                                                                                                  Quantity = dd.Quantity,
                                                                                                  NetAmount = dd.NetAmount,
                                                                                                  VendorPayout = dd.VendorPayout,
                                                                                                  LotteryPayout = dd.LotteryPayout,
                                                                                                  SafeDrop = dd.SafeDrop,
                                                                                              }).ToList()
                                                                                          }).FirstOrDefault();

                    // Initializing With Default Values If No Voucher Found.!!
                    if (salesDocVoucherModel == null)
                        salesDocVoucherModel = new SalesDocVoucherModel();


                    // Getting All Items With Existing Voucher Values, If Any.
                    foreach (var item in itemList)
                    {
                        ItemModel itemModel = new ItemModel();
                        itemModel.Pk_ItemId = item.Pk_ItemId;
                        itemModel.Brand = item.Brand;
                        itemModel.SubCategoryId = item.SubCategoryId;
                        itemModel.SubSubCategoryId = item.SubSubCategoryId;
                        itemModel.Item = item.Item;
                        itemModel.PackSize = item.PackSize;
                        itemModel.SalePricePerUOM = item.SalePricePerUOM;
                        if (salesDocVoucherModel.SalesDocVoucherDetailModelList.Count > 0)
                        {
                            var vchrDtl = salesDocVoucherModel.SalesDocVoucherDetailModelList.Where(cc => cc.Pk_ItemId == item.Pk_ItemId).FirstOrDefault();
                            if (vchrDtl != null)
                            {
                                itemModel.VoucherQuantity = vchrDtl.Quantity;
                                itemModel.VoucherUnitPrice = vchrDtl.UnitPrice;
                                itemModel.VoucherNetAmount = vchrDtl.NetAmount;
                                itemModel.VoucherVendorPayout = vchrDtl.VendorPayout;
                                itemModel.VoucherSafeDrop = vchrDtl.SafeDrop;
                                itemModel.VoucherLotteryPayout = vchrDtl.LotteryPayout;
                            }
                        }
                        itemModel.InwardQuantity = itemInventoryList.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice).ToList().
                            Sum(cc => cc.InwardQuantity);
                        itemModel.OutwardQuantity = itemInventoryList.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice).ToList().
                            Sum(cc => cc.OutwardQuantity);
                        itemModel.StockInHand = itemModel.InwardQuantity - itemModel.OutwardQuantity;
                        itemModel.BalanceQuantity = itemModel.StockInHand - itemModel.VoucherQuantity;
                        salesDocVoucherModel.SalesDocVoucherItemList.Add(itemModel);
                    }

                    return salesDocVoucherModel;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return new SalesDocVoucherModel();
            }

        }
        #endregion

        #region [Save Doc Voucher]
        /// <summary>
        /// Data Provider - Save Doc Voucher
        /// </summary>
        /// <param name="salesDocVoucherModel"></param>
        /// <param name="categoryTypeEnum"></param>
        /// <returns></returns>
        public int SaveDocVoucher(SalesDocVoucherModel salesDocVoucherModel, ItemCategoryEnum categoryTypeEnum)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    Tbl_SalesDocVoucher tbl_SalesDocVoucher = new Tbl_SalesDocVoucher();
                    Tbl_SalesDocVoucherDetail tbl_SalesDocVoucherDetail = new Tbl_SalesDocVoucherDetail();
                    Tbl_SalesDocVoucher tbl_SalesDocVoucherNew = new Tbl_SalesDocVoucher();

                    int categoryId = (int)categoryTypeEnum;
                    tbl_SalesDocVoucherNew = db.Tbl_SalesDocVoucher.Where(cc => cc.SiteId == salesDocVoucherModel.SiteId && cc.SaleDocDate == salesDocVoucherModel.SaleDocDate && cc.ItemCategoryID == categoryId).FirstOrDefault();
                    if (tbl_SalesDocVoucherNew != null)
                    {
                        salesDocVoucherModel.SalesDocId = tbl_SalesDocVoucherNew.SalesDocID;
                    }

                    if (salesDocVoucherModel.SalesDocId > 0)
                        tbl_SalesDocVoucher = db.Tbl_SalesDocVoucher.Where(cc => cc.SalesDocID == salesDocVoucherModel.SalesDocId).FirstOrDefault();

                    tbl_SalesDocVoucher.IsTransactionPosted = false;
                    tbl_SalesDocVoucher.SaleDocNo = salesDocVoucherModel.SaleDocNo;

                    tbl_SalesDocVoucher.TotalAmount = salesDocVoucherModel.TotalAmount;
                    tbl_SalesDocVoucher.CompId = salesDocVoucherModel.CompId;
                    tbl_SalesDocVoucher.SiteId = salesDocVoucherModel.SiteId;
                    tbl_SalesDocVoucher.InitiateBy = salesDocVoucherModel.InitiateBy;
                    tbl_SalesDocVoucher.App1Comment = salesDocVoucherModel.App1Comment;
                    tbl_SalesDocVoucher.ItemCategoryID = (int)categoryTypeEnum;
                    tbl_SalesDocVoucher.Discount = salesDocVoucherModel.Discount;
                    tbl_SalesDocVoucher.Tax = salesDocVoucherModel.Tax;
                    tbl_SalesDocVoucher.GiftCardActivation = salesDocVoucherModel.GiftCardActivation;
                    tbl_SalesDocVoucher.ContainerDeposite = salesDocVoucherModel.ContainerDeposite;
                    tbl_SalesDocVoucher.TotalLotteryPayout = salesDocVoucherModel.TotalLotteryPayout;
                    tbl_SalesDocVoucher.TotalVendorPayout = salesDocVoucherModel.TotalVendorPayout;
                    tbl_SalesDocVoucher.TotalSafeDrop = salesDocVoucherModel.TotalSafeDrop;
                    tbl_SalesDocVoucher.OverShort = salesDocVoucherModel.OverShort;

                    if (salesDocVoucherModel.App1 != null)
                        tbl_SalesDocVoucher.App1 = salesDocVoucherModel.App1;
                    if (salesDocVoucherModel.App1Date != DateTime.MinValue)
                        tbl_SalesDocVoucher.App1Date = salesDocVoucherModel.App1Date;
                    tbl_SalesDocVoucher.App1Comment = salesDocVoucherModel.App1Comment;
                    if (salesDocVoucherModel.App2 != null)
                        tbl_SalesDocVoucher.App2 = salesDocVoucherModel.App2;
                    if (salesDocVoucherModel.App2Date != DateTime.MinValue)
                        tbl_SalesDocVoucher.App2Date = salesDocVoucherModel.App2Date;
                    tbl_SalesDocVoucher.App2Comment = salesDocVoucherModel.App2Comment;
                    if (salesDocVoucherModel.App3 != null)
                        tbl_SalesDocVoucher.App3 = salesDocVoucherModel.App3;
                    if (salesDocVoucherModel.App3Date != DateTime.MinValue)
                        tbl_SalesDocVoucher.App3Date = salesDocVoucherModel.App3Date;
                    tbl_SalesDocVoucher.App3Comment = salesDocVoucherModel.App3Comment;
                    if (salesDocVoucherModel.App4 != null)
                        tbl_SalesDocVoucher.App4 = salesDocVoucherModel.App4;
                    if (salesDocVoucherModel.App4Date != DateTime.MinValue)
                        tbl_SalesDocVoucher.App4Date = salesDocVoucherModel.App4Date;
                    tbl_SalesDocVoucher.App4Comment = salesDocVoucherModel.App4Comment;
                    if (salesDocVoucherModel.App5 != null)
                        tbl_SalesDocVoucher.App5 = salesDocVoucherModel.App5;
                    if (salesDocVoucherModel.App5Date != DateTime.MinValue)
                        tbl_SalesDocVoucher.App5Date = salesDocVoucherModel.App5Date;
                    tbl_SalesDocVoucher.App5Comment = salesDocVoucherModel.App5Comment;
                    tbl_SalesDocVoucher.PrintComment = salesDocVoucherModel.PrintComment;
                    //if (salesDocVoucherModel.Status > 0)
                    tbl_SalesDocVoucher.Status = salesDocVoucherModel.Status;
                    if (salesDocVoucherModel.SalesDocId == 0)
                    {
                        tbl_SalesDocVoucher.StrSaleDocDate = salesDocVoucherModel.StrSaleDocDate;
                        tbl_SalesDocVoucher.SaleDocDate = salesDocVoucherModel.SaleDocDate;
                        tbl_SalesDocVoucher.CreatedDate = DateTime.Now;
                        tbl_SalesDocVoucher.CreatedBy = 1;
                        db.Tbl_SalesDocVoucher.AddObject(tbl_SalesDocVoucher);
                    }

                    db.SaveChanges();
                    if (salesDocVoucherModel.SalesDocId > 0)
                    {
                        // Deleting Existing Records.
                        var salesDocDtlList = db.Tbl_SalesDocVoucherDetail.Where(cc => cc.SalesDocID == salesDocVoucherModel.SalesDocId).ToList();
                        foreach (var salesDocDtl in salesDocDtlList)
                        {
                            var inventoryItemLst = db.Tbl_ItemInventory.Where(cc => cc.SalesDocDetailID == salesDocDtl.SalesDocDetailID).ToList();
                            foreach (var item in inventoryItemLst)
                            {
                                db.Tbl_ItemInventory.DeleteObject(item);
                                db.SaveChanges();
                            }
                        }

                        // Deleting Existing Records.

                        foreach (var salesDocDtl in salesDocDtlList)
                        {
                            db.Tbl_SalesDocVoucherDetail.DeleteObject(salesDocDtl);
                            db.SaveChanges();
                        }
                    }
                    var onlineLoto = db.Tbl_OnlineLottoSale.Where(cc => cc.SalesDocID == salesDocVoucherModel.SalesDocId).ToList();
                    foreach (var salesDocDtl in onlineLoto)
                    {
                        db.Tbl_OnlineLottoSale.DeleteObject(salesDocDtl);
                        db.SaveChanges();
                    }
                    foreach (var salesDocDetailModel in salesDocVoucherModel.SalesDocVoucherDetailModelList)
                    {
                        tbl_SalesDocVoucherDetail = new Tbl_SalesDocVoucherDetail();
                        tbl_SalesDocVoucherDetail.Tbl_SalesDocVoucher = tbl_SalesDocVoucher;
                        tbl_SalesDocVoucherDetail.Pk_ItemId = salesDocDetailModel.Pk_ItemId;
                        tbl_SalesDocVoucherDetail.UnitPrice = salesDocDetailModel.UnitPrice;
                        tbl_SalesDocVoucherDetail.Quantity = salesDocDetailModel.Quantity;
                        tbl_SalesDocVoucherDetail.NetAmount = salesDocDetailModel.NetAmount;
                        tbl_SalesDocVoucherDetail.VendorPayout = salesDocDetailModel.VendorPayout;
                        tbl_SalesDocVoucherDetail.LotteryPayout = salesDocDetailModel.LotteryPayout;
                        tbl_SalesDocVoucherDetail.SafeDrop = salesDocDetailModel.SafeDrop;
                        tbl_SalesDocVoucherDetail.UsedOutside = salesDocDetailModel.UsedOutsideQuantity;
                        tbl_SalesDocVoucherDetail.AdjustQty = salesDocDetailModel.AdjustQty;
                        tbl_SalesDocVoucherDetail.ExpiredQty = salesDocDetailModel.ExpiredQty;
                        db.Tbl_SalesDocVoucherDetail.AddObject(tbl_SalesDocVoucherDetail);
                        db.SaveChanges();
                    }
                    if (categoryTypeEnum == ItemCategoryEnum.Lotto)
                    {
                        salesDocVoucherModel.SalesDocId = tbl_SalesDocVoucher.SalesDocID;
                        SaveOnlineLottoRecord(salesDocVoucherModel);
                    }
                    PostSaleDocVoucher(tbl_SalesDocVoucher.SalesDocID, categoryTypeEnum, salesDocVoucherModel.SiteId);
                    db.SaveChanges();
                    return (int)ScreenMessageEnum.RecordSavedSuccessfully;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return (int)ScreenMessageEnum.SomethingWentWorng;
            }

        }
        #endregion

        #region [Post Sale Doc Voucher]
        /// <summary>
        /// Data Provider - Post Sale Doc Voucher
        /// </summary>
        /// <param name="salesDocId"></param>
        /// <param name="categoryTypeEnum"></param>
        /// <returns></returns>
        public int PostSaleDocVoucher(decimal salesDocId, ItemCategoryEnum categoryTypeEnum, string SiteId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    bool isEntryPostable = true;
                    //Tbl_LedgerTransaction tbl_LedgerTransaction = new Tbl_LedgerTransaction();
                    Tbl_ItemInventory tbl_ItemInventory = new Tbl_ItemInventory();
                    Tbl_SalesDocVoucher tbl_SalesDocVoucher = new Tbl_SalesDocVoucher();
                    int itemCatLedgerId = db.Tbl_ItemCategory.Where(cc => cc.ItemCategoryID == (int)categoryTypeEnum && cc.SalesLedgerID != null)
                                                       .Select(cc => cc.SalesLedgerID ?? 0).FirstOrDefault();
                    int totalCashLedgerId = db.Tbl_Ledger.Where(led => led.LedgerAccount == 101000).Select(led => led.LedgerID).FirstOrDefault();

                    if (itemCatLedgerId > 0 && totalCashLedgerId > 0)
                    {
                        if (salesDocId > 0) tbl_SalesDocVoucher = db.Tbl_SalesDocVoucher.Where(cc => cc.SalesDocID == salesDocId).FirstOrDefault();
                        if (tbl_SalesDocVoucher != null)
                        {
                            tbl_SalesDocVoucher.Status = 0;
                        }

                        if (salesDocId > 0)
                        {
                            // Deleting Existing Records.
                            //var salesDocTransactionList = db.Tbl_LedgerTransaction.Where(cc => cc.SalesDocID == salesDocId).ToList();
                            //foreach (var salesDocDtl in salesDocTransactionList)
                            //{
                            //    db.Tbl_LedgerTransaction.DeleteObject(salesDocDtl);
                            //    db.SaveChanges();
                            //}

                        }

                        var salesDocInfo = db.Tbl_SalesDocVoucher.Where(cc => cc.SalesDocID == salesDocId).FirstOrDefault();
                        foreach (var item in salesDocInfo.Tbl_SalesDocVoucherDetail)
                        {
                            // if i = 0: for Sales Debit; if i = 1: for Cash Credit;
                            //for (int i = 0; i < 2; i++)
                            //{
                            //    tbl_LedgerTransaction = new Tbl_LedgerTransaction();
                            //    tbl_LedgerTransaction.VoucherTypeID = (int)VoucherTypeEnum.SaleVoucher;
                            //    tbl_LedgerTransaction.DrAmount = i == 0 ? salesDocInfo.TotalAmount : 0M;
                            //    tbl_LedgerTransaction.CrAmount = i == 0 ? 0M : salesDocInfo.TotalAmount;
                            //    tbl_LedgerTransaction.LedgerID = i == 0 ? itemCatLedgerId : totalCashLedgerId;
                            //    tbl_LedgerTransaction.SalesDocID = salesDocInfo.SalesDocID;
                            //    tbl_LedgerTransaction.ReferenceDate = salesDocInfo.SaleDocDate;
                            //    tbl_LedgerTransaction.ReferenceNo = salesDocInfo.SaleDocNo;
                            //    tbl_LedgerTransaction.CreatedBy = 1;
                            //    tbl_LedgerTransaction.CreatedDate = DateTime.Now;
                            //    db.Tbl_LedgerTransaction.AddObject(tbl_LedgerTransaction);
                            //}
                            //**************** Inward Entry in Item Inventory  ****************/
                            //*****************************************************************/

                            tbl_ItemInventory = new Tbl_ItemInventory();
                            tbl_ItemInventory.Pk_ItemId = item.Pk_ItemId;
                            tbl_ItemInventory.SalesDocDetailID = item.SalesDocDetailID;
                            tbl_ItemInventory.ReferenceDate = item.Tbl_SalesDocVoucher.SaleDocDate;
                            tbl_ItemInventory.OutwardQuantity = item.Quantity;
                            tbl_ItemInventory.StockPointID = (int)StockPointEnum.FrontOffice;
                            tbl_ItemInventory.InwardQuantity = 0;
                            tbl_ItemInventory.SiteId = SiteId;//item.tbl_Item.SiteId;
                            tbl_ItemInventory.IsStockTransfer = false;
                            tbl_ItemInventory.CreatedBy = 1;
                            tbl_ItemInventory.CreatedDate = DateTime.Now;
                            if (tbl_ItemInventory.OutwardQuantity == 0)
                                isEntryPostable = false;
                            else
                                db.Tbl_ItemInventory.AddObject(tbl_ItemInventory);
                        } // For loops Ends
                        db.SaveChanges();
                    }
                    db.SaveChanges();
                    if (isEntryPostable)
                        return (int)ScreenMessageEnum.TransactionCompletedSuccessfully;
                    else
                        return (int)ScreenMessageEnum.AnErrorOccuredInTransaction;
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

        public List<EODFileModel> GetEodFileLinksByDate1(string saleType, DateTime dt, string SiteId)
        {
            //using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            //{
            //    DateTime date = dt.Date;
            //    List<EODFileModel> result = db.tbl_EODFile.Where(cc => cc.SaleType == saleType && cc.SiteId == SiteId &&
            //    EntityFunctions.TruncateTime(cc.InitDate) == EntityFunctions.TruncateTime(date))
            //        .Select(cc => new EODFileModel
            //        {
            //            SaleLink = cc.SaleLink,
            //            PhysicalName = cc.PhysicalName,
            //            EODFileId = cc.EODFileID,
            //        }).ToList();
            //    return result;
            //}

            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                DateTime fromDate = dt.Date;
                DateTime toDate = fromDate.AddDays(1);

                List<EODFileModel> result = db.tbl_EODFile
                    .Where(cc =>
                        cc.SaleType == saleType &&
                        cc.SiteId == SiteId &&
                        cc.InitDate >= fromDate &&
                        cc.InitDate < toDate)
                    .Select(cc => new EODFileModel
                    {
                        SaleLink = cc.SaleLink,
                        PhysicalName = cc.PhysicalName,
                        EODFileId = cc.EODFileID,
                    })
                    .ToList();

                return result;
            }

        }

        public List<EODFileModel> GetEodFileLinksByDate(
    string saleType,
    DateTime dt,
    string siteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                DateTime fromDate = dt.Date;
                DateTime toDate = fromDate.AddDays(1);

                return db.tbl_EODFile
                    .Where(cc =>
                        cc.SaleType == saleType &&
                        cc.SiteId == siteCode &&
                        cc.InitDate >= fromDate &&
                        cc.InitDate < toDate)
                    .Select(cc => new EODFileModel
                    {
                        SaleLink = cc.SaleLink,
                        PhysicalName = cc.PhysicalName,
                        EODFileId = cc.EODFileID,
                    })
                    .ToList();
            }
        }
        public List<EODFileModel> GetNFTEodFileLinksByDate(
    string saleType,
    DateTime dt,
    string siteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                DateTime fromDate = dt.Date;
                DateTime toDate = fromDate.AddDays(1);

                return db.tbl_EODFile
                    .Where(cc =>
                        cc.SaleType == saleType &&
                        cc.SiteId == siteCode &&
                        cc.EFTDate >= fromDate &&
                        cc.EFTDate < toDate)
                    .Select(cc => new EODFileModel
                    {
                        SaleLink = cc.SaleLink,
                        PhysicalName = cc.PhysicalName,
                        EODFileId = cc.EODFileID,
                    })
                    .ToList();
            }
        }

        public List<EODFileModel> GetEodFileLinksByDateSurveyShift(string saleType, DateTime dt, string SiteId)
        {
            //using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            //{
            //    DateTime date = dt.Date;
            //    List<EODFileModel> result = db.tbl_EODFile.Where(cc => cc.SurveyShift == saleType && cc.SiteId == SiteId &&
            //    EntityFunctions.TruncateTime(cc.InitDate) == EntityFunctions.TruncateTime(date))
            //        .Select(cc => new EODFileModel
            //        {
            //            SaleLink = cc.SaleLink,
            //            PhysicalName = cc.PhysicalName,
            //            EODFileId = cc.EODFileID,
            //        }).ToList();
            //    return result;
            //}

            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                DateTime fromDate = dt.Date;
                DateTime toDate = fromDate.AddDays(1);

                List<EODFileModel> result = db.tbl_EODFile
                    .Where(cc =>
                        cc.SurveyShift == saleType &&
                        cc.SiteId == SiteId &&
                        cc.InitDate >= fromDate &&
                        cc.InitDate < toDate)
                    .Select(cc => new EODFileModel
                    {
                        SaleLink = cc.SaleLink,
                        PhysicalName = cc.PhysicalName,
                        EODFileId = cc.EODFileID,
                    })
                    .ToList();

                return result;
            }

        }
        public List<EODFileModel> GetEodFileLinksBySurveyShift(string SurveyShift, DateTime dt, string SiteId)
        {
            //using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            //{
            //    DateTime date = dt.Date;
            //    List<EODFileModel> result = db.tbl_EODFile.Where(cc => cc.SurveyShift == SurveyShift && cc.SiteId == SiteId &&
            //    EntityFunctions.TruncateTime(cc.InitDate) == EntityFunctions.TruncateTime(date))
            //        .Select(cc => new EODFileModel
            //        {
            //            SaleLink = cc.SaleLink,
            //            PhysicalName = cc.PhysicalName,
            //            EODFileId = cc.EODFileID,
            //        }).ToList();
            //    return result;
            //}

            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                DateTime fromDate = dt.Date;
                DateTime toDate = fromDate.AddDays(1);

                List<EODFileModel> result = db.tbl_EODFile
                    .Where(cc =>
                        cc.SurveyShift == SurveyShift &&
                        cc.SiteId == SiteId &&
                        cc.InitDate >= fromDate &&
                        cc.InitDate < toDate)
                    .Select(cc => new EODFileModel
                    {
                        SaleLink = cc.SaleLink,
                        PhysicalName = cc.PhysicalName,
                        EODFileId = cc.EODFileID,
                    })
                    .ToList();

                return result;
            }

        }
        public List<EODFileModel> GetEodPurchaseFileLinksByDate(string saleType, DateTime dt, string InvoiceType, string SiteCode)
        {
            //using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            //{
            //    DateTime date = dt.Date;
            //    List<EODFileModel> result = db.tbl_EODFile.Where(cc => cc.SaleType == saleType && cc.SiteId == SiteCode && 
            //    EntityFunctions.TruncateTime(cc.InitDate) == EntityFunctions.TruncateTime(date))
            //        .Select(cc => new EODFileModel
            //        {
            //            SaleLink = cc.SaleLink,
            //            PhysicalName = cc.PhysicalName,
            //            EODFileId = cc.EODFileID,
            //        }).ToList();
            //    return result;
            //}

            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                DateTime fromDate = dt.Date;
                DateTime toDate = fromDate.AddDays(1);

                List<EODFileModel> result = db.tbl_EODFile
                    .Where(cc =>
                        cc.SaleType == saleType &&
                        cc.SiteId == SiteCode &&
                        cc.InitDate >= fromDate &&
                        cc.InitDate < toDate)
                    .Select(cc => new EODFileModel
                    {
                        SaleLink = cc.SaleLink,
                        PhysicalName = cc.PhysicalName,
                        EODFileId = cc.EODFileID,
                    })
                    .ToList();

                return result;
            }


        }
        public List<EODFileModel> GetEodDEOUploadedFileLinksByDate(string saleType, DateTime dateTime, string SaleDocId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<EODFileModel> result = db.tbl_EODlink.Where(cc => cc.SaleType == saleType && cc.SaleDocDate == dateTime && cc.SaleDocId == SaleDocId)
                    .Select(cc => new EODFileModel
                    {
                        SaleLink = cc.SaleLink,
                    }).ToList();
                return result;
            }
        }

        public decimal GetLottoPayoutFromTill(DateTime voucherDate, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal amount = db.tbl_EODCashOut.Where(cc => cc.TransactionDocDate == voucherDate && cc.SiteId == SiteCode).ToList()
                    .Select(cc => cc.CashLottoPayOutFromTill ?? 0M).FirstOrDefault();
                return amount;
            }
        }

        public int SaveOnlineLottoRecord(SalesDocVoucherModel salesDocVoucherModel)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                Tbl_OnlineLottoSale tbl_OnlineLottoSale = new Tbl_OnlineLottoSale();
                //if (salesDocVoucherModel.OnlineLottoSaleId > 0)
                //    tbl_OnlineLottoSale = db.Tbl_OnlineLottoSale.Where(cc => cc.SalesDocID == salesDocVoucherModel.SalesDocId).FirstOrDefault();
                //if (tbl_OnlineLottoSale != null)
                //{
                tbl_OnlineLottoSale.SalesDocID = salesDocVoucherModel.SalesDocId;
                tbl_OnlineLottoSale.OnlineLottoSold = salesDocVoucherModel.OnlineLottoSold;
                tbl_OnlineLottoSale.OnlineLottoPayout = salesDocVoucherModel.OnlineLottoPayout;
                tbl_OnlineLottoSale.BackOfficeSold = salesDocVoucherModel.BackOfficeSold;
                tbl_OnlineLottoSale.BackOfficePayout = salesDocVoucherModel.BackOfficePayout;
                tbl_OnlineLottoSale.CancelledSold = salesDocVoucherModel.CancelledSold;
                tbl_OnlineLottoSale.CancelledPayout = salesDocVoucherModel.CancelledPayout;
                tbl_OnlineLottoSale.TotalSold = salesDocVoucherModel.TotalSold;
                tbl_OnlineLottoSale.TotalPayout = salesDocVoucherModel.TotalPayout;
                tbl_OnlineLottoSale.ShiftDiffSold = salesDocVoucherModel.ShiftDiffSold;
                tbl_OnlineLottoSale.ShiftDiffPayout = salesDocVoucherModel.ShiftDiffPayout;
                tbl_OnlineLottoSale.TotalLottoSold = salesDocVoucherModel.TotalLottoSold;
                tbl_OnlineLottoSale.ScratchWinQty = salesDocVoucherModel.ScratchWinQty;
                //if (salesDocVoucherModel.OnlineLottoSaleId == 0)
                //{
                db.Tbl_OnlineLottoSale.AddObject(tbl_OnlineLottoSale);
                //}
                db.SaveChanges();
                //}

                return 1;
            }
        }
    }
}
