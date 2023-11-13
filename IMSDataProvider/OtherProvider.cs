using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace IMSDataProvider
{
    public class OtherProvider
    {
        #region [Generate VoucherNo By ItemCategory]
        /// <summary>
        /// Data Provider: Generate VoucherNo By ItemCategory
        /// </summary>
        /// <param name="vendorId"></param>
        /// <param name="siteid"></param>
        /// <param name="itemId"></param>
        /// <returns></returns>
        public string GenerateVoucherNoByItemCategory(string vendorId, string siteid, decimal itemId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    string intialLetter = string.Empty;
                    if ((decimal)OthersEnum.PhoneCard == itemId) intialLetter = "P";
                    else if ((decimal)OthersEnum.GiftCard == itemId) intialLetter = "G";
                    string voucherNumber = string.Empty;
                    int count = db.Tabl_CardSaleDocVoucher.Where(cc => cc.Pk_ItemID == itemId).Count();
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

        #region [Get Site List For Dropdown]
        /// <summary>
        /// Data Provider:Get Site List For Dropdown
        /// </summary>
        /// <returns></returns>
        public List<OtherModel> GetSiteList()
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<OtherModel> result = db.tbl_Site.Select(cc => new OtherModel
                {
                    SiteCode = cc.SiteCode,
                    SiteName = cc.SiteName,
                }).ToList();
                return result;
            }
        }
        #endregion

        #region [Get Items For Dropdown]
        /// <summary>
        /// Data Provider: Get Items For Dropdown
        /// </summary>
        /// <returns></returns>
        public List<ItemModel> GetItems()
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<ItemModel> result = db.tbl_Item.Where(cc => cc.ItemCategoryID == (int)ItemCategoryEnum.Other && cc.IsDeleted== false)
                    .Select(cc => new ItemModel
                    {
                        Item = cc.Item,
                        Pk_ItemId = cc.Pk_ItemId,
                    }).ToList();
                return result;
            }
        }
        #endregion

        #region [Save PhoneCard Activation]
        /// <summary>
        /// Data Provider: Save PhoneCard Activation
        /// </summary>
        /// <param name="otherItemList"></param>
        /// <returns></returns>
        public int SavePhoneCardActivation(List<OtherModel> otherItemList)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {

                    foreach (var item in otherItemList)
                    {
                        Tbl_OthersActivation tbl_Others = new Tbl_OthersActivation();
                        tbl_Others.ItemName = item.ItemName;
                        tbl_Others.ActivationAmount = item.ActivationAmount;
                        tbl_Others.ActivationDate = item.ActivationDate;
                        tbl_Others.StrSessionDate = item.StrSessionDate;
                        tbl_Others.SiteCode = item.SiteCode;
                        tbl_Others.SiteName = item.SiteName;
                        tbl_Others.CreatedBy = item.EmployeeId;
                        tbl_Others.CreatedDate = DateTime.Now;
                        tbl_Others.PkItemId = item.PkItemId;
                        tbl_Others.ActivationFee = item.ActivationFee;
                        db.Tbl_OthersActivation.AddObject(tbl_Others);
                        db.SaveChanges();
                    }
                    return (int)ScreenMessageEnum.RecordSavedSuccessfully;
                }
            }
            catch (Exception)
            {
                return (int)ScreenMessageEnum.SomethingWentWorng;
            }
        }
        #endregion

        #region [Get Items List By Date]
        /// <summary>
        /// Data Provider:Get Items List By Date
        /// </summary>
        /// <param name="strDate"></param>
        /// <param name="pkItemId"></param>
        /// <returns></returns>
        public List<OtherModel> GetItemsListByDate(string strDate, decimal pkItemId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<OtherModel> result = db.Tbl_OthersActivation.Where(cc => cc.PkItemId == pkItemId
                                             && cc.StrSessionDate == strDate).ToList()
                                           .Select(cc => new OtherModel
                                           {
                                               CardActivationId = cc.CardActivationID,
                                               ItemName = cc.ItemName,
                                               ActivationAmount = cc.ActivationAmount,
                                               SiteCode = cc.SiteCode,
                                               SiteName = cc.SiteName,
                                               ActivationFee = cc.ActivationFee,
                                               EmployeeId = cc.CreatedBy,
                                               ActivationDate = cc.ActivationDate,
                                               StrSessionDate = cc.StrSessionDate,
                                               PkItemId = cc.PkItemId,
                                               PkItemName = cc.tbl_Item.Item,
                                           }).ToList();
                return result;
            }
        }
        #endregion

        #region [Get GrandTotal Of ActivationAmt]
        /// <summary>
        /// Data Provider:Get GrandTotal Of ActivationAmt
        /// </summary>
        /// <param name="strDate"></param>
        /// <returns></returns>
        public decimal GetGrandTotalOfActivationAmt(string strDate)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal activationAmount = db.Tbl_OthersActivation.Where(cc => cc.StrSessionDate == strDate).ToList()
                                           .Sum(cc => cc.ActivationAmount);
                return activationAmount;
            }
        }
        #endregion

        #region [Save Doc Voucher]
        /// <summary>
        /// Data Provider - Save Doc Voucher
        /// </summary>
        /// <param name="salesDocVoucherModel"></param>
        /// <param name="pkItemId"></param>
        /// <returns></returns>
        public int SaveDocVoucher(OtherModel salesDocVoucherModel, decimal pkItemId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    Tabl_CardSaleDocVoucher tbl_SalesDocVoucher = new Tabl_CardSaleDocVoucher();
                    Tbl_CardSaleDocVoucherDetail tbl_SalesDocVoucherDetail = new Tbl_CardSaleDocVoucherDetail();

                    if (salesDocVoucherModel.CardSaleDocVoucherId > 0)
                        tbl_SalesDocVoucher = db.Tabl_CardSaleDocVoucher.Where(cc => cc.CardSaleDocVoucherID == salesDocVoucherModel.CardSaleDocVoucherId).FirstOrDefault();
                    tbl_SalesDocVoucher.CardSaleDocVoucher = salesDocVoucherModel.CardSaleDocVoucher;
                    tbl_SalesDocVoucher.VoucherDate = salesDocVoucherModel.VoucherDate;
                    tbl_SalesDocVoucher.TotalAmount = salesDocVoucherModel.TotalAmount;
                    tbl_SalesDocVoucher.CompId = salesDocVoucherModel.CompId;
                    tbl_SalesDocVoucher.SiteCode = salesDocVoucherModel.SiteCode;
                    tbl_SalesDocVoucher.CompId = salesDocVoucherModel.CompId;
                    tbl_SalesDocVoucher.StrSessionDate = salesDocVoucherModel.StrSessionDate;
                    tbl_SalesDocVoucher.VoucherDate = salesDocVoucherModel.VoucherDate;
                    tbl_SalesDocVoucher.Pk_ItemID = (decimal)pkItemId;
                    if (salesDocVoucherModel.CardSaleDocVoucherId == 0)
                    {
                        tbl_SalesDocVoucher.CreatedDate = DateTime.Now;
                        tbl_SalesDocVoucher.CreatedName = salesDocVoucherModel.EmployeeId;
                        db.Tabl_CardSaleDocVoucher.AddObject(tbl_SalesDocVoucher);
                    }
                    db.SaveChanges();
                    foreach (var salesDocDetailModel in salesDocVoucherModel.SalesDocVoucherDetailModelList)
                    {
                        tbl_SalesDocVoucherDetail = new Tbl_CardSaleDocVoucherDetail();
                        tbl_SalesDocVoucherDetail.Tabl_CardSaleDocVoucher = tbl_SalesDocVoucher;
                        tbl_SalesDocVoucherDetail.CardActivationID = salesDocDetailModel.CardActivationId;
                        tbl_SalesDocVoucherDetail.ItemName = salesDocDetailModel.ItemName;
                        tbl_SalesDocVoucherDetail.SoldAmount = salesDocDetailModel.SoldAmount;
                        db.Tbl_CardSaleDocVoucherDetail.AddObject(tbl_SalesDocVoucherDetail);
                        db.SaveChanges();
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
    }
}
