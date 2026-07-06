using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Objects;
using System.Data;
using PayrollDataAccess;

namespace IMSDataProvider
{
    public class StockTransferProvider
    {
        #region [Generate Voucher No]
        /// <summary>
        /// Data Provider - Generate Voucher No
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public string GenerateVoucherNo(string str)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    string voucherNumber = string.Empty;
                    decimal generateVoucherNo = db.StockTransferVouchers.Count();
                    if (generateVoucherNo == 0) voucherNumber = $"{str}1";
                    else voucherNumber = str + (++generateVoucherNo);
                    return voucherNumber;
                }
            }
            catch (Exception) { return string.Empty; }
        }
        #endregion

        #region [Get ItemList By CategoryId]
        /// <summary>
        /// Data Provider- Get ItemList By CategoryId
        /// </summary>
        /// <param name="itemCategoryId"></param>
        /// <returns></returns>
        public List<ItemModel> GetItemListByCategoryId(int itemCategoryId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemModel> result = db.tbl_Item.Where(cc => !cc.IsDeleted && cc.ItemCategoryID == itemCategoryId && cc.IsDeleted == false)
                      .Select(cc => new ItemModel
                      {
                          Pk_ItemId = cc.Pk_ItemId,
                          Item = cc.Item,
                      }).ToList();
                return result;
            }
        }
        #endregion

        #region [Stock Point List]
        /// <summary>
        /// Data Provider- Stock Point List
        /// </summary>
        /// <returns></returns>
        public List<StockTransferModel> StockPointList()
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<StockTransferModel> result = db.StockPoints.Select(cc => new StockTransferModel
                    {
                        StockPointId = cc.StockPointID,
                        StockPointName = cc.StockPointName,
                    }).ToList();
                    return result;
                }
            }
            catch (Exception)
            {
                return new List<StockTransferModel>();
            }
        }
        #endregion

        #region [Save Stock Transfer Voucher]
        /// <summary>
        /// Data Provider - Save Stock Transfer Voucher
        /// </summary>
        /// <param name="stockTransferModel"></param>
        /// <returns></returns>
        public int SaveStockTransferVoucher(StockTransferModel stockTransferModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    StockTransferVoucher stockTransferVoucher = new StockTransferVoucher();
                    StockTransferVoucherDetail stockTransferVoucherDetail = new StockTransferVoucherDetail();
                    Tbl_ItemInventory tbl_ItemInventory = new Tbl_ItemInventory();
                    if (stockTransferModel.StockTransferVoucherId > 0)
                        stockTransferVoucher = db.StockTransferVouchers.Where(cc => cc.StockTransferVoucherID == stockTransferModel.StockTransferVoucherId).FirstOrDefault();
                    if (stockTransferVoucher != null)
                    {
                        stockTransferVoucher.StockTransferVoucherNumber = stockTransferModel.StockTransferVoucherNumber;
                        stockTransferVoucher.StockTransferVoucherDate = stockTransferModel.StockTransferVoucherDate;
                        stockTransferVoucher.FromStockPointID = stockTransferModel.FromStockPointId;
                        stockTransferVoucher.ToStockPointID = stockTransferModel.ToStockPointId;
                        stockTransferVoucher.SiteId = stockTransferModel.SiteId;
                        stockTransferVoucher.UpdatedBy = stockTransferModel.CreatedBy;
                        stockTransferVoucher.EmployeeId = stockTransferModel.EmployeeId;
                        stockTransferVoucher.UpdatedDate = DateTime.Now;
                        stockTransferVoucher.SessionEntryDate = stockTransferModel.SessionEntryDate;
                        if (!string.IsNullOrEmpty(stockTransferModel.App1))
                            stockTransferVoucher.App1 = stockTransferModel.App1;
                        stockTransferVoucher.App1Comments = stockTransferModel.App1Comments;
                        if (!string.IsNullOrEmpty(stockTransferModel.App2))
                            stockTransferVoucher.App2 = stockTransferModel.App2;
                        stockTransferVoucher.App2Comments = stockTransferModel.App2Comments;
                        if (!string.IsNullOrEmpty(stockTransferModel.App3))
                            stockTransferVoucher.App3 = stockTransferModel.App3;
                        stockTransferVoucher.App3Comments = stockTransferModel.App3Comments;
                        if (!string.IsNullOrEmpty(stockTransferModel.App4))
                            stockTransferVoucher.App4 = stockTransferModel.App4;
                        stockTransferVoucher.App4Comments = stockTransferModel.App4Comments;
                        stockTransferVoucher.App5 = stockTransferModel.App5;
                        if (stockTransferModel.StockTransferVoucherId == 0)
                        {
                            stockTransferVoucher.CreatedDate = DateTime.Now;
                            stockTransferVoucher.CreatedBy = stockTransferModel.CreatedBy;
                            db.StockTransferVouchers.AddObject(stockTransferVoucher);
                        }
                        if (stockTransferModel.StockTransferVoucherId > 0)
                        {
                            // Deleting Existing Records.
                            var stockTransferDtlList = db.StockTransferVoucherDetails.Where(cc => cc.StockTransferVoucherID == stockTransferModel.StockTransferVoucherId).ToList();
                            foreach (var stockTransfer in stockTransferDtlList)
                            {
                                db.StockTransferVoucherDetails.DeleteObject(stockTransfer);
                                db.SaveChanges();
                            }
                        }
                        foreach (var stockTransferDetailModel in stockTransferModel.StockTransferVoucherDetailModelList)
                        {
                            stockTransferVoucherDetail = new StockTransferVoucherDetail();
                            stockTransferVoucherDetail.StockTransferVoucher = stockTransferVoucher;
                            stockTransferVoucherDetail.Pk_ItemID = stockTransferDetailModel.Pk_ItemId;
                            stockTransferVoucherDetail.ItemQuantity = stockTransferDetailModel.ItemQuantity;
                            db.StockTransferVoucherDetails.AddObject(stockTransferVoucherDetail);

                            for (int i = 0; i < 2; i++)
                            {
                                /**************** Inward or Outward Entry in Item Inventory  ****************/
                                /*****************************************************************/
                                tbl_ItemInventory = new Tbl_ItemInventory();
                                tbl_ItemInventory.Pk_ItemId = stockTransferDetailModel.Pk_ItemId;
                                tbl_ItemInventory.StockTransferVoucherDetail = stockTransferVoucherDetail;
                                tbl_ItemInventory.ReferenceDate = stockTransferModel.StockTransferVoucherDate;
                                tbl_ItemInventory.InwardQuantity = i == 0 ? 0M : stockTransferDetailModel.ItemQuantity;
                                tbl_ItemInventory.OutwardQuantity = i == 0 ? stockTransferDetailModel.ItemQuantity : 0M;
                                tbl_ItemInventory.StockPointID = i == 0 ? (int)StockPointEnum.Store : (int)StockPointEnum.FrontOffice;
                                tbl_ItemInventory.SiteId = stockTransferModel.SiteId;
                                tbl_ItemInventory.IsStockTransfer = true;
                                tbl_ItemInventory.CreatedBy = 1;
                                tbl_ItemInventory.CreatedDate = DateTime.Now;
                                db.Tbl_ItemInventory.AddObject(tbl_ItemInventory);
                            }
                            db.SaveChanges();
                        }
                    }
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

        #region[Save Product Item Opening Quantity]
        /// <summary>
        /// Save Product Item Opening Quantity
        /// </summary>
        /// <param name="lstProductitem"></param>
        /// <returns></returns>
        public int SaveStockTransferredQuantity(StockTransferModel stockTransferModel,bool isLottoFront)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    StockTransferVoucher stockTransferVoucher = new StockTransferVoucher();
                    StockTransferVoucherDetail stockTransferVoucherDetail = new StockTransferVoucherDetail();
                    Tbl_ItemInventory tbl_ItemInventory = new Tbl_ItemInventory();
                    Tbl_LottoActivation lottoActivation = new Tbl_LottoActivation();
                    if (stockTransferModel.StockTransferVoucherId > 0)
                        stockTransferVoucher = db.StockTransferVouchers.Where(cc => cc.StockTransferVoucherID == stockTransferModel.StockTransferVoucherId).FirstOrDefault();
                    if (stockTransferVoucher != null)
                    {
                        stockTransferVoucher.StockTransferVoucherNumber = stockTransferModel.StockTransferVoucherNumber;
                        stockTransferVoucher.StockTransferVoucherDate = stockTransferModel.StockTransferVoucherDate;
                        stockTransferVoucher.FromStockPointID = stockTransferModel.FromStockPointId;
                        stockTransferVoucher.ToStockPointID = stockTransferModel.ToStockPointId;
                        stockTransferVoucher.SiteId = stockTransferModel.SiteId;
                        stockTransferVoucher.ItemCategoryID = stockTransferModel.ItemCategoryId;
                        stockTransferVoucher.UpdatedBy = stockTransferModel.CreatedBy;
                        stockTransferVoucher.EmployeeId = stockTransferModel.EmployeeId;
                        stockTransferVoucher.UpdatedDate = DateTime.Now;
                        stockTransferVoucher.SessionEntryDate = stockTransferModel.SessionEntryDate;
                        stockTransferVoucher.CreatedDate = DateTime.Now;
                        stockTransferVoucher.CreatedBy = stockTransferModel.CreatedBy;
                        db.StockTransferVouchers.AddObject(stockTransferVoucher);
                        
                        foreach (var stockTransferDetailModel in stockTransferModel.StockTransferVoucherDetailModelList)
                        {
                            stockTransferVoucherDetail = new StockTransferVoucherDetail();
                            stockTransferVoucherDetail.StockTransferVoucher = stockTransferVoucher;
                            stockTransferVoucherDetail.Pk_ItemID = stockTransferDetailModel.Pk_ItemId;
                            stockTransferVoucherDetail.ItemQuantity = stockTransferDetailModel.ItemQuantity;
                            db.StockTransferVoucherDetails.AddObject(stockTransferVoucherDetail);
                            for (int i = 0; i < 2; i++)
                            {
                                /**************** Inward or Outward Entry in Item Inventory  ****************/
                                /*****************************************************************/
                                if (isLottoFront)
                                {
                                    tbl_ItemInventory = new Tbl_ItemInventory();
                                    tbl_ItemInventory.Pk_ItemId = stockTransferDetailModel.Pk_ItemId;
                                    tbl_ItemInventory.StockTransferVoucherDetail = stockTransferVoucherDetail;
                                    tbl_ItemInventory.ReferenceDate = stockTransferModel.StockTransferVoucherDate;
                                    tbl_ItemInventory.InwardQuantity = i == 0 ? 0M : stockTransferDetailModel.ItemQuantity;
                                    tbl_ItemInventory.OutwardQuantity = i == 0 ? stockTransferDetailModel.ItemQuantity : 0M;
                                    tbl_ItemInventory.StockPointID = i == 0 ? (int)StockPointEnum.FrontOffice : (int)StockPointEnum.Store;
                                    tbl_ItemInventory.SiteId = stockTransferModel.SiteId;
                                    tbl_ItemInventory.IsStockTransfer = true;
                                    tbl_ItemInventory.CreatedBy = 1;
                                    tbl_ItemInventory.CreatedDate = DateTime.Now;
                                    db.Tbl_ItemInventory.AddObject(tbl_ItemInventory);
                                }
                                else
                                {
                                    tbl_ItemInventory = new Tbl_ItemInventory();
                                    tbl_ItemInventory.Pk_ItemId = stockTransferDetailModel.Pk_ItemId;
                                    tbl_ItemInventory.StockTransferVoucherDetail = stockTransferVoucherDetail;
                                    tbl_ItemInventory.ReferenceDate = stockTransferModel.StockTransferVoucherDate;
                                    tbl_ItemInventory.InwardQuantity = i == 0 ? 0M : stockTransferDetailModel.ItemQuantity;
                                    tbl_ItemInventory.OutwardQuantity = i == 0 ? stockTransferDetailModel.ItemQuantity : 0M;
                                    tbl_ItemInventory.StockPointID = i == 0 ? (int)StockPointEnum.Store : (int)StockPointEnum.FrontOffice;
                                    tbl_ItemInventory.SiteId = stockTransferModel.SiteId;
                                    tbl_ItemInventory.IsStockTransfer = true;
                                    tbl_ItemInventory.CreatedBy = 1;
                                    tbl_ItemInventory.CreatedDate = DateTime.Now;
                                    db.Tbl_ItemInventory.AddObject(tbl_ItemInventory);
                                }
                            }

                            if (stockTransferModel.ItemCategoryId == (int)ItemCategoryEnum.Lotto)
                            {
                                if (isLottoFront)
                                {
                                    //lottoActivation = new Tbl_LottoActivation();
                                    //lottoActivation.Pk_ItemID = stockTransferDetailModel.Pk_ItemId;
                                    //lottoActivation.OutwardQuantity = 0M;
                                    //lottoActivation.InwardQuantity = stockTransferDetailModel.ItemQuantity;
                                    //lottoActivation.StrSessionDate = stockTransferModel.SessionEntryDate;
                                    //lottoActivation.SiteId = stockTransferModel.SiteId;
                                    //lottoActivation.EmployeeId = stockTransferModel.EmployeeId;
                                    //lottoActivation.CreatedBy = stockTransferModel.CreatedBy;
                                    //lottoActivation.ActivationDate = stockTransferVoucher.StockTransferVoucherDate;
                                    //db.Tbl_LottoActivation.AddObject(lottoActivation);
                                }
                                else
                                {
                                    lottoActivation = new Tbl_LottoActivation();
                                    lottoActivation.Pk_ItemID = stockTransferDetailModel.Pk_ItemId;
                                    lottoActivation.OutwardQuantity = stockTransferDetailModel.ItemQuantity;
                                    lottoActivation.InwardQuantity = 0M;
                                    lottoActivation.StrSessionDate = stockTransferModel.SessionEntryDate;
                                    lottoActivation.SiteId = stockTransferModel.SiteId;
                                    lottoActivation.EmployeeId = stockTransferModel.EmployeeId;
                                    lottoActivation.CreatedBy = stockTransferModel.CreatedBy;
                                    lottoActivation.ActivationDate = stockTransferVoucher.StockTransferVoucherDate;
                                    db.Tbl_LottoActivation.AddObject(lottoActivation);
                                }
                            }
                            db.SaveChanges();
                        }
                    }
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

        #region [Get StockInHand For Store]
        /// <summary>
        /// Data Provider - Get StockInHand For Store
        /// </summary>
        /// <param name="pkItemId"></param>
        /// <returns></returns>
        public string GetStockInHandForStore(decimal pkItemId, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                var itemList = db.Tbl_ItemInventory.Where(cc => cc.StockPointID == (int)StockPointEnum.Store && cc.Pk_ItemId == pkItemId && cc.SiteId == SiteCode)
                    .Select(cc => new ItemModel
                    {
                        InwardQuantity = cc.InwardQuantity,
                        OutwardQuantity = cc.OutwardQuantity,
                    }).ToList();
                decimal stockInHand = itemList.Sum(cc => cc.InwardQuantity) - itemList.Sum(cc => cc.OutwardQuantity);
                string uomName = db.tbl_Item.Where(cc => cc.Pk_ItemId == pkItemId && cc.IsDeleted == false).Select(cc => cc.tbl_UOMMaster.UOMName).FirstOrDefault();
                decimal uomCompoundValue = db.tbl_Item.Where(cc => cc.Pk_ItemId == pkItemId && cc.IsDeleted == false).Select(cc => cc.tbl_UOMMaster.UOMCompoundValue ?? 0M).FirstOrDefault();
                if (uomCompoundValue > 0M)
                {
                    stockInHand = stockInHand / uomCompoundValue;
                }
                else
                {
                    stockInHand = stockInHand / 1;
                }
                string concStockwidUOM = stockInHand.ToString() + " ( " + uomName + " )";
                return concStockwidUOM;
            }
        }

        public decimal GetStockInHandForStoreForCompund(decimal pkItemId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                var itemList = db.Tbl_ItemInventory.Where(cc => cc.StockPointID == (int)StockPointEnum.Store && cc.Pk_ItemId == pkItemId)
                    .Select(cc => new ItemModel
                    {
                        InwardQuantity = cc.InwardQuantity,
                        OutwardQuantity = cc.OutwardQuantity,
                    }).ToList();
                decimal stockInHand = itemList.Sum(cc => cc.InwardQuantity) - itemList.Sum(cc => cc.OutwardQuantity);
                string uomName = db.tbl_Item.Where(cc => cc.Pk_ItemId == pkItemId && cc.IsDeleted == false).Select(cc => cc.tbl_UOMMaster.UOMName).FirstOrDefault();
                string concStockwidUOM = stockInHand.ToString() + " ( " + uomName + " )";
                return stockInHand;
            }
        }
        #endregion

        #region [Get Stock Transfer Detail By Date]
        /// <summary>
        /// Data Provider - Get Stock Transfer Detail By Date
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public List<StockTransferModel> GetStockTransferDetailByDate(string dt, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<StockTransferModel> result = db.StockTransferVouchers.Where(cc => cc.SessionEntryDate == dt && cc.SiteId == SiteCode).ToList()
                    .Select(cc => new StockTransferModel
                    {
                        StockTransferVoucherId = cc.StockTransferVoucherID,
                        StockTransferVoucherNumber = cc.StockTransferVoucherNumber,
                        FromStockPointId = cc.FromStockPointID,
                        ToStockPointId = cc.ToStockPointID,
                        StrStockTransferVoucherDate = cc.StockTransferVoucherDate.ToString("dd-MMM-yyyy"),
                        StockTransferVoucherDetailModelList = cc.StockTransferVoucherDetails.Where(ss => ss.StockTransferVoucherID == cc.StockTransferVoucherID)
                        .Select(ss => new StockTransferDetailModel
                        {
                            Pk_ItemId = ss.Pk_ItemID,
                            ItemName = ss.tbl_Item.Item,
                            ItemQuantity = ss.ItemQuantity
                        }).ToList(),
                    }).ToList();
                return result;
            }
        }
        #endregion

        #region [UOM Value By Id]
        /// <summary>
        /// Data Provider- UOM Value By Id
        /// </summary>
        /// <param name="uomId"></param>
        /// <returns></returns>
        public decimal UOMValueById(int uomId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    decimal value = db.tbl_UOMMaster.Where(cc => cc.UOMID == uomId).
                        Select(cc => cc.UOMCompoundValue ?? 0M).FirstOrDefault();
                    return value;
                }
            }
            catch
            {
                return 0M;
            }
        }
        #endregion

        #region [Get All Items For Opening]
        /// <summary>
        /// Data Provider- Get All Items For Opening Screen
        /// </summary>
        /// <returns></returns>
        public List<ItemModel> GetAllItemsForStockTransfer(int itemCategoryId, int subcategoryId, DateTime voucherDt, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                //List<ItemModel> result = db.tbl_Item.Where(cc => (cc.ItemCategoryID == itemCategoryId || itemCategoryId == 0) && cc.ParentItem == 0
                //                         && (cc.SubCategoryID == subcategoryId || subcategoryId == 0) && cc.ParentItem == 0).ToList()
                List<ItemModel> result = db.tbl_Item.Where(cc => !cc.IsDeleted && cc.IsManagedInInventory && cc.ParentItem == 0
&& (cc.ItemCategoryID == itemCategoryId || itemCategoryId == 0) &&
(cc.tbl_SubCategory.SubCategoryID == subcategoryId || subcategoryId == 0)).ToList()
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
                          StockPointName = cc.StockPoint.StockPointName,
                          SubCategory = cc.SubCategory,
                          SubSubCategory = cc.SubSubCategory,
                          // UOM = cc.UOM,
                          UOMId = cc.UOMID ?? 0,
                          UOMCompoundId = cc.tbl_UOMMaster.UOMCompoundID ?? 0,
                          UOMCompoundValue = cc.tbl_UOMMaster.UOMCompoundValue ?? 0M,
                          UOMValue = "one " + cc.tbl_UOMMaster.UOMName + " = " + cc.tbl_UOMMaster.UOMCompoundValue,
                          UOMName = cc.tbl_UOMMaster.UOMName,
                          VendorId = cc.VendorId,
                          Volume = cc.Volume ?? 0,
                          PriceMasterId = cc.PriceMasters.Select(pp => pp.PriceMasterID).FirstOrDefault(),

                      }).ToList();
                if (itemCategoryId == (int)ItemCategoryEnum.Lotto)
                {
                    result.RemoveAll(r => LottoPhysicalInventoryMerge.IsMergeSource(r.Pk_ItemId));
                }
                int row = 0;
                foreach (var item in result)
                {
                    row++;
                    decimal val = item.UOMCompoundValue;
                    decimal? mergeSourceItemId = LottoPhysicalInventoryMerge.GetMergeSource(item.Pk_ItemId);
                    // Getting Item Quantity
                    decimal stockInHand = 0M;
                    var itemInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.SiteId == SiteCode && cc.StockPointID == (int)StockPointEnum.Store).ToList();
                    int uomId = itemInfo.Where(cc => cc.tbl_Item.tbl_UOMMaster.UOMCompoundID == item.UOMCompoundId).Select(cc => cc.tbl_Item.tbl_UOMMaster.UOMID).FirstOrDefault();
                    int compoundId = itemInfo.Where(cc => cc.tbl_Item.tbl_UOMMaster.UOMCompoundID == item.UOMCompoundId).Select(cc => cc.tbl_Item.tbl_UOMMaster.UOMCompoundID ?? 0).FirstOrDefault();
                    string parentUOMName = db.tbl_UOMMaster.Where(cc => cc.UOMID == uomId).Select(cc => cc.UOMName).FirstOrDefault();
                    string uomName = db.tbl_UOMMaster.Where(cc => cc.UOMID == compoundId).Select(cc => cc.UOMName).FirstOrDefault();

                    DateTime CurrentdateTime = voucherDt;
                    DateTime dateTime = voucherDt.AddDays(-1);
                    var itemPhysicalInvetoryInfo = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId
                       && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                       && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();


                    /************************Return Quantity**************************************/
                    var itemPhysicalInvetoryReturn = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId
                    && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                    && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(voucherDt)).ToList();

                    /***********Purchase Info***********/
                    var itemPurchaseInvetoryInfo = db.Tbl_ItemInventory
                        .Where(
                        cc => cc.Pk_ItemId == item.Pk_ItemId
                        && cc.StockPointID == (int)StockPointEnum.Store && cc.SiteId == SiteCode
                        && ((itemCategoryId == (int)ItemCategoryEnum.Tobacco
                        || itemCategoryId == (int)ItemCategoryEnum.Lotto) ?
                        (cc.InvoiceDetailID != null) : (cc.InvoiceDetailID != null))
                    && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();
                    /***********Transfer Info***********/
                    var itemTransferredInfo = db.Tbl_ItemInventory
                        .Where(
                        cc => cc.Pk_ItemId == item.Pk_ItemId
                        && cc.StockPointID == (int)StockPointEnum.Store && cc.SiteId == SiteCode
                        && ((itemCategoryId == (int)ItemCategoryEnum.Tobacco
                        || itemCategoryId == (int)ItemCategoryEnum.Lotto) ?
                        (cc.StockTransferVoucherDetailID != null || cc.StockTransferVoucherDetailID != null) : (cc.StockTransferVoucherDetailID != null))
                    && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(voucherDt)).ToList();
                    //************Current Day Transfer Qty **********************/
                    var itemTransferredCurrentDate = db.Tbl_ItemInventory
                       .Where(
                       cc => cc.Pk_ItemId == item.Pk_ItemId
                       && cc.StockPointID == (int)StockPointEnum.Store
                       && cc.SiteId == SiteCode
                       && ((itemCategoryId == (int)ItemCategoryEnum.Tobacco
                       || itemCategoryId == (int)ItemCategoryEnum.Lotto) ?
                       (cc.StockTransferVoucherDetailID != null || cc.StockTransferVoucherDetailID != null) : (cc.StockTransferVoucherDetailID != null))
                   && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(CurrentdateTime)).ToList();
                    //**********************ExternalTransfer Qty******************************* 
                    var itemExternalTransferredCurrentDate = db.Tbl_ItemInventory
                       .Where(
                       cc => cc.Pk_ItemId == item.Pk_ItemId
                       && cc.StockPointID == (int)StockPointEnum.Store
                       && cc.SiteId == SiteCode
                       && ((itemCategoryId == (int)ItemCategoryEnum.Tobacco
                       || itemCategoryId == (int)ItemCategoryEnum.Lotto || itemCategoryId == (int)ItemCategoryEnum.Milk) ?
                       (cc.InternalStockTransferDetailID != null || cc.InternalStockTransferDetailID != null) : (cc.InternalStockTransferDetailID != null))
                   && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(CurrentdateTime)
                   && (cc.StockTransferVoucherDetailID == null)).ToList();


                    //***********Sale Info***********/

                    var itemSoldInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                        cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                    var itemPhysicalInvetoryInfoMerged = mergeSourceItemId.HasValue
                        ? db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == mergeSourceItemId.Value
                       && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                       && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList()
                        : new List<Tbl_PhysicalInventoryDetail>();
                    var itemPhysicalInvetoryReturnMerged = mergeSourceItemId.HasValue
                        ? db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == mergeSourceItemId.Value
                    && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                    && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(voucherDt)).ToList()
                        : new List<Tbl_PhysicalInventoryDetail>();
                    var itemPurchaseInvetoryInfoMerged = mergeSourceItemId.HasValue
                        ? db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == mergeSourceItemId.Value
                        && cc.StockPointID == (int)StockPointEnum.Store && cc.SiteId == SiteCode
                        && ((itemCategoryId == (int)ItemCategoryEnum.Tobacco || itemCategoryId == (int)ItemCategoryEnum.Lotto) ? (cc.InvoiceDetailID != null) : (cc.InvoiceDetailID != null))
                    && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList()
                        : new List<Tbl_ItemInventory>();
                    var itemTransferredInfoMerged = mergeSourceItemId.HasValue
                        ? db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == mergeSourceItemId.Value
                        && cc.StockPointID == (int)StockPointEnum.Store && cc.SiteId == SiteCode
                        && ((itemCategoryId == (int)ItemCategoryEnum.Tobacco || itemCategoryId == (int)ItemCategoryEnum.Lotto) ? (cc.StockTransferVoucherDetailID != null || cc.StockTransferVoucherDetailID != null) : (cc.StockTransferVoucherDetailID != null))
                    && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList()
                        : new List<Tbl_ItemInventory>();
                    var itemTransferredCurrentDateMerged = mergeSourceItemId.HasValue
                       ? db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == mergeSourceItemId.Value
                       && cc.StockPointID == (int)StockPointEnum.Store && cc.SiteId == SiteCode
                       && ((itemCategoryId == (int)ItemCategoryEnum.Tobacco || itemCategoryId == (int)ItemCategoryEnum.Lotto) ? (cc.StockTransferVoucherDetailID != null || cc.StockTransferVoucherDetailID != null) : (cc.StockTransferVoucherDetailID != null))
                   && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(CurrentdateTime)).ToList()
                       : new List<Tbl_ItemInventory>();
                    var itemExternalTransferredCurrentDateMerged = mergeSourceItemId.HasValue
                       ? db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == mergeSourceItemId.Value
                       && cc.StockPointID == (int)StockPointEnum.Store && cc.SiteId == SiteCode
                       && ((itemCategoryId == (int)ItemCategoryEnum.Tobacco || itemCategoryId == (int)ItemCategoryEnum.Lotto || itemCategoryId == (int)ItemCategoryEnum.Milk) ? (cc.InternalStockTransferDetailID != null || cc.InternalStockTransferDetailID != null) : (cc.InternalStockTransferDetailID != null))
                   && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(CurrentdateTime) && (cc.StockTransferVoucherDetailID == null)).ToList()
                       : new List<Tbl_ItemInventory>();

                    decimal BalanceQuantity = 0, PurchasedQuantity = 0M, TransferredQuantity = 0M, ExternalTransfer = 0M;
                    if (item.ItemCategoryId == (int)ItemCategoryEnum.Lotto)
                    {
                        PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity) + itemPurchaseInvetoryInfoMerged.Sum(pp => pp.InwardQuantity);
                        TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity) + itemTransferredInfoMerged.Sum(ss => ss.OutwardQuantity);
                    }
                    else
                    {
                        PurchasedQuantity = (itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity) + itemPurchaseInvetoryInfoMerged.Sum(pp => pp.InwardQuantity)) / item.UOMCompoundValue;
                        TransferredQuantity = (itemTransferredInfo.Sum(ss => ss.OutwardQuantity) + itemTransferredInfoMerged.Sum(ss => ss.OutwardQuantity)) / item.UOMCompoundValue;
                    }
                    if (item.ItemCategoryId == (int)ItemCategoryEnum.Lotto)
                    {
                        ExternalTransfer = itemExternalTransferredCurrentDate.Sum(ff => ff.OutwardQuantity) + itemExternalTransferredCurrentDateMerged.Sum(ff => ff.OutwardQuantity);
                    }
                    else
                    {
                        ExternalTransfer = (itemExternalTransferredCurrentDate.Sum(ff => ff.OutwardQuantity) + itemExternalTransferredCurrentDateMerged.Sum(ff => ff.OutwardQuantity)) / item.UOMCompoundValue;
                    }
                    //decimal SoldQuantity = itemSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity) / item.UOMCompoundValue;//Sold

                    //stockInHand = itemPhysicalInvetoryInfo[0].Quantity; //lottoItemInfo.Sum(cc => cc.InwardQuantity) - itemInfo.Sum(cc => cc.OutwardQuantity);
                    decimal ReturnQuantity = 0, LastDayPhysicalQty = 0;
                    decimal lastDayPhysicalTotal = itemPhysicalInvetoryInfo.Sum(ii => ii.Quantity) + itemPhysicalInvetoryInfoMerged.Sum(ii => ii.Quantity);
                    if (lastDayPhysicalTotal > 0M)
                    {
                        if (item.UOMCompoundValue > 0M)
                            if (item.ItemCategoryId == (int)ItemCategoryEnum.Lotto)
                                LastDayPhysicalQty = lastDayPhysicalTotal;
                            else
                                LastDayPhysicalQty = lastDayPhysicalTotal / item.UOMCompoundValue;
                        else
                            LastDayPhysicalQty = lastDayPhysicalTotal;
                    }
                    decimal returnTotal = itemPhysicalInvetoryReturn.Sum(ii => ii.ReturnQuantity) + itemPhysicalInvetoryReturnMerged.Sum(ii => ii.ReturnQuantity);
                    if (returnTotal > 0M)
                    {
                        if (item.UOMCompoundValue > 0M)
                            if (item.ItemCategoryId == (int)ItemCategoryEnum.Lotto)
                                ReturnQuantity = returnTotal;
                            else
                                ReturnQuantity = returnTotal / item.UOMCompoundValue;
                        else
                            ReturnQuantity = returnTotal;
                    }
                    //stockInHand= (itemPhysicalInvetoryInfo[0].Quantity + itemPhysicalInvetoryInfo[0].pu) - (itemModel.TransferredQuantity + itemModel.ReturnQuantity);

                    BalanceQuantity = (LastDayPhysicalQty + PurchasedQuantity) - (TransferredQuantity + ReturnQuantity + ExternalTransfer);
                    if (itemTransferredCurrentDate.Count > 0 || itemTransferredCurrentDateMerged.Count > 0)
                    {
                        if (item.ItemCategoryId != (int)ItemCategoryEnum.Lotto)
                        {
                            item.VoucherQuantity = (itemTransferredCurrentDate.Sum(tt => tt.OutwardQuantity) + itemTransferredCurrentDateMerged.Sum(tt => tt.OutwardQuantity)) / item.UOMCompoundValue;
                        }
                        else
                        {
                            item.VoucherQuantity = itemTransferredCurrentDate.Sum(tt => tt.OutwardQuantity) + itemTransferredCurrentDateMerged.Sum(tt => tt.OutwardQuantity);
                        }
                    }
                    else
                        item.VoucherQuantity = 0;
                    if (item.ItemCategoryId == (int)ItemCategoryEnum.Lotto)
                    {
                        /************************Lotto Activation**************************************/
                        string vtDate = voucherDt.ToString("dd-MMM-yyyy");
                        var itemActivationInfo = new List<Tbl_LottoActivation>();
                        var TotalitemActivation = new List<Tbl_LottoActivation>();
                        var itemActivationInfo1 = new List<Tbl_LottoActivation>();
                        var TotalitemActivation1 = new List<Tbl_LottoActivation>();
                        if (item.Pk_ItemId == LottoPhysicalInventoryMerge.TwentyDollarTenPackItemId)
                        {
                            itemActivationInfo = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && (cc.StrSessionDate == vtDate) && cc.SiteId == SiteCode).ToList();
                            itemActivationInfo1 = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == LottoPhysicalInventoryMerge.TwentyDollarFivePackItemId && (cc.StrSessionDate == vtDate) && cc.SiteId == SiteCode).ToList();
                            TotalitemActivation = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && (cc.ActivationDate <= voucherDt) && cc.SiteId == SiteCode).ToList();
                            TotalitemActivation1 = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == LottoPhysicalInventoryMerge.TwentyDollarFivePackItemId && (cc.ActivationDate <= voucherDt) && cc.SiteId == SiteCode).ToList();
                        }
                        else if (item.Pk_ItemId == LottoPhysicalInventoryMerge.FiveDollarScratchLottoItemId)
                        {
                            itemActivationInfo = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && (cc.StrSessionDate == vtDate) && cc.SiteId == SiteCode).ToList();
                            itemActivationInfo1 = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == LottoPhysicalInventoryMerge.FiveDollarLotterySkuItemId && (cc.StrSessionDate == vtDate) && cc.SiteId == SiteCode).ToList();
                            TotalitemActivation = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && (cc.ActivationDate <= voucherDt) && cc.SiteId == SiteCode).ToList();
                            TotalitemActivation1 = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == LottoPhysicalInventoryMerge.FiveDollarLotterySkuItemId && (cc.ActivationDate <= voucherDt) && cc.SiteId == SiteCode).ToList();
                        }
                        else if (item.Pk_ItemId == LottoPhysicalInventoryMerge.ThirtyDollarScratchLottoItemId)
                        {
                            itemActivationInfo = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && (cc.StrSessionDate == vtDate) && cc.SiteId == SiteCode).ToList();
                            itemActivationInfo1 = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == LottoPhysicalInventoryMerge.ThirtyDollarFivePackItemId && (cc.StrSessionDate == vtDate) && cc.SiteId == SiteCode).ToList();
                            TotalitemActivation = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && (cc.ActivationDate <= voucherDt) && cc.SiteId == SiteCode).ToList();
                            TotalitemActivation1 = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == LottoPhysicalInventoryMerge.ThirtyDollarFivePackItemId && (cc.ActivationDate <= voucherDt) && cc.SiteId == SiteCode).ToList();
                        }
                        else
                        {
                            itemActivationInfo = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && (cc.StrSessionDate == vtDate) && cc.SiteId == SiteCode).ToList();
                            TotalitemActivation = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && (cc.ActivationDate <= voucherDt) && cc.SiteId == SiteCode).ToList();

                        }
                        decimal ActivatedLotteryQuantity = itemActivationInfo.Sum(cc => cc.InwardQuantity) + itemActivationInfo1.Sum(cc => cc.InwardQuantity);
                        decimal TotalActivatedLotteryQuantity = TotalitemActivation.Sum(cc => cc.InwardQuantity) + TotalitemActivation1.Sum(cc => cc.InwardQuantity);
                        decimal TotalActivatedTransfredLotteryQuantity = TotalitemActivation.Sum(cc => cc.OutwardQuantity) + TotalitemActivation1.Sum(cc => cc.OutwardQuantity);
                        //itemActivationInfo.Sum(cc => cc.InwardQuantity);
                        //BalanceQuantity = (LastDayPhysicalQty + ActivatedLotteryQuantity + PurchasedQuantity) - (TransferredQuantity + ReturnQuantity);
                        BalanceQuantity = (LastDayPhysicalQty + ActivatedLotteryQuantity) - (TransferredQuantity + ReturnQuantity);

                        var lottoItemInfo = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && cc.SiteId == SiteCode).ToList();
                        //if (itemPhysicalInvetoryInfo.Count > 0)
                        //{
                        item.UOMCompoundValue = item.UOMCompoundValue;
                        if (item.UOMCompoundValue > 0M)
                        {
                            item.ItemQuantity = BalanceQuantity;// TotalActivatedLotteryQuantity - TotalActivatedTransfredLotteryQuantity; //BalanceQuantity;// Convert.ToDecimal((stockInHand / item.UOMCompoundValue).ToString("0.00"));
                        }
                        else
                        {
                            item.ItemQuantity = BalanceQuantity;//TotalActivatedLotteryQuantity - TotalActivatedTransfredLotteryQuantity; //BalanceQuantity;
                        }
                        //}
                        //else
                        //    item.ItemQuantity = 0;
                        if (uomName != null)
                            item.StrStockInHand = item.ItemQuantity.ToString("0.00");// + "( " + parentUOMName + " )" + "= " + (item.ItemQuantity * item.UOMCompoundValue).ToString("0.00") + "(" + uomName + ")";
                        else
                            item.StrStockInHand = item.ItemQuantity.ToString("0.00");// + "( " + parentUOMName + " )" + "= " + (item.ItemQuantity * item.UOMCompoundValue).ToString("0.00") + "(" + parentUOMName + ")";
                    }
                    else
                    {
                        //stockInHand = itemInfo.Sum(cc => cc.InwardQuantity) - itemInfo.Sum(cc => cc.OutwardQuantity);
                        //if (itemPhysicalInvetoryInfo.Count > 0)
                        //{
                        stockInHand = BalanceQuantity; //itemPhysicalInvetoryInfo[0].Quantity;

                        item.UOMCompoundValue = item.UOMCompoundValue;
                        if (item.UOMCompoundValue > 0M)
                        {
                            item.ItemQuantity = BalanceQuantity; //Convert.ToDecimal((/*stockInHand*/BalanceQuantity / item.UOMCompoundValue).ToString("0.00"));
                        }
                        else
                        {
                            item.ItemQuantity = BalanceQuantity;// stockInHand;
                        }
                        //}
                        //else
                        //    item.ItemQuantity = 0;
                        if (uomName != null)
                            item.StrStockInHand = item.ItemQuantity.ToString("0.00");// item.ItemQuantity + "( " + parentUOMName + " )" + "= " + stockInHand + "(" + uomName + ")";
                        else
                            item.StrStockInHand = item.ItemQuantity.ToString("0.00");// item.ItemQuantity + "( " + parentUOMName + " )" + "= " + stockInHand + "(" + parentUOMName + ")";
                    }
                }
                return result;
            }
        }
        public PhysicalInventoryModel GetLottoPhysicalInventoryVoucher(DateTime voucherDt, int categoryId, string SiteCode)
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
                    physicalInventoryModel = db.tbl_PhysicalInventory.Where(cc => EntityFunctions.TruncateTime(cc.PhysicalInventoryDocDate) == voucherDt && cc.ItemCategoryID == categoryId && cc.SiteId == SiteCode && cc.StockPointID == (int)StockPointEnum.FrontOffice).ToList()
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
                                                                                              IsApproved = cc.IsApproved ?? false,
                                                                                              PhysicalInventoryVoucherDetailModelList = cc.Tbl_PhysicalInventoryDetail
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
                        if (LottoPhysicalInventoryMerge.ShouldDisplayItem(item.Pk_ItemId))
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
                            itemModel.StrSaleDocVoucherDate = voucherDt.ToString();
                            itemModel.UOMValue= item.UOMName;
                            if (physicalInventoryModel.PhysicalInventoryVoucherDetailModelList.Count > 0)
                            {
                                var vchrDtl = physicalInventoryModel.PhysicalInventoryVoucherDetailModelList.Where(cc => cc.Pk_ItemId == item.Pk_ItemId).FirstOrDefault();
                                if (vchrDtl != null)
                                {                                    
                                    itemModel.ReturnQuantity = vchrDtl.ReturnQuantity;
                                }
                            }
                            DateTime dateTime = voucherDt.AddDays(-1);
                            DateTime dateTime1 = voucherDt.AddDays(-2);
                            decimal? mergeSourceItemId = LottoPhysicalInventoryMerge.GetMergeSource(item.Pk_ItemId);
                            //Last Day physical Inventory Detail
                            var itemPhysicalInvetoryInfo = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId
                            && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.FrontOffice && ii.tbl_PhysicalInventory.SiteId == SiteCode
                            && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();

                            var itemPhysicalInvetoryInfoMerged = mergeSourceItemId.HasValue
                                ? db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == mergeSourceItemId.Value
                                && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.FrontOffice && ii.tbl_PhysicalInventory.SiteId == SiteCode
                                && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList()
                                : new List<Tbl_PhysicalInventoryDetail>();

                            var itemPhysicalInvetoryInfo1 = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId
                                         && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.FrontOffice && ii.tbl_PhysicalInventory.SiteId == SiteCode
                                   && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) <= EntityFunctions.TruncateTime(dateTime1)).ToList();

                            // item.IsEditEnabled = !db.Tbl_PhysicalInventoryDetail.Any(ii => ii.Pk_ItemId == item.Pk_ItemId
                            // && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.FrontOffice
                            //&& EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(voucherDt));
                            item.IsEditEnabled = true;
                            //Last Day Inventory Detail
                            var itemInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                            EntityFunctions.TruncateTime(cc.ReferenceDate) <= EntityFunctions.TruncateTime(dateTime)).ToList();
                            var itemPurchaseInvetoryInfo = db.Tbl_ItemInventory
                                .Where(
                                cc => cc.Pk_ItemId == item.Pk_ItemId
                                && cc.StockPointID == (int)StockPointEnum.FrontOffice
                                && cc.SiteId == SiteCode
                                && ((categoryId == (int)ItemCategoryEnum.Tobacco
                                || categoryId == (int)ItemCategoryEnum.Lotto) ?
                                (cc.InvoiceDetailID != null) : (cc.InvoiceDetailID != null))
                            && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();
                            // Transferred Quantity back to front Of EOD
                            var itemTransferredInfo = db.Tbl_ItemInventory
                                .Where(
                                cc => cc.Pk_ItemId == item.Pk_ItemId
                                && cc.StockPointID == (int)StockPointEnum.FrontOffice
                                && cc.SiteId == SiteCode
                                && ((categoryId == (int)ItemCategoryEnum.Tobacco
                                || categoryId == (int)ItemCategoryEnum.Lotto) ?
                                (cc.StockTransferVoucherDetailID != null || cc.StockTransferVoucherDetailID != null) : (cc.StockTransferVoucherDetailID != null))
                            && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                            var itemTransferredInfoMerged = mergeSourceItemId.HasValue
                                ? db.Tbl_ItemInventory.Where(
                                cc => cc.Pk_ItemId == mergeSourceItemId.Value
                                && cc.StockPointID == (int)StockPointEnum.FrontOffice
                                && cc.SiteId == SiteCode
                                && ((categoryId == (int)ItemCategoryEnum.Tobacco
                                || categoryId == (int)ItemCategoryEnum.Lotto) ?
                                (cc.StockTransferVoucherDetailID != null || cc.StockTransferVoucherDetailID != null) : (cc.StockTransferVoucherDetailID != null))
                            && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList()
                                : new List<Tbl_ItemInventory>();

                            // Sold Quantity Of EOD
                            string sql = "EXEC [dbo].[usp_GetItemSoldQty] '" + voucherDt.ToString("yyyy-MM-dd") + "','" + itemModel.Pk_ItemId + "','" + SiteCode + "'";
                            DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
                            if (dt.Rows.Count > 0)
                            {
                                itemModel.SoldQuantity = Convert.ToDecimal(dt.Rows[0]["Quantity"]);
                            }
                            if (mergeSourceItemId.HasValue)
                            {
                                string sqlMerged = "EXEC [dbo].[usp_GetItemSoldQty] '" + voucherDt.ToString("yyyy-MM-dd") + "','" + mergeSourceItemId.Value + "','" + SiteCode + "'";
                                DataTable dtMerged = ERPDAL.ShowResult.FetchDataTable(sqlMerged);
                                if (dtMerged.Rows.Count > 0)
                                {
                                    itemModel.SoldQuantity += Convert.ToDecimal(dtMerged.Rows[0]["Quantity"]);
                                }
                            }

                            itemModel.ItemPhysicalQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(ii => ii.Quantity) + itemPhysicalInvetoryInfoMerged.Sum(ii => ii.Quantity);
                            itemModel.ReceivedStock = itemTransferredInfo.Sum(ss => ss.InwardQuantity) + itemTransferredInfoMerged.Sum(ss => ss.InwardQuantity);
                            itemModel.VoucherQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity) + itemTransferredInfoMerged.Sum(ss => ss.OutwardQuantity);
                                                                                                       //itemModel.SoldQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity);//Sold
                            if (itemPhysicalInvetoryInfo.Count > 0 || itemPhysicalInvetoryInfoMerged.Count > 0)
                            { itemModel.ItemQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(ii => ii.Quantity) + itemPhysicalInvetoryInfoMerged.Sum(ii => ii.Quantity); }
                            else
                                itemModel.ItemQuantityForDayBefore = 0;
                            //itemModel.ItemQuantityForDayBefore = itemInvetoryInfo.Sum(cc => cc.InwardQuantity) - itemInvetoryInfo.Sum(cc => cc.OutwardQuantity);
                            itemModel.ItemQuantity = (itemModel.ItemPhysicalQuantityForDayBefore + itemModel.ReceivedStock) - (itemModel.SoldQuantity + itemModel.ReturnQuantity+ itemModel.VoucherQuantity);
                            itemModel.IsEditEnabled = item.IsEditEnabled;                           
                            itemModel.StrStockInHand = itemModel.ItemQuantity.ToString();
                            physicalInventoryModel.PhysicalInventoryVoucherItemList.Add(itemModel);
                        }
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

        #region [Get All Items For Internal Stock Transfer]
        /// <summary>
        /// Data Provider- Get All Items For Opening Screen
        /// </summary>
        /// <returns></returns>
        public List<ItemModel> GetAllItemsInternalStockTransfer(int itemCategoryId, int subcategoryId, DateTime voucherDt, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemModel> result = db.tbl_Item.Where(cc => (cc.ItemCategoryID == itemCategoryId || itemCategoryId == 0)
                                         && (cc.SubCategoryID == subcategoryId || subcategoryId == 0) && cc.ParentItem == 0 && cc.IsDeleted == false).ToList()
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
                          StockPointName = cc.StockPoint.StockPointName,
                          SubCategory = cc.SubCategory,
                          SubSubCategory = cc.SubSubCategory,
                          // UOM = cc.UOM,
                          UOMId = cc.UOMID ?? 0,
                          UOMCompoundId = cc.tbl_UOMMaster.UOMCompoundID ?? 0,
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
                    decimal stockInHand = 0M;
                    var itemInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.SiteId == SiteCode && cc.StockPointID == (int)StockPointEnum.Store).ToList();
                    int uomId = itemInfo.Where(cc => cc.tbl_Item.tbl_UOMMaster.UOMCompoundID == item.UOMCompoundId).Select(cc => cc.tbl_Item.tbl_UOMMaster.UOMID).FirstOrDefault();
                    int compoundId = itemInfo.Where(cc => cc.tbl_Item.tbl_UOMMaster.UOMCompoundID == item.UOMCompoundId).Select(cc => cc.tbl_Item.tbl_UOMMaster.UOMCompoundID ?? 0).FirstOrDefault();
                    string parentUOMName = db.tbl_UOMMaster.Where(cc => cc.UOMID == uomId).Select(cc => cc.UOMName).FirstOrDefault();
                    string uomName = db.tbl_UOMMaster.Where(cc => cc.UOMID == compoundId).Select(cc => cc.UOMName).FirstOrDefault();

                    DateTime CurrentdateTime = voucherDt;
                    DateTime dateTime = voucherDt.AddDays(-1);
                    var itemPhysicalInvetoryInfo = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId
                       && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                       && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();


                    /************************Return Quantity**************************************/
                    var itemPhysicalInvetoryReturn = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId
                    && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                    && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(voucherDt)).ToList();

                    /***********Purchase Info***********/
                    var itemPurchaseInvetoryInfo = db.Tbl_ItemInventory
                        .Where(
                        cc => cc.Pk_ItemId == item.Pk_ItemId
                        && cc.StockPointID == (int)StockPointEnum.Store && cc.SiteId == SiteCode
                        && ((itemCategoryId == (int)ItemCategoryEnum.Tobacco
                        || itemCategoryId == (int)ItemCategoryEnum.Lotto || itemCategoryId == (int)ItemCategoryEnum.Milk) ?
                        (cc.InvoiceDetailID != null) : (cc.InvoiceDetailID != null))
                    && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();
                    /***********Transfer Info***********/
                    var itemTransferredInfo = db.Tbl_ItemInventory
                        .Where(
                        cc => cc.Pk_ItemId == item.Pk_ItemId
                        && cc.StockPointID == (int)StockPointEnum.Store && cc.SiteId == SiteCode
                        && ((itemCategoryId == (int)ItemCategoryEnum.Tobacco
                        || itemCategoryId == (int)ItemCategoryEnum.Lotto || itemCategoryId == (int)ItemCategoryEnum.Milk) ?
                        (cc.InternalStockTransferDetailID != null || cc.InternalStockTransferDetailID != null) : (cc.InternalStockTransferDetailID != null))
                    && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(voucherDt)).ToList();
                    //************Current Day Transfer Qty **********************/
                    var itemTransferredCurrentDate = db.Tbl_ItemInventory
                       .Where(
                       cc => cc.Pk_ItemId == item.Pk_ItemId
                       && cc.StockPointID == (int)StockPointEnum.Store
                       && cc.SiteId == SiteCode
                       && ((itemCategoryId == (int)ItemCategoryEnum.Tobacco
                       || itemCategoryId == (int)ItemCategoryEnum.Lotto || itemCategoryId == (int)ItemCategoryEnum.Milk) ?
                       (cc.InternalStockTransferDetailID != null || cc.InternalStockTransferDetailID != null) : (cc.InternalStockTransferDetailID != null))
                   && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(CurrentdateTime)
                   && (cc.StockTransferVoucherDetailID == null)).ToList();
                    //***********Sale Info***********/

                    var itemSoldInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                        cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                    decimal BalanceQuantity = 0, PurchasedQuantity = 0M, TransferredQuantity = 0M;
                    if (item.ItemCategoryId == (int)ItemCategoryEnum.Lotto)
                    {
                        PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity); // Purchased
                        TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity);//Transferred Quantity
                    }
                    else
                    {
                        PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity) / item.UOMCompoundValue;// Purchased
                        TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity) / item.UOMCompoundValue;//Transferred Quantity
                    }
                    //decimal SoldQuantity = itemSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity) / item.UOMCompoundValue;//Sold

                    //stockInHand = itemPhysicalInvetoryInfo[0].Quantity; //lottoItemInfo.Sum(cc => cc.InwardQuantity) - itemInfo.Sum(cc => cc.OutwardQuantity);
                    decimal ReturnQuantity = 0, LastDayPhysicalQty = 0;
                    if (itemPhysicalInvetoryInfo.Count > 0)
                    {
                        if (item.UOMCompoundValue > 0M)
                            if (item.ItemCategoryId == (int)ItemCategoryEnum.Lotto)
                                LastDayPhysicalQty = itemPhysicalInvetoryInfo[0].Quantity;
                            else
                                LastDayPhysicalQty = itemPhysicalInvetoryInfo[0].Quantity / item.UOMCompoundValue;
                        else
                            LastDayPhysicalQty = itemPhysicalInvetoryInfo[0].Quantity;
                    }
                    if (itemPhysicalInvetoryReturn.Count > 0)
                    {
                        if (item.UOMCompoundValue > 0M)
                            if (item.ItemCategoryId == (int)ItemCategoryEnum.Lotto)
                                ReturnQuantity = itemPhysicalInvetoryReturn[0].ReturnQuantity;
                            else
                                ReturnQuantity = itemPhysicalInvetoryReturn[0].ReturnQuantity / item.UOMCompoundValue;
                        else
                            ReturnQuantity = itemPhysicalInvetoryReturn[0].ReturnQuantity;
                    }
                    //stockInHand= (itemPhysicalInvetoryInfo[0].Quantity + itemPhysicalInvetoryInfo[0].pu) - (itemModel.TransferredQuantity + itemModel.ReturnQuantity);

                    BalanceQuantity = (LastDayPhysicalQty + PurchasedQuantity) - (TransferredQuantity + ReturnQuantity);
                    if (itemTransferredCurrentDate.Count > 0)
                        item.VoucherQuantity = itemTransferredCurrentDate.Sum(tt => tt.OutwardQuantity);// / item.UOMCompoundValue;// Current day Transfer Qty
                    else
                        item.VoucherQuantity = 0;
                    if (item.ItemCategoryId == (int)ItemCategoryEnum.Lotto)
                    {
                        /************************Lotto Activation**************************************/
                        string vtDate = voucherDt.ToString("dd-MMM-yyyy");
                        var itemActivationInfo = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && (cc.StrSessionDate == vtDate) && cc.SiteId == SiteCode).ToList();
                        var TotalitemActivation = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && (cc.ActivationDate <= voucherDt) && cc.SiteId == SiteCode).ToList();
                        decimal ActivatedLotteryQuantity = itemActivationInfo.Sum(cc => cc.InwardQuantity);
                        decimal TotalActivatedLotteryQuantity = TotalitemActivation.Sum(cc => cc.InwardQuantity);
                        decimal TotalActivatedTransfredLotteryQuantity = TotalitemActivation.Sum(cc => cc.OutwardQuantity);
                        itemActivationInfo.Sum(cc => cc.InwardQuantity);
                        BalanceQuantity = (LastDayPhysicalQty + ActivatedLotteryQuantity + PurchasedQuantity) - (TransferredQuantity + ReturnQuantity);

                        var lottoItemInfo = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && cc.SiteId == SiteCode).ToList();
                        //if (itemPhysicalInvetoryInfo.Count > 0)
                        //{
                        item.UOMCompoundValue = item.UOMCompoundValue;
                        if (item.UOMCompoundValue > 0M)
                        {
                            item.ItemQuantity = TotalActivatedLotteryQuantity - TotalActivatedTransfredLotteryQuantity; //BalanceQuantity;// Convert.ToDecimal((stockInHand / item.UOMCompoundValue).ToString("0.00"));
                        }
                        else
                        {
                            item.ItemQuantity = TotalActivatedLotteryQuantity - TotalActivatedTransfredLotteryQuantity; //BalanceQuantity;
                        }
                        //}
                        //else
                        //    item.ItemQuantity = 0;
                        if (uomName != null)
                            item.StrStockInHand = item.ItemQuantity + "( " + parentUOMName + " )";// + "= " + (item.ItemQuantity * item.UOMCompoundValue).ToString("0.00") + "(" + uomName + ")";
                        else
                            item.StrStockInHand = item.ItemQuantity + "( " + parentUOMName + " )";// + "= " + (item.ItemQuantity * item.UOMCompoundValue).ToString("0.00") + "(" + parentUOMName + ")";
                    }
                    else
                    {
                        //stockInHand = itemInfo.Sum(cc => cc.InwardQuantity) - itemInfo.Sum(cc => cc.OutwardQuantity);
                        //if (itemPhysicalInvetoryInfo.Count > 0)
                        //{
                        stockInHand = BalanceQuantity; //itemPhysicalInvetoryInfo[0].Quantity;

                        item.UOMCompoundValue = item.UOMCompoundValue;
                        if (item.UOMCompoundValue > 0M)
                        {
                            item.ItemQuantity = BalanceQuantity; //Convert.ToDecimal((/*stockInHand*/BalanceQuantity / item.UOMCompoundValue).ToString("0.00"));
                        }
                        else
                        {
                            item.ItemQuantity = BalanceQuantity;// stockInHand;
                        }
                        //}
                        //else
                        //    item.ItemQuantity = 0;
                        if (uomName != null)
                            item.StrStockInHand = item.ItemQuantity + "( " + parentUOMName + " )";// + "= " + stockInHand + "(" + uomName + ")";
                        else
                            item.StrStockInHand = item.ItemQuantity + "( " + parentUOMName + " )";// + "= " + stockInHand + "(" + parentUOMName + ")";
                    }

                }
                return result;
            }
        }
        #endregion
        #region [Save Stock Transfer Voucher]
        /// <summary>
        /// Data Provider - Save Stock Transfer Voucher
        /// </summary>
        /// <param name="stockTransferModel"></param>
        /// <returns></returns>
        public int SaveInternalStockTransferVoucher(InternalStockTransferModel stockTransferModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    tbl_InternalStockTransfer stockTransferVoucher = new tbl_InternalStockTransfer();
                    tbl_InternalStockTransferDetail stockTransferVoucherDetail = new tbl_InternalStockTransferDetail();
                    Tbl_ItemInventory tbl_ItemInventory = new Tbl_ItemInventory();
                    if (stockTransferModel.InternalStockTransferID > 0)
                        stockTransferVoucher = db.tbl_InternalStockTransfer.Where(cc => cc.InternalStockTransferID == stockTransferModel.InternalStockTransferID).FirstOrDefault();
                    if (stockTransferVoucher != null)
                    {
                        //stockTransferVoucher.StockTransferVoucherNumber = stockTransferModel.StockTransferVoucherNumber;
                        stockTransferVoucher.StockTransferVoucherDate = stockTransferModel.StockTransferVoucherDate;
                        stockTransferVoucher.FromStockPointID = stockTransferModel.FromStockPointId;
                        stockTransferVoucher.ToStockPointID = stockTransferModel.ToStockPointId;
                        stockTransferVoucher.SiteIdFrom = stockTransferModel.SiteIdFrom;
                        stockTransferVoucher.SiteIdTo = stockTransferModel.SiteIdTo;
                        stockTransferVoucher.ItemCategoryID = stockTransferModel.ItemCategoryId;

                        if (stockTransferModel.InternalStockTransferID == 0)
                        {
                            stockTransferVoucher.CreatedDate = DateTime.Now;
                            stockTransferVoucher.CreatedBy = stockTransferModel.CreatedBy;
                            db.tbl_InternalStockTransfer.AddObject(stockTransferVoucher);
                        }
                        if (stockTransferModel.InternalStockTransferID > 0)
                        {
                            // Deleting Existing Records.
                            var stockTransferDtlList = db.StockTransferVoucherDetails.Where(cc => cc.StockTransferVoucherID == stockTransferModel.InternalStockTransferID).ToList();
                            foreach (var stockTransfer in stockTransferDtlList)
                            {
                                db.StockTransferVoucherDetails.DeleteObject(stockTransfer);
                                db.SaveChanges();
                            }
                        }
                        foreach (var stockTransferDetailModel in stockTransferModel.InternalStockTransferDetailModelList)
                        {
                            stockTransferVoucherDetail = new tbl_InternalStockTransferDetail();
                            stockTransferVoucherDetail.tbl_InternalStockTransfer = stockTransferVoucher;
                            stockTransferVoucherDetail.Pk_ItemID = stockTransferDetailModel.Pk_ItemId;
                            stockTransferVoucherDetail.ItemQuantity = stockTransferDetailModel.ItemQuantity;
                            db.tbl_InternalStockTransferDetail.AddObject(stockTransferVoucherDetail);
                            db.SaveChanges();

                            for (int i = 0; i < 2; i++)
                            {
                                /**************** Inward or Outward Entry in Item Inventory  ****************/
                                /*****************************************************************/
                                tbl_ItemInventory = new Tbl_ItemInventory();
                                tbl_ItemInventory.Pk_ItemId = stockTransferDetailModel.Pk_ItemId;
                                tbl_ItemInventory.tbl_InternalStockTransferDetail = stockTransferVoucherDetail;
                                tbl_ItemInventory.ReferenceDate = stockTransferModel.StockTransferVoucherDate;
                                tbl_ItemInventory.InwardQuantity = i == 0 ? 0M : stockTransferDetailModel.ItemQuantity;
                                tbl_ItemInventory.OutwardQuantity = i == 0 ? stockTransferDetailModel.ItemQuantity : 0M;
                                tbl_ItemInventory.StockPointID = 1;
                                if (i == 0)
                                {
                                    tbl_ItemInventory.SiteId = stockTransferModel.SiteIdFrom;
                                }
                                else
                                {
                                    tbl_ItemInventory.SiteId = stockTransferModel.SiteIdTo;
                                }
                                tbl_ItemInventory.IsStockTransfer = true;
                                tbl_ItemInventory.CreatedBy = 1;
                                tbl_ItemInventory.CreatedDate = DateTime.Now;
                                db.Tbl_ItemInventory.AddObject(tbl_ItemInventory);
                            }
                            db.SaveChanges();
                        }
                    }
                    return (int)ScreenMessageEnum.RecordSavedSuccessfully;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return (int)ScreenMessageEnum.SomethingWentWorng;
            }

        }

        public List<ItemModel> GetMilkItemsInternalStockTransfer(int itemCategoryId, int subcategoryId, DateTime voucherDt, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemModel> result = db.tbl_Item.Where(cc => (cc.ItemCategoryID == itemCategoryId || itemCategoryId == 0)
                                         && (cc.SubCategoryID == subcategoryId || subcategoryId == 0) && cc.IsDeleted == false).ToList()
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
                          StockPointName = cc.StockPoint.StockPointName,
                          SubCategory = cc.SubCategory,
                          SubSubCategory = cc.SubSubCategory,
                          // UOM = cc.UOM,
                          UOMId = cc.UOMID ?? 0,
                          UOMCompoundId = cc.tbl_UOMMaster.UOMCompoundID ?? 0,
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
                    decimal stockInHand = 0M;
                    var itemInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.SiteId == SiteCode && cc.StockPointID == (int)StockPointEnum.FrontOffice).ToList();
                    int uomId = itemInfo.Where(cc => cc.tbl_Item.tbl_UOMMaster.UOMCompoundID == item.UOMCompoundId).Select(cc => cc.tbl_Item.tbl_UOMMaster.UOMID).FirstOrDefault();
                    int compoundId = itemInfo.Where(cc => cc.tbl_Item.tbl_UOMMaster.UOMCompoundID == item.UOMCompoundId).Select(cc => cc.tbl_Item.tbl_UOMMaster.UOMCompoundID ?? 0).FirstOrDefault();
                    string parentUOMName = db.tbl_UOMMaster.Where(cc => cc.UOMID == uomId).Select(cc => cc.UOMName).FirstOrDefault();
                    string uomName = db.tbl_UOMMaster.Where(cc => cc.UOMID == compoundId).Select(cc => cc.UOMName).FirstOrDefault();

                    DateTime CurrentdateTime = voucherDt;
                    DateTime dateTime = voucherDt.AddDays(-1);
                    var itemPhysicalInvetoryInfo = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId
                       && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.FrontOffice && ii.tbl_PhysicalInventory.SiteId == SiteCode
                       && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();


                    /************************Return Quantity**************************************/
                    var itemPhysicalInvetoryReturn = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId
                    && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.FrontOffice && ii.tbl_PhysicalInventory.SiteId == SiteCode
                    && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(voucherDt)).ToList();

                    /***********Purchase Info***********/
                    var itemPurchaseInvetoryInfo = db.Tbl_ItemInventory
                        .Where(
                        cc => cc.Pk_ItemId == item.Pk_ItemId
                        && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode
                        && ((itemCategoryId == (int)ItemCategoryEnum.Tobacco
                        || itemCategoryId == (int)ItemCategoryEnum.Lotto || itemCategoryId == (int)ItemCategoryEnum.Milk || itemCategoryId == (int)ItemCategoryEnum.Other) ?
                        (cc.InvoiceDetailID != null) : (cc.InvoiceDetailID != null))
                    && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();
                    /***********Transfer Info***********/
                    var itemTransferredInfo = db.Tbl_ItemInventory
                        .Where(
                        cc => cc.Pk_ItemId == item.Pk_ItemId
                        && cc.StockPointID == (int)StockPointEnum.Store && cc.SiteId == SiteCode
                        && ((itemCategoryId == (int)ItemCategoryEnum.Tobacco
                        || itemCategoryId == (int)ItemCategoryEnum.Lotto || itemCategoryId == (int)ItemCategoryEnum.Milk || itemCategoryId == (int)ItemCategoryEnum.Other) ?
                        (cc.InternalStockTransferDetailID != null || cc.InternalStockTransferDetailID != null) : (cc.InternalStockTransferDetailID != null))
                    && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(voucherDt)).ToList();
                    //************Current Day Transfer Qty **********************/
                    var itemTransferredCurrentDate = db.Tbl_ItemInventory
                       .Where(
                       cc => cc.Pk_ItemId == item.Pk_ItemId
                       && cc.StockPointID == (int)StockPointEnum.Store
                       && cc.SiteId == SiteCode
                       && ((itemCategoryId == (int)ItemCategoryEnum.Tobacco
                       || itemCategoryId == (int)ItemCategoryEnum.Lotto || itemCategoryId == (int)ItemCategoryEnum.Milk || itemCategoryId == (int)ItemCategoryEnum.Other) ?
                       (cc.InternalStockTransferDetailID != null || cc.InternalStockTransferDetailID != null) : (cc.InternalStockTransferDetailID != null))
                   && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(CurrentdateTime)
                   && (cc.StockTransferVoucherDetailID == null)).ToList();
                    //***********Sale Info***********/

                    var itemSoldInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                        cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                    decimal BalanceQuantity = 0, PurchasedQuantity = 0M, TransferredQuantity = 0M;
                    if (item.ItemCategoryId == (int)ItemCategoryEnum.Lotto)
                    {
                        PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity); // Purchased
                        TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity);//Transferred Quantity
                    }
                    else
                    {
                        PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity) / item.UOMCompoundValue;// Purchased
                        TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity) / item.UOMCompoundValue;//Transferred Quantity
                    }

                    decimal ReturnQuantity = 0, LastDayPhysicalQty = 0;
                    if (itemPhysicalInvetoryInfo.Count > 0)
                    {
                        if (item.UOMCompoundValue > 0M)
                            if (item.ItemCategoryId == (int)ItemCategoryEnum.Lotto)
                                LastDayPhysicalQty = itemPhysicalInvetoryInfo[0].Quantity;
                            else
                                LastDayPhysicalQty = itemPhysicalInvetoryInfo[0].Quantity / item.UOMCompoundValue;
                        else
                            LastDayPhysicalQty = itemPhysicalInvetoryInfo[0].Quantity;
                    }
                    if (itemPhysicalInvetoryReturn.Count > 0)
                    {
                        if (item.UOMCompoundValue > 0M)
                            if (item.ItemCategoryId == (int)ItemCategoryEnum.Lotto)
                                ReturnQuantity = itemPhysicalInvetoryReturn[0].ReturnQuantity;
                            else
                                ReturnQuantity = itemPhysicalInvetoryReturn[0].ReturnQuantity / item.UOMCompoundValue;
                        else
                            ReturnQuantity = itemPhysicalInvetoryReturn[0].ReturnQuantity;
                    }
                    //stockInHand= (itemPhysicalInvetoryInfo[0].Quantity + itemPhysicalInvetoryInfo[0].pu) - (itemModel.TransferredQuantity + itemModel.ReturnQuantity);
                    if (itemTransferredCurrentDate.Count > 0)
                        item.VoucherQuantity = itemTransferredCurrentDate.Sum(tt => tt.OutwardQuantity);// / item.UOMCompoundValue;// Current day Transfer Qty
                    else
                        item.VoucherQuantity = 0;
                    decimal ReceivedQty = 0M;
                    if (itemTransferredInfo.Count > 0)
                        ReceivedQty = itemTransferredInfo.Sum(tt => tt.InwardQuantity);// Received From Other Site in current date
                    BalanceQuantity = (LastDayPhysicalQty + PurchasedQuantity+ ReceivedQty) - (TransferredQuantity + ReturnQuantity);

                    stockInHand = BalanceQuantity; //itemPhysicalInvetoryInfo[0].Quantity;

                    item.UOMCompoundValue = item.UOMCompoundValue;
                    if (item.UOMCompoundValue > 0M)
                    {
                        item.ItemQuantity = BalanceQuantity; //Convert.ToDecimal((/*stockInHand*/BalanceQuantity / item.UOMCompoundValue).ToString("0.00"));
                    }
                    else
                    {
                        item.ItemQuantity = BalanceQuantity;// stockInHand;
                    }
                    if (uomName != null)
                        item.StrStockInHand = item.ItemQuantity + "( " + parentUOMName + " )";// + "= " + stockInHand + "(" + uomName + ")";
                    else
                        item.StrStockInHand = item.ItemQuantity + "( " + parentUOMName + " )";// + "= " + stockInHand + "(" + parentUOMName + ")";
                }
                return result;
            }
        }
        #endregion
    }
}
