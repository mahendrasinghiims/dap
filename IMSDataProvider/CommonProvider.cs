using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Data.Objects;
using System.Linq;


namespace IMSDataProvider
{
    public class CommonProvider
    {
        //#region [Get SSVR EOD File List]
        ///// <summary>
        ///// Data Provider- Get SSVR EOD File List
        ///// </summary>
        ///// <returns></returns>
        //public List<CommonModel> GetSSVREODFileList(DateTime startDt, DateTime endDate, string siteId)
        //{
        //    using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
        //    {
        //        List<CommonModel> result = db.tbl_EODFile.Where(cc => cc.SiteId == siteId&& (EntityFunctions.TruncateTime(cc.InitDate) >= startDt && EntityFunctions.TruncateTime(cc.InitDate) <= endDate) && 
        //        cc.Status == true ? true : false).ToList().Select(cc => new CommonModel
        //        {
        //            InitDate = cc.InitDate ?? default(DateTime),
        //            Date = cc.InitDate.HasValue ? cc.InitDate.Value.ToString("dd-MMM-yyyy") : "",
        //            SiteId = cc.SiteId,
        //            FuelSale = cc.FuelSale ?? 0M,
        //            Merchandise = cc.CStore ?? 0M,
        //            Status = cc.Status.HasValue ? true : false,
        //        }).ToList();
        //        return result;
        //    }
        //}
        //#endregion

        #region [Get SSVR EOD File List]
        /// <summary>
        /// Data Provider- Get SSVR EOD File List
        /// </summary>
        /// <returns></returns>
        public List<CommonModel> GetSSVREODFileList(DateTime startDt, DateTime endDate, string siteId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<CommonModel> result = db.tbl_ConsolidateFile.Where(cc => cc.SiteId == siteId && (EntityFunctions.TruncateTime(cc.InitiateDate) >= startDt && EntityFunctions.TruncateTime(cc.InitiateDate) <= endDate)).ToList()
                    .Select(cc => new CommonModel
                    {
                        InitDate = cc.InitiateDate ?? default(DateTime),
                        Date = cc.SaleDate,
                        SiteId = cc.SiteId,
                        FuelSale = cc.FuelSaleAmount ?? 0M,
                        Merchandise = cc.MerchandiseAmount ?? 0M,
                        Status = cc.Status,
                        DataEntryStatus = "Entry Completed",
                        //DataEntryStatus = cc.Status == 3 ? "Entry Completed" : "In-Progress",ms23jun2021
                    }).ToList();
                return result.OrderByDescending(cc => cc.InitDate).ToList();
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
        public List<SalesDocVoucherModel> GetSalesDocVoucher(DateTime startDt, DateTime endDate, ItemCategoryEnum itemCategory, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<SalesDocVoucherModel> salesDocVoucherModelsList = new List<SalesDocVoucherModel>();
                    SalesDocVoucherModel salesDocVoucherModel = new SalesDocVoucherModel();
                    Tbl_SalesDocVoucherDetail tbl_SalesDocVoucherDetail = new Tbl_SalesDocVoucherDetail();
                    // Getting All Items List
                    var itemList = new ProductItemProvider().GetItemListWithInventoryManagedForDropdown((int)itemCategory);

                    // Getting If Any Existing Voucher Is Saved
                    salesDocVoucherModel = db.Tbl_SalesDocVoucher.Where(cc => EntityFunctions.TruncateTime(cc.SaleDocDate) >= startDt && cc.SiteId == SiteCode && EntityFunctions.TruncateTime(cc.SaleDocDate) <= endDate && cc.ItemCategoryID == (int)itemCategory).ToList()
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
                                                                                              SalesDocVoucherDetailModelList = cc.Tbl_SalesDocVoucherDetail
                                                                                              .Select(dd => new SalesDocVoucherDetailModel
                                                                                              {
                                                                                                  Pk_ItemId = dd.Pk_ItemId,
                                                                                                  UnitPrice = dd.UnitPrice,
                                                                                                  Quantity = dd.Quantity,
                                                                                                  NetAmount = dd.NetAmount,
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
                            }
                        }
                        salesDocVoucherModel.SalesDocVoucherItemList.Add(itemModel);
                    }
                    salesDocVoucherModelsList.Add(salesDocVoucherModel);
                    return salesDocVoucherModelsList;
                }
            }
            catch (Exception ex)
            {
                
                string errorMsg = ex.Message;
                return new List<SalesDocVoucherModel>();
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
        public List<SalesDocVoucherModel> GetSalesDocVoucherTotalAmount(DateTime startDt, DateTime endDate, ItemCategoryEnum itemCategory, string siteId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<SalesDocVoucherModel> result = db.Tbl_SalesDocVoucher.Where(cc => cc.SiteId == siteId && EntityFunctions.TruncateTime(cc.SaleDocDate) >= startDt && EntityFunctions.TruncateTime(cc.SaleDocDate) <= endDate && cc.ItemCategoryID == (int)itemCategory).ToList()
                        .Select(cc => new SalesDocVoucherModel
                        {
                            SalesDocId = cc.SalesDocID,
                            SaleDocNo = cc.SaleDocNo,
                            TotalAmount = cc.TotalAmount,
                        }).ToList();
                    return result;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return new List<SalesDocVoucherModel>();
            }

        }
        public List<SalesDocVoucherModel> GetDeoSalesDocVoucherTotalAmount(DateTime startDt, DateTime endDate, ItemCategoryEnum itemCategory, string siteId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<SalesDocVoucherModel> result = db.DEOSaleDocVouchers.Where(cc => cc.SiteId == siteId && EntityFunctions.TruncateTime(cc.SaleDocDate) >= startDt && EntityFunctions.TruncateTime(cc.SaleDocDate) <= endDate && cc.ItemCategoryID == (int)itemCategory).ToList()
                        .Select(cc => new SalesDocVoucherModel
                        {
                            SalesDocId = cc.SaleDocID,
                            SaleDocNo = cc.SaleDocNo,
                            TotalAmount = cc.TotalAmount ?? 0M,
                        }).ToList();
                    return result;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return new List<SalesDocVoucherModel>();
            }

        }

        public List<SalesDocVoucherModel> GetDeoTenderDocVoucherTotalAmount(DateTime startDt, DateTime endDate, ItemCategoryEnum itemCategory, string siteId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<SalesDocVoucherModel> result = db.TenderDetails.Where(cc => cc.SiteCode == siteId && EntityFunctions.TruncateTime(cc.SaleDocDate) >= startDt && EntityFunctions.TruncateTime(cc.SaleDocDate) <= endDate).ToList()
                        .Select(cc => new SalesDocVoucherModel
                        {
                            SalesDocId = cc.TenderID,
                            SaleDocNo = cc.TenderDocNo,
                            TotalAmount = cc.TotalCStoreSale ?? 0M,
                        }).ToList();
                    return result;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return new List<SalesDocVoucherModel>();
            }

        }
        #endregion

        #region [Get FuelSurvey By Day]
        /// <summary>
        /// Data Provider- Get FuelSurvey By Day
        /// </summary>
        /// <param name="sessionEntryDate"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        public List<EODFileModel> GetFuelSurveyByDay(DateTime sessionEntryDate, string siteId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<EODFileModel> result = db.tbl_EODFile.Where(cc => EntityFunctions.TruncateTime(cc.InitDate) == sessionEntryDate
                    && cc.SiteId == siteId && (cc.SurveyShift == "Morning" || cc.SurveyShift == "Evening")).ToList()
                        .Select(cc => new EODFileModel
                        {
                            SaleLink = cc.SaleLink != null ? cc.SaleLink : "N/A",
                            SurveyShift = cc.SurveyShift,
                            OurPrice = cc.OurFuelPrice ?? 0M,
                            CompatitorPrice = cc.CompetitorPrice ?? 0M,
                            SaleType = cc.SaleType,

                        }).ToList();
                    return result;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return new List<EODFileModel>();
            }
        }
        #endregion

        #region [Get EODs Amount By Month]
        /// <summary>
        /// Data Provider- Get EODs Amount By Month
        /// </summary>
        /// <param name="startDt"></param>
        /// <param name="endDate"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        public List<ConsolidateModel> GetEODsAmountByMonth(DateTime startDt, DateTime endDate, string siteId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<ConsolidateModel> result = db.tbl_ConsolidateFile.Where(cc => cc.SiteId == siteId && EntityFunctions.TruncateTime(cc.InitiateDate) >= startDt && EntityFunctions.TruncateTime(cc.InitiateDate) <= endDate).ToList()
                        .Select(cc => new ConsolidateModel
                        {
                            FuelSaleAmount = cc.FuelSaleAmount ?? 0M,
                            MerchandiseAmount = cc.MerchandiseAmount ?? 0M,
                            CashPaid = cc.CashPaid ?? 0M,
                            AvailBankDrop = cc.AvailBankDrop ?? 0M,
                            GrandTotal = (cc.FuelSaleAmount ?? 0M) + (cc.MerchandiseAmount ?? 0M),
                            InitiateDate = cc.InitiateDate ?? default(DateTime),
                            StrInitDate = cc.InitiateDate.HasValue ? cc.InitiateDate.Value.ToString("dd-MMM-yyyy") : "",
                            SaleDate = cc.SaleDate,
                            ConsolidateFileId = cc.ConsolidateFileID,
                            SaleDocId = cc.SaleDocId,
                            SiteId = cc.SiteId,
                        }).ToList();
                    return result.OrderByDescending(cc => cc.SaleDate).ToList();
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return new List<ConsolidateModel>();
            }
        }
        #endregion

        #region [Get Invoice Detail For Auditor]
        /// <summary>
        /// Data Provider - Get Invoice Detail For Auditor
        /// </summary>
        /// <returns></returns>
        public List<InvoiceModel> GetInvoiceDetailForAuditor()
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<InvoiceModel> result = db.tbl_Invoice.Select(cc => new InvoiceModel
                {
                    InvoiceDate = cc.InvoiceDate,
                    Vendor = cc.tbl_Vendor.VendorName,
                    InvoiceNo = cc.InvoiceNo,
                    InvoiceAmount = cc.InvoiceAmount,

                }).ToList();
                return result;
            }
        }
        #endregion

        public List<SalesDocVoucherModel> GetSalesCountOnDashboard(DateTime startDt, DateTime endDate, string siteId, ItemCategoryEnum itemCategory)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<SalesDocVoucherModel> result = db.Tbl_SalesDocVoucher.Where(cc => cc.SiteId == siteId &&
                cc.ItemCategoryID == (int)itemCategory && EntityFunctions.TruncateTime(cc.SaleDocDate) >= startDt
                && EntityFunctions.TruncateTime(cc.SaleDocDate) <= endDate).ToList()
                    .Select(cc => new SalesDocVoucherModel
                    {
                        SalesDocId = cc.SalesDocID,
                        SaleDocNo = cc.SaleDocNo,
                        ItemCategoryId = cc.ItemCategoryID,
                        ItemCategoryName = cc.Tbl_ItemCategory.ItemCategoryName,
                        SiteId = cc.SiteId,
                        TotalAmount = cc.TotalAmount,
                        Discount = cc.Discount,
                        Tax = cc.Tax,
                        ContainerDeposite = cc.ContainerDeposite,
                        TotalLotteryPayout = cc.TotalLotteryPayout,
                        TotalSafeDrop = cc.TotalSafeDrop,
                        TotalVendorPayout = cc.TotalVendorPayout,
                        OverShort = cc.OverShort,
                        SaleDocDate = cc.SaleDocDate,
                        StrSaleDocDate = cc.SaleDocDate.ToString("dd MMM yyyy"),
                        InitiateBy = cc.InitiateBy,
                        StrStatus = cc.Status == 1 ? "Pending At Audit" : "Completed",
                        SalesDocVoucherDetailModelList = cc.Tbl_SalesDocVoucherDetail.Select(ii => new SalesDocVoucherDetailModel
                        {
                            SalesDocDetailId = ii.SalesDocDetailID,
                            SalesDocId = ii.SalesDocID,
                            Pk_ItemId = ii.Pk_ItemId,
                            UnitPrice = ii.UnitPrice,
                            Quantity = ii.Quantity,
                            NetAmount = ii.NetAmount,
                            VendorPayout = ii.VendorPayout,
                            LotteryPayout = ii.LotteryPayout,
                            SafeDrop = ii.SafeDrop,
                        }).ToList(),
                        TotalSoldQuantity = cc.Tbl_SalesDocVoucherDetail.Sum(tt => tt.Quantity),
                    }).ToList();
                return result;
            }
        }

        #region [Get Sales Doc Voucher By Item Category]
        /// <summary>
        /// Data Provider - Get Sales Doc Voucher By Item Category
        /// </summary>
        /// <param name="voucherDt"></param>
        /// <param name="itemCategory"></param>
        /// <returns></returns>
        public SalesDocVoucherModel GetSalesDocVoucherDetails(decimal salesDocId, ItemCategoryEnum itemCategory, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    SalesDocVoucherModel salesDocVoucherModel = new SalesDocVoucherModel();
                    Tbl_SalesDocVoucherDetail tbl_SalesDocVoucherDetail = new Tbl_SalesDocVoucherDetail();

                    // Getting If Any Existing Voucher Is Saved
                    salesDocVoucherModel = db.Tbl_SalesDocVoucher.Where(cc => cc.SalesDocID == salesDocId && cc.SiteId == SiteCode).ToList()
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
                                                                                              OverShort = cc.OverShort,
                                                                                              ContainerDeposite = cc.ContainerDeposite,
                                                                                              TotalLotteryPayout = cc.TotalLotteryPayout,
                                                                                              TotalSafeDrop = cc.TotalSafeDrop,
                                                                                              TotalVendorPayout = cc.TotalVendorPayout,
                                                                                              LotteryPayout = cc.TotalLotteryPayout,
                                                                                              SafeDrop = cc.TotalSafeDrop,
                                                                                              VendorPayout = cc.TotalVendorPayout,
                                                                                              App1 = cc.App1,                                                                                              
                                                                                              App1Comment = cc.App1Comment,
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
                                                                                                  ItemName = dd.tbl_Item.Item,
                                                                                                  Item = dd.tbl_Item.Item,
                                                                                                  SalePricePerUOM = dd.tbl_Item.SalePricePerUOM ?? 0M,
                                                                                                  PackSize = dd.tbl_Item.PackSize,
                                                                                                  VoucherQuantity = dd.Quantity,
                                                                                                  VoucherNetAmount = dd.NetAmount,
                                                                                                  VoucherUnitPrice = dd.UnitPrice,
                                                                                                  VoucherVendorPayout = dd.VendorPayout,
                                                                                                  VoucherSafeDrop = dd.SafeDrop,
                                                                                                  VoucherLotteryPayout = dd.LotteryPayout,
                                                                                                  AdjustQty = Convert.ToDecimal(dd.AdjustQty),
                                                                                                  PurchaseQty = 0,
                                                                                                  ExpiredQty = Convert.ToDecimal(dd.ExpiredQty),
                                                                                              }).OrderByDescending(dd => dd.DisplayOrder).ToList()
                                                                                          }).OrderByDescending(cc => cc.DisplayOrder).FirstOrDefault();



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

        public decimal GetSalesDocId(string loginId, string siteId, string compId, DateTime sessionDate)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal id = db.Tbl_SalesDocVoucher.Where(cc => cc.InitiateBy == loginId && cc.SiteId == siteId && cc.CompId == compId
               && cc.SaleDocDate == sessionDate).
                    Select(cc => cc.SalesDocID).FirstOrDefault();
                return id;
            }
        }

        public int UpdateEntryDate(CommonModel commonModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    Tbl_DEOEntryDate tbl_DEOEntryDate = new Tbl_DEOEntryDate();

                    if (commonModel.DEOEntryDateId > 0) tbl_DEOEntryDate = db.Tbl_DEOEntryDate.Where(cc => cc.InitBy == commonModel.InitBy &&
                    cc.SiteId == commonModel.SiteId && cc.CompId == commonModel.CompId
               && cc.EntryDate == commonModel.EntryDate).FirstOrDefault();
                    if (tbl_DEOEntryDate != null)
                    {
                        tbl_DEOEntryDate.LastUpdatedDate = commonModel.LastUpdatedDate;
                        db.SaveChanges();
                    }
                    return commonModel.DEOEntryDateId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return 0;
            }
        }

        public DateTime GetLastDate(string loginId, string siteId, string compId, DateTime sessionDate)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                DateTime id = db.Tbl_DEOEntryDate.Where(cc => cc.InitBy == loginId && cc.SiteId == siteId && cc.CompId == compId
               && cc.EntryDate == sessionDate).
                    Select(cc => cc.LastUpdatedDate ?? default(DateTime)).FirstOrDefault();
                return id;
            }
        }

        public CommonModel GetFuelSurveyAmount(string initBy, string vendorId, string siteId, DateTime initDate)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                CommonModel result = db.tbl_EODFile.Where(cc => cc.SaleType == "Fuel Survey" && cc.InitBy == initBy && cc.VendorId == vendorId &&
                cc.SiteId == siteId && cc.InitDate == initDate).ToList()
                    .Select(cc => new CommonModel
                    {
                        OurFuelPrice = cc.OurFuelPrice ?? 0M,
                        CompetitorPrice = cc.CompetitorPrice ?? 0M
                    }).FirstOrDefault();
                return result;
            }
        }

        public List<CommonModel> GetModeOfPayment()
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<CommonModel> result = db.ModeOfPayments.Select(cc => new CommonModel
                    {
                        MOPId = cc.ModeOfPaymentID,
                        MOPName = cc.ModeOfPaymentName,
                    }).ToList();
                    return result;
                }
            }
            catch (Exception)
            {

                return new List<CommonModel>();
            }
        }

        public List<CommonModel> GetPendingInvoices()
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<CommonModel> finalList = new List<CommonModel>();
                List<CommonModel> result = db.tbl_EODFile.Where(cc => cc.SaleType == "Purchase/invoice").ToList()
                    .Select(cc => new CommonModel
                    {
                        PhysicalFileName = cc.PhysicalName,
                        StrInitDate = cc.InitDate.ToString("dd/MMM/yyyy")
                    }).ToList();
                finalList.AddRange(result);
                foreach (var item in result)
                {
                    CommonModel list = db.tbl_Invoice.Where(cc => cc.InvoiceFileName == item.PhysicalFileName)
                        .Select(cc => new CommonModel
                        {
                            PhysicalFileName = cc.InvoiceFileName,

                        }).FirstOrDefault();
                    if (list != null)

                    {
                        if (list.PhysicalFileName == item.PhysicalFileName)
                            finalList.Remove(item);
                    }
                }
                return finalList;
            }
        }

        public List<CashPayoutModel> GetReturnedCashpayout()
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<CashPayoutModel> result = db.tbl_EODCashOut.Where(cc => cc.IsReturn && !cc.IsApproved).ToList()
                    .Select(cc => new CashPayoutModel
                    {
                        TotalPayout = cc.TotalPayout ?? 0M,
                        StrTransactionDocDate = cc.TransactionDocDate.ToString("dd/MMM/yyyy"),
                        TransactionDocId = cc.TransactionDocId,
                        EODCashpayoutId = cc.EODCashpayoutID
                    }).ToList();
                return result;
            }
        }
        public List<BankDropModel> GetReturnedBankDrop()
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<BankDropModel> result = db.tbl_EODBankDrop.Where(cc => cc.IsReturn && !cc.IsApproved).ToList()
                    .Select(cc => new BankDropModel
                    {
                        ActualBankDropAmount = cc.ActualBankDropAmount ?? 0M,
                        StrSaleDocDate = cc.SaleDocDate.ToString("dd/MMM/yyyy"),
                        SaleDocId = cc.SaleDocId,
                        BankDropId = cc.BankDropID
                    }).ToList();
                return result;
            }
        }
        public List<CommonModel> GetSite()
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<CommonModel> result = db.tbl_Site.Select(cc => new CommonModel
                    {
                        SiteId = cc.SiteCode,
                        SiteName = cc.SiteName
                    }).ToList();
                    return result;
                }
            }
            catch (Exception)
            {
                return new List<CommonModel>();
            }
        }
        public List<CommonModel> GetSiteBySiteId(string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<CommonModel> result = db.tbl_Site.Where(cc=>cc.SiteCode==SiteCode).Select(cc => new CommonModel
                    {
                        SiteId = cc.SiteCode,
                        SiteName = cc.SiteName
                    }).ToList();
                    return result;
                }
            }
            catch (Exception)
            {
                return new List<CommonModel>();
            }
        }
        public List<CommonModel> GetEmployeesClockIn()
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                try
                {
                    List<CommonModel> lstEmployee = db.sp_GetEmployee()
                                .Select(cc => new CommonModel
                                {
                                    EmpId = cc.EmpId,
                                    EmpName = cc.EmpName
                                }).ToList();
                    return lstEmployee;
                }
                catch (Exception ex)
                {
                    return new List<CommonModel>();
                }
            }
        }
        public CommonModel GetApproversId(string formName, string siteId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                try
                {
                    CommonModel lstApp = db.tbl_EmployeeApproval.Where(cc => cc.RequestedID == "1" &&
                    cc.FORM_NAME == formName && cc.SiteId == siteId).Select(cc => new CommonModel
                    {
                        App1 = cc.APP1,
                        App2 = cc.APP2
                    }).FirstOrDefault();
                    return lstApp;
                }
                catch (Exception ex)
                {
                    return new CommonModel();
                }
            }
        }



        #region [Get Payroll Company]
        /// <summary>
        /// Common Provider - Get Payroll Company
        /// </summary>
        /// <returns></returns>
        public List<CommonModel> GetPayrollCompany()
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<CommonModel> result = db.tbl_PayrollCompany.Select(cc => new CommonModel
                    {
                        PayrollCompanyId = cc.PayrollCompanyId,
                        PayrollCompanyName = cc.PayrollCompanyName
                    }).ToList();
                    return result;
                }
            }
            catch (Exception)
            {
                return new List<CommonModel>();
            }
        }
        #endregion

        public List<CommonModel> GetSiteByCompanyName(string name="")
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<CommonModel> result = db.tbl_Site.Where(cc=>cc.CompanyName==name || name=="").Select(cc => new CommonModel
                    {
                        SiteId = cc.SiteCode,
                        SiteName = cc.SiteName
                    }).ToList();
                    return result;
                }
            }
            catch (Exception)
            {
                return new List<CommonModel>();
            }
        }
    }
}
