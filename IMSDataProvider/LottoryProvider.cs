using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Data.Objects;
using System.Linq;
using System.Data;
using PayrollDataAccess;

namespace IMSDataProvider
{
    public class LottoryProvider
    {
        // Lotto physical inventory merge: source item rolls up into target item (see IMSCommon.LottoPhysicalInventoryMerge)
        private static bool IsLottoPhysicalInventoryMergeSource(decimal pkItemId)
        {
            return LottoPhysicalInventoryMerge.IsMergeSource(pkItemId);
        }

        public static bool ShouldDisplayLottoPhysicalInventoryItem(decimal pkItemId)
        {
            return LottoPhysicalInventoryMerge.ShouldDisplayItem(pkItemId);
        }

        private static decimal? GetLottoPhysicalInventoryMergeSource(decimal targetPkItemId)
        {
            return LottoPhysicalInventoryMerge.GetMergeSource(targetPkItemId);
        }

        private static decimal GetItemSoldQty(DateTime voucherDt, decimal pkItemId, string siteCode)
        {
            string sql = "EXEC [dbo].[usp_GetItemSoldQty] '" + voucherDt.ToString("yyyy-MM-dd") + "','" + pkItemId + "','" + siteCode + "'";
            DataTable dt = ERPDAL.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
                return Convert.ToDecimal(dt.Rows[0]["Quantity"]);
            return 0;
        }

        #region [Get All Items For Lotto Activation]
        /// <summary>
        /// Data Provider- Get All Items For Lotto Activation
        /// </summary>
        /// <returns></returns>
        //public List<ItemModel> GetAllItemsForLottoActivation(DateTime voucherDt, string SiteCode)
        //{
        //    using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
        //    {
        //        List<ItemModel> itemList = new List<ItemModel>();
        //        List<ItemModel> result = db.tbl_Item.Where(cc => cc.ItemCategoryID == (int)ItemCategoryEnum.Lotto
        //                                                  && cc.SubCategoryID != 20).ToList()
        //              .Select(cc => new ItemModel
        //              {
        //                  Pk_ItemId = cc.Pk_ItemId,
        //                  Item = cc.Item,
        //                  ItemDescript = cc.ItemDescript,
        //                  ItemId = cc.ItemId,
        //                  Brand = cc.Brand,
        //                  ItemCategoryId = cc.ItemCategoryID,
        //                  Category = cc.Category,
        //                  CreatedDate = cc.CreatedDate,
        //                  Discount = cc.Discount ?? 0,
        //                  PackSize = cc.PackSize,
        //                  SubCategoryId = cc.SubCategoryID ?? 0,
        //                  SubSubCategoryId = cc.SubSubCategoryId ?? 0,
        //                  PurchasePricePerPack = cc.PurchasePricePerPack ?? 0,
        //                  PurchasePricePerUOM = cc.PurchasePricePerUOM ?? 0,
        //                  SalePrice = cc.SalePrice ?? 0,
        //                  SalePricePerUOM = cc.SalePricePerUOM ?? 0,
        //                  SiteId = cc.SiteId,
        //                  StockPointId = cc.StockPointID ?? 0,
        //                  StockPointName = cc.StockPoint.StockPointName,
        //                  SubCategory = cc.SubCategory,
        //                  SubSubCategory = cc.SubSubCategory,
        //                  // UOM = cc.UOM,
        //                  UOMId = cc.UOMID ?? 0,
        //                  UOMCompoundId = cc.tbl_UOMMaster.UOMCompoundID ?? 0,
        //                  UOMCompoundValue = cc.tbl_UOMMaster.UOMCompoundValue ?? 0M,
        //                  UOMValue = "one " + cc.tbl_UOMMaster.UOMName + " = " + cc.tbl_UOMMaster.UOMCompoundValue,
        //                  UOMName = cc.tbl_UOMMaster.UOMName,
        //                  VendorId = cc.VendorId,
        //                  Volume = cc.Volume ?? 0,
        //                  PriceMasterId = cc.PriceMasters.Select(pp => pp.PriceMasterID).FirstOrDefault(),

        //              }).ToList();

        //        foreach (var item in result)
        //        {
        //            // Getting Item Quantity
        //            var itemInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.Store && EntityFunctions.TruncateTime(cc.ReferenceDate) <= EntityFunctions.TruncateTime(voucherDt) && cc.InvoiceDetailID != null && cc.SiteId==SiteCode).ToList();
        //            //var itemActivationInfo = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && EntityFunctions.TruncateTime(Convert.ToDateTime(cc.StrSessionDate)) <= EntityFunctions.TruncateTime(voucherDt)).ToList();
        //            DataTable dt = ERPDAL.ShowResult.FetchDataTable("EXEC usp_GetLotoActvatedQty '" + item.Pk_ItemId + "','" + voucherDt.ToString("yyyy-MM-dd") + "','"+ SiteCode + "'");
        //            DataTable dtCurrent = ERPDAL.ShowResult.FetchDataTable("EXEC usp_GetLotoActvatedQtyCurrentDate '" + item.Pk_ItemId + "','" + voucherDt.ToString("yyyy-MM-dd") + "','"+ SiteCode + "'");

        //            /***********Purchase Info***********/
        //            var itemPurchaseInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.InvoiceDetailID != null
        //                                           && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(voucherDt) && cc.SiteId==SiteCode).ToList();

        //            int uomId = itemInfo.Where(cc => cc.tbl_Item.tbl_UOMMaster.UOMCompoundID == item.UOMCompoundId).Select(cc => cc.tbl_Item.tbl_UOMMaster.UOMID).FirstOrDefault();
        //            int compoundId = itemInfo.Where(cc => cc.tbl_Item.tbl_UOMMaster.UOMCompoundID == item.UOMCompoundId).Select(cc => cc.tbl_Item.tbl_UOMMaster.UOMCompoundID ?? 0).FirstOrDefault();
        //            string parentUOMName = db.tbl_UOMMaster.Where(cc => cc.UOMID == uomId).Select(cc => cc.UOMName).FirstOrDefault();
        //            string uomName = db.tbl_UOMMaster.Where(cc => cc.UOMID == compoundId).Select(cc => cc.UOMName).FirstOrDefault();
        //            decimal stockInHand = 0M;
        //            stockInHand = itemInfo.Sum(cc => cc.InwardQuantity) - itemInfo.Sum(cc => cc.OutwardQuantity);
        //            item.UOMCompoundValue = item.UOMCompoundValue;
        //            //item.ItemQuantity = stockInHand;
        //            decimal itemQty = 0M;
        //            if (dt.Rows.Count > 0)
        //            {
        //                item.TransferredQuantity = Convert.ToDecimal(dt.Rows[0]["InwardQuantity"]); //itemActivationInfo.Sum(cc => cc.InwardQuantity);
        //                itemQty = itemInfo.Sum(cc => cc.InwardQuantity) - (Convert.ToDecimal(dt.Rows[0]["InwardQuantity"]));// itemActivationInfo.Sum(cc => cc.InwardQuantity);
        //            }
        //            if (item.UOMCompoundValue > 0M)
        //            {
        //                item.ItemQuantity = decimal.Round((itemQty / item.UOMCompoundValue), 0, MidpointRounding.AwayFromZero);
        //            }
        //            else
        //            {
        //                item.ItemQuantity = decimal.Round(itemQty, 0, MidpointRounding.AwayFromZero);
        //            }
        //            //item.ItemQuantity = itemQty;
        //            item.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity) / item.UOMCompoundValue;// Purchased
        //            decimal PurchaseQty = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity);
        //            //itemQty = itemQty + PurchaseQty;// Converted Stock in Hand
        //            //item.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity);// Purchased
        //            if (uomName != null)
        //                item.StrStockInHand = item.ItemQuantity + "( " + parentUOMName + " )" + "= " + itemQty + "(" + uomName + ")";
        //            else
        //                item.StrStockInHand = item.ItemQuantity + "( " + parentUOMName + " )" + "= " + itemQty + "(" + parentUOMName + ")";
        //            if (dtCurrent.Rows.Count > 0)
        //            {
        //                if (item.UOMCompoundValue > 0M)
        //                {
        //                    item.CurrentQty = decimal.Round(Convert.ToDecimal(dtCurrent.Rows[0]["InwardQuantity"].ToString()) / item.UOMCompoundValue, 2, MidpointRounding.AwayFromZero);
        //                }
        //                else
        //                {
        //                    item.CurrentQty = decimal.Round(Convert.ToDecimal(dtCurrent.Rows[0]["InwardQuantity"].ToString()), 2, MidpointRounding.AwayFromZero);
        //                }
        //            }
        //            itemList.Add(item);
        //        }
        //        return itemList;
        //    }
        //}
        public List<ItemModel> GetAllItemsForLottoActivation(DateTime voucherDt, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemModel> itemList = new List<ItemModel>();
                List<ItemModel> result = db.tbl_Item.Where(cc => cc.ItemCategoryID == (int)ItemCategoryEnum.Lotto
                                                          && cc.SubCategoryID != 20 && cc.ParentItem == 0 && cc.IsDeleted == false).ToList()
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
                    var itemInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId
                    && cc.StockPointID == (int)StockPointEnum.Store
                    && EntityFunctions.TruncateTime(cc.ReferenceDate) <= EntityFunctions.TruncateTime(voucherDt)
                    && cc.InvoiceDetailID != null && cc.SiteId == SiteCode).ToList();
                    //var itemActivationInfo = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && EntityFunctions.TruncateTime(Convert.ToDateTime(cc.StrSessionDate)) <= EntityFunctions.TruncateTime(voucherDt)).ToList();
                    DataTable dt = ERPDAL.ShowResult.FetchDataTable("EXEC usp_GetLotoActvatedQty '" + item.Pk_ItemId + "','" + (voucherDt).ToString("yyyy-MM-dd") + "','" + SiteCode + "'");
                    DataTable dtCurrent = ERPDAL.ShowResult.FetchDataTable("EXEC usp_GetLotoActvatedQtyCurrentDate '" + item.Pk_ItemId + "','" + (voucherDt).ToString("yyyy-MM-dd") + "','" + SiteCode + "'");

                    /***********Purchase Info***********/
                    var itemPurchaseInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.InvoiceDetailID != null
                                                   && EntityFunctions.TruncateTime(cc.ReferenceDate) == EntityFunctions.TruncateTime(voucherDt) && cc.SiteId == SiteCode).ToList();
                    // Lotto Return Non Activated  Qty
                    var LottoNonActivatedReturnQty = db.Tbl_LottoReturn.Where(cc => cc.Pk_ItemID == item.Pk_ItemId
                    && EntityFunctions.TruncateTime(cc.ReturnDate) <= EntityFunctions.TruncateTime(voucherDt)
                    && cc.SiteId == SiteCode).ToList();

                    var TodayLottoNonActivatedReturnQty = db.Tbl_LottoReturn.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && EntityFunctions.TruncateTime(cc.ReturnDate) == EntityFunctions.TruncateTime(voucherDt) && cc.SiteId == SiteCode).ToList();


                    int uomId = itemInfo.Where(cc => cc.tbl_Item.tbl_UOMMaster.UOMCompoundID == item.UOMCompoundId).Select(cc => cc.tbl_Item.tbl_UOMMaster.UOMID).FirstOrDefault();
                    int compoundId = itemInfo.Where(cc => cc.tbl_Item.tbl_UOMMaster.UOMCompoundID == item.UOMCompoundId).Select(cc => cc.tbl_Item.tbl_UOMMaster.UOMCompoundID ?? 0).FirstOrDefault();
                    string parentUOMName = db.tbl_UOMMaster.Where(cc => cc.UOMID == uomId).Select(cc => cc.UOMName).FirstOrDefault();
                    string uomName = db.tbl_UOMMaster.Where(cc => cc.UOMID == compoundId).Select(cc => cc.UOMName).FirstOrDefault();
                    decimal stockInHand = 0M;
                    stockInHand = itemInfo.Sum(cc => cc.InwardQuantity) - itemInfo.Sum(cc => cc.OutwardQuantity);
                    item.UOMCompoundValue = item.UOMCompoundValue;
                    //item.ItemQuantity = stockInHand;
                    decimal itemQty = 0M, TotalNonAtivatedQty = 0M;
                    if (dt.Rows.Count > 0)
                    {
                        item.TransferredQuantity = Convert.ToDecimal(dt.Rows[0]["InwardQuantity"]); //itemActivationInfo.Sum(cc => cc.InwardQuantity);
                        itemQty = itemInfo.Sum(cc => cc.InwardQuantity) - (Convert.ToDecimal(dt.Rows[0]["InwardQuantity"]));// itemActivationInfo.Sum(cc => cc.InwardQuantity);
                    }
                    if (item.UOMCompoundValue > 0M)
                    {
                        TotalNonAtivatedQty = LottoNonActivatedReturnQty.Sum(tt => tt.OutwardQuantity) / item.UOMCompoundValue;
                        item.ReturnQuantity = TodayLottoNonActivatedReturnQty.Sum(rr => rr.OutwardQuantity) / item.UOMCompoundValue;
                        item.ItemQuantity = decimal.Round((itemQty / item.UOMCompoundValue), 0, MidpointRounding.AwayFromZero) - TotalNonAtivatedQty;
                    }
                    else
                    {
                        item.ReturnQuantity = TodayLottoNonActivatedReturnQty.Sum(rr => rr.OutwardQuantity);
                        TotalNonAtivatedQty = LottoNonActivatedReturnQty.Sum(tt => tt.OutwardQuantity);
                        item.ItemQuantity = decimal.Round(itemQty, 0, MidpointRounding.AwayFromZero) - TotalNonAtivatedQty;
                    }
                    //item.ItemQuantity = itemQty;
                    item.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity) / item.UOMCompoundValue;// Purchased
                    decimal PurchaseQty = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity);
                    //itemQty = itemQty + PurchaseQty;// Converted Stock in Hand
                    //item.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity);// Purchased
                    if (uomName != null)
                        item.StrStockInHand = item.ItemQuantity + "( " + parentUOMName + " )" + "= " + itemQty + "(" + uomName + ")";
                    else
                        item.StrStockInHand = item.ItemQuantity + "( " + parentUOMName + " )" + "= " + itemQty + "(" + parentUOMName + ")";
                    if (dtCurrent.Rows.Count > 0)
                    {
                        if (item.UOMCompoundValue > 0M)
                        {
                            item.CurrentQty = decimal.Round(Convert.ToDecimal(dtCurrent.Rows[0]["InwardQuantity"].ToString()) / item.UOMCompoundValue, 2, MidpointRounding.AwayFromZero);
                        }
                        else
                        {
                            item.CurrentQty = decimal.Round(Convert.ToDecimal(dtCurrent.Rows[0]["InwardQuantity"].ToString()), 2, MidpointRounding.AwayFromZero);
                        }
                    }
                    itemList.Add(item);
                }
                return itemList;
            }
        }
        #endregion

        #region[Save Lottory Activation Quantity]
        /// <summary>
        /// Data Provider- Save Lottory Activation Quantity
        /// </summary>
        /// <param name="lstLottoActivationModel"></param>
        /// <param name="sessionDate"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        public int SaveLottoryActivationQuantity(List<LottoryActivationModel> lstLottoActivationModel, string sessionDate, string siteId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {

                    foreach (var item in lstLottoActivationModel)
                    {
                        Tbl_LottoActivation lottoActivation = new Tbl_LottoActivation();
                        lottoActivation.Pk_ItemID = item.Pk_ItemId;
                        lottoActivation.InwardQuantity = item.InwardQuantity;
                        lottoActivation.OutwardQuantity = 0;
                        lottoActivation.SiteId = siteId;
                        lottoActivation.StrSessionDate = sessionDate;
                        lottoActivation.ActivationDate = item.ActivationDate;
                        lottoActivation.CreatedBy = item.CreatedBy;
                        lottoActivation.EmployeeId = item.EmployeeId;
                        lottoActivation.App1 = "EMP00005";
                        db.Tbl_LottoActivation.AddObject(lottoActivation);
                    }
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
        public int SaveLottoryReturnQuantity(List<LottoryReturnModel> lstLottoReturnModel, string sessionDate, string siteId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {

                    foreach (var item in lstLottoReturnModel)
                    {
                        Tbl_LottoReturn lottoActivation = new Tbl_LottoReturn();
                        lottoActivation.Pk_ItemID = item.Pk_ItemId;
                        lottoActivation.InwardQuantity = item.InwardQuantity;
                        lottoActivation.OutwardQuantity = item.OutwardQuantity;
                        lottoActivation.SiteId = siteId;
                        lottoActivation.StrSessionDate = sessionDate;
                        lottoActivation.ReturnDate = item.ReturnDate;
                        lottoActivation.CreatedBy = item.CreatedBy;
                        lottoActivation.EmployeeId = item.EmployeeId;
                        lottoActivation.App1 = "EMP00005";
                        db.Tbl_LottoReturn.AddObject(lottoActivation);
                    }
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

        #region [Get Physical Inventory Voucher By Item Category]
        /// <summary>
        /// Data Provider - Get Physical Inventory Voucher By Item Category
        /// </summary>
        /// <param name="voucherDt"></param>
        /// <param name="itemCategory"></param>
        /// <returns></returns>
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
                        if (!IsLottoPhysicalInventoryMergeSource(item.Pk_ItemId))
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
                            DateTime dateTime1 = voucherDt.AddDays(-2);
                            decimal? mergeSourceItemId = GetLottoPhysicalInventoryMergeSource(item.Pk_ItemId);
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

                            var itemPhysicalInvetoryInfo1Merged = mergeSourceItemId.HasValue
                                ? db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == mergeSourceItemId.Value
                                         && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.FrontOffice && ii.tbl_PhysicalInventory.SiteId == SiteCode
                                   && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) <= EntityFunctions.TruncateTime(dateTime1)).ToList()
                                : new List<Tbl_PhysicalInventoryDetail>();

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

                            itemModel.SoldQuantity = GetItemSoldQty(voucherDt, itemModel.Pk_ItemId, SiteCode);
                            if (mergeSourceItemId.HasValue)
                                itemModel.SoldQuantity += GetItemSoldQty(voucherDt, mergeSourceItemId.Value, SiteCode);

                            itemModel.ItemPhysicalQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(ii => ii.Quantity) + itemPhysicalInvetoryInfoMerged.Sum(ii => ii.Quantity);
                            itemModel.ReceivedStock = itemTransferredInfo.Sum(ss => ss.InwardQuantity) + itemTransferredInfoMerged.Sum(ss => ss.InwardQuantity);
                            itemModel.TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity) + itemTransferredInfoMerged.Sum(ss => ss.OutwardQuantity);
                            if (itemPhysicalInvetoryInfo.Count > 0 || itemPhysicalInvetoryInfoMerged.Count > 0)
                                itemModel.ItemQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(pp => pp.Quantity) + itemPhysicalInvetoryInfoMerged.Sum(pp => pp.Quantity);
                            else
                                itemModel.ItemQuantityForDayBefore = 0;
                            itemModel.BalanceQuantity = (itemModel.ItemPhysicalQuantityForDayBefore + itemModel.ReceivedStock) - (itemModel.SoldQuantity + itemModel.ReturnQuantity+ itemModel.TransferredQuantity);
                            itemModel.ItemDifferenceQuantityForDayBefore = Math.Abs(itemModel.VoucherQuantity - itemModel.BalanceQuantity);
                            itemModel.IsEditEnabled = item.IsEditEnabled;
                            itemModel.Difference1 = itemPhysicalInvetoryInfo.Sum(ii => ii.DifferenceQuantity) + itemPhysicalInvetoryInfoMerged.Sum(ii => ii.DifferenceQuantity);
                            itemModel.Difference2 = itemPhysicalInvetoryInfo1.Sum(ii => ii.DifferenceQuantity) + itemPhysicalInvetoryInfo1Merged.Sum(ii => ii.DifferenceQuantity);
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

        public List<StockTransferModel> GetLottoTransferredItemsDetail(string voucherDt, String SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                var itemList = db.tbl_Item.Where(ii => ii.ItemCategoryID == (int)ItemCategoryEnum.Lotto && ii.IsDeleted == false).ToList();
                List<StockTransferModel> finalList = new List<StockTransferModel>();
                foreach (var item in itemList)
                {
                    StockTransferModel model = new StockTransferModel();
                    var result = db.StockTransferVoucherDetails.Where(cc => cc.StockTransferVoucher.SessionEntryDate == voucherDt
                    && cc.Pk_ItemID == item.Pk_ItemId && cc.StockTransferVoucher.SiteId == SiteCode).ToList();
                    foreach (var item1 in result)
                    {
                        model.ItemName = item1.tbl_Item.Item;
                        model.UOMId = item1.tbl_Item.UOMID ?? 0;
                        model.CompoundId = item1.tbl_Item.tbl_UOMMaster.UOMCompoundID ?? 0;
                        model.CompundValue = item1.tbl_Item.tbl_UOMMaster.UOMCompoundValue ?? 1M;
                    }
                    if (model.CompundValue > 0M)
                    {
                        string ItemQty = "0.00";
                        ItemQty = (result.Sum(cc => cc.ItemQuantity) / model.CompundValue).ToString("0.00");
                        model.ItemQuantity = Convert.ToDecimal(ItemQty);
                    }
                    model.Total = result.Sum(cc => cc.ItemQuantity);
                    if (model.Total > 0)
                        finalList.Add(model);
                }

                return finalList;
            }
        }

        #region [Get Physical Inventory Voucher By Item Category]
        /// <summary>
        /// Data Provider - Get Physical Inventory Voucher By Item Category
        /// </summary>
        /// <param name="voucherDt"></param>
        /// <param name="itemCategory"></param>
        /// <returns></returns>
        public PhysicalInventoryModel GetLottoBackOffPhysicalInventoryVoucher1(DateTime voucherDt, int categoryId, string SiteCode)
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
                        string vtDate = voucherDt.ToString("dd-MMM-yyyy");
                        var itemActivationInfo = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && cc.SiteId == SiteCode && (cc.StrSessionDate == vtDate)).ToList();
                        var itemPhysicalInvetoryInfo = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId
                        && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                        && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();

                        //item.IsEditEnabled = !db.Tbl_PhysicalInventoryDetail.Any(ii => ii.Pk_ItemId == item.Pk_ItemId
                        //&& ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store
                        //&& EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(voucherDt));
                        item.IsEditEnabled = true;
                        //Last Day Inventory Detail
                        var itemInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.Store && cc.SiteId == SiteCode &&
                        EntityFunctions.TruncateTime(cc.ReferenceDate) <= EntityFunctions.TruncateTime(dateTime)).ToList();
                        var itemInvetoryInfo1 = db.Tbl_ItemInventory.Where(cc => !cc.IsSetteled && cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.Store && cc.SiteId == SiteCode &&
                       EntityFunctions.TruncateTime(cc.OpeningDate) <= EntityFunctions.TruncateTime(voucherDt)).ToList();
                        var itemPurchaseInvetoryInfo = db.Tbl_ItemInventory
                            .Where(
                            cc => cc.Pk_ItemId == item.Pk_ItemId
                            && cc.StockPointID == (int)StockPointEnum.Store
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
                        var itemSoldInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                        cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();
                        itemModel.ItemPhysicalQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(ii => ii.Quantity);
                        itemModel.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity);// Purchased
                        itemModel.TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity);//Transferred Quantity
                        itemModel.SoldQuantity = itemSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity);//Sold
                                                                                                    //if (itemInvetoryInfo.Count > 0)
                        if (itemPhysicalInvetoryInfo.Count > 0)
                            itemModel.ItemQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(pp => pp.Quantity); //itemInvetoryInfo.Sum(cc => cc.InwardQuantity) - itemInvetoryInfo.Sum(cc => cc.OutwardQuantity);
                        else
                            itemModel.ItemQuantityForDayBefore = 0;
                        //else
                        //{
                        //    itemModel.ItemQuantityForDayBefore = itemInvetoryInfo1.Sum(cc => cc.InwardQuantity) - itemInvetoryInfo1.Sum(cc => cc.OutwardQuantity);
                        //}
                        itemModel.ActivatedLotteryQuantity = itemActivationInfo.Sum(cc => cc.InwardQuantity);
                        itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.ActivatedLotteryQuantity) - (itemModel.TransferredQuantity + itemModel.ReturnQuantity);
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
        public PhysicalInventoryModel GetLottoBackOffPhysicalInventoryVoucher(DateTime voucherDt, int categoryId, string SiteCode)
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
                        string vtDate = voucherDt.ToString("dd-MMM-yyyy");
                        if (item.Pk_ItemId == 30)
                        {
                            var itemActivationInfo = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && cc.SiteId == SiteCode && (cc.StrSessionDate == vtDate)).ToList();
                            var itemActivationInfo1 = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId - 1 && cc.SiteId == SiteCode && (cc.StrSessionDate == vtDate)).ToList();
                            var itemPhysicalInvetoryInfo = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId
                            && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                            && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();

                            var itemPhysicalInvetoryInfo1 = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId - 1
                           && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                           && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();

                            item.IsEditEnabled = true;
                            var itemPurchaseInvetoryInfo = db.Tbl_ItemInventory
                                .Where(
                                cc => cc.Pk_ItemId == item.Pk_ItemId
                                && cc.StockPointID == (int)StockPointEnum.Store
                                && cc.SiteId == SiteCode
                                && ((categoryId == (int)ItemCategoryEnum.Tobacco
                                || categoryId == (int)ItemCategoryEnum.Lotto) ?
                                (cc.InvoiceDetailID != null) : (cc.InvoiceDetailID != null))
                            && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                            var itemPurchaseInvetoryInfo1 = db.Tbl_ItemInventory
                                .Where(
                                cc => cc.Pk_ItemId == item.Pk_ItemId - 1
                                && cc.StockPointID == (int)StockPointEnum.Store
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

                            var itemTransferredInfo1 = db.Tbl_ItemInventory
                                .Where(
                                cc => cc.Pk_ItemId == item.Pk_ItemId - 1
                                && cc.StockPointID == (int)StockPointEnum.Store
                                && cc.SiteId == SiteCode
                                && ((categoryId == (int)ItemCategoryEnum.Tobacco
                                || categoryId == (int)ItemCategoryEnum.Lotto) ?
                                (cc.StockTransferVoucherDetailID != null || cc.StockTransferVoucherDetailID != null) : (cc.StockTransferVoucherDetailID != null))
                            && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                            // Sold Quantity Of EOD
                            var itemSoldInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                            cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                            var itemSoldInvetoryInfo1 = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId - 1 && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                           cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                            itemModel.ItemPhysicalQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(ii => ii.Quantity) + itemPhysicalInvetoryInfo1.Sum(ii => ii.Quantity);
                            itemModel.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity) + itemPurchaseInvetoryInfo1.Sum(pp => pp.InwardQuantity);// Purchased
                            itemModel.TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity) + itemTransferredInfo1.Sum(ss => ss.OutwardQuantity);//Transferred Quantity
                            itemModel.ReceivedStock = itemTransferredInfo.Sum(ss => ss.InwardQuantity) + itemTransferredInfo1.Sum(ss => ss.InwardQuantity); ;//Received Quantity
                            itemModel.SoldQuantity = itemSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity) + itemSoldInvetoryInfo1.Sum(ss => ss.OutwardQuantity);//Sold
                                                                                                                                                              //if (itemInvetoryInfo.Count > 0)
                            if (itemPhysicalInvetoryInfo.Count > 0 || itemPhysicalInvetoryInfo1.Count > 0)
                                itemModel.ItemQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(pp => pp.Quantity) + itemPhysicalInvetoryInfo1.Sum(pp => pp.Quantity); //itemInvetoryInfo.Sum(cc => cc.InwardQuantity) - itemInvetoryInfo.Sum(cc => cc.OutwardQuantity);
                            else
                                itemModel.ItemQuantityForDayBefore = 0;
                            itemModel.ActivatedLotteryQuantity = itemActivationInfo.Sum(cc => cc.InwardQuantity) + itemActivationInfo1.Sum(cc => cc.InwardQuantity);
                            itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.ActivatedLotteryQuantity+ itemModel.ReceivedStock) - (itemModel.TransferredQuantity + itemModel.ReturnQuantity);
                            itemModel.ItemDifferenceQuantityForDayBefore = Math.Abs(itemModel.VoucherQuantity - itemModel.BalanceQuantity);
                            itemModel.IsEditEnabled = item.IsEditEnabled;
                        }
                        else if (item.Pk_ItemId == 26)
                        {
                            const decimal mergeSourceItemId = 351;
                            var itemActivationInfo = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && cc.SiteId == SiteCode && (cc.StrSessionDate == vtDate)).ToList();
                            var itemActivationInfo1 = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == mergeSourceItemId && cc.SiteId == SiteCode && (cc.StrSessionDate == vtDate)).ToList();
                            var itemPhysicalInvetoryInfo = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId
                            && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                            && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();

                            var itemPhysicalInvetoryInfo1 = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == mergeSourceItemId
                           && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                           && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();

                            item.IsEditEnabled = true;
                            var itemPurchaseInvetoryInfo = db.Tbl_ItemInventory
                                .Where(
                                cc => cc.Pk_ItemId == item.Pk_ItemId
                                && cc.StockPointID == (int)StockPointEnum.Store
                                && cc.SiteId == SiteCode
                                && ((categoryId == (int)ItemCategoryEnum.Tobacco
                                || categoryId == (int)ItemCategoryEnum.Lotto) ?
                                (cc.InvoiceDetailID != null) : (cc.InvoiceDetailID != null))
                            && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                            var itemPurchaseInvetoryInfo1 = db.Tbl_ItemInventory
                                .Where(
                                cc => cc.Pk_ItemId == mergeSourceItemId
                                && cc.StockPointID == (int)StockPointEnum.Store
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

                            var itemTransferredInfo1 = db.Tbl_ItemInventory
                                .Where(
                                cc => cc.Pk_ItemId == mergeSourceItemId
                                && cc.StockPointID == (int)StockPointEnum.Store
                                && cc.SiteId == SiteCode
                                && ((categoryId == (int)ItemCategoryEnum.Tobacco
                                || categoryId == (int)ItemCategoryEnum.Lotto) ?
                                (cc.StockTransferVoucherDetailID != null || cc.StockTransferVoucherDetailID != null) : (cc.StockTransferVoucherDetailID != null))
                            && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                            var itemSoldInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                            cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                            var itemSoldInvetoryInfo1 = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == mergeSourceItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                           cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                            itemModel.ItemPhysicalQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(ii => ii.Quantity) + itemPhysicalInvetoryInfo1.Sum(ii => ii.Quantity);
                            itemModel.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity) + itemPurchaseInvetoryInfo1.Sum(pp => pp.InwardQuantity);
                            itemModel.TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity) + itemTransferredInfo1.Sum(ss => ss.OutwardQuantity);
                            itemModel.ReceivedStock = itemTransferredInfo.Sum(ss => ss.InwardQuantity) + itemTransferredInfo1.Sum(ss => ss.InwardQuantity);
                            itemModel.SoldQuantity = itemSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity) + itemSoldInvetoryInfo1.Sum(ss => ss.OutwardQuantity);
                            if (itemPhysicalInvetoryInfo.Count > 0 || itemPhysicalInvetoryInfo1.Count > 0)
                                itemModel.ItemQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(pp => pp.Quantity) + itemPhysicalInvetoryInfo1.Sum(pp => pp.Quantity);
                            else
                                itemModel.ItemQuantityForDayBefore = 0;
                            itemModel.ActivatedLotteryQuantity = itemActivationInfo.Sum(cc => cc.InwardQuantity) + itemActivationInfo1.Sum(cc => cc.InwardQuantity);
                            itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.ActivatedLotteryQuantity + itemModel.ReceivedStock) - (itemModel.TransferredQuantity + itemModel.ReturnQuantity);
                            itemModel.ItemDifferenceQuantityForDayBefore = Math.Abs(itemModel.VoucherQuantity - itemModel.BalanceQuantity);
                            itemModel.IsEditEnabled = item.IsEditEnabled;
                        }
                        else if (item.Pk_ItemId == LottoPhysicalInventoryMerge.ThirtyDollarScratchLottoItemId)
                        {
                            const decimal mergeSourceItemId = LottoPhysicalInventoryMerge.ThirtyDollarFivePackItemId;
                            var itemActivationInfo = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && cc.SiteId == SiteCode && (cc.StrSessionDate == vtDate)).ToList();
                            var itemActivationInfo1 = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == mergeSourceItemId && cc.SiteId == SiteCode && (cc.StrSessionDate == vtDate)).ToList();
                            var itemPhysicalInvetoryInfo = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId
                            && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                            && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();

                            var itemPhysicalInvetoryInfo1 = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == mergeSourceItemId
                           && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                           && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();

                            item.IsEditEnabled = true;
                            var itemPurchaseInvetoryInfo = db.Tbl_ItemInventory
                                .Where(
                                cc => cc.Pk_ItemId == item.Pk_ItemId
                                && cc.StockPointID == (int)StockPointEnum.Store
                                && cc.SiteId == SiteCode
                                && ((categoryId == (int)ItemCategoryEnum.Tobacco
                                || categoryId == (int)ItemCategoryEnum.Lotto) ?
                                (cc.InvoiceDetailID != null) : (cc.InvoiceDetailID != null))
                            && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                            var itemPurchaseInvetoryInfo1 = db.Tbl_ItemInventory
                                .Where(
                                cc => cc.Pk_ItemId == mergeSourceItemId
                                && cc.StockPointID == (int)StockPointEnum.Store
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

                            var itemTransferredInfo1 = db.Tbl_ItemInventory
                                .Where(
                                cc => cc.Pk_ItemId == mergeSourceItemId
                                && cc.StockPointID == (int)StockPointEnum.Store
                                && cc.SiteId == SiteCode
                                && ((categoryId == (int)ItemCategoryEnum.Tobacco
                                || categoryId == (int)ItemCategoryEnum.Lotto) ?
                                (cc.StockTransferVoucherDetailID != null || cc.StockTransferVoucherDetailID != null) : (cc.StockTransferVoucherDetailID != null))
                            && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                            var itemSoldInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                            cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                            var itemSoldInvetoryInfo1 = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == mergeSourceItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                           cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                            itemModel.ItemPhysicalQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(ii => ii.Quantity) + itemPhysicalInvetoryInfo1.Sum(ii => ii.Quantity);
                            itemModel.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity) + itemPurchaseInvetoryInfo1.Sum(pp => pp.InwardQuantity);
                            itemModel.TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity) + itemTransferredInfo1.Sum(ss => ss.OutwardQuantity);
                            itemModel.ReceivedStock = itemTransferredInfo.Sum(ss => ss.InwardQuantity) + itemTransferredInfo1.Sum(ss => ss.InwardQuantity);
                            itemModel.SoldQuantity = itemSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity) + itemSoldInvetoryInfo1.Sum(ss => ss.OutwardQuantity);
                            if (itemPhysicalInvetoryInfo.Count > 0 || itemPhysicalInvetoryInfo1.Count > 0)
                                itemModel.ItemQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(pp => pp.Quantity) + itemPhysicalInvetoryInfo1.Sum(pp => pp.Quantity);
                            else
                                itemModel.ItemQuantityForDayBefore = 0;
                            itemModel.ActivatedLotteryQuantity = itemActivationInfo.Sum(cc => cc.InwardQuantity) + itemActivationInfo1.Sum(cc => cc.InwardQuantity);
                            itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.ActivatedLotteryQuantity + itemModel.ReceivedStock) - (itemModel.TransferredQuantity + itemModel.ReturnQuantity);
                            itemModel.ItemDifferenceQuantityForDayBefore = Math.Abs(itemModel.VoucherQuantity - itemModel.BalanceQuantity);
                            itemModel.IsEditEnabled = item.IsEditEnabled;
                        }
                        else
                        {
                            var itemActivationInfo = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && cc.SiteId == SiteCode && (cc.StrSessionDate == vtDate)).ToList();
                            var itemPhysicalInvetoryInfo = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId
                            && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                            && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();

                            item.IsEditEnabled = true;
                            var itemPurchaseInvetoryInfo = db.Tbl_ItemInventory
                                .Where(
                                cc => cc.Pk_ItemId == item.Pk_ItemId
                                && cc.StockPointID == (int)StockPointEnum.Store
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
                            var itemSoldInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                            cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();
                            itemModel.ItemPhysicalQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(ii => ii.Quantity);
                            itemModel.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity);// Purchased
                            itemModel.TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity);//Transferred Quantity
                            itemModel.ReceivedStock = itemTransferredInfo.Sum(ss => ss.InwardQuantity);//Received Quantity
                            itemModel.SoldQuantity = itemSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity);//Sold
                                                                                                        //if (itemInvetoryInfo.Count > 0)
                            if (itemPhysicalInvetoryInfo.Count > 0)
                                itemModel.ItemQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(pp => pp.Quantity); //itemInvetoryInfo.Sum(cc => cc.InwardQuantity) - itemInvetoryInfo.Sum(cc => cc.OutwardQuantity);
                            else
                                itemModel.ItemQuantityForDayBefore = 0;
                            itemModel.ActivatedLotteryQuantity = itemActivationInfo.Sum(cc => cc.InwardQuantity);
                            itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.ActivatedLotteryQuantity+ itemModel.ReceivedStock) - (itemModel.TransferredQuantity + itemModel.ReturnQuantity);
                            itemModel.ItemDifferenceQuantityForDayBefore = Math.Abs(itemModel.VoucherQuantity - itemModel.BalanceQuantity);
                            itemModel.IsEditEnabled = item.IsEditEnabled;
                        }
                        if (!IsLottoPhysicalInventoryMergeSource(item.Pk_ItemId))
                        {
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
        public PhysicalInventoryModel GetLottoBackOffPhysicalInventoryVoucherLottoReport(DateTime voucherDt, int categoryId, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    PhysicalInventoryModel physicalInventoryModel = new PhysicalInventoryModel();
                    Tbl_PhysicalInventoryDetail tbl_physicalInventoryDetail = new Tbl_PhysicalInventoryDetail();
                    if (physicalInventoryModel == null)
                        physicalInventoryModel = new PhysicalInventoryModel();
                    // Getting All Items List
                    var itemList = new ProductItemProvider().GetItemListWithInventoryManagedForDropdown(categoryId);
                    //for (DateTime voucherDt = fromDadate; voucherDt <= ToDate; voucherDt = voucherDt.AddDays(1))
                    //{
                        // Getting If Any Existing Voucher Is Saved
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
                            itemModel.StrSaleDocVoucherDate = voucherDt.ToString();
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
                            string vtDate = voucherDt.ToString("dd-MMM-yyyy");
                            if (item.Pk_ItemId == 30)
                            {
                                var itemActivationInfo = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && cc.SiteId == SiteCode && (cc.StrSessionDate == vtDate)).ToList();
                                var itemActivationInfo1 = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId - 1 && cc.SiteId == SiteCode && (cc.StrSessionDate == vtDate)).ToList();
                                var itemPhysicalInvetoryInfo = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId
                                && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                                && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();

                                var itemPhysicalInvetoryInfo1 = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId - 1
                               && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                               && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();

                                item.IsEditEnabled = true;
                                var itemPurchaseInvetoryInfo = db.Tbl_ItemInventory
                                    .Where(
                                    cc => cc.Pk_ItemId == item.Pk_ItemId
                                    && cc.StockPointID == (int)StockPointEnum.Store
                                    && cc.SiteId == SiteCode
                                    && ((categoryId == (int)ItemCategoryEnum.Tobacco
                                    || categoryId == (int)ItemCategoryEnum.Lotto) ?
                                    (cc.InvoiceDetailID != null) : (cc.InvoiceDetailID != null))
                                && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                                var itemPurchaseInvetoryInfo1 = db.Tbl_ItemInventory
                                    .Where(
                                    cc => cc.Pk_ItemId == item.Pk_ItemId - 1
                                    && cc.StockPointID == (int)StockPointEnum.Store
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

                                var itemTransferredInfo1 = db.Tbl_ItemInventory
                                    .Where(
                                    cc => cc.Pk_ItemId == item.Pk_ItemId - 1
                                    && cc.StockPointID == (int)StockPointEnum.Store
                                    && cc.SiteId == SiteCode
                                    && ((categoryId == (int)ItemCategoryEnum.Tobacco
                                    || categoryId == (int)ItemCategoryEnum.Lotto) ?
                                    (cc.StockTransferVoucherDetailID != null || cc.StockTransferVoucherDetailID != null) : (cc.StockTransferVoucherDetailID != null))
                                && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                                // Sold Quantity Of EOD
                                var itemSoldInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                                cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                                var itemSoldInvetoryInfo1 = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId - 1 && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                               cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                                itemModel.ItemPhysicalQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(ii => ii.Quantity) + itemPhysicalInvetoryInfo1.Sum(ii => ii.Quantity);
                                itemModel.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity) + itemPurchaseInvetoryInfo1.Sum(pp => pp.InwardQuantity);// Purchased
                                itemModel.TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity) + itemTransferredInfo1.Sum(ss => ss.OutwardQuantity);//Transferred Quantity
                                itemModel.SoldQuantity = itemSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity) + itemSoldInvetoryInfo1.Sum(ss => ss.OutwardQuantity);//Sold
                                                                                                                                                                  //if (itemInvetoryInfo.Count > 0)
                                if (itemPhysicalInvetoryInfo.Count > 0 || itemPhysicalInvetoryInfo1.Count > 0)
                                    itemModel.ItemQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(pp => pp.Quantity) + itemPhysicalInvetoryInfo1.Sum(pp => pp.Quantity); //itemInvetoryInfo.Sum(cc => cc.InwardQuantity) - itemInvetoryInfo.Sum(cc => cc.OutwardQuantity);
                                else
                                    itemModel.ItemQuantityForDayBefore = 0;
                                itemModel.ActivatedLotteryQuantity = itemActivationInfo.Sum(cc => cc.InwardQuantity) + itemActivationInfo1.Sum(cc => cc.InwardQuantity);
                                itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.ActivatedLotteryQuantity) - (itemModel.TransferredQuantity + itemModel.ReturnQuantity);
                                itemModel.ItemDifferenceQuantityForDayBefore = Math.Abs(itemModel.VoucherQuantity - itemModel.BalanceQuantity);
                                itemModel.IsEditEnabled = item.IsEditEnabled;
                            }
                            else if (item.Pk_ItemId == 26)
                            {
                                const decimal mergeSourceItemId = 351;
                                var itemActivationInfo = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && cc.SiteId == SiteCode && (cc.StrSessionDate == vtDate)).ToList();
                                var itemActivationInfo1 = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == mergeSourceItemId && cc.SiteId == SiteCode && (cc.StrSessionDate == vtDate)).ToList();
                                var itemPhysicalInvetoryInfo = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId
                                && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                                && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();

                                var itemPhysicalInvetoryInfo1 = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == mergeSourceItemId
                               && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                               && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();

                                item.IsEditEnabled = true;
                                var itemPurchaseInvetoryInfo = db.Tbl_ItemInventory
                                    .Where(
                                    cc => cc.Pk_ItemId == item.Pk_ItemId
                                    && cc.StockPointID == (int)StockPointEnum.Store
                                    && cc.SiteId == SiteCode
                                    && ((categoryId == (int)ItemCategoryEnum.Tobacco
                                    || categoryId == (int)ItemCategoryEnum.Lotto) ?
                                    (cc.InvoiceDetailID != null) : (cc.InvoiceDetailID != null))
                                && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                                var itemPurchaseInvetoryInfo1 = db.Tbl_ItemInventory
                                    .Where(
                                    cc => cc.Pk_ItemId == mergeSourceItemId
                                    && cc.StockPointID == (int)StockPointEnum.Store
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

                                var itemTransferredInfo1 = db.Tbl_ItemInventory
                                    .Where(
                                    cc => cc.Pk_ItemId == mergeSourceItemId
                                    && cc.StockPointID == (int)StockPointEnum.Store
                                    && cc.SiteId == SiteCode
                                    && ((categoryId == (int)ItemCategoryEnum.Tobacco
                                    || categoryId == (int)ItemCategoryEnum.Lotto) ?
                                    (cc.StockTransferVoucherDetailID != null || cc.StockTransferVoucherDetailID != null) : (cc.StockTransferVoucherDetailID != null))
                                && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                                var itemSoldInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                                cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                                var itemSoldInvetoryInfo1 = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == mergeSourceItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                               cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                                itemModel.ItemPhysicalQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(ii => ii.Quantity) + itemPhysicalInvetoryInfo1.Sum(ii => ii.Quantity);
                                itemModel.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity) + itemPurchaseInvetoryInfo1.Sum(pp => pp.InwardQuantity);
                                itemModel.TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity) + itemTransferredInfo1.Sum(ss => ss.OutwardQuantity);
                                itemModel.SoldQuantity = itemSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity) + itemSoldInvetoryInfo1.Sum(ss => ss.OutwardQuantity);
                                if (itemPhysicalInvetoryInfo.Count > 0 || itemPhysicalInvetoryInfo1.Count > 0)
                                    itemModel.ItemQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(pp => pp.Quantity) + itemPhysicalInvetoryInfo1.Sum(pp => pp.Quantity);
                                else
                                    itemModel.ItemQuantityForDayBefore = 0;
                                itemModel.ActivatedLotteryQuantity = itemActivationInfo.Sum(cc => cc.InwardQuantity) + itemActivationInfo1.Sum(cc => cc.InwardQuantity);
                                itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.ActivatedLotteryQuantity) - (itemModel.TransferredQuantity + itemModel.ReturnQuantity);
                                itemModel.ItemDifferenceQuantityForDayBefore = Math.Abs(itemModel.VoucherQuantity - itemModel.BalanceQuantity);
                                itemModel.IsEditEnabled = item.IsEditEnabled;
                            }
                            else if (item.Pk_ItemId == LottoPhysicalInventoryMerge.ThirtyDollarScratchLottoItemId)
                            {
                                const decimal mergeSourceItemId = LottoPhysicalInventoryMerge.ThirtyDollarFivePackItemId;
                                var itemActivationInfo = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && cc.SiteId == SiteCode && (cc.StrSessionDate == vtDate)).ToList();
                                var itemActivationInfo1 = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == mergeSourceItemId && cc.SiteId == SiteCode && (cc.StrSessionDate == vtDate)).ToList();
                                var itemPhysicalInvetoryInfo = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId
                                && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                                && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();

                                var itemPhysicalInvetoryInfo1 = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == mergeSourceItemId
                               && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                               && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();

                                item.IsEditEnabled = true;
                                var itemPurchaseInvetoryInfo = db.Tbl_ItemInventory
                                    .Where(
                                    cc => cc.Pk_ItemId == item.Pk_ItemId
                                    && cc.StockPointID == (int)StockPointEnum.Store
                                    && cc.SiteId == SiteCode
                                    && ((categoryId == (int)ItemCategoryEnum.Tobacco
                                    || categoryId == (int)ItemCategoryEnum.Lotto) ?
                                    (cc.InvoiceDetailID != null) : (cc.InvoiceDetailID != null))
                                && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                                var itemPurchaseInvetoryInfo1 = db.Tbl_ItemInventory
                                    .Where(
                                    cc => cc.Pk_ItemId == mergeSourceItemId
                                    && cc.StockPointID == (int)StockPointEnum.Store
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

                                var itemTransferredInfo1 = db.Tbl_ItemInventory
                                    .Where(
                                    cc => cc.Pk_ItemId == mergeSourceItemId
                                    && cc.StockPointID == (int)StockPointEnum.Store
                                    && cc.SiteId == SiteCode
                                    && ((categoryId == (int)ItemCategoryEnum.Tobacco
                                    || categoryId == (int)ItemCategoryEnum.Lotto) ?
                                    (cc.StockTransferVoucherDetailID != null || cc.StockTransferVoucherDetailID != null) : (cc.StockTransferVoucherDetailID != null))
                                && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                                var itemSoldInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                                cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                                var itemSoldInvetoryInfo1 = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == mergeSourceItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                               cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();

                                itemModel.ItemPhysicalQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(ii => ii.Quantity) + itemPhysicalInvetoryInfo1.Sum(ii => ii.Quantity);
                                itemModel.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity) + itemPurchaseInvetoryInfo1.Sum(pp => pp.InwardQuantity);
                                itemModel.TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity) + itemTransferredInfo1.Sum(ss => ss.OutwardQuantity);
                                itemModel.SoldQuantity = itemSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity) + itemSoldInvetoryInfo1.Sum(ss => ss.OutwardQuantity);
                                if (itemPhysicalInvetoryInfo.Count > 0 || itemPhysicalInvetoryInfo1.Count > 0)
                                    itemModel.ItemQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(pp => pp.Quantity) + itemPhysicalInvetoryInfo1.Sum(pp => pp.Quantity);
                                else
                                    itemModel.ItemQuantityForDayBefore = 0;
                                itemModel.ActivatedLotteryQuantity = itemActivationInfo.Sum(cc => cc.InwardQuantity) + itemActivationInfo1.Sum(cc => cc.InwardQuantity);
                                itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.ActivatedLotteryQuantity) - (itemModel.TransferredQuantity + itemModel.ReturnQuantity);
                                itemModel.ItemDifferenceQuantityForDayBefore = Math.Abs(itemModel.VoucherQuantity - itemModel.BalanceQuantity);
                                itemModel.IsEditEnabled = item.IsEditEnabled;
                            }
                            else
                            {
                                var itemActivationInfo = db.Tbl_LottoActivation.Where(cc => cc.Pk_ItemID == item.Pk_ItemId && cc.SiteId == SiteCode && (cc.StrSessionDate == vtDate)).ToList();
                                var itemPhysicalInvetoryInfo = db.Tbl_PhysicalInventoryDetail.Where(ii => ii.Pk_ItemId == item.Pk_ItemId
                                && ii.tbl_PhysicalInventory.StockPointID == (int)StockPointEnum.Store && ii.tbl_PhysicalInventory.SiteId == SiteCode
                                && EntityFunctions.TruncateTime(ii.PhysicalInventoryDocDate) == EntityFunctions.TruncateTime(dateTime)).ToList();

                                item.IsEditEnabled = true;
                                var itemPurchaseInvetoryInfo = db.Tbl_ItemInventory
                                    .Where(
                                    cc => cc.Pk_ItemId == item.Pk_ItemId
                                    && cc.StockPointID == (int)StockPointEnum.Store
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
                                var itemSoldInvetoryInfo = db.Tbl_ItemInventory.Where(cc => cc.Pk_ItemId == item.Pk_ItemId && cc.StockPointID == (int)StockPointEnum.FrontOffice && cc.SiteId == SiteCode &&
                                cc.SalesDocDetailID != null && EntityFunctions.TruncateTime(cc.ReferenceDate) == voucherDt).ToList();
                                itemModel.ItemPhysicalQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(ii => ii.Quantity);
                                itemModel.PurchasedQuantity = itemPurchaseInvetoryInfo.Sum(pp => pp.InwardQuantity);// Purchased
                                itemModel.TransferredQuantity = itemTransferredInfo.Sum(ss => ss.OutwardQuantity);//Transferred Quantity
                                itemModel.SoldQuantity = itemSoldInvetoryInfo.Sum(ss => ss.OutwardQuantity);//Sold
                                                                                                            //if (itemInvetoryInfo.Count > 0)
                                if (itemPhysicalInvetoryInfo.Count > 0)
                                    itemModel.ItemQuantityForDayBefore = itemPhysicalInvetoryInfo.Sum(pp => pp.Quantity); //itemInvetoryInfo.Sum(cc => cc.InwardQuantity) - itemInvetoryInfo.Sum(cc => cc.OutwardQuantity);
                                else
                                    itemModel.ItemQuantityForDayBefore = 0;
                                itemModel.ActivatedLotteryQuantity = itemActivationInfo.Sum(cc => cc.InwardQuantity);
                                itemModel.BalanceQuantity = (itemModel.ItemQuantityForDayBefore + itemModel.ActivatedLotteryQuantity) - (itemModel.TransferredQuantity + itemModel.ReturnQuantity);
                                itemModel.ItemDifferenceQuantityForDayBefore = Math.Abs(itemModel.VoucherQuantity - itemModel.BalanceQuantity);
                                itemModel.IsEditEnabled = item.IsEditEnabled;
                            }
                            if (!IsLottoPhysicalInventoryMergeSource(item.Pk_ItemId))
                            {
                                physicalInventoryModel.PhysicalInventoryVoucherItemList.Add(itemModel);
                            }
                        }
                    //}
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

        public SalesDocVoucherModel GetOnlineLottoDetails(decimal lottoSaleId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                SalesDocVoucherModel result = db.Tbl_OnlineLottoSale.Where(cc => cc.SalesDocID == lottoSaleId).
                    Select(cc => new SalesDocVoucherModel
                    {
                        OnlineLottoSold = cc.OnlineLottoSold,
                        OnlineLottoPayout = cc.OnlineLottoPayout,
                        BackOfficeSold = cc.BackOfficeSold,
                        BackOfficePayout = cc.BackOfficePayout,
                        CancelledSold = cc.CancelledSold,
                        CancelledPayout = cc.CancelledPayout,
                        TotalSold = cc.TotalSold,
                        TotalPayout = cc.TotalPayout,
                        ShiftDiffSold = cc.ShiftDiffSold,
                        ShiftDiffPayout = cc.ShiftDiffPayout,
                        OnlineLottoSaleId = cc.OnlineLottoSaleID,
                        TotalLottoSold = cc.TotalLottoSold,
                        ScratchWinQty = cc.ScratchWinQty,
                    }).FirstOrDefault();
                return result;
            }
        }
    }
}
