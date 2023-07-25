using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Data.Objects;
using System.Linq;
using System.Security.Policy;

namespace IMSDataProvider
{
    public class PhoneCardProvider
    {
        public int SaveUpdatePhoneCard(PhoneCardModel model)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                tbl_PhoneCard tbl = new tbl_PhoneCard();
                if (model.PK_PhoneCardId > 0)
                    tbl = db.tbl_PhoneCard.Where(cc => cc.PK_PhoneCardID == model.PK_PhoneCardId).FirstOrDefault();

                tbl.PhoneCard = model.PhoneCard;
                tbl.Price = model.Price;
                tbl.ActivationFee = model.ActivationFee;
                tbl.GST = model.GST;
                tbl.UpdatedBy = model.CreatedBy;
                tbl.UpdatedDate = DateTime.Now;
                if (model.PK_PhoneCardId == 0)
                {
                    tbl.CreatedBy = model.CreatedBy;
                    tbl.CreatedDate = DateTime.Now;
                    tbl.StrCreatedDate = model.StrCreatedDate;
                    db.tbl_PhoneCard.AddObject(tbl);

                }
                db.SaveChanges();
                return (int)ScreenMessageEnum.RecordSavedSuccessfully;
            }
        }
        public List<PhoneCardSalesDocVoucherDetailModel> GetPhoneCard(string strDate, string siteId)
        {

            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                try
                {
                    List<PhoneCardSalesDocVoucherDetailModel> phoneCardSaleVoucher = db.sp_GetPhoneCardVoucherDetail(siteId, strDate)
                                .Select(cc => new PhoneCardSalesDocVoucherDetailModel
                                {
                                    PK_PhoneCardId = cc.PK_PhoneCardId,
                                    PhoneCardSaleVoucherNo = cc.PhoneCardSaleVoucherNo,
                                    PhoneCard = cc.PhoneCard,
                                    Price = cc.Price,
                                    ActivationFee = cc.ActivationFee,
                                    GST = cc.GST ?? 0,
                                    Quantity = cc.Quantity,
                                    App1Comment = cc.App1Comment,
                                    App2Comment = cc.App2Comment,
                                    App3Comment = cc.App3Comment,
                                    ItemId = cc.ItemId,
                                    SerialNo = cc.SerialNo,
                                    Total = cc.Total
                                }).ToList();
                    return phoneCardSaleVoucher;
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }
        public PhoneCardModel GetItemByItemId(decimal pkItemId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                PhoneCardModel result = db.tbl_PhoneCard.Where(cc => cc.PK_PhoneCardID == pkItemId)
                      .Select(cc => new PhoneCardModel
                      {
                          PK_PhoneCardId = cc.PK_PhoneCardID,
                          PhoneCard = cc.PhoneCard,
                          Price = cc.Price,
                          ActivationFee = cc.ActivationFee,
                          GST = cc.GST ?? 0M,
                          StrCreatedDate = cc.StrCreatedDate
                      }).FirstOrDefault();
                return result;
            }
        }
        public PhoneCardModel GetItemByItemId(string pkItem)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                PhoneCardModel result = db.tbl_PhoneCard.Where(cc => cc.PhoneCard == pkItem)
                      .Select(cc => new PhoneCardModel
                      {
                          PK_PhoneCardId = cc.PK_PhoneCardID,
                          PhoneCard = cc.PhoneCard,
                          Price = cc.Price,
                          ActivationFee = cc.ActivationFee,
                          GST = cc.GST ?? 0M,
                          StrCreatedDate = cc.StrCreatedDate
                      }).FirstOrDefault();
                return result;
            }
        }
        public string GenerateVoucherNo(string vendorId, string siteid)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    string intialLetter = "PH";
                    string voucherNumber = string.Empty;
                    int count = db.Tbl_PhoneCardSaleVoucher.Count();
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
        public static int DeleteItem(decimal pk_itemId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    //Tbl_SalesDocVoucherDetail 
                    tbl_PhoneCard item = new tbl_PhoneCard();
                    Tbl_PhoneCardSaleVoucher itemSale = new Tbl_PhoneCardSaleVoucher();
                    bool result = false;
                    item = db.tbl_PhoneCard.SingleOrDefault(cc => cc.PK_PhoneCardID == pk_itemId);

                    bool IsUsed = db.Tbl_PhoneCardSaleVoucherDetail.Any(cc => cc.PK_PhoneCardID == item.PK_PhoneCardID);
                    if (!IsUsed)
                    {
                        if (item != null)
                        {
                            item.IsDeleted = true;
                            item.DeletedDate = DateTime.Now;
                            result = db.SaveChanges() > 0 ? true : false;
                        }
                        return (int)ScreenMessageEnum.RecordDeletedSuccessfully;
                    }
                    else return (int)ScreenMessageEnum.CannotDeleteRecordRecordIsInUse;
                }
            }
            catch (Exception) { return (int)ScreenMessageEnum.SomethingWentWorng; }
        }
        //public PhoneCardModel PhoneCardSalesDocVoucher()
        //{
        //    try
        //    {
        //        using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
        //        {
        //            PhoneCardModel salesDocVoucherModel = new PhoneCardModel();
        //            Tbl_PhoneCardSaleVoucherDetail tbl_SalesDocVoucherDetail = new Tbl_PhoneCardSaleVoucherDetail();
        //            Tbl_PhoneCardSaleVoucher phoneCardSaleVoucher = new Tbl_PhoneCardSaleVoucher();
        //            // Getting All Items List
        //            var itemList = new PhoneCardProvider().GetPhoneCard();

        //            //// Getting If Any Existing Voucher Is Saved
        //            salesDocVoucherModel = db.Tbl_PhoneCardSaleVoucher.ToList()
        //                                                                                  .Select(cc => new PhoneCardModel
        //                                                                                  {
        //                                                                                      PhoneCardSaleVoucherNo = cc.PhoneCardSaleVoucherNo,
        //                                                                                      SiteId = cc.SiteID,
        //                                                                                      StrSessionDate = cc.StrSessionDate,
        //                                                                                      App1Comment = cc.App1Comment,
        //                                                                                      App1 = cc.App1,
        //                                                                                      App2Comment = cc.App2Comment,
        //                                                                                      App2 = cc.App2,
        //                                                                                      App3Comment = cc.App3Comment,
        //                                                                                      App3 = cc.App3,
        //                                                                                      App4Comment = cc.App4Comment,
        //                                                                                      App4 = cc.App4,
        //                                                                                      SalesDocVoucherDetailModelList = cc.Tbl_PhoneCardSaleVoucherDetail.ToList()
        //                                                                                      .Select(dd => new PhoneCardSalesDocVoucherDetailModel
        //                                                                                      {
        //                                                                                          PhoneCardSaleVoucherId = dd.PhoneCardSaleVoucherID,
        //                                                                                          PK_PhoneCardId = dd.PK_PhoneCardID,
        //                                                                                          Rate = dd.tbl_PhoneCard.Price,
        //                                                                                          GST = dd.tbl_PhoneCard.GST ?? 0M,
        //                                                                                          Quantity = dd.Quantity,
        //                                                                                          Total = dd.Total
        //                                                                                      }).ToList(),

        //                                                                                  }).FirstOrDefault();

        //            //// Initializing With Default Values If No Voucher Found.!!
        //            if (salesDocVoucherModel == null)
        //                salesDocVoucherModel = new PhoneCardModel();


        //            // Getting All Items With Existing Voucher Values, If Any.
        //            foreach (var item in itemList)
        //            {
        //                PhoneCardModel itemModel = new PhoneCardModel();
        //                itemModel.PK_PhoneCardId = item.PK_PhoneCardId;
        //                itemModel.PhoneCard = item.PhoneCard;
        //                itemModel.ActivationFee = item.ActivationFee;
        //                itemModel.GST = item.GST;
        //                itemModel.Price = item.Price;
        //                //if (salesDocVoucherModel.SalesDocVoucherDetailModelList.Count > 0 || salesDocVoucherModel != null)
        //                //{
        //                //    var vchrDtl = salesDocVoucherModel.SalesDocVoucherDetailModelList.Where(cc => cc.PK_PhoneCardId == item.PK_PhoneCardId).FirstOrDefault();
        //                //    if (vchrDtl != null)
        //                //    {
        //                //        //itemModel.Quantity = vchrDtl.Quantity;
        //                //        //itemModel.Price = vchrDtl.pr
        //                //        //itemModel.GST = vchrDtl.GST;
        //                //        //itemModel.ActivationFee = vchrDtl.ActivationFee;
        //                //        //itemModel.Total = vchrDtl.Total;
        //                //    }
        //                //}
        //                //itemModel.VoucherQuantity = itemModel.OutwardQuantity;
        //                salesDocVoucherModel.SalesDocVoucherItemList.Add(itemModel);
        //            }
        //            return salesDocVoucherModel;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        string errorMsg = ex.Message;
        //        return new PhoneCardModel();
        //    }

        //}


        public int SavePhoneSaleDocVoucher(PhoneCardModel model)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    Tbl_PhoneCardSaleVoucher phoneCardSalesDocVoucher = new Tbl_PhoneCardSaleVoucher();
                    Tbl_PhoneCardSaleVoucherDetail tblPhoneCardSaleVoucherDetail = new Tbl_PhoneCardSaleVoucherDetail();

                    if (model.PhoneCardSaleVoucherId > 0)
                        phoneCardSalesDocVoucher = db.Tbl_PhoneCardSaleVoucher.Where(cc => cc.PhoneCardSaleVoucherID == model.PhoneCardSaleVoucherId).FirstOrDefault();

                    phoneCardSalesDocVoucher.PhoneCardSaleVoucherNo = model.PhoneCardSaleVoucherNo;

                    if (model.TotalQuantity > 0M)
                        phoneCardSalesDocVoucher.TotalQuantity = model.TotalQuantity;
                    if (model.TotalAmount > 0M)
                        phoneCardSalesDocVoucher.TotalAmount = model.TotalAmount;

                    phoneCardSalesDocVoucher.SiteID = model.SiteId;
                    if (model.App1 != null)
                        phoneCardSalesDocVoucher.App1 = model.App1;
                    phoneCardSalesDocVoucher.App1Comment = model.App1Comment;
                    if (model.App2 != null)
                        phoneCardSalesDocVoucher.App2 = model.App2;
                    phoneCardSalesDocVoucher.App2Comment = model.App2Comment;

                    if (model.PhoneCardSaleVoucherId == 0)
                    {
                        phoneCardSalesDocVoucher.CreatedDate = DateTime.Now;
                        phoneCardSalesDocVoucher.StrSessionDate = Convert.ToDateTime(model.StrSessionDate);
                        phoneCardSalesDocVoucher.CreatedBy = model.CreatedBy;
                        db.Tbl_PhoneCardSaleVoucher.AddObject(phoneCardSalesDocVoucher);
                    }
                    if (model.PhoneCardSaleVoucherId > 0)
                    {
                        // Deleting Existing Records.
                        var physicalInvDocDtlList = db.Tbl_PhoneCardSaleVoucherDetail.Where(cc => cc.PhoneCardSaleVoucherID == model.PhoneCardSaleVoucherId).ToList();
                        foreach (var phyDocDtl in physicalInvDocDtlList)
                        {
                            db.Tbl_PhoneCardSaleVoucherDetail.DeleteObject(phyDocDtl);
                            db.SaveChanges();
                        }
                    }
                    foreach (var phyDocDetailModel in model.SalesDocVoucherDetailModelList)
                    {
                        tblPhoneCardSaleVoucherDetail = new Tbl_PhoneCardSaleVoucherDetail();
                        tblPhoneCardSaleVoucherDetail.Tbl_PhoneCardSaleVoucher = phoneCardSalesDocVoucher;
                        tblPhoneCardSaleVoucherDetail.PK_PhoneCardID = phyDocDetailModel.PK_PhoneCardId;
                        tblPhoneCardSaleVoucherDetail.Quantity = phyDocDetailModel.Quantity;
                        tblPhoneCardSaleVoucherDetail.Total = phyDocDetailModel.Total;
                        db.Tbl_PhoneCardSaleVoucherDetail.AddObject(tblPhoneCardSaleVoucherDetail);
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
    }
}
