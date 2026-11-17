
#region [ Namespaces ]

using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Data.Objects;
using System.Linq;

#endregion

namespace IMSDataProvider
{
    public class InvoiceProvider
    {
        #region [Generate Reciept No By SiteId]
        /// <summary>
        /// Data Provider - Generate Reciept No By SiteId
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public string GenerateRecieptNoBySiteId(string str)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    string recieptNumber = string.Empty;
                    decimal generateRecieptNo = db.tbl_Invoice.Count();
                    if (generateRecieptNo == 0) recieptNumber = $"{str}1";
                    else recieptNumber = str + (++generateRecieptNo);
                    return recieptNumber;
                }
            }
            catch (Exception) { return string.Empty; }
        }
        #endregion

        #region[Save Update Invoice]
        /// <summary>
        /// Data Provider : Save Update Invoice
        /// </summary>
        /// <param name="invoiceModel"></param>
        /// <returns></returns>
        public int SaveUpdateInvoice(InvoiceModel invoiceModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    tbl_Invoice tblInvoice = new tbl_Invoice();
                    Tbl_InvoiceDetail tblInvoiceDetail = new Tbl_InvoiceDetail();
                    Tbl_ItemInventory tbl_ItemInventory = new Tbl_ItemInventory();
                    //Tbl_LedgerTransaction tbl_LedgerTransaction = new Tbl_LedgerTransaction();
                    if (invoiceModel.InvoiceId > 0) tblInvoice = db.tbl_Invoice.Where(cc => cc.InvoiceID == invoiceModel.InvoiceId).FirstOrDefault();
                    if (tblInvoice != null)
                    {
                        tblInvoice.SNo = invoiceModel.SNo;
                        tblInvoice.CompId = invoiceModel.CompanyId;
                        tblInvoice.SiteId = invoiceModel.SiteId;
                        tblInvoice.ReceiptNo = invoiceModel.ReceiptNo;
                        tblInvoice.ReceiptDate = invoiceModel.ReceiptDate;
                        tblInvoice.StrReceiptDate = invoiceModel.StrReceiptDate;
                        tblInvoice.InvoiceNo = invoiceModel.InvoiceNo;
                        tblInvoice.InvoiceFileName = invoiceModel.InvoiceFileName;
                        tblInvoice.InvoiceDate = invoiceModel.InvoiceDate;
                        tblInvoice.IsCashPaid = invoiceModel.IsCashPaid;
                        if (invoiceModel.AmountPaidByDrawer != 0M)
                            tblInvoice.AmountPaidByDrawer = invoiceModel.AmountPaidByDrawer;
                        if (invoiceModel.AmountPaidBySafe != 0M)
                            tblInvoice.AmountPaidBySafe = invoiceModel.AmountPaidBySafe;
                        if (invoiceModel.PONo != null)
                            tblInvoice.PONo = invoiceModel.PONo;
                        if (invoiceModel.PODate != DateTime.MinValue)
                            tblInvoice.PODate = invoiceModel.PODate;
                        if (invoiceModel.DeliveryDocumentNo != null)
                            tblInvoice.DlvDocNo = invoiceModel.DeliveryDocumentNo;
                        if (invoiceModel.DeliveryDocumentDate != DateTime.MinValue)
                            tblInvoice.DlvDocDate = invoiceModel.DeliveryDocumentDate;
                        tblInvoice.VendorID = invoiceModel.VendorId;
                        if (invoiceModel.Vendor != null)
                            tblInvoice.Vendor = invoiceModel.Vendor;
                        if (invoiceModel.Address != null)
                            tblInvoice.Address = invoiceModel.Address;
                        tblInvoice.InitiateBy = invoiceModel.InitiateBy;
                        tblInvoice.InitiateDate = DateTime.Now;
                        tblInvoice.InitiateComment = invoiceModel.InitiateComment;
                        if (invoiceModel.App1 != null)
                            tblInvoice.App1 = invoiceModel.App1;
                        if (invoiceModel.App1Date != DateTime.MinValue)
                            tblInvoice.App1Date = invoiceModel.App1Date;
                        tblInvoice.App1Comment = invoiceModel.App1Comment;
                        if (invoiceModel.App2 != null)
                            tblInvoice.App2 = invoiceModel.App2;
                        if (invoiceModel.App2Date != DateTime.MinValue)
                            tblInvoice.App2Date = invoiceModel.App2Date;
                        tblInvoice.App2Comment = invoiceModel.App2Comment;
                        if (invoiceModel.App3 != null)
                            tblInvoice.App3 = invoiceModel.App3;
                        if (invoiceModel.App3Date != DateTime.MinValue)
                            tblInvoice.App3Date = invoiceModel.App3Date;
                        tblInvoice.App3Comment = invoiceModel.App3Comment;
                        if (invoiceModel.App4 != null)
                            tblInvoice.App4 = invoiceModel.App4;
                        if (invoiceModel.App4Date != DateTime.MinValue)
                            tblInvoice.App4Date = invoiceModel.App4Date;
                        tblInvoice.App4Comment = invoiceModel.App4Comment;
                        if (invoiceModel.App5 != null)
                            tblInvoice.App5 = invoiceModel.App5;
                        if (invoiceModel.App5Date != DateTime.MinValue)
                            tblInvoice.App5Date = invoiceModel.App5Date;
                        tblInvoice.App5Comment = invoiceModel.App5Comment;
                        tblInvoice.PrintComment = invoiceModel.PrintComment;
                        tblInvoice.GeneralComment = invoiceModel.GeneralComment;
                        tblInvoice.Status = invoiceModel.Status;
                        if (invoiceModel.PrintDate != DateTime.MinValue)
                            tblInvoice.PrintDate = invoiceModel.PrintDate;
                        if (invoiceModel.ClaimFormNo != null)
                            tblInvoice.ClaimFormNo = invoiceModel.ClaimFormNo;
                        tblInvoice.CheckedBy = invoiceModel.CheckedBy;
                        tblInvoice.VerifiedBy = invoiceModel.VerifiedBy;
                        tblInvoice.InvoiceAmount = invoiceModel.InvoiceAmount;
                        tblInvoice.InvoiceGSTAmount = invoiceModel.InvoiceGstAmount;
                        tblInvoice.InvoiceTotalAmount = invoiceModel.InvoiceTotalAmount;
                        tblInvoice.EntryDate = invoiceModel.SessionEntryDate;
                        tblInvoice.UpdatedDate = DateTime.Now;
                        tblInvoice.UpdatedBy = invoiceModel.InitiateBy;
                        tblInvoice.IsApproved = invoiceModel.IsApproved;
                        tblInvoice.InvoicePSTAmount = invoiceModel.InvoicePstAmount;
                        if (invoiceModel.Status >= 0)
                            tblInvoice.Status = invoiceModel.Status;
                        tblInvoice.EODFileID = invoiceModel.EODFileID;
                        if (invoiceModel.InvoiceId == 0)
                        {
                            tblInvoice.InitiateBy = invoiceModel.InitiateBy;
                            db.tbl_Invoice.AddObject(tblInvoice);
                            db.SaveChanges();
                        }
                        var itemInvList = db.Tbl_InvoiceDetail.Where(cc => cc.InvoiceID == tblInvoice.InvoiceID).ToList();
                        foreach (var item1 in itemInvList)
                        {
                            var itemInventories = db.Tbl_ItemInventory.Where(cc => cc.InvoiceDetailID == item1.InvoiceDetailID).ToList();
                            foreach (var items in itemInventories)
                            {
                                db.Tbl_ItemInventory.DeleteObject(items);
                            }
                            db.SaveChanges();
                        }
                        // Deleting Existing Records.
                        var itemLst = db.Tbl_InvoiceDetail.Where(cc => cc.InvoiceID == tblInvoice.InvoiceID).ToList();
                        foreach (var itemdel in itemLst)
                        {
                            db.Tbl_InvoiceDetail.DeleteObject(itemdel);
                            db.SaveChanges();

                        }
                        // Saving New Records in Save/Update.
                        foreach (var pItem in invoiceModel.InvoiceModelList)
                        {
                            tblInvoiceDetail = new Tbl_InvoiceDetail();
                            if (tblInvoiceDetail.InvoiceID > 0) tblInvoiceDetail = db.Tbl_InvoiceDetail.Where(cc => cc.InvoiceID == tblInvoice.InvoiceID).FirstOrDefault();
                            if (tblInvoiceDetail != null)
                                tblInvoiceDetail = new Tbl_InvoiceDetail();
                            tblInvoiceDetail.InvoiceID = tblInvoice.InvoiceID;
                            tblInvoiceDetail.EntryDate = DateTime.Now;
                            tblInvoiceDetail.Pk_ItemId = pItem.Pk_ItemId;
                            tblInvoiceDetail.UOMID = pItem.UOMId;
                            tblInvoiceDetail.UOMValue = pItem.UOMValue;
                            tblInvoiceDetail.Qty = pItem.Quantity;
                            tblInvoiceDetail.OrderedQuantity = pItem.OrderedQunatity;
                            //tblInvoiceDetail.UOMCompoundValue = pItem.UOMCompoundValue;
                            //if (pItem.UOMCompoundValue > 0M)
                            //    tblInvoiceDetail.Qty = pItem.Quantity * pItem.UOMCompoundValue;
                            //else
                            //    tblInvoiceDetail.Qty = pItem.Quantity;
                            //if (pItem.UOMCompoundValue > 0M)
                            //    tblInvoiceDetail.OrderedQuantity = pItem.OrderedQunatity * pItem.UOMCompoundValue;
                            //else
                            //    tblInvoiceDetail.OrderedQuantity = pItem.OrderedQunatity;
                            tblInvoiceDetail.Rate = pItem.Rate;
                            tblInvoiceDetail.Amount = pItem.Amount;
                            tblInvoiceDetail.GST = pItem.GST;
                            tblInvoiceDetail.TotAmount = pItem.TotalAmount;
                            if (pItem.IsShortage)
                            {
                                tblInvoiceDetail.Qty = pItem.Quantity;
                                tblInvoiceDetail.RecievedQty = pItem.RecievedQty;
                                tblInvoiceDetail.IsShortage = true;
                                //if (pItem.UOMCompoundValue > 0M)
                                //    tblInvoiceDetail.Qty = pItem.Quantity * pItem.UOMCompoundValue;
                                //else
                                //    tblInvoiceDetail.Qty = pItem.Quantity;
                                //if (pItem.UOMCompoundValue > 0M)
                                //    tblInvoiceDetail.RecievedQty = pItem.RecievedQty * pItem.UOMCompoundValue;
                                //else
                                //    tblInvoiceDetail.RecievedQty = pItem.RecievedQty;
                                tblInvoiceDetail.ClaimedAmount = pItem.ClaimedAmount;
                                tblInvoiceDetail.ClaimedGST = pItem.ClaimedGST;
                                tblInvoiceDetail.ClaimedTotalAmount = pItem.ClaimedTotalAmount;
                                //tblInvoiceDetail.ClaimNo = pItem.ClaimNo;
                                //if (pItem.ClaimDate != DateTime.MinValue)
                                //   tblInvoiceDetail.ClaimDate = pItem.ClaimDate;
                            }
                            db.Tbl_InvoiceDetail.AddObject(tblInvoiceDetail);
                            db.SaveChanges();
                        }
                        db.SaveChanges();

                        /**************** Debit Entires - To Item And GST/HST Paid­ Suppliers ****************/
                        /**************************************************************************************/
                        // Deleting Existing Records.
                        //var itemList = db.Tbl_LedgerTransaction.Where(cc => cc.InvoiceID == tblInvoice.InvoiceID).ToList();
                        //foreach (var itemdelete in itemList)
                        //{
                        //    db.Tbl_LedgerTransaction.DeleteObject(itemdelete);
                        //    db.SaveChanges();
                        //}
                        //int vendorLedgerId = GetVendorLedgerIdByVendorId(tblInvoice.VendorID);
                        foreach (var invoiceDtl in tblInvoice.Tbl_InvoiceDetail)//.Where(cc => !cc.IsShortage)) comment by ms 5-sep21 bacuse if invoice having Shortage this entry not populate in tbl_ItemInventory
                        {
                            //if i = 0: for Purchase Debit; if i = 1: for GST Detbit for ledger no avail;
                            //for (int i = 0; i < 2; i++)
                            //{
                            //    tbl_LedgerTransaction = new Tbl_LedgerTransaction();
                            //    tbl_LedgerTransaction.VoucherTypeID = (int)VoucherTypeEnum.PurchaseVoucher;
                            //    tbl_LedgerTransaction.CrAmount = 0M;
                            //    tbl_LedgerTransaction.DrAmount = i == 0 ? invoiceDtl.Amount ?? 0M : invoiceDtl.GST ?? 0M;
                            //    tbl_LedgerTransaction.LedgerID = i == 0 ?
                            //        invoiceDtl.tbl_Item.Tbl_ItemCategory.InventoryLedgerID ?? 0 : 11; // GST/HST Paid  ­ Suppliers
                            //    tbl_LedgerTransaction.InvoiceID = tblInvoice.InvoiceID;
                            //    tbl_LedgerTransaction.ReferenceNo = tblInvoice.InvoiceNo;
                            //    tbl_LedgerTransaction.ReferenceDate = tblInvoice.InvoiceDate;
                            //    tbl_LedgerTransaction.CreatedBy = invoiceModel.CreatedBy;
                            //    tbl_LedgerTransaction.CreatedDate = DateTime.Now;
                            //    db.Tbl_LedgerTransaction.AddObject(tbl_LedgerTransaction);
                            //    db.SaveChanges();
                            //}

                            /**************** Inward Entry in Item Inventory  ****************/
                            /*****************************************************************/
                            var ParentItem = db.tbl_Item.Where(cc => cc.Pk_ItemId == invoiceDtl.Pk_ItemId && cc.IsDeleted == false).ToList();
                            int Parent = 0;
                            if (ParentItem.Count > 0)
                            {
                                Parent = Convert.ToInt32(ParentItem[0].ParentItem);
                            }
                            tbl_ItemInventory = new Tbl_ItemInventory();
                            if (Parent > 0)
                            { tbl_ItemInventory.Pk_ItemId = Parent; }
                            else
                            {
                                tbl_ItemInventory.Pk_ItemId = invoiceDtl.Pk_ItemId;
                            }
                            tbl_ItemInventory.InvoiceDetailID = invoiceDtl.InvoiceDetailID;
                            tbl_ItemInventory.InwardQuantity = (invoiceDtl.Qty * invoiceDtl.tbl_UOMMaster.UOMCompoundValue) ?? 0M;// Tbl_ItemInventory Store InwardQuantity in pics
                            tbl_ItemInventory.OutwardQuantity = 0;
                            tbl_ItemInventory.ReferenceDate = invoiceDtl.tbl_Invoice.ReceiptDate;
                            tbl_ItemInventory.SiteId = invoiceModel.SiteId;
                            tbl_ItemInventory.IsStockTransfer = false;
                            if (invoiceDtl.tbl_Item.ItemCategoryID == (int)ItemCategoryEnum.Tobacco || invoiceDtl.tbl_Item.ItemCategoryID == (int)ItemCategoryEnum.ECigarette
                                || invoiceDtl.tbl_Item.ItemCategoryID == (int)ItemCategoryEnum.Lotto)
                                tbl_ItemInventory.StockPointID = (int)StockPointEnum.Store;
                            else
                                tbl_ItemInventory.StockPointID = (int)StockPointEnum.FrontOffice;
                            tbl_ItemInventory.CreatedBy = invoiceModel.CreatedBy;
                            tbl_ItemInventory.CreatedDate = DateTime.Now;

                            db.Tbl_ItemInventory.AddObject(tbl_ItemInventory);
                            db.SaveChanges();
                        } // For loops Ends

                        /**************** Credit Entry - To Vendor ms due to ledger not avail****************/
                        /**********************************************************/
                        //tbl_LedgerTransaction = new Tbl_LedgerTransaction();
                        //tbl_LedgerTransaction.VoucherTypeID = (int)VoucherTypeEnum.PurchaseVoucher;
                        //tbl_LedgerTransaction.DrAmount = 0M;
                        //tbl_LedgerTransaction.CrAmount = tblInvoice.InvoiceTotalAmount;
                        //tbl_LedgerTransaction.LedgerID = vendorLedgerId;
                        //tbl_LedgerTransaction.InvoiceID = tblInvoice.InvoiceID;
                        //tbl_LedgerTransaction.ReferenceNo = tblInvoice.InvoiceNo;
                        //tbl_LedgerTransaction.ReferenceDate = tblInvoice.InvoiceDate;
                        //tbl_LedgerTransaction.CreatedBy = invoiceModel.CreatedBy;
                        //tbl_LedgerTransaction.CreatedDate = DateTime.Now;
                        //db.Tbl_LedgerTransaction.AddObject(tbl_LedgerTransaction);
                    }
                    db.SaveChanges();
                    return invoiceModel.InvoiceId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
                }
            }
            catch (Exception ex)
            {
                throw ex;
                //string errorMsg = ex.Message; return 0;
            }
        }
        public int SaveUpdateOtherInvoice(InvoiceModel invoiceModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    tbl_OtherInvoice tblInvoice = new tbl_OtherInvoice();
                    Tbl_InvoiceDetail tblInvoiceDetail = new Tbl_InvoiceDetail();
                    Tbl_ItemInventory tbl_ItemInventory = new Tbl_ItemInventory();
                    if (invoiceModel.InvoiceId > 0) tblInvoice = db.tbl_OtherInvoice.Where(cc => cc.InvoiceID == invoiceModel.InvoiceId).FirstOrDefault();
                    if (tblInvoice != null)
                    {
                        tblInvoice.SNo = invoiceModel.SNo;
                        tblInvoice.CompId = invoiceModel.CompanyId;
                        tblInvoice.SiteId = invoiceModel.SiteId;
                        tblInvoice.ReceiptNo = invoiceModel.ReceiptNo;
                        tblInvoice.ReceiptDate = invoiceModel.ReceiptDate;
                        tblInvoice.StrReceiptDate = invoiceModel.StrReceiptDate;
                        tblInvoice.InvoiceNo = invoiceModel.InvoiceNo;
                        tblInvoice.InvoiceFileName = invoiceModel.InvoiceFileName;
                        tblInvoice.InvoiceDate = invoiceModel.InvoiceDate;
                        tblInvoice.IsCashPaid = invoiceModel.IsCashPaid;
                        if (invoiceModel.AmountPaidByDrawer != 0M)
                            tblInvoice.AmountPaidByDrawer = invoiceModel.AmountPaidByDrawer;
                        if (invoiceModel.AmountPaidBySafe != 0M)
                            tblInvoice.AmountPaidBySafe = invoiceModel.AmountPaidBySafe;
                        if (invoiceModel.PONo != null)
                            tblInvoice.PONo = invoiceModel.PONo;
                        if (invoiceModel.PODate != DateTime.MinValue)
                            tblInvoice.PODate = invoiceModel.PODate;
                        if (invoiceModel.DeliveryDocumentNo != null)
                            tblInvoice.DlvDocNo = invoiceModel.DeliveryDocumentNo;
                        if (invoiceModel.DeliveryDocumentDate != DateTime.MinValue)
                            tblInvoice.DlvDocDate = invoiceModel.DeliveryDocumentDate;
                        tblInvoice.VendorID = invoiceModel.VendorId;
                        if (invoiceModel.Vendor != null)
                            tblInvoice.Vendor = invoiceModel.Vendor;
                        if (invoiceModel.Address != null)
                            tblInvoice.Address = invoiceModel.Address;
                        tblInvoice.InitiateBy = invoiceModel.InitiateBy;
                        tblInvoice.InitiateDate = DateTime.Now;
                        tblInvoice.InitiateComment = invoiceModel.InitiateComment;
                        if (invoiceModel.App1 != null)
                            tblInvoice.App1 = invoiceModel.App1;
                        if (invoiceModel.App1Date != DateTime.MinValue)
                            tblInvoice.App1Date = invoiceModel.App1Date;
                        tblInvoice.App1Comment = invoiceModel.App1Comment;
                        if (invoiceModel.App2 != null)
                            tblInvoice.App2 = invoiceModel.App2;
                        if (invoiceModel.App2Date != DateTime.MinValue)
                            tblInvoice.App2Date = invoiceModel.App2Date;
                        tblInvoice.App2Comment = invoiceModel.App2Comment;
                        if (invoiceModel.App3 != null)
                            tblInvoice.App3 = invoiceModel.App3;
                        if (invoiceModel.App3Date != DateTime.MinValue)
                            tblInvoice.App3Date = invoiceModel.App3Date;
                        tblInvoice.App3Comment = invoiceModel.App3Comment;
                        if (invoiceModel.App4 != null)
                            tblInvoice.App4 = invoiceModel.App4;
                        if (invoiceModel.App4Date != DateTime.MinValue)
                            tblInvoice.App4Date = invoiceModel.App4Date;
                        tblInvoice.App4Comment = invoiceModel.App4Comment;
                        if (invoiceModel.App5 != null)
                            tblInvoice.App5 = invoiceModel.App5;
                        if (invoiceModel.App5Date != DateTime.MinValue)
                            tblInvoice.App5Date = invoiceModel.App5Date;
                        tblInvoice.App5Comment = invoiceModel.App5Comment;
                        tblInvoice.PrintComment = invoiceModel.PrintComment;
                        tblInvoice.Status = invoiceModel.Status;
                        if (invoiceModel.PrintDate != DateTime.MinValue)
                            tblInvoice.PrintDate = invoiceModel.PrintDate;
                        if (invoiceModel.ClaimFormNo != null)
                            tblInvoice.ClaimFormNo = invoiceModel.ClaimFormNo;
                        tblInvoice.CheckedBy = invoiceModel.CheckedBy;
                        tblInvoice.VerifiedBy = invoiceModel.VerifiedBy;
                        tblInvoice.InvoiceAmount = invoiceModel.InvoiceAmount;
                        tblInvoice.InvoiceGSTAmount = invoiceModel.InvoiceGstAmount;
                        tblInvoice.InvoiceTotalAmount = invoiceModel.InvoiceTotalAmount;
                        tblInvoice.EntryDate = invoiceModel.SessionEntryDate;
                        tblInvoice.UpdatedDate = DateTime.Now;
                        tblInvoice.UpdatedBy = invoiceModel.InitiateBy;
                        tblInvoice.IsApproved = invoiceModel.IsApproved;
                        if (invoiceModel.Status >= 0)
                            tblInvoice.Status = invoiceModel.Status;
                        tblInvoice.EODFileID = invoiceModel.EODFileID;
                        if (invoiceModel.InvoiceId == 0)
                        {
                            tblInvoice.InitiateBy = invoiceModel.InitiateBy;
                            db.tbl_OtherInvoice.AddObject(tblInvoice);
                            db.SaveChanges();
                        }
                    }
                    db.SaveChanges();
                    return invoiceModel.InvoiceId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
                }
            }
            catch (Exception ex)
            {
                throw ex;
                //string errorMsg = ex.Message; return 0;
            }
        }
        #endregion

        #region [Get Invoices By LoginId]
        /// <summary>
        /// Data Provider- Get Invoices By LoginId
        /// </summary>
        /// <param name="loginId"></param>
        /// <returns></returns>
        public List<InvoiceModel> GetInvoicesByLoginId(string loginId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<InvoiceModel> result = db.tbl_Invoice.Where(cc => cc.InitiateBy == loginId).ToList()
                        .Select(cc => new InvoiceModel
                        {
                            InvoiceId = cc.InvoiceID,
                            SNo = cc.SNo,
                            CompanyId = cc.CompId,
                            SiteId = cc.SiteId,
                            ReceiptNo = cc.ReceiptNo,
                            ReceiptDate = cc.ReceiptDate,
                            StrReceiptDate = cc.StrReceiptDate,
                            InvoiceFileName = cc.InvoiceFileName,
                            PONo = cc.PONo,
                            PODate = cc.PODate ?? default(DateTime),
                            InvoiceNo = cc.InvoiceNo,
                            InvoiceDate = cc.InvoiceDate,
                            StrInvoiceDate = cc.InvoiceDate.ToString("dd-MMM-yyyy"),
                            DeliveryDocumentNo = cc.DlvDocNo,
                            DeliveryDocumentDate = cc.DlvDocDate ?? default(DateTime),
                            VendorId = cc.VendorID,
                            Vendor = cc.tbl_Vendor.VendorName,
                            Address = cc.Address,
                            InitiateBy = cc.InitiateBy,
                            InitiateDate = cc.InitiateDate,
                            SessionEntryDate = cc.EntryDate,
                            InitiateComment = cc.InitiateComment,
                            App1 = cc.App1,
                            App2 = cc.App2,
                            App3 = cc.App3,
                            App4 = cc.App4,
                            App5 = cc.App5,
                            App1Date = cc.App1Date ?? default(DateTime),
                            App2Date = cc.App2Date ?? default(DateTime),
                            App3Date = cc.App3Date ?? default(DateTime),
                            App4Date = cc.App4Date ?? default(DateTime),
                            App5Date = cc.App5Date ?? default(DateTime),
                            App1Comment = cc.App1Comment,
                            App2Comment = cc.App2Comment,
                            App3Comment = cc.App3Comment,
                            App4Comment = cc.App4Comment,
                            App5Comment = cc.App5Comment,
                            PrintComment = cc.PrintComment,
                            PrintDate = cc.PrintDate ?? default(DateTime),
                            Status = cc.Status ?? 0,
                            ClaimFormNo = cc.ClaimFormNo,
                            CheckedBy = cc.CheckedBy,
                            VerifiedBy = cc.VerifiedBy,
                            InvoiceAmount = cc.InvoiceAmount,
                            InvoiceGstAmount = cc.InvoiceGSTAmount,
                            InvoicePstAmount = cc.InvoicePSTAmount ?? 0M,
                            InvoiceTotalAmount = cc.InvoiceTotalAmount,
                            IsCashPaid = cc.IsCashPaid,
                            AmountPaidByDrawer = cc.AmountPaidByDrawer ?? 0M,
                            AmountPaidBySafe = cc.AmountPaidBySafe ?? 0M,
                            InvoiceModelList = cc.Tbl_InvoiceDetail.Select(ii => new InvoiceDetailModel
                            {
                                InvoiceId = ii.InvoiceID,
                                InvoiceDetailId = ii.InvoiceDetailID,
                                EntryDate = ii.EntryDate ?? default(DateTime),
                                Pk_ItemId = ii.Pk_ItemId,
                                Quantity = ii.Qty ?? 0M,
                                OrderedQunatity = ii.OrderedQuantity ?? 0M,
                                Rate = ii.Rate ?? 0M,
                                Amount = ii.Amount ?? 0M,
                                GST = ii.GST ?? 0M,
                                TotalAmount = ii.TotAmount ?? 0M,
                                IsShortage = ii.IsShortage,
                                ClaimNo = ii.ClaimNo,
                                ClaimDate = ii.ClaimDate ?? default(DateTime),
                                RecievedQty = ii.RecievedQty ?? 0M,
                                ClaimedAmount = ii.ClaimedAmount ?? 0M,
                                ClaimedGST = ii.ClaimedGST ?? 0M,
                                ClaimedTotalAmount = ii.ClaimedTotalAmount ?? 0M,
                                DifferenceQty = ii.Qty - ii.RecievedQty ?? 0M,
                            }).ToList(),
                        }).ToList();
                    return result;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return new List<InvoiceModel>();
            }
        }
        #endregion

        #region [Get Invoices By LoginId]
        /// <summary>
        /// Data Provider- Get Invoices By LoginId
        /// </summary>
        /// <param name="loginId"></param>
        /// <param name="sessionEntryDate"></param>
        /// <returns></returns>
        public List<InvoiceModel> GetInvoicesByLoginIdandDate(string loginId, DateTime sessionEntryDate, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<InvoiceModel> result = db.tbl_Invoice.Where(cc => cc.ReceiptDate == sessionEntryDate && cc.SiteId == SiteCode).ToList()
                        .Select(cc => new InvoiceModel
                        {
                            InvoiceId = cc.InvoiceID,
                            SNo = cc.SNo,
                            CompanyId = cc.CompId,
                            SiteId = cc.SiteId,
                            ReceiptNo = cc.ReceiptNo,
                            ReceiptDate = cc.ReceiptDate,
                            StrReceiptDate = cc.StrReceiptDate,
                            PONo = cc.PONo,
                            PODate = cc.PODate ?? default(DateTime),
                            InvoiceNo = cc.InvoiceNo,
                            InvoiceDate = cc.InvoiceDate,
                            StrInvoiceDate = cc.InvoiceDate.ToString("dd-MMM-yyyy"),
                            DeliveryDocumentNo = cc.DlvDocNo,
                            DeliveryDocumentDate = cc.DlvDocDate ?? default(DateTime),
                            VendorId = cc.VendorID,
                            Vendor = cc.tbl_Vendor.VendorName,
                            Address = cc.Address,
                            InitiateBy = cc.InitiateBy,
                            InitiateDate = cc.InitiateDate,
                            SessionEntryDate = cc.EntryDate,
                            InitiateComment = cc.InitiateComment,
                            App1 = cc.App1,
                            App2 = cc.App2,
                            App3 = cc.App3,
                            App4 = cc.App4,
                            App5 = cc.App5,
                            App1Date = cc.App1Date ?? default(DateTime),
                            App2Date = cc.App2Date ?? default(DateTime),
                            App3Date = cc.App3Date ?? default(DateTime),
                            App4Date = cc.App4Date ?? default(DateTime),
                            App5Date = cc.App5Date ?? default(DateTime),
                            App1Comment = cc.App1Comment,
                            App2Comment = cc.App2Comment,
                            App3Comment = cc.App3Comment,
                            App4Comment = cc.App4Comment,
                            App5Comment = cc.App5Comment,
                            PrintComment = cc.PrintComment,
                            PrintDate = cc.PrintDate ?? default(DateTime),
                            Status = cc.Status ?? 0,
                            ClaimFormNo = cc.ClaimFormNo,
                            CheckedBy = cc.CheckedBy,
                            VerifiedBy = cc.VerifiedBy,
                            InvoiceAmount = cc.InvoiceAmount,
                            InvoiceGstAmount = cc.InvoiceGSTAmount,
                            InvoicePstAmount = Convert.ToDecimal(cc.InvoicePSTAmount),
                            InvoiceTotalAmount = cc.InvoiceTotalAmount,
                            IsCashPaid = cc.IsCashPaid,
                            AmountPaidByDrawer = cc.AmountPaidByDrawer ?? 0M,
                            AmountPaidBySafe = cc.AmountPaidBySafe ?? 0M,
                            InvoiceModelList = cc.Tbl_InvoiceDetail.Select(ii => new InvoiceDetailModel
                            {
                                InvoiceId = ii.InvoiceID,
                                InvoiceDetailId = ii.InvoiceDetailID,
                                EntryDate = ii.EntryDate ?? default(DateTime),
                                Pk_ItemId = ii.Pk_ItemId,
                                Quantity = ii.Qty ?? 0M,
                                OrderedQunatity = ii.OrderedQuantity ?? 0M,
                                Rate = ii.Rate ?? 0M,
                                Amount = ii.Amount ?? 0M,
                                GST = ii.GST ?? 0M,
                                TotalAmount = ii.TotAmount ?? 0M,
                                IsShortage = ii.IsShortage,
                                ClaimNo = ii.ClaimNo,
                                ClaimDate = ii.ClaimDate ?? default(DateTime),
                                RecievedQty = ii.RecievedQty ?? 0M,
                                ClaimedAmount = ii.ClaimedAmount ?? 0M,
                                ClaimedGST = ii.ClaimedGST ?? 0M,
                                ClaimedTotalAmount = ii.ClaimedTotalAmount ?? 0M,
                                DifferenceQty = ii.Qty - ii.RecievedQty ?? 0M,
                            }).ToList(),
                        }).ToList();
                    return result;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return new List<InvoiceModel>();
            }
        }

        public List<InvoiceModel> GetInvoicesByDate(DateTime sessionEntryDate, string Siteid)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<InvoiceModel> result = db.tbl_Invoice.Where(cc => cc.ReceiptDate == sessionEntryDate && cc.SiteId == Siteid).ToList()
                        .Select(cc => new InvoiceModel
                        {
                            InvoiceId = cc.InvoiceID,
                            SNo = cc.SNo,
                            CompanyId = cc.CompId,
                            SiteId = cc.SiteId,
                            ReceiptNo = cc.ReceiptNo,
                            ReceiptDate = cc.ReceiptDate,
                            StrReceiptDate = cc.StrReceiptDate,
                            PONo = cc.PONo,
                            PODate = cc.PODate ?? default(DateTime),
                            InvoiceNo = cc.InvoiceNo,
                            InvoiceDate = cc.InvoiceDate,
                            StrInvoiceDate = cc.InvoiceDate.ToString("dd-MMM-yyyy"),
                            DeliveryDocumentNo = cc.DlvDocNo,
                            DeliveryDocumentDate = cc.DlvDocDate ?? default(DateTime),
                            VendorId = cc.VendorID,
                            Vendor = cc.tbl_Vendor.VendorName,
                            Address = cc.Address,
                            InitiateBy = cc.InitiateBy,
                            InitiateDate = cc.InitiateDate,
                            SessionEntryDate = cc.EntryDate,
                            InitiateComment = cc.InitiateComment,
                            App1 = cc.App1,
                            App2 = cc.App2,
                            App3 = cc.App3,
                            App4 = cc.App4,
                            App5 = cc.App5,
                            App1Date = cc.App1Date ?? default(DateTime),
                            App2Date = cc.App2Date ?? default(DateTime),
                            App3Date = cc.App3Date ?? default(DateTime),
                            App4Date = cc.App4Date ?? default(DateTime),
                            App5Date = cc.App5Date ?? default(DateTime),
                            App1Comment = cc.App1Comment,
                            App2Comment = cc.App2Comment,
                            App3Comment = cc.App3Comment,
                            App4Comment = cc.App4Comment,
                            App5Comment = cc.App5Comment,
                            PrintComment = cc.PrintComment,
                            PrintDate = cc.PrintDate ?? default(DateTime),
                            Status = cc.Status ?? 0,
                            ClaimFormNo = cc.ClaimFormNo,
                            CheckedBy = cc.CheckedBy,
                            VerifiedBy = cc.VerifiedBy,
                            InvoiceAmount = cc.InvoiceAmount,
                            InvoiceGstAmount = cc.InvoiceGSTAmount,
                            InvoicePstAmount = cc.InvoicePSTAmount ?? 0M,
                            InvoiceTotalAmount = cc.InvoiceTotalAmount,
                            IsCashPaid = cc.IsCashPaid,
                            AmountPaidByDrawer = cc.AmountPaidByDrawer ?? 0M,
                            AmountPaidBySafe = cc.AmountPaidBySafe ?? 0M,
                            InvoiceModelList = cc.Tbl_InvoiceDetail.Select(ii => new InvoiceDetailModel
                            {
                                InvoiceId = ii.InvoiceID,
                                InvoiceDetailId = ii.InvoiceDetailID,
                                EntryDate = ii.EntryDate ?? default(DateTime),
                                Pk_ItemId = ii.Pk_ItemId,
                                Quantity = ii.Qty ?? 0M,
                                OrderedQunatity = ii.OrderedQuantity ?? 0M,
                                Rate = ii.Rate ?? 0M,
                                Amount = ii.Amount ?? 0M,
                                GST = ii.GST ?? 0M,
                                TotalAmount = ii.TotAmount ?? 0M,
                                IsShortage = ii.IsShortage,
                                ClaimNo = ii.ClaimNo,
                                ClaimDate = ii.ClaimDate ?? default(DateTime),
                                RecievedQty = ii.RecievedQty ?? 0M,
                                ClaimedAmount = ii.ClaimedAmount ?? 0M,
                                ClaimedGST = ii.ClaimedGST ?? 0M,
                                ClaimedTotalAmount = ii.ClaimedTotalAmount ?? 0M,
                                DifferenceQty = ii.Qty - ii.RecievedQty ?? 0M,
                            }).ToList(),
                        }).ToList();
                    return result;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return new List<InvoiceModel>();
            }
        }

        public List<InvoiceModel> GetOtherInvoicesByLoginIdandDate(string loginId, string sessionEntryDate, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<InvoiceModel> result = db.tbl_OtherInvoice.Where(cc => cc.InitiateBy == loginId
                    && cc.StrReceiptDate == sessionEntryDate && cc.SiteId == SiteCode).ToList()
                        .Select(cc => new InvoiceModel
                        {
                            InvoiceId = cc.InvoiceID,
                            SNo = cc.SNo,
                            CompanyId = cc.CompId,
                            SiteId = cc.SiteId,
                            ReceiptNo = cc.ReceiptNo,
                            ReceiptDate = cc.ReceiptDate,
                            StrReceiptDate = cc.StrReceiptDate,
                            PONo = cc.PONo,
                            PODate = cc.PODate ?? default(DateTime),
                            InvoiceNo = cc.InvoiceNo,
                            InvoiceDate = cc.InvoiceDate,
                            StrInvoiceDate = cc.InvoiceDate.ToString("dd-MMM-yyyy"),
                            DeliveryDocumentNo = cc.DlvDocNo,
                            DeliveryDocumentDate = cc.DlvDocDate ?? default(DateTime),
                            //VendorId = cc.VendorID,
                            Vendor = cc.tbl_Vendor.VendorName,
                            Address = cc.Address,
                            InitiateBy = cc.InitiateBy,
                            InitiateDate = cc.InitiateDate,
                            SessionEntryDate = cc.EntryDate,
                            InitiateComment = cc.InitiateComment,
                            App1 = cc.App1,
                            App2 = cc.App2,
                            App3 = cc.App3,
                            App4 = cc.App4,
                            App5 = cc.App5,
                            App1Date = cc.App1Date ?? default(DateTime),
                            App2Date = cc.App2Date ?? default(DateTime),
                            App3Date = cc.App3Date ?? default(DateTime),
                            App4Date = cc.App4Date ?? default(DateTime),
                            App5Date = cc.App5Date ?? default(DateTime),
                            App1Comment = cc.App1Comment,
                            App2Comment = cc.App2Comment,
                            App3Comment = cc.App3Comment,
                            App4Comment = cc.App4Comment,
                            App5Comment = cc.App5Comment,
                            PrintComment = cc.PrintComment,
                            PrintDate = cc.PrintDate ?? default(DateTime),
                            Status = cc.Status ?? 0,
                            ClaimFormNo = cc.ClaimFormNo,
                            CheckedBy = cc.CheckedBy,
                            VerifiedBy = cc.VerifiedBy,
                            InvoiceAmount = cc.InvoiceAmount,
                            InvoiceGstAmount = cc.InvoiceGSTAmount,
                            InvoiceTotalAmount = cc.InvoiceTotalAmount,
                            IsCashPaid = cc.IsCashPaid,
                            AmountPaidByDrawer = cc.AmountPaidByDrawer ?? 0M,
                            AmountPaidBySafe = cc.AmountPaidBySafe ?? 0M,
                        }).ToList();
                    return result;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return new List<InvoiceModel>();
            }
        }

        public List<InvoiceModel> GetOtherInvoicesByDate(string sessionEntryDate, string Siteid)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<InvoiceModel> result = db.tbl_OtherInvoice.Where(cc => cc.StrReceiptDate == sessionEntryDate && cc.SiteId == Siteid).ToList()
                        .Select(cc => new InvoiceModel
                        {
                            InvoiceId = cc.InvoiceID,
                            SNo = cc.SNo,
                            CompanyId = cc.CompId,
                            SiteId = cc.SiteId,
                            ReceiptNo = cc.ReceiptNo,
                            ReceiptDate = cc.ReceiptDate,
                            StrReceiptDate = cc.StrReceiptDate,
                            PONo = cc.PONo,
                            PODate = cc.PODate ?? default(DateTime),
                            InvoiceNo = cc.InvoiceNo,
                            InvoiceDate = cc.InvoiceDate,
                            StrInvoiceDate = cc.InvoiceDate.ToString("dd-MMM-yyyy"),
                            DeliveryDocumentNo = cc.DlvDocNo,
                            DeliveryDocumentDate = cc.DlvDocDate ?? default(DateTime),
                            //VendorId = cc.VendorID,
                            Vendor = cc.tbl_Vendor.VendorName,
                            Address = cc.Address,
                            InitiateBy = cc.InitiateBy,
                            InitiateDate = cc.InitiateDate,
                            SessionEntryDate = cc.EntryDate,
                            InitiateComment = cc.InitiateComment,
                            App1 = cc.App1,
                            App2 = cc.App2,
                            App3 = cc.App3,
                            App4 = cc.App4,
                            App5 = cc.App5,
                            App1Date = cc.App1Date ?? default(DateTime),
                            App2Date = cc.App2Date ?? default(DateTime),
                            App3Date = cc.App3Date ?? default(DateTime),
                            App4Date = cc.App4Date ?? default(DateTime),
                            App5Date = cc.App5Date ?? default(DateTime),
                            App1Comment = cc.App1Comment,
                            App2Comment = cc.App2Comment,
                            App3Comment = cc.App3Comment,
                            App4Comment = cc.App4Comment,
                            App5Comment = cc.App5Comment,
                            PrintComment = cc.PrintComment,
                            PrintDate = cc.PrintDate ?? default(DateTime),
                            Status = cc.Status ?? 0,
                            ClaimFormNo = cc.ClaimFormNo,
                            CheckedBy = cc.CheckedBy,
                            VerifiedBy = cc.VerifiedBy,
                            InvoiceAmount = cc.InvoiceAmount,
                            InvoiceGstAmount = cc.InvoiceGSTAmount,
                            InvoiceTotalAmount = cc.InvoiceTotalAmount,
                            IsCashPaid = cc.IsCashPaid,
                            AmountPaidByDrawer = cc.AmountPaidByDrawer ?? 0M,
                            AmountPaidBySafe = cc.AmountPaidBySafe ?? 0M,
                        }).ToList();
                    return result;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return new List<InvoiceModel>();
            }
        }

        public List<InvoiceModel> GetInvoicesByInvoiceIdSite(decimal InvoiceId, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<InvoiceModel> result = db.tbl_Invoice.Where(cc => cc.InvoiceID == InvoiceId && cc.SiteId == SiteCode).ToList()
                        .Select(cc => new InvoiceModel
                        {
                            InvoiceId = cc.InvoiceID,
                            SNo = cc.SNo,
                            CompanyId = cc.CompId,
                            SiteId = cc.SiteId,
                            ReceiptNo = cc.ReceiptNo,
                            ReceiptDate = cc.ReceiptDate,
                            StrReceiptDate = cc.StrReceiptDate,
                            PONo = cc.PONo,
                            PODate = cc.PODate ?? default(DateTime),
                            InvoiceNo = cc.InvoiceNo,
                            InvoiceDate = cc.InvoiceDate,
                            StrInvoiceDate = cc.InvoiceDate.ToString("dd-MMM-yyyy"),
                            DeliveryDocumentNo = cc.DlvDocNo,
                            DeliveryDocumentDate = cc.DlvDocDate ?? default(DateTime),
                            //VendorId = cc.VendorID,
                            Vendor = cc.tbl_Vendor.VendorName,
                            Address = cc.Address,
                            InitiateBy = cc.InitiateBy,
                            InitiateDate = cc.InitiateDate,
                            SessionEntryDate = cc.EntryDate,
                            InitiateComment = cc.InitiateComment,
                            App1 = cc.App1,
                            App2 = cc.App2,
                            App3 = cc.App3,
                            App4 = cc.App4,
                            App5 = cc.App5,
                            App1Date = cc.App1Date ?? default(DateTime),
                            App2Date = cc.App2Date ?? default(DateTime),
                            App3Date = cc.App3Date ?? default(DateTime),
                            App4Date = cc.App4Date ?? default(DateTime),
                            App5Date = cc.App5Date ?? default(DateTime),
                            App1Comment = cc.App1Comment,
                            App2Comment = cc.App2Comment,
                            App3Comment = cc.App3Comment,
                            App4Comment = cc.App4Comment,
                            App5Comment = cc.App5Comment,
                            PrintComment = cc.PrintComment,
                            PrintDate = cc.PrintDate ?? default(DateTime),
                            Status = cc.Status ?? 0,
                            ClaimFormNo = cc.ClaimFormNo,
                            CheckedBy = cc.CheckedBy,
                            VerifiedBy = cc.VerifiedBy,
                            InvoiceAmount = cc.InvoiceAmount,
                            InvoiceGstAmount = cc.InvoiceGSTAmount,
                            InvoicePstAmount = cc.InvoicePSTAmount ?? 0M,
                            InvoiceTotalAmount = cc.InvoiceTotalAmount,
                            IsCashPaid = cc.IsCashPaid,
                            AmountPaidByDrawer = cc.AmountPaidByDrawer ?? 0M,
                            AmountPaidBySafe = cc.AmountPaidBySafe ?? 0M,
                        }).ToList();
                    return result;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return new List<InvoiceModel>();
            }
        }

        #endregion

        #region [Get Invoices By InvoiceId]
        /// <summary>
        /// Data provider- Get Invoices By InvoiceId
        /// </summary>
        /// <param name="invoiceId"></param>
        /// <returns></returns>
        public InvoiceModel GetInvoicesByInvoiceId(decimal invoiceId, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    InvoiceModel result = db.tbl_Invoice.Where(cc => cc.InvoiceID == invoiceId && cc.SiteId == SiteCode).ToList()
                        .Select(cc => new InvoiceModel
                        {
                            InvoiceId = cc.InvoiceID,
                            InvoiceFileName = cc.InvoiceFileName,
                            SNo = cc.SNo,
                            CompanyId = cc.CompId,
                            SiteId = cc.SiteId,
                            ReceiptNo = cc.ReceiptNo,
                            ReceiptDate = cc.ReceiptDate,
                            StrReceiptDate = cc.StrReceiptDate,
                            PONo = cc.PONo,
                            PODate = cc.PODate ?? default(DateTime),
                            InvoiceNo = cc.InvoiceNo,
                            InvoiceDate = cc.InvoiceDate,

                            DeliveryDocumentNo = cc.DlvDocNo,
                            DeliveryDocumentDate = cc.DlvDocDate ?? default(DateTime),
                            VendorId = cc.VendorID,
                            Vendor = cc.tbl_Vendor.VendorName,
                            Address = cc.Address,
                            InitiateBy = cc.InitiateBy,
                            InitiateDate = cc.InitiateDate,
                            SessionEntryDate = cc.EntryDate,
                            InitiateComment = cc.InitiateComment,
                            App1 = cc.App1,
                            App2 = cc.App2,
                            App3 = cc.App3,
                            App4 = cc.App4,
                            App5 = cc.App5,
                            App1Date = cc.App1Date ?? default(DateTime),
                            App2Date = cc.App2Date ?? default(DateTime),
                            App3Date = cc.App3Date ?? default(DateTime),
                            App4Date = cc.App4Date ?? default(DateTime),
                            App5Date = cc.App5Date ?? default(DateTime),
                            App1Comment = cc.App1Comment,
                            App2Comment = cc.App2Comment,
                            App3Comment = cc.App3Comment,
                            App4Comment = cc.App4Comment,
                            App5Comment = cc.App5Comment,
                            PrintComment = cc.PrintComment,
                            PrintDate = cc.PrintDate ?? default(DateTime),
                            Status = cc.Status ?? 0,
                            ClaimFormNo = cc.ClaimFormNo,
                            CheckedBy = cc.CheckedBy,
                            VerifiedBy = cc.VerifiedBy,
                            InvoiceAmount = cc.InvoiceAmount,
                            InvoiceGstAmount = cc.InvoiceGSTAmount,
                            InvoicePstAmount = cc.InvoicePSTAmount ?? 0M,
                            InvoiceTotalAmount = cc.InvoiceTotalAmount,
                            IsCashPaid = cc.IsCashPaid,
                            AmountPaidByDrawer = cc.AmountPaidByDrawer ?? 0M,
                            AmountPaidBySafe = cc.AmountPaidBySafe ?? 0M,
                            EODFileID = cc.EODFileID,
                            GeneralComment = cc.GeneralComment,
                            InvoiceModelList = cc.Tbl_InvoiceDetail.ToList().Select(ii => new InvoiceDetailModel
                            {
                                InvoiceId = ii.InvoiceID,
                                InvoiceDetailId = ii.InvoiceDetailID,
                                EntryDate = ii.EntryDate ?? default(DateTime),
                                Pk_ItemId = ii.Pk_ItemId,
                                UOMId = ii.UOMID ?? 0,
                                UOMValue = ii.UOMValue,
                                UOMCompoundValue = ii.UOMCompoundValue ?? 0M,
                                ItemName = ii.tbl_Item.Item,
                                ItemCategoryName = ii.tbl_Item.Tbl_ItemCategory.ItemCategoryName,
                                UOM = ii.tbl_Item.UOM,
                                UOMName = ii.tbl_UOMMaster.UOMName,
                                Quantity = ii.UOMCompoundValue.HasValue ? (ii.Qty.Value / ii.UOMCompoundValue.Value) : (ii.Qty ?? 0M),
                                OrderedQunatity = ii.OrderedQuantity ?? 0M,
                                //OrderedQunatity = ii.UOMCompoundValue.HasValue ? (ii.OrderedQuantity.Value / ii.UOMCompoundValue.Value) : (ii.OrderedQuantity ?? 0M),
                                Rate = ii.Rate ?? 0M,
                                Amount = ii.Amount ?? 0M,
                                GST = ii.GST ?? 0M,
                                TotalAmount = ii.TotAmount ?? 0M,
                                IsShortage = ii.IsShortage,
                                ClaimNo = ii.ClaimNo,
                                ClaimDate = ii.ClaimDate ?? default(DateTime),
                                RecievedQty = ii.RecievedQty ?? 0M,
                                //RecievedQty = ii.RecievedQty.HasValue && ii.UOMCompoundValue.HasValue ? (ii.RecievedQty.Value / ii.UOMCompoundValue.Value) : (ii.RecievedQty ?? 0M),
                                ClaimedAmount = ii.ClaimedAmount ?? 0M,
                                ClaimedGST = ii.ClaimedGST ?? 0M,
                                ClaimedTotalAmount = ii.ClaimedTotalAmount ?? 0M,
                                DifferenceQty = ii.OrderedQuantity - ii.RecievedQty ?? 0M,
                            }).ToList(),
                        }).FirstOrDefault();
                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
                //string errorMsg = ex.Message; return new InvoiceModel();
            }
        }
        public InvoiceModel GetInvoicesDetailByInvoiceId(decimal invoiceId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    InvoiceModel result = db.tbl_Invoice.Where(cc => cc.InvoiceID == invoiceId).ToList()
                        .Select(cc => new InvoiceModel
                        {
                            InvoiceId = cc.InvoiceID,
                            InvoiceFileName = cc.InvoiceFileName,
                            SNo = cc.SNo,
                            CompanyId = cc.CompId,
                            SiteId = cc.SiteId,
                            ReceiptNo = cc.ReceiptNo,
                            ReceiptDate = cc.ReceiptDate,
                            StrReceiptDate = cc.StrReceiptDate,
                            PONo = cc.PONo,
                            PODate = cc.PODate ?? default(DateTime),
                            InvoiceNo = cc.InvoiceNo,
                            InvoiceDate = cc.InvoiceDate,

                            DeliveryDocumentNo = cc.DlvDocNo,
                            DeliveryDocumentDate = cc.DlvDocDate ?? default(DateTime),
                            VendorId = cc.VendorID,
                            Vendor = cc.tbl_Vendor.VendorName,
                            Address = cc.Address,
                            InitiateBy = cc.InitiateBy,
                            InitiateDate = cc.InitiateDate,
                            SessionEntryDate = cc.EntryDate,
                            InitiateComment = cc.InitiateComment,
                            App1 = cc.App1,
                            App2 = cc.App2,
                            App3 = cc.App3,
                            App4 = cc.App4,
                            App5 = cc.App5,
                            App1Date = cc.App1Date ?? default(DateTime),
                            App2Date = cc.App2Date ?? default(DateTime),
                            App3Date = cc.App3Date ?? default(DateTime),
                            App4Date = cc.App4Date ?? default(DateTime),
                            App5Date = cc.App5Date ?? default(DateTime),
                            App1Comment = cc.App1Comment,
                            App2Comment = cc.App2Comment,
                            App3Comment = cc.App3Comment,
                            App4Comment = cc.App4Comment,
                            App5Comment = cc.App5Comment,
                            PrintComment = cc.PrintComment,
                            PrintDate = cc.PrintDate ?? default(DateTime),
                            Status = cc.Status ?? 0,
                            ClaimFormNo = cc.ClaimFormNo,
                            CheckedBy = cc.CheckedBy,
                            VerifiedBy = cc.VerifiedBy,
                            InvoiceAmount = cc.InvoiceAmount,
                            InvoiceGstAmount = cc.InvoiceGSTAmount,
                            InvoicePstAmount = cc.InvoicePSTAmount ?? 0M,
                            InvoiceTotalAmount = cc.InvoiceTotalAmount,
                            IsCashPaid = cc.IsCashPaid,
                            AmountPaidByDrawer = cc.AmountPaidByDrawer ?? 0M,
                            AmountPaidBySafe = cc.AmountPaidBySafe ?? 0M,
                            EODFileID = cc.EODFileID,
                            GeneralComment = cc.GeneralComment,
                            InvoiceModelList = cc.Tbl_InvoiceDetail.ToList().Select(ii => new InvoiceDetailModel
                            {
                                InvoiceId = ii.InvoiceID,
                                InvoiceDetailId = ii.InvoiceDetailID,
                                EntryDate = ii.EntryDate ?? default(DateTime),
                                Pk_ItemId = ii.Pk_ItemId,
                                UOMId = ii.UOMID ?? 0,
                                UOMValue = ii.UOMValue,
                                UOMCompoundValue = ii.UOMCompoundValue ?? 0M,
                                ItemName = ii.tbl_Item.Item,
                                ItemCategoryName = ii.tbl_Item.Tbl_ItemCategory.ItemCategoryName,
                                UOM = ii.tbl_Item.UOM,
                                UOMName = ii.tbl_UOMMaster.UOMName,
                                Quantity = ii.UOMCompoundValue.HasValue ? (ii.Qty.Value / ii.UOMCompoundValue.Value) : (ii.Qty ?? 0M),
                                OrderedQunatity = ii.OrderedQuantity ?? 0M,
                                //OrderedQunatity = ii.UOMCompoundValue.HasValue ? (ii.OrderedQuantity.Value / ii.UOMCompoundValue.Value) : (ii.OrderedQuantity ?? 0M),
                                Rate = ii.Rate ?? 0M,
                                Amount = ii.Amount ?? 0M,
                                GST = ii.GST ?? 0M,
                                TotalAmount = ii.TotAmount ?? 0M,
                                IsShortage = ii.IsShortage,
                                ClaimNo = ii.ClaimNo,
                                ClaimDate = ii.ClaimDate ?? default(DateTime),
                                RecievedQty = ii.RecievedQty ?? 0M,
                                //RecievedQty = ii.RecievedQty.HasValue && ii.UOMCompoundValue.HasValue ? (ii.RecievedQty.Value / ii.UOMCompoundValue.Value) : (ii.RecievedQty ?? 0M),
                                ClaimedAmount = ii.ClaimedAmount ?? 0M,
                                ClaimedGST = ii.ClaimedGST ?? 0M,
                                ClaimedTotalAmount = ii.ClaimedTotalAmount ?? 0M,
                                DifferenceQty = ii.OrderedQuantity - ii.RecievedQty ?? 0M,
                            }).ToList(),
                        }).FirstOrDefault();
                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
                //string errorMsg = ex.Message; return new InvoiceModel();
            }
        }
        public InvoiceModel GetOtherInvoicesByInvoiceId(decimal invoiceId, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    InvoiceModel result = db.tbl_OtherInvoice.Where(cc => cc.InvoiceID == invoiceId && cc.SiteId == SiteCode).ToList()
                        .Select(cc => new InvoiceModel
                        {
                            InvoiceId = cc.InvoiceID,
                            InvoiceFileName = cc.InvoiceFileName,
                            SNo = cc.SNo,
                            CompanyId = cc.CompId,
                            SiteId = cc.SiteId,
                            ReceiptNo = cc.ReceiptNo,
                            ReceiptDate = cc.ReceiptDate,
                            StrReceiptDate = cc.StrReceiptDate,
                            PONo = cc.PONo,
                            PODate = cc.PODate ?? default(DateTime),
                            InvoiceNo = cc.InvoiceNo,
                            InvoiceDate = cc.InvoiceDate,

                            DeliveryDocumentNo = cc.DlvDocNo,
                            DeliveryDocumentDate = cc.DlvDocDate ?? default(DateTime),
                            VendorId = Convert.ToInt32(cc.VendorID),
                            Vendor = cc.tbl_Vendor.VendorName,
                            Address = cc.Address,
                            InitiateBy = cc.InitiateBy,
                            InitiateDate = cc.InitiateDate,
                            SessionEntryDate = cc.EntryDate,
                            InitiateComment = cc.InitiateComment,
                            App1 = cc.App1,
                            App2 = cc.App2,
                            App3 = cc.App3,
                            App4 = cc.App4,
                            App5 = cc.App5,
                            App1Date = cc.App1Date ?? default(DateTime),
                            App2Date = cc.App2Date ?? default(DateTime),
                            App3Date = cc.App3Date ?? default(DateTime),
                            App4Date = cc.App4Date ?? default(DateTime),
                            App5Date = cc.App5Date ?? default(DateTime),
                            App1Comment = cc.App1Comment,
                            App2Comment = cc.App2Comment,
                            App3Comment = cc.App3Comment,
                            App4Comment = cc.App4Comment,
                            App5Comment = cc.App5Comment,
                            PrintComment = cc.PrintComment,
                            PrintDate = cc.PrintDate ?? default(DateTime),
                            Status = cc.Status ?? 0,
                            ClaimFormNo = cc.ClaimFormNo,
                            CheckedBy = cc.CheckedBy,
                            VerifiedBy = cc.VerifiedBy,
                            InvoiceAmount = cc.InvoiceAmount,
                            InvoiceGstAmount = cc.InvoiceGSTAmount,
                            InvoiceTotalAmount = cc.InvoiceTotalAmount,
                            IsCashPaid = cc.IsCashPaid,
                            IsApproved = cc.IsApproved,
                            AmountPaidByDrawer = cc.AmountPaidByDrawer ?? 0M,
                            AmountPaidBySafe = cc.AmountPaidBySafe ?? 0M,
                            EODFileID = cc.EODFileID,
                            AuditStatus = cc.AuditStatus ?? 0,
                        }).FirstOrDefault();
                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
                //string errorMsg = ex.Message; return new InvoiceModel();
            }
        }
        #endregion

        #region[Post Invoice Transaction]
        /// <summary>
        /// Data Provider - Post Invoice Transaction
        /// </summary>
        /// <param name="invoiceId"></param>
        /// <returns></returns>
        public int PostInvoiceTransaction(decimal invoiceId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    bool isEntryPostable = true;
                    tbl_Invoice tblInvoice = new tbl_Invoice();
                    Tbl_ItemInventory tbl_ItemInventory = new Tbl_ItemInventory();
                    Tbl_LedgerTransaction tbl_LedgerTransaction = new Tbl_LedgerTransaction();

                    tblInvoice = db.tbl_Invoice.Include("Tbl_InvoiceDetail").Where(inv => inv.InvoiceID == invoiceId).FirstOrDefault();
                    int vendorLedgerId = GetVendorLedgerIdByVendorId(tblInvoice.VendorID);
                    if (tblInvoice != null && tblInvoice.Tbl_InvoiceDetail != null)
                    {
                        if (invoiceId > 0) tblInvoice = db.tbl_Invoice.Where(cc => cc.InvoiceID == invoiceId).FirstOrDefault();
                        if (tblInvoice != null)
                        {
                            tblInvoice.Status = 2;
                        }
                        /**************** Debit Entires - To Item And GST/HST Paid­ Suppliers ****************/
                        /**************************************************************************************/
                        foreach (var invoiceDtl in tblInvoice.Tbl_InvoiceDetail.Where(cc => !cc.IsShortage))
                        {
                            // if i = 0: for Purchase Debit; if i = 1: for GST Detbit;
                            for (int i = 0; i < 2; i++)
                            {
                                tbl_LedgerTransaction = new Tbl_LedgerTransaction();
                                tbl_LedgerTransaction.VoucherTypeID = (int)VoucherTypeEnum.PurchaseVoucher;
                                tbl_LedgerTransaction.CrAmount = 0M;
                                tbl_LedgerTransaction.DrAmount = i == 0 ? invoiceDtl.Amount ?? 0M : invoiceDtl.GST ?? 0M;
                                tbl_LedgerTransaction.LedgerID = i == 0 ?
                                    invoiceDtl.tbl_Item.Tbl_ItemCategory.InventoryLedgerID ?? 0 : 11; // GST/HST Paid  ­ Suppliers
                                tbl_LedgerTransaction.InvoiceID = tblInvoice.InvoiceID;
                                tbl_LedgerTransaction.ReferenceNo = tblInvoice.InvoiceNo;
                                tbl_LedgerTransaction.ReferenceDate = tblInvoice.InvoiceDate;
                                tbl_LedgerTransaction.CreatedBy = 1;
                                tbl_LedgerTransaction.CreatedDate = DateTime.Now;
                                if (tbl_LedgerTransaction.DrAmount == 0 && tbl_LedgerTransaction.LedgerID == 0)
                                    isEntryPostable = false;
                                else
                                    db.Tbl_LedgerTransaction.AddObject(tbl_LedgerTransaction);
                                db.SaveChanges();
                            }

                            /**************** Inward Entry in Item Inventory  ****************/
                            /*****************************************************************/
                            tbl_ItemInventory = new Tbl_ItemInventory();
                            tbl_ItemInventory.Pk_ItemId = invoiceDtl.Pk_ItemId;
                            tbl_ItemInventory.InvoiceDetailID = invoiceDtl.InvoiceDetailID;
                            tbl_ItemInventory.InwardQuantity = invoiceDtl.Qty ?? 0M;
                            tbl_ItemInventory.OutwardQuantity = 0;
                            tbl_ItemInventory.ReferenceDate = invoiceDtl.tbl_Invoice.InvoiceDate;
                            tbl_ItemInventory.SiteId = invoiceDtl.tbl_Item.SiteId;
                            tbl_ItemInventory.IsStockTransfer = false;
                            tbl_ItemInventory.StockPointID = (int)StockPointEnum.Store;
                            tbl_ItemInventory.CreatedBy = 1;
                            tbl_ItemInventory.CreatedDate = DateTime.Now;
                            if (tbl_ItemInventory.InwardQuantity == 0)
                                isEntryPostable = false;
                            //else
                            //    db.Tbl_ItemInventory.AddObject(tbl_ItemInventory);
                            //db.SaveChanges();
                        } // For loops Ends

                        /**************** Credit Entry - To Vendor ****************/
                        /**********************************************************/
                        tbl_LedgerTransaction = new Tbl_LedgerTransaction();
                        tbl_LedgerTransaction.VoucherTypeID = (int)VoucherTypeEnum.PurchaseVoucher;
                        tbl_LedgerTransaction.DrAmount = 0M;
                        tbl_LedgerTransaction.CrAmount = tblInvoice.InvoiceTotalAmount;
                        tbl_LedgerTransaction.LedgerID = vendorLedgerId;
                        tbl_LedgerTransaction.InvoiceID = tblInvoice.InvoiceID;
                        tbl_LedgerTransaction.ReferenceNo = tblInvoice.InvoiceNo;
                        tbl_LedgerTransaction.ReferenceDate = tblInvoice.InvoiceDate;
                        tbl_LedgerTransaction.CreatedBy = 1;
                        tbl_LedgerTransaction.CreatedDate = DateTime.Now;
                        if (tbl_LedgerTransaction.CrAmount == 0 && tbl_LedgerTransaction.LedgerID == 0)
                            isEntryPostable = false;
                        else
                            db.Tbl_LedgerTransaction.AddObject(tbl_LedgerTransaction);
                        if (isEntryPostable)
                            db.SaveChanges();
                    }
                    if (isEntryPostable)
                        return (int)ScreenMessageEnum.TransactionCompletedSuccessfully;
                    else
                        return (int)ScreenMessageEnum.AnErrorOccuredInTransaction;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return (int)ScreenMessageEnum.SomethingWentWorng;
            }
        }
        #endregion

        #region[Get Vendor Ledger Id By VendorId]
        /// <summary>
        /// Data Provider - Get Vendor Ledger Id By VendorId
        /// </summary>
        /// <param name="vendorId"></param>
        /// <returns></returns>
        public int GetVendorLedgerIdByVendorId(int vendorId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    int vendorLederId = db.Tbl_Ledger.Where(cc => cc.VendorID == vendorId).Select(cc => cc.LedgerID).FirstOrDefault();
                    return vendorLederId;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return 0;
            }
        }
        #endregion

        #region [Get Invoices For Auditor]
        /// <summary>
        /// /// Data provider- Get Invoices For Auditor
        /// </summary>
        /// <param name="startDt"></param>
        /// <param name="endDate"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        public List<InvoiceModel> GetInvoicesForAuditor(DateTime startDt, DateTime endDate, string siteId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    //List<InvoiceModel> result = db.tbl_Invoice.Where(cc => cc.SiteId == siteId && EntityFunctions.TruncateTime(cc.InitiateDate) >= startDt && EntityFunctions.TruncateTime(cc.InitiateDate) <= endDate).ToList()
                    List<InvoiceModel> result = db.tbl_Invoice.Where(cc => cc.SiteId == siteId && cc.IsApproved == true).ToList()
                       .Select(cc => new InvoiceModel
                       {
                           InvoiceId = cc.InvoiceID,
                           SNo = cc.SNo,
                           CompanyId = cc.CompId,
                           SiteId = cc.SiteId,
                           ReceiptNo = cc.ReceiptNo,
                           ReceiptDate = cc.ReceiptDate,
                           StrReceiptDate = cc.StrReceiptDate,
                           PONo = cc.PONo,
                           PODate = cc.PODate ?? default(DateTime),
                           InvoiceNo = cc.InvoiceNo,
                           InvoiceFileName = cc.InvoiceFileName,
                           InvoiceDate = cc.InvoiceDate,
                           StrInvoiceDate = cc.InvoiceDate.ToString("dd-MMM-yyyy"),
                           DeliveryDocumentNo = cc.DlvDocNo,
                           DeliveryDocumentDate = cc.DlvDocDate ?? default(DateTime),
                           VendorId = cc.VendorID,
                           Vendor = cc.tbl_Vendor.VendorName,
                           Address = cc.Address,
                           InitiateBy = cc.InitiateBy,
                           InitiateDate = cc.InitiateDate,
                           SessionEntryDate = cc.EntryDate,
                           InitiateComment = cc.InitiateComment,
                           App1 = cc.App1,
                           App2 = cc.App2,
                           App3 = cc.App3,
                           App4 = cc.App4,
                           App5 = cc.App5,
                           App1Date = cc.App1Date ?? default(DateTime),
                           App2Date = cc.App2Date ?? default(DateTime),
                           App3Date = cc.App3Date ?? default(DateTime),
                           App4Date = cc.App4Date ?? default(DateTime),
                           App5Date = cc.App5Date ?? default(DateTime),
                           App1Comment = cc.App1Comment,
                           App2Comment = cc.App2Comment,
                           App3Comment = cc.App3Comment,
                           App4Comment = cc.App4Comment,
                           App5Comment = cc.App5Comment,
                           PrintComment = cc.PrintComment,
                           PrintDate = cc.PrintDate ?? default(DateTime),
                           Status = cc.Status ?? 0,
                           //StrStatus=cc.Status==0?"In-Progress":"Complete",
                           StrStatus = cc.Status == 0 ? "Pending At DEO" : (cc.Status == 1 ? "Pending At Audit" : "Completed"),
                           ClaimFormNo = cc.ClaimFormNo,
                           CheckedBy = cc.CheckedBy,
                           VerifiedBy = cc.VerifiedBy,
                           InvoiceAmount = cc.InvoiceAmount,
                           InvoiceGstAmount = cc.InvoiceGSTAmount,
                           InvoicePstAmount = cc.InvoicePSTAmount ?? 0M,
                           InvoiceTotalAmount = cc.InvoiceTotalAmount,
                           InvoiceModelList = cc.Tbl_InvoiceDetail.Select(ii => new InvoiceDetailModel
                           {
                               InvoiceId = ii.InvoiceID,
                               InvoiceDetailId = ii.InvoiceDetailID,
                               EntryDate = ii.EntryDate ?? default(DateTime),
                               Pk_ItemId = ii.Pk_ItemId,
                               ItemName = ii.tbl_Item.Item,
                               UOM = ii.tbl_Item.UOM,
                               Quantity = ii.Qty ?? 0M,
                               Rate = ii.Rate ?? 0M,
                               Amount = ii.Amount ?? 0M,
                               GST = ii.GST ?? 0M,
                               TotalAmount = ii.TotAmount ?? 0M,
                               IsShortage = ii.IsShortage,
                               ClaimNo = ii.ClaimNo,
                               ClaimDate = ii.ClaimDate ?? default(DateTime),
                               RecievedQty = ii.RecievedQty ?? 0M,
                               ClaimedAmount = ii.ClaimedAmount ?? 0M,
                               ClaimedGST = ii.ClaimedGST ?? 0M,
                               ClaimedTotalAmount = ii.ClaimedTotalAmount ?? 0M,
                               DifferenceQty = ii.Qty - ii.RecievedQty ?? 0M,
                           }).ToList(),
                       }).ToList();
                    return result.OrderByDescending(cc => cc.InvoiceDate).ToList();
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return new List<InvoiceModel>();
            }
        }
        #endregion

        #region [Get Invoices For Auditor]
        /// <summary>
        /// /// Data provider- Get Invoices For Auditor
        /// </summary>
        /// <param name="startDt"></param>
        /// <param name="endDate"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        public List<InvoiceModel> GetInvoicesByStatus(DateTime startDt, DateTime endDate, int status)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<InvoiceModel> result = db.tbl_Invoice.Where(cc => cc.Status == status
                    && EntityFunctions.TruncateTime(cc.InitiateDate) >= startDt && EntityFunctions.TruncateTime(cc.InitiateDate) <= endDate).ToList()
                        .Select(cc => new InvoiceModel
                        {
                            InvoiceId = cc.InvoiceID,
                            SNo = cc.SNo,
                            CompanyId = cc.CompId,
                            SiteId = cc.SiteId,
                            ReceiptNo = cc.ReceiptNo,
                            ReceiptDate = cc.ReceiptDate,
                            StrReceiptDate = cc.StrReceiptDate,
                            PONo = cc.PONo,
                            InvoiceFileName = cc.InvoiceFileName,
                            PODate = cc.PODate ?? default(DateTime),
                            InvoiceNo = cc.InvoiceNo,
                            InvoiceDate = cc.InvoiceDate,
                            StrInvoiceDate = cc.InvoiceDate.ToString("dd-MMM-yyyy"),
                            DeliveryDocumentNo = cc.DlvDocNo,
                            DeliveryDocumentDate = cc.DlvDocDate ?? default(DateTime),
                            VendorId = cc.VendorID,
                            Vendor = cc.tbl_Vendor.VendorName,
                            Address = cc.Address,
                            InitiateBy = cc.InitiateBy,
                            InitiateDate = cc.InitiateDate,
                            SessionEntryDate = cc.EntryDate,
                            InitiateComment = cc.InitiateComment,
                            App1 = cc.App1,
                            App2 = cc.App2,
                            App3 = cc.App3,
                            App4 = cc.App4,
                            App5 = cc.App5,
                            App1Date = cc.App1Date ?? default(DateTime),
                            App2Date = cc.App2Date ?? default(DateTime),
                            App3Date = cc.App3Date ?? default(DateTime),
                            App4Date = cc.App4Date ?? default(DateTime),
                            App5Date = cc.App5Date ?? default(DateTime),
                            App1Comment = cc.App1Comment,
                            App2Comment = cc.App2Comment,
                            App3Comment = cc.App3Comment,
                            App4Comment = cc.App4Comment,
                            App5Comment = cc.App5Comment,
                            PrintComment = cc.PrintComment,
                            PrintDate = cc.PrintDate ?? default(DateTime),
                            Status = cc.Status ?? 0,
                            //StrStatus=cc.Status==0?"In-Progress":"Complete",
                            StrStatus = cc.Status == 0 ? "Pending At DEO" : cc.Status == 2 ? "Pending At Audit" : cc.Status == 3 ? "Pending At Management" : "Completed",
                            ClaimFormNo = cc.ClaimFormNo,
                            CheckedBy = cc.CheckedBy,
                            VerifiedBy = cc.VerifiedBy,
                            InvoiceAmount = cc.InvoiceAmount,
                            InvoiceGstAmount = cc.InvoiceGSTAmount,
                            InvoicePstAmount = cc.InvoicePSTAmount ?? 0M,
                            InvoiceTotalAmount = cc.InvoiceTotalAmount,
                            InvoiceModelList = cc.Tbl_InvoiceDetail.Select(ii => new InvoiceDetailModel
                            {
                                InvoiceId = ii.InvoiceID,
                                InvoiceDetailId = ii.InvoiceDetailID,
                                EntryDate = ii.EntryDate ?? default(DateTime),
                                Pk_ItemId = ii.Pk_ItemId,
                                ItemName = ii.tbl_Item.Item,
                                UOM = ii.tbl_Item.UOM,
                                Quantity = ii.Qty ?? 0M,
                                Rate = ii.Rate ?? 0M,
                                Amount = ii.Amount ?? 0M,
                                GST = ii.GST ?? 0M,
                                TotalAmount = ii.TotAmount ?? 0M,
                                IsShortage = ii.IsShortage,
                                ClaimNo = ii.ClaimNo,
                                ClaimDate = ii.ClaimDate ?? default(DateTime),
                                RecievedQty = ii.RecievedQty ?? 0M,
                                ClaimedAmount = ii.ClaimedAmount ?? 0M,
                                ClaimedGST = ii.ClaimedGST ?? 0M,
                                ClaimedTotalAmount = ii.ClaimedTotalAmount ?? 0M,
                                DifferenceQty = ii.Qty - ii.RecievedQty ?? 0M,
                            }).ToList(),
                        }).ToList();
                    return result;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return new List<InvoiceModel>();
            }
        }
        #endregion

        //public string GetCompoundValueByUOMId(int uomId)
        //{
        //    using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
        //    {
        //        var result = db.spGetUOMName(uomId).FirstOrDefault();
        //        string compoundValue = result.CompoundValue + " " + result.CompoundName;
        //        return compoundValue;
        //    }
        //}

        #region [Get CompoundValue By UOMId]
        /// <summary>
        /// Data Provider- Get CompoundValue By UOMId
        /// </summary>
        /// <param name="uomId"></param>
        /// <returns></returns>
        public string GetCompoundValueByUOMId(int uomId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                var result = db.tbl_UOMMaster.Where(cc => cc.UOMID == uomId)
                    .Select(cc => new UOMModel
                    {
                        UOMName = cc.UOMName,
                        UOMCompoundId = cc.UOMCompoundID ?? 0,
                        UOMCompoundValue = cc.UOMCompoundValue ?? 0M,

                    }).FirstOrDefault();
                string uOMCompoundName = db.tbl_UOMMaster.Where(ee => ee.UOMID == result.UOMCompoundId)
                     .Select(ee => ee.UOMName).FirstOrDefault();
                string compoundValue = result.UOMCompoundId == 0 ? result.UOMCompoundValue + " " + result.UOMName :
                    result.UOMCompoundValue + " " + uOMCompoundName;
                return compoundValue;
            }
        }
        #endregion

        //public decimal GetCompoundValueForOpeningByUOMId(int uomId)
        //{
        //    using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
        //    {
        //        var result = db.spGetUOMName(uomId).FirstOrDefault();
        //        decimal compoundValue = result.CompoundValue ?? 0M;
        //        return compoundValue;
        //    }
        //}

        #region [Get CompoundValue For Opening By UOMId]
        /// <summary>
        /// Data Provider- Get CompoundValue For Opening By UOMId
        /// </summary>
        /// <param name="uomId"></param>
        /// <returns></returns>
        public decimal GetCompoundValueForOpeningByUOMId(int uomId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal compoundValue = db.tbl_UOMMaster.Where(cc => cc.UOMID == uomId)
                    .Select(cc => cc.UOMCompoundValue ?? 0M).FirstOrDefault();

                return compoundValue;
            }
        }
        #endregion
    }
}
