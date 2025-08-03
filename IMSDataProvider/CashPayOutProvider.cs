using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Data.Objects;
using System.Linq;

namespace IMSDataProvider
{
    public class CashPayOutProvider
    {

        #region [Generate DocumentNo By SiteId]
        /// <summary>
        /// Data Provider: Generate DocumentNo By SiteId
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public string GenerateDocumentNoBySiteId(string str)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    string documentNumber = string.Empty;
                    decimal generateDocNo = db.tbl_EODCashOut.Count();
                    if (generateDocNo == 0) documentNumber = $"{str}1";
                    else documentNumber = str + (++generateDocNo);
                    return documentNumber;
                }
            }
            catch (Exception) { return string.Empty; }
        }
        #endregion

        #region [Get Vendor Items List]
        /// <summary>
        /// Data Provider: Get Vendor Items List
        /// </summary>
        /// <param name="loginId"></param>
        /// <param name="sessionEntryDate"></param>
        /// <returns></returns>
        public List<InvoiceModel> GetVendorItemsList(string loginId, string sessionEntryDate, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<InvoiceModel> result = db.tbl_Invoice.Where(cc => cc.StrReceiptDate == sessionEntryDate && cc.IsCashPaid && cc.SiteId == SiteCode).ToList()
                        .Select(cc => new InvoiceModel
                        {
                            InvoiceId = cc.InvoiceID,
                            SNo = cc.SNo,
                            CompanyId = cc.CompId,
                            SiteId = cc.SiteId,
                            ReceiptNo = cc.ReceiptNo,
                            InvoiceFileName = cc.InvoiceFileName,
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
                            InvoiceTotalAmount = cc.InvoiceTotalAmount,
                            IsCashPaid = cc.IsCashPaid,
                            AmountPaidByDrawer = cc.AmountPaidByDrawer ?? 0M,
                            AmountPaidBySafe = cc.AmountPaidBySafe ?? 0M,
                            StorePurchPO = cc.AmountPaidByDrawer + cc.AmountPaidBySafe ?? 0M,
                            InvoiceModelList = cc.Tbl_InvoiceDetail.ToList().Select(ii => new InvoiceDetailModel
                            {
                                InvoiceId = ii.InvoiceID,
                                InvoiceDetailId = ii.InvoiceDetailID,
                                EntryDate = ii.EntryDate ?? default(DateTime),
                                Pk_ItemId = ii.Pk_ItemId,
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

        #region[Save Update Cash Payout]
        /// <summary>
        /// Data Provider : Save Update Cash Payout
        /// </summary>
        /// <param name="cashPayoutModel"></param>
        /// <returns></returns>
        public int SaveUpdateCashPayout(CashPayoutModel cashPayoutModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    tbl_EODCashOut tblEODCashOut = new tbl_EODCashOut();
                    tbl_EODCashPayoutdetail tblEODCashPayoutdetail = new tbl_EODCashPayoutdetail();
                    tbl_EODFile tblEODFile = new tbl_EODFile();
                    Tbl_EODCashPayoutEmployee tblEODCashPayoutEmployee = new Tbl_EODCashPayoutEmployee();
                    Tbl_EODCashPayoutManagement tblEODCashPayoutManagement = new Tbl_EODCashPayoutManagement();
                    Tbl_EODCashReceivedEmployee TblEODCashReceivedEmployee = new Tbl_EODCashReceivedEmployee();
                    tbl_EODCashOut tblEODCashOutNew = new tbl_EODCashOut();
                    tblEODCashOutNew = db.tbl_EODCashOut.Where(cc => cc.SiteId == cashPayoutModel.SiteId && cc.TransactionDocDate == cashPayoutModel.TransactionDocDate).FirstOrDefault();
                    if (tblEODCashOutNew != null)
                    {
                        cashPayoutModel.EODCashpayoutId = tblEODCashOutNew.EODCashpayoutID;
                    }
                    if (cashPayoutModel.EODCashpayoutId > 0)
                        tblEODCashOut = db.tbl_EODCashOut.Where(cc => cc.EODCashpayoutID == cashPayoutModel.EODCashpayoutId).FirstOrDefault();
                    if (tblEODCashOut != null)
                    {
                        tblEODCashOut.SNo = cashPayoutModel.SNo;
                        tblEODCashOut.TransactionDocId = cashPayoutModel.TransactionDocId;
                        tblEODCashOut.TransactionDocDate = cashPayoutModel.TransactionDocDate;
                        tblEODCashOut.SaleType = "CashPayout";
                        tblEODCashOut.PaymentBy = cashPayoutModel.PaymentBy;
                        tblEODCashOut.CashRecieved = cashPayoutModel.CashRecieved;
                        tblEODCashOut.AvailableCashToDepositInBank = cashPayoutModel.AvailableCashToDepositInBank;
                        tblEODCashOut.ActualBankDeposit = cashPayoutModel.ActualBankDeposit;
                        tblEODCashOut.CashPayOutFromTill = cashPayoutModel.CashPayOutFromTill;
                        tblEODCashOut.CashPayoutFromDrawer = cashPayoutModel.CashPayoutFromDrawer;
                        tblEODCashOut.CashLottoPayOutFromTill = cashPayoutModel.CashLottoPayOutFromTill;
                        tblEODCashOut.TotalPayout = cashPayoutModel.TotalPayout;
                        tblEODCashOut.CashPaidToStorePurchase = cashPayoutModel.CashPaidToStorePurchase;
                        tblEODCashOut.CashPaidToEmployee = cashPayoutModel.CashPaidToEmployee;
                        tblEODCashOut.CashPaidToManagement = cashPayoutModel.CashPaidToManagement;
                        tblEODCashOut.CashShortAddedChange = cashPayoutModel.CashShortAddedChange;
                        tblEODCashOut.TotalInternalCashPaid = cashPayoutModel.TotalInternalCashPaid;
                        tblEODCashOut.CashPaidToEmmployeeName = cashPayoutModel.CashPaidToEmmployeeName;
                        tblEODCashOut.CashPaidToManagementName = cashPayoutModel.CashPaidToManagementName;
                        tblEODCashOut.GiftCertificateUSDollar = cashPayoutModel.GiftCertificateUSDollar;
                        tblEODCashOut.GrandTotalCashPaid = cashPayoutModel.GrandTotalCashPaid;
                        tblEODCashOut.InitiateComment = cashPayoutModel.InitiateComment;
                        tblEODCashOut.App1 = cashPayoutModel.App1;
                        //if (cashPayoutModel.App1Date != DateTime.MinValue)
                        //    tblEODCashOut.App1Date = cashPayoutModel.App1Date;
                        //tblEODCashOut.App1Comment = cashPayoutModel.App1Comment;
                        tblEODCashOut.App2 = cashPayoutModel.App2;
                        //if (cashPayoutModel.App2Date != DateTime.MinValue)
                        //    tblEODCashOut.App2Date = cashPayoutModel.App2Date;
                        //tblEODCashOut.App2Comment = cashPayoutModel.App2Comment;
                        tblEODCashOut.App3 = cashPayoutModel.App3;
                        //if (cashPayoutModel.App3Date != DateTime.MinValue)
                        //    tblEODCashOut.App3Date = cashPayoutModel.App3Date;
                        //tblEODCashOut.App3Comment = cashPayoutModel.App3Comment;
                        tblEODCashOut.App4 = cashPayoutModel.App4;
                        //if (cashPayoutModel.App4Date != DateTime.MinValue)
                        //    tblEODCashOut.App4Date = cashPayoutModel.App4Date;
                        //tblEODCashOut.App4Comment = cashPayoutModel.App4Comment;
                        //tblEODCashOut.App5 = cashPayoutModel.App5;
                        //if (cashPayoutModel.App5Date != DateTime.MinValue)
                        //    tblEODCashOut.App5Date = cashPayoutModel.App5Date;
                        //tblEODCashOut.App5Comment = cashPayoutModel.App5Comment;
                        tblEODCashOut.PrintComment = cashPayoutModel.PrintComment;
                        tblEODCashOut.Status = cashPayoutModel.Status;
                        if (cashPayoutModel.PrintDate != DateTime.MinValue)
                            tblEODCashOut.PrintDate = cashPayoutModel.PrintDate;
                        tblEODCashOut.CompId = cashPayoutModel.CompId;
                        tblEODCashOut.SiteId = cashPayoutModel.SiteId;
                        tblEODCashOut.CheckedBy = cashPayoutModel.CheckedBy;
                        tblEODCashOut.VerifiedBy = cashPayoutModel.VerifiedBy;
                        //tblEODCashOut.IsApproved = cashPayoutModel.IsApproved;
                        tblEODCashOut.ToSafeDrop = cashPayoutModel.ToSafeDrop;
                        tblEODCashOut.CashInHand = cashPayoutModel.CashInHand;
                        tblEODCashOut.Difference = cashPayoutModel.Difference;
                        tblEODCashOut.CashOnHand = cashPayoutModel.CashOnHand;
                        tblEODCashOut.CashReceivedRentOther = cashPayoutModel.CashReceivedRentOther;
                        tblEODCashOut.CarWash = cashPayoutModel.CarWash;
                        tblEODCashOut.USDReceived = cashPayoutModel.USDReceived;
                        tblEODCashOut.InitiateBy = cashPayoutModel.InitiateBy;
                        tblEODCashOut.InitiateDate = cashPayoutModel.InitiateDate;
                        if (cashPayoutModel.EODCashpayoutId == 0)
                        {
                            db.tbl_EODCashOut.AddObject(tblEODCashOut);
                        }
                        // Deleting Existing Records.
                        var invoiceLst = db.tbl_EODCashPayoutdetail.Where(cc => cc.EODCashpayoutID == tblEODCashOut.EODCashpayoutID).ToList();
                        foreach (var item in invoiceLst)
                        {
                            db.tbl_EODCashPayoutdetail.DeleteObject(item);
                            db.SaveChanges();
                        }
                        // Saving Record In EOdCashPayoutDetail.
                        foreach (var item in cashPayoutModel.CashPayoutModelList)
                        {
                            tblEODCashPayoutdetail = new tbl_EODCashPayoutdetail();
                            tblEODCashPayoutdetail.tbl_EODCashOut = tblEODCashOut;
                            tblEODCashPayoutdetail.InvoiceID = item.InvoiceId;
                            tblEODCashPayoutdetail.Item = item.Item;
                            tblEODCashPayoutdetail.Qty = item.Qty;
                            tblEODCashPayoutdetail.InvoiceAmount = item.InvoiceAmount;
                            tblEODCashPayoutdetail.InvoiceGST = item.InvoiceGST;
                            tblEODCashPayoutdetail.InvoiceTotalAmount = item.InvoiceTotalAmount;
                            tblEODCashPayoutdetail.InvoiceNo = item.InvoiceNo;
                            tblEODCashPayoutdetail.CashPO = item.CashPO;
                            tblEODCashPayoutdetail.Vendor = item.Vendor;
                            if (item.TDate != DateTime.MinValue)
                                tblEODCashPayoutdetail.TDate = item.TDate;
                            tblEODCashPayoutdetail.StorePurchPO = item.StorePurchPO;
                            tblEODCashPayoutdetail.ShortQty = item.ShortQty;

                            db.tbl_EODCashPayoutdetail.AddObject(tblEODCashPayoutdetail);
                        }

                        // Deleting Existing Records.
                        var fileLst = db.tbl_EODFile.Where(cc => cc.EODCashpayoutID == tblEODCashOut.EODCashpayoutID).ToList();
                        foreach (var item in fileLst)
                        {
                            db.tbl_EODFile.DeleteObject(item);
                            db.SaveChanges();
                        }

                        // Saving Record In EODFile.
                        foreach (var itemFile in cashPayoutModel.EODFileModelList)
                        {
                            tblEODFile = new tbl_EODFile();
                            tblEODFile.tbl_EODCashOut = tblEODCashOut;
                            if (itemFile.InitDate != DateTime.MinValue)
                                tblEODFile.InitDate = itemFile.InitDate;
                            tblEODFile.SaleType = itemFile.SaleType;
                            tblEODFile.SaleLink = itemFile.SaleLink;
                            tblEODFile.PhysicalName = itemFile.PhysicalName;
                            tblEODFile.Description = itemFile.Description;
                            tblEODFile.InitBy = cashPayoutModel.InitiateBy;
                            tblEODFile.InitDate = cashPayoutModel.InitiateDate;
                            tblEODFile.Status = false;
                            tblEODFile.SiteId = cashPayoutModel.SiteId;
                            db.tbl_EODFile.AddObject(tblEODFile);
                        }
                        db.SaveChanges();

                        // Deleting Existing Records.
                        var empCashPayoutLst = db.Tbl_EODCashPayoutEmployee.Where(cc => cc.EODCashpayoutID == tblEODCashOut.EODCashpayoutID).ToList();
                        foreach (var emp in empCashPayoutLst)
                        {
                            db.Tbl_EODCashPayoutEmployee.DeleteObject(emp);
                            db.SaveChanges();
                        }

                        // Saving Record In EOD CashPayout to Employee.
                        foreach (var itemEmployeeCashPayout in cashPayoutModel.CashPayoutEmployeeList)
                        {
                            tblEODCashPayoutEmployee = new Tbl_EODCashPayoutEmployee();
                            tblEODCashPayoutEmployee.tbl_EODCashOut = tblEODCashOut;
                            if (itemEmployeeCashPayout.SessionEntryDate != DateTime.MinValue)
                                tblEODCashPayoutEmployee.SessionEntryDate = itemEmployeeCashPayout.SessionEntryDate;
                            tblEODCashPayoutEmployee.CreatedBy = itemEmployeeCashPayout.CreatedBy;
                            tblEODCashPayoutEmployee.EmployeeCode = itemEmployeeCashPayout.EmployeeCode;
                            tblEODCashPayoutEmployee.EmployeeName = itemEmployeeCashPayout.EmployeeName;
                            tblEODCashPayoutEmployee.EmployeeAmount = itemEmployeeCashPayout.CashPaidAmount;
                            tblEODCashPayoutEmployee.EntryDate = DateTime.Now;
                            tblEODCashPayoutEmployee.PaymentTypeId = itemEmployeeCashPayout.PaymentTypeId;
                            tblEODCashPayoutEmployee.PaymentType = itemEmployeeCashPayout.PaymentType;
                            if (itemEmployeeCashPayout.EODCashPayoutEmployeeId == 0)
                                db.Tbl_EODCashPayoutEmployee.AddObject(tblEODCashPayoutEmployee);
                        }
                        var TblEODCashPayoutManagement = db.Tbl_EODCashPayoutManagement.Where(cc => cc.EODCashpayoutID == tblEODCashOut.EODCashpayoutID).ToList();
                        foreach (var emp in TblEODCashPayoutManagement)
                        {
                            db.Tbl_EODCashPayoutManagement.DeleteObject(emp);
                            db.SaveChanges();
                        }
                        // Saving Record In EOD CashPayout to Management Employee.
                        foreach (var itemManagementEmployeeCashPayout in cashPayoutModel.CashPayoutManagementEmployeeList)
                        {
                            tblEODCashPayoutManagement = new Tbl_EODCashPayoutManagement();
                            tblEODCashPayoutManagement.tbl_EODCashOut = tblEODCashOut;
                            if (itemManagementEmployeeCashPayout.SessionEntryDate != DateTime.MinValue)
                                tblEODCashPayoutManagement.SessionEntryDate = itemManagementEmployeeCashPayout.SessionEntryDate;
                            tblEODCashPayoutManagement.CreatedBy = itemManagementEmployeeCashPayout.CreatedBy;
                            tblEODCashPayoutManagement.ManagementEmpCode = itemManagementEmployeeCashPayout.ManagementEmpCode;
                            tblEODCashPayoutManagement.ManagementEmpName = itemManagementEmployeeCashPayout.ManagementEmpName;
                            tblEODCashPayoutManagement.ManagementEmpAmount = itemManagementEmployeeCashPayout.ManagementEmpAmount;
                            tblEODCashPayoutManagement.EntryDate = DateTime.Now;
                            if (itemManagementEmployeeCashPayout.EODCashPayoutManagementId == 0)
                                db.Tbl_EODCashPayoutManagement.AddObject(tblEODCashPayoutManagement);
                        }
                        // Deleting Existing Records.
                        var empCashReceivedList = db.Tbl_EODCashReceivedEmployee.Where(cc => cc.EODCashpayoutID == tblEODCashOut.EODCashpayoutID).ToList();
                        foreach (var emp in empCashReceivedList)
                        {
                            db.Tbl_EODCashReceivedEmployee.DeleteObject(emp);
                            db.SaveChanges();
                        }

                        foreach (var itemEmployeeCashPayout in cashPayoutModel.CashPayoutReceivedList)
                        {
                            TblEODCashReceivedEmployee = new Tbl_EODCashReceivedEmployee();
                            TblEODCashReceivedEmployee.tbl_EODCashOut = tblEODCashOut;
                            if (itemEmployeeCashPayout.SessionEntryDate != DateTime.MinValue)
                                TblEODCashReceivedEmployee.SessionEntryDate = itemEmployeeCashPayout.SessionEntryDate;
                            TblEODCashReceivedEmployee.CreatedBy = itemEmployeeCashPayout.CreatedBy;
                            TblEODCashReceivedEmployee.EmployeeCode = itemEmployeeCashPayout.EmployeeCode;
                            TblEODCashReceivedEmployee.EmployeeName = itemEmployeeCashPayout.EmployeeName;
                            TblEODCashReceivedEmployee.EmployeeAmount = itemEmployeeCashPayout.CashPaidAmount;
                            TblEODCashReceivedEmployee.EntryDate = DateTime.Now;
                            TblEODCashReceivedEmployee.PaymentTypeId = itemEmployeeCashPayout.PaymentTypeId;
                            TblEODCashReceivedEmployee.PaymentType = itemEmployeeCashPayout.PaymentType;
                            if (itemEmployeeCashPayout.EODCashReceivedEmployeeID == 0)
                                db.Tbl_EODCashReceivedEmployee.AddObject(TblEODCashReceivedEmployee);
                        }
                        db.SaveChanges();
                    }
                    return cashPayoutModel.EODCashpayoutId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return 0;
            }
        }
        #endregion

        #region [Get Eod Cash Payout Id]
        /// <summary>
        /// Data Provider- Get Eod Cash Payout Id
        /// </summary>
        /// <param name="loginId"></param>
        /// <param name="sessionEntryDate"></param>
        /// <returns></returns>
        public decimal GetEodCashPayoutId(string loginId, DateTime sessionEntryDate, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal id = db.tbl_EODCashOut.Where(cc => cc.InitiateBy == loginId && cc.TransactionDocDate == sessionEntryDate && cc.SiteId == SiteCode).Select(cc => cc.EODCashpayoutID).FirstOrDefault();
                return id;
            }
        }
        public decimal GetEodCashPayoutIdByDate(DateTime sessionEntryDate, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal id = db.tbl_EODCashOut.Where(cc => cc.TransactionDocDate == sessionEntryDate && cc.SiteId == SiteCode).Select(cc => cc.EODCashpayoutID).FirstOrDefault();
                return id;
            }
        }
        #endregion

        #region [Get Cash Payout For Grid]
        /// <summary>
        /// Data Provider- Get Cash Payout For Grid
        /// </summary>
        /// <param name="eodCashPayoutId"></param>
        /// <param name="loginId"></param>
        /// <param name="sessionEntryDate"></param>
        /// <returns></returns>
        public CashPayoutModel GetCashPayoutForGrid(decimal eodCashPayoutId, string loginId, DateTime sessionEntryDate, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    CashPayoutModel result = db.tbl_EODCashOut.Where(cc => cc.EODCashpayoutID == eodCashPayoutId && cc.TransactionDocDate == sessionEntryDate && cc.SiteId == SiteCode).ToList()
                        .Select(cc => new CashPayoutModel
                        {
                            EODCashpayoutId = cc.EODCashpayoutID,
                            SNo = cc.SNo ?? 0M,
                            TransactionDocId = cc.TransactionDocId,
                            TransactionDocDate = cc.TransactionDocDate,
                            SaleType = cc.SaleType,
                            PaymentBy = cc.PaymentBy,
                            CashRecieved = cc.CashRecieved,
                            AvailableCashToDepositInBank = cc.AvailableCashToDepositInBank ?? 0M,
                            ActualBankDeposit = cc.ActualBankDeposit ?? 0M,
                            CashPayOutFromTill = cc.CashPayOutFromTill ?? 0M,
                            CashLottoPayOutFromTill = cc.CashLottoPayOutFromTill ?? 0M,
                            TotalPayout = cc.TotalPayout ?? 0M,
                            CashPaidToStorePurchase = cc.CashPaidToStorePurchase ?? 0M,
                            CashPaidToEmployee = cc.CashPaidToEmployee ?? 0M,
                            CashPaidToManagement = cc.CashPaidToManagement ?? 0M,
                            CashShortAddedChange = cc.CashShortAddedChange ?? 0M,
                            TotalInternalCashPaid = cc.TotalInternalCashPaid ?? 0M,
                            CashPaidToEmmployeeName = cc.CashPaidToEmmployeeName,
                            CashPaidToManagementName = cc.CashPaidToManagementName,
                            GiftCertificateUSDollar = cc.GiftCertificateUSDollar ?? 0M,
                            GrandTotalCashPaid = cc.GrandTotalCashPaid ?? 0M,
                            InitiateBy = cc.InitiateBy,
                            InitiateDate = cc.InitiateDate ?? default(DateTime),
                            InitiateComment = cc.InitiateComment,
                            App1 = cc.App1,
                            App1Date = cc.App1Date ?? default(DateTime),
                            App1Comment = cc.App1Comment,
                            App2 = cc.App2,
                            App2Date = cc.App2Date ?? default(DateTime),
                            App2Comment = cc.App2Comment,
                            App3Date = cc.App3Date ?? default(DateTime),
                            App3Comment = cc.App3Comment,
                            App4 = cc.App4,
                            App4Date = cc.App4Date ?? default(DateTime),
                            App4Comment = cc.App4Comment,
                            App5 = cc.App5,
                            App5Date = cc.App5Date ?? default(DateTime),
                            App5Comment = cc.App5Comment,
                            PrintComment = cc.PrintComment,
                            Status = cc.Status ?? 0,
                            PrintDate = cc.PrintDate ?? default(DateTime),
                            CompId = cc.CompId,
                            SiteId = cc.SiteId,
                            CheckedBy = cc.CheckedBy,
                            VerifiedBy = cc.VerifiedBy,
                            ToSafeDrop = cc.ToSafeDrop ?? 0M,
                            CashInHand = cc.CashInHand ?? 0M,
                            Difference = cc.Difference ?? 0M,
                            CashOnHand = cc.CashOnHand ?? 0M,
                            CashReceivedRentOther = cc.CashReceivedRentOther ?? 0M,
                            CarWash = cc.CarWash ?? 0M,
                            IsApproved = cc.IsApproved,
                            PaymentTypeId = cc.PaymentTypeId ?? 0,
                            USDReceived = cc.USDReceived ?? 0,
                            CashPayoutModelList = cc.tbl_EODCashPayoutdetail.Select(ii => new CashPayoutDetailModel
                            {
                                EODCashpayoutDetailId = ii.EODCashpayoutDetailID,
                                EODCashpayoutId = ii.EODCashpayoutID,
                                InvoiceId = ii.InvoiceID,
                                Item = ii.Item,
                                Qty = ii.Qty ?? 0M,
                                InvoiceAmount = ii.InvoiceAmount ?? 0M,
                                InvoiceGST = ii.InvoiceGST ?? 0M,
                                InvoiceTotalAmount = ii.InvoiceTotalAmount ?? 0M,
                                InvoiceNo = ii.InvoiceNo,
                                CashPO = ii.CashPO ?? 0M,
                                Vendor = ii.Vendor,
                                TDate = ii.TDate ?? default(DateTime),
                                StorePurchPO = ii.StorePurchPO ?? 0M,
                                ShortQty = ii.ShortQty ?? 0M,
                            }).ToList(),
                            EODFileModelList = cc.tbl_EODFile.Select(ff => new EODFileModel
                            {
                                EODFileId = ff.EODFileID,
                                EODCashpayoutId = ff.EODCashpayoutID ?? 0M,
                                SaleLink = ff.SaleLink,
                                PhysicalName = ff.PhysicalName,
                                SaleType = ff.SaleType,
                                Description = ff.Description,
                                InitBy = ff.InitBy,
                                VendorId = ff.VendorId,
                                SiteId = ff.SiteId,
                                InitDate = ff.InitDate,
                                Status = ff.Status ?? false,
                                FuelSale = ff.FuelSale ?? 0M,
                                CStore = ff.CStore ?? 0M,
                                CondAccept = ff.CondAccept ?? false,
                                Struck = ff.Struck ?? false,
                                SurveyShift = ff.SurveyShift,
                            }).ToList(),
                            CashPayoutEmployeeList = cc.Tbl_EODCashPayoutEmployee.Select(ee => new CashPayoutDetailModel
                            {
                                EODCashPayoutEmployeeId = ee.EODCashPayoutEmployeeID,
                                SessionEntryDate = ee.SessionEntryDate,
                                EmployeeName = ee.EmployeeName,
                                EmployeeCode = ee.EmployeeCode,
                                CashPaidAmount = ee.EmployeeAmount,
                                CreatedBy = ee.CreatedBy,
                                PaymentTypeId = ee.PaymentTypeId ?? 0,
                                PaymentType = ee.PaymentType,
                            }).ToList(),
                            CashPayoutManagementEmployeeList = cc.Tbl_EODCashPayoutManagement.Select(mm => new CashPayoutDetailModel
                            {
                                EODCashPayoutManagementId = mm.EODCashPayoutManagementID,
                                SessionEntryDate = mm.SessionEntryDate,
                                ManagementEmpName = mm.ManagementEmpName,
                                ManagementEmpAmount = mm.ManagementEmpAmount,
                                CreatedBy = mm.CreatedBy,
                                ManagementEmpCode = mm.ManagementEmpCode,
                            }).ToList(),
                            CashPayoutReceivedList = cc.Tbl_EODCashReceivedEmployee.Select(ee => new CashPayoutDetailModel
                            {
                                EODCashPayoutEmployeeId = ee.EODCashReceivedEmployeeID,
                                SessionEntryDate = ee.SessionEntryDate,
                                EmployeeName = ee.EmployeeName,
                                EmployeeCode = ee.EmployeeCode,
                                CashPaidAmount = ee.EmployeeAmount,
                                CreatedBy = ee.CreatedBy,
                                PaymentTypeId = ee.PaymentTypeId ?? 0,
                                PaymentType = ee.PaymentType,
                            }).ToList(),
                        }).FirstOrDefault();
                    return result;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return new CashPayoutModel();
            }
        }
        #endregion

        #region [ Get Reconcile Files For CashPayout]
        /// <summary>
        /// Data Provider - Get Reconcile Files For CashPayout
        /// </summary>
        /// <param name="employeeId"></param>
        /// <param name="initDate"></param>
        /// <returns></returns>
        public List<EODFileModel> GetReconcileFilesForCashPayout(string employeeId, DateTime initDate, string SiteId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<EODFileModel> result = db.tbl_EODFile.Where(cc => cc.SaleType == "Sale" && cc.InitBy == employeeId && cc.InitDate == initDate && cc.SiteId == SiteId)
                    .Select(cc => new EODFileModel
                    {
                        EODFileId = cc.EODFileID,
                        SaleLink = cc.SaleLink,
                    }).ToList();
                return result;
            }
        }
        public List<EODFileModel> GetReconcileFilesForCashPayoutNew(string employeeId, DateTime initDate, string SiteId, string SaleType)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<EODFileModel> result = db.tbl_EODFile.Where(cc => cc.SaleType == SaleType && cc.InitBy == employeeId && cc.InitDate == initDate && cc.SiteId == SiteId)
                    .Select(cc => new EODFileModel
                    {
                        EODFileId = cc.EODFileID,
                        SaleLink = cc.SaleLink,
                    }).ToList();
                return result;
            }
        }
        #endregion

        #region [Get CashPayoutDetails For CashpayoutStatus]
        /// <summary>
        /// Data Provider- Get CashPayoutDetails For CashpayoutStatus
        /// </summary>
        /// <param name="startDt"></param>
        /// <param name="endDate"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        public List<CashPayoutModel> GetCashPayoutDetailsForCashpayoutStatus(DateTime startDt, DateTime endDate, string siteId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<CashPayoutModel> result = db.tbl_EODCashOut.Where(cc => cc.SiteId == siteId && EntityFunctions.TruncateTime(cc.InitiateDate) >= startDt && EntityFunctions.TruncateTime(cc.InitiateDate) <= endDate).ToList()
                    .Select(cc => new CashPayoutModel
                    {
                        EODCashpayoutId = cc.EODCashpayoutID,
                        SNo = cc.SNo ?? 0M,
                        TransactionDocId = cc.TransactionDocId,
                        TransactionDocDate = cc.TransactionDocDate,
                        StrTransactionDocDate = cc.TransactionDocDate.ToString("dd MMM yyyy"),
                        SaleType = cc.SaleType,
                        PaymentBy = cc.PaymentBy,
                        CashRecieved = cc.CashRecieved,
                        AvailableCashToDepositInBank = cc.AvailableCashToDepositInBank ?? 0M,
                        ActualBankDeposit = cc.ActualBankDeposit ?? 0M,
                        CashPayOutFromTill = cc.CashPayOutFromTill ?? 0M,
                        CashLottoPayOutFromTill = cc.CashLottoPayOutFromTill ?? 0M,
                        TotalPayout = cc.TotalPayout ?? 0M,
                        CashPaidToStorePurchase = cc.CashPaidToStorePurchase ?? 0M,
                        CashPaidToEmployee = cc.CashPaidToEmployee ?? 0M,
                        CashPaidToManagement = cc.CashPaidToManagement ?? 0M,
                        CashShortAddedChange = cc.CashShortAddedChange ?? 0M,
                        TotalInternalCashPaid = cc.TotalInternalCashPaid ?? 0M,
                        CashPaidToEmmployeeName = cc.CashPaidToEmmployeeName,
                        CashPaidToManagementName = cc.CashPaidToManagementName,
                        GiftCertificateUSDollar = cc.GiftCertificateUSDollar ?? 0M,
                        GrandTotalCashPaid = cc.GrandTotalCashPaid ?? 0M,
                        InitiateBy = cc.InitiateBy,
                        InitiateDate = cc.InitiateDate ?? default(DateTime),
                        InitiateComment = cc.InitiateComment,
                        App1 = cc.App1,
                        App1Date = cc.App1Date ?? default(DateTime),
                        App1Comment = cc.App1Comment,
                        App2 = cc.App2,
                        App2Date = cc.App2Date ?? default(DateTime),
                        App2Comment = cc.App2Comment,
                        App3Date = cc.App3Date ?? default(DateTime),
                        App3Comment = cc.App3Comment,
                        App4 = cc.App4,
                        App4Date = cc.App4Date ?? default(DateTime),
                        App4Comment = cc.App4Comment,
                        App5 = cc.App5,
                        App5Date = cc.App5Date ?? default(DateTime),
                        App5Comment = cc.App5Comment,
                        PrintComment = cc.PrintComment,
                        Status = cc.Status ?? 0,
                        StrStatus = cc.Status == 0 ? "In-Progress" : "Completed",
                        PrintDate = cc.PrintDate ?? default(DateTime),
                        CompId = cc.CompId,
                        SiteId = cc.SiteId,
                        CheckedBy = cc.CheckedBy,
                        VerifiedBy = cc.VerifiedBy,
                        CashPayoutModelList = cc.tbl_EODCashPayoutdetail.Select(ii => new CashPayoutDetailModel
                        {
                            EODCashpayoutDetailId = ii.EODCashpayoutDetailID,
                            EODCashpayoutId = ii.EODCashpayoutID,
                            InvoiceId = ii.InvoiceID,
                            Item = ii.Item,
                            Qty = ii.Qty ?? 0M,
                            InvoiceAmount = ii.InvoiceAmount ?? 0M,
                            InvoiceGST = ii.InvoiceGST ?? 0M,
                            InvoiceTotalAmount = ii.InvoiceTotalAmount ?? 0M,
                            InvoiceNo = ii.InvoiceNo,
                            CashPO = ii.CashPO ?? 0M,
                            Vendor = ii.Vendor,
                            TDate = ii.TDate ?? default(DateTime),
                            StorePurchPO = ii.StorePurchPO ?? 0M,
                            ShortQty = ii.ShortQty ?? 0M,
                        }).ToList(),
                        EODFileModelList = cc.tbl_EODFile.Select(ff => new EODFileModel
                        {
                            EODFileId = ff.EODFileID,
                            EODCashpayoutId = ff.EODCashpayoutID ?? 0M,
                            SaleLink = ff.SaleLink,
                            PhysicalName = ff.PhysicalName,
                            SaleType = ff.SaleType,
                            Description = ff.Description,
                            InitBy = ff.InitBy,
                            VendorId = ff.VendorId,
                            SiteId = ff.SiteId,
                            InitDate = ff.InitDate,
                            Status = ff.Status ?? false,
                            FuelSale = ff.FuelSale ?? 0M,
                            CStore = ff.CStore ?? 0M,
                            CondAccept = ff.CondAccept ?? false,
                            Struck = ff.Struck ?? false,
                            SurveyShift = ff.SurveyShift,
                        }).ToList(),
                    }).ToList();
                return result;
            }
        }
        #endregion

        #region [Get CashPayoutDetails For CashpayoutStatus By Id]
        /// <summary>
        /// Data Provider- Get Cash Payout For Grid
        /// </summary>
        /// <param name="eodCashPayoutId"></param>
        /// <param name="loginId"></param>
        /// <param name="sessionEntryDate"></param>
        /// <returns></returns>
        public CashPayoutModel GetCashPayoutDetailsForCashpayoutStatusById(decimal eodCashPayoutId, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    CashPayoutModel result = db.tbl_EODCashOut.Where(cc => cc.EODCashpayoutID == eodCashPayoutId && cc.SiteId == SiteCode).ToList()
                        .Select(cc => new CashPayoutModel
                        {
                            EODCashpayoutId = cc.EODCashpayoutID,
                            SNo = cc.SNo ?? 0M,
                            TransactionDocId = cc.TransactionDocId,
                            TransactionDocDate = cc.TransactionDocDate,
                            SaleType = cc.SaleType,
                            PaymentBy = cc.PaymentBy,
                            CashRecieved = cc.CashRecieved,
                            AvailableCashToDepositInBank = cc.AvailableCashToDepositInBank ?? 0M,
                            ActualBankDeposit = cc.ActualBankDeposit ?? 0M,
                            CashPayOutFromTill = cc.CashPayOutFromTill ?? 0M,
                            CashLottoPayOutFromTill = cc.CashLottoPayOutFromTill ?? 0M,
                            TotalPayout = cc.TotalPayout ?? 0M,
                            CashPaidToStorePurchase = cc.CashPaidToStorePurchase ?? 0M,
                            CashPaidToEmployee = cc.CashPaidToEmployee ?? 0M,
                            CashPaidToManagement = cc.CashPaidToManagement ?? 0M,
                            CashShortAddedChange = cc.CashShortAddedChange ?? 0M,
                            TotalInternalCashPaid = cc.TotalInternalCashPaid ?? 0M,
                            CashPaidToEmmployeeName = cc.CashPaidToEmmployeeName,
                            CashPaidToManagementName = cc.CashPaidToManagementName,
                            GiftCertificateUSDollar = cc.GiftCertificateUSDollar ?? 0M,
                            GrandTotalCashPaid = cc.GrandTotalCashPaid ?? 0M,
                            InitiateBy = cc.InitiateBy,
                            InitiateDate = cc.InitiateDate ?? default(DateTime),
                            InitiateComment = cc.InitiateComment,
                            App1 = cc.App1,
                            App1Date = cc.App1Date ?? default(DateTime),
                            App1Comment = cc.App1Comment,
                            App2 = cc.App2,
                            App2Date = cc.App2Date ?? default(DateTime),
                            App2Comment = cc.App2Comment,
                            App3Date = cc.App3Date ?? default(DateTime),
                            App3Comment = cc.App3Comment,
                            App4 = cc.App4,
                            App4Date = cc.App4Date ?? default(DateTime),
                            App4Comment = cc.App4Comment,
                            App5 = cc.App5,
                            App5Date = cc.App5Date ?? default(DateTime),
                            App5Comment = cc.App5Comment,
                            PrintComment = cc.PrintComment,
                            Status = cc.Status ?? 0,
                            PrintDate = cc.PrintDate ?? default(DateTime),
                            CompId = cc.CompId,
                            SiteId = cc.SiteId,
                            CheckedBy = cc.CheckedBy,
                            VerifiedBy = cc.VerifiedBy,
                            ToSafeDrop = cc.ToSafeDrop ?? 0M,
                            CashInHand = cc.CashInHand ?? 0M,
                            Difference = cc.Difference ?? 0M,
                            CashOnHand = cc.CashOnHand ?? 0M,
                            CarWash = cc.CarWash ?? 0M,
                            IsApproved = cc.IsApproved,
                            CashReceivedRentOther = cc.CashReceivedRentOther ?? 0M,
                            USDReceived = cc.USDReceived ?? 0,
                            CashPayoutModelList = cc.tbl_EODCashPayoutdetail.Select(ii => new CashPayoutDetailModel
                            {
                                EODCashpayoutDetailId = ii.EODCashpayoutDetailID,
                                EODCashpayoutId = ii.EODCashpayoutID,
                                InvoiceId = ii.InvoiceID,
                                Item = ii.Item,
                                Qty = ii.Qty ?? 0M,
                                InvoiceAmount = ii.InvoiceAmount ?? 0M,
                                InvoiceGST = ii.InvoiceGST ?? 0M,
                                InvoiceTotalAmount = ii.InvoiceTotalAmount ?? 0M,
                                InvoiceNo = ii.InvoiceNo,
                                CashPO = ii.CashPO ?? 0M,
                                Vendor = ii.Vendor,
                                TDate = ii.TDate ?? default(DateTime),
                                StorePurchPO = ii.StorePurchPO ?? 0M,
                                ShortQty = ii.ShortQty ?? 0M,
                            }).ToList(),
                            EODFileModelList = cc.tbl_EODFile.Select(ff => new EODFileModel
                            {
                                EODFileId = ff.EODFileID,
                                EODCashpayoutId = ff.EODCashpayoutID ?? 0M,
                                SaleLink = ff.SaleLink,
                                PhysicalName = ff.PhysicalName,
                                SaleType = ff.SaleType,
                                Description = ff.Description,
                                InitBy = ff.InitBy,
                                VendorId = ff.VendorId,
                                SiteId = ff.SiteId,
                                InitDate = ff.InitDate,
                                Status = ff.Status ?? false,
                                FuelSale = ff.FuelSale ?? 0M,
                                CStore = ff.CStore ?? 0M,
                                CondAccept = ff.CondAccept ?? false,
                                Struck = ff.Struck ?? false,
                                SurveyShift = ff.SurveyShift,
                            }).ToList(),
                            CashPayoutEmployeeList = cc.Tbl_EODCashPayoutEmployee.Select(ee => new CashPayoutDetailModel
                            {
                                EODCashPayoutEmployeeId = ee.EODCashPayoutEmployeeID,
                                SessionEntryDate = ee.SessionEntryDate,
                                EmployeeName = ee.EmployeeName,
                                EmployeeCode = ee.EmployeeCode,
                                CashPaidAmount = ee.EmployeeAmount,
                                CreatedBy = ee.CreatedBy,
                            }).ToList(),
                            CashPayoutManagementEmployeeList = cc.Tbl_EODCashPayoutManagement.Select(mm => new CashPayoutDetailModel
                            {
                                EODCashPayoutManagementId = mm.EODCashPayoutManagementID,
                                SessionEntryDate = mm.SessionEntryDate,
                                ManagementEmpName = mm.ManagementEmpName,
                                ManagementEmpAmount = mm.ManagementEmpAmount,
                                CreatedBy = mm.CreatedBy,
                                ManagementEmpCode = mm.ManagementEmpCode,
                            }).ToList(),
                            CashPayoutReceivedList = cc.Tbl_EODCashReceivedEmployee.Select(ee => new CashPayoutDetailModel
                            {
                                EODCashPayoutEmployeeId = ee.EODCashReceivedEmployeeID,
                                SessionEntryDate = ee.SessionEntryDate,
                                EmployeeName = ee.EmployeeName,
                                EmployeeCode = ee.EmployeeCode,
                                CashPaidAmount = ee.EmployeeAmount,
                                CreatedBy = ee.CreatedBy,
                                PaymentTypeId = ee.PaymentTypeId ?? 0,
                                PaymentType = ee.PaymentType,
                            }).ToList(),
                        }).FirstOrDefault();
                    return result;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return new CashPayoutModel();
            }
        }
        #endregion

        #region [ Get Reconcile Files For CashPayout Status]
        /// <summary>
        /// Data Provider - Get Reconcile Files For CashPayout Status
        /// </summary>
        /// <param name="employeeId"></param>
        /// <param name="initDate"></param>
        /// <returns></returns>
        public List<EODFileModel> GetReconcileFilesForCashPayoutStatus(DateTime initDate, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<EODFileModel> result = db.tbl_EODFile.Where(cc => cc.SaleType == "Sale" && cc.InitDate == initDate && cc.SiteId == SiteCode)
                    .Select(cc => new EODFileModel
                    {
                        EODFileId = cc.EODFileID,
                        SaleLink = cc.SaleLink,
                    }).ToList();
                return result;
            }
        }
        #endregion
        #region[After Audit Save Update Cash Payout]
        /// <summary>
        /// Data Provider : Save Update Cash Payout
        /// </summary>
        /// <param name="cashPayoutModel"></param>
        /// <returns></returns>
        public int AfterAuditSaveUpdateCashPayout(CashPayoutModel cashPayoutModel, string UserApp1, string UserApp2)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    tbl_EODCashOut tblEODCashOut = new tbl_EODCashOut();
                    tbl_EODCashPayoutdetail tblEODCashPayoutdetail = new tbl_EODCashPayoutdetail();
                    tbl_EODFile tblEODFile = new tbl_EODFile();
                    Tbl_EODCashPayoutEmployee tblEODCashPayoutEmployee = new Tbl_EODCashPayoutEmployee();
                    Tbl_EODCashPayoutManagement tblEODCashPayoutManagement = new Tbl_EODCashPayoutManagement();

                    if (cashPayoutModel.EODCashpayoutId > 0) tblEODCashOut = db.tbl_EODCashOut.Where(cc => cc.EODCashpayoutID == cashPayoutModel.EODCashpayoutId).FirstOrDefault();
                    if (tblEODCashOut != null)
                    {
                        tblEODCashOut.SNo = cashPayoutModel.SNo;
                        tblEODCashOut.TransactionDocId = cashPayoutModel.TransactionDocId;
                        tblEODCashOut.TransactionDocDate = cashPayoutModel.TransactionDocDate;
                        tblEODCashOut.SaleType = "CashPayout";
                        tblEODCashOut.PaymentBy = cashPayoutModel.PaymentBy;
                        tblEODCashOut.CashRecieved = cashPayoutModel.CashRecieved;
                        tblEODCashOut.AvailableCashToDepositInBank = cashPayoutModel.AvailableCashToDepositInBank;
                        tblEODCashOut.ActualBankDeposit = cashPayoutModel.ActualBankDeposit;
                        tblEODCashOut.CashPayOutFromTill = cashPayoutModel.CashPayOutFromTill;
                        tblEODCashOut.CashPayoutFromDrawer = cashPayoutModel.CashPayoutFromDrawer;
                        tblEODCashOut.CashLottoPayOutFromTill = cashPayoutModel.CashLottoPayOutFromTill;
                        tblEODCashOut.TotalPayout = cashPayoutModel.TotalPayout;
                        tblEODCashOut.CashPaidToStorePurchase = cashPayoutModel.CashPaidToStorePurchase;
                        tblEODCashOut.CashPaidToEmployee = cashPayoutModel.CashPaidToEmployee;
                        tblEODCashOut.CashPaidToManagement = cashPayoutModel.CashPaidToManagement;
                        tblEODCashOut.CashShortAddedChange = cashPayoutModel.CashShortAddedChange;
                        tblEODCashOut.TotalInternalCashPaid = cashPayoutModel.TotalInternalCashPaid;
                        tblEODCashOut.CashPaidToEmmployeeName = cashPayoutModel.CashPaidToEmmployeeName;
                        tblEODCashOut.CashPaidToManagementName = cashPayoutModel.CashPaidToManagementName;
                        tblEODCashOut.GiftCertificateUSDollar = cashPayoutModel.GiftCertificateUSDollar;
                        tblEODCashOut.GrandTotalCashPaid = cashPayoutModel.GrandTotalCashPaid;
                        tblEODCashOut.InitiateComment = cashPayoutModel.InitiateComment;
                        tblEODCashOut.App1 = cashPayoutModel.App1;
                        if (cashPayoutModel.App1Date != DateTime.MinValue)
                            tblEODCashOut.App1Date = cashPayoutModel.App1Date;
                        tblEODCashOut.App1Comment = cashPayoutModel.App1Comment;
                        tblEODCashOut.App2 = cashPayoutModel.App2;
                        if (cashPayoutModel.App2Date != DateTime.MinValue)
                            tblEODCashOut.App2Date = cashPayoutModel.App2Date;
                        tblEODCashOut.App2Comment = cashPayoutModel.App2Comment;
                        tblEODCashOut.App3 = cashPayoutModel.App3;
                        if (cashPayoutModel.App3Date != DateTime.MinValue)
                            tblEODCashOut.App3Date = cashPayoutModel.App3Date;
                        tblEODCashOut.App3Comment = cashPayoutModel.App3Comment;
                        tblEODCashOut.App4 = cashPayoutModel.App4;
                        if (cashPayoutModel.App4Date != DateTime.MinValue)
                            tblEODCashOut.App4Date = cashPayoutModel.App4Date;
                        tblEODCashOut.App4Comment = cashPayoutModel.App4Comment;
                        tblEODCashOut.App5 = cashPayoutModel.App5;
                        if (cashPayoutModel.App5Date != DateTime.MinValue)
                            tblEODCashOut.App5Date = cashPayoutModel.App5Date;
                        tblEODCashOut.App5Comment = cashPayoutModel.App5Comment;
                        tblEODCashOut.PrintComment = cashPayoutModel.PrintComment;
                        tblEODCashOut.Status = cashPayoutModel.Status;
                        if (cashPayoutModel.PrintDate != DateTime.MinValue)
                            tblEODCashOut.PrintDate = cashPayoutModel.PrintDate;
                        tblEODCashOut.CompId = cashPayoutModel.CompId;
                        tblEODCashOut.SiteId = cashPayoutModel.SiteId;
                        tblEODCashOut.CheckedBy = cashPayoutModel.CheckedBy;
                        tblEODCashOut.VerifiedBy = cashPayoutModel.VerifiedBy;
                        tblEODCashOut.App1 = UserApp1;
                        tblEODCashOut.App2 = UserApp2;
                        tblEODCashOut.IsApproved = cashPayoutModel.IsApproved;
                        if (cashPayoutModel.EODCashpayoutId == 0)
                        {
                            tblEODCashOut.InitiateBy = cashPayoutModel.InitiateBy;
                            tblEODCashOut.InitiateDate = cashPayoutModel.InitiateDate;
                            db.tbl_EODCashOut.AddObject(tblEODCashOut);
                        }
                        // Deleting Existing Records.
                        var invoiceLst = db.tbl_EODCashPayoutdetail.Where(cc => cc.EODCashpayoutID == tblEODCashOut.EODCashpayoutID).ToList();
                        foreach (var item in invoiceLst)
                        {
                            db.tbl_EODCashPayoutdetail.DeleteObject(item);
                            db.SaveChanges();
                        }
                        // Saving Record In EOdCashPayoutDetail.
                        foreach (var item in cashPayoutModel.CashPayoutModelList)
                        {
                            tblEODCashPayoutdetail = new tbl_EODCashPayoutdetail();
                            tblEODCashPayoutdetail.tbl_EODCashOut = tblEODCashOut;
                            tblEODCashPayoutdetail.InvoiceID = item.InvoiceId;
                            tblEODCashPayoutdetail.Item = item.Item;
                            tblEODCashPayoutdetail.Qty = item.Qty;
                            tblEODCashPayoutdetail.InvoiceAmount = item.InvoiceAmount;
                            tblEODCashPayoutdetail.InvoiceGST = item.InvoiceGST;
                            tblEODCashPayoutdetail.InvoiceTotalAmount = item.InvoiceTotalAmount;
                            tblEODCashPayoutdetail.InvoiceNo = item.InvoiceNo;
                            tblEODCashPayoutdetail.CashPO = item.CashPO;
                            tblEODCashPayoutdetail.Vendor = item.Vendor;
                            if (item.TDate != DateTime.MinValue)
                                tblEODCashPayoutdetail.TDate = item.TDate;
                            tblEODCashPayoutdetail.StorePurchPO = item.StorePurchPO;
                            tblEODCashPayoutdetail.ShortQty = item.ShortQty;

                            db.tbl_EODCashPayoutdetail.AddObject(tblEODCashPayoutdetail);
                        }

                        // Deleting Existing Records.
                        var fileLst = db.tbl_EODFile.Where(cc => cc.EODCashpayoutID == tblEODCashOut.EODCashpayoutID).ToList();
                        foreach (var item in fileLst)
                        {
                            db.tbl_EODFile.DeleteObject(item);
                            db.SaveChanges();
                        }

                        // Saving Record In EODFile.
                        foreach (var itemFile in cashPayoutModel.EODFileModelList)
                        {
                            tblEODFile = new tbl_EODFile();
                            tblEODFile.tbl_EODCashOut = tblEODCashOut;
                            if (itemFile.InitDate != DateTime.MinValue)
                                tblEODFile.InitDate = itemFile.InitDate;
                            tblEODFile.SaleType = itemFile.SaleType;
                            tblEODFile.SaleLink = itemFile.SaleLink;
                            tblEODFile.PhysicalName = itemFile.PhysicalName;
                            tblEODFile.Description = itemFile.Description;
                            tblEODFile.InitBy = cashPayoutModel.InitiateBy;
                            tblEODFile.InitDate = cashPayoutModel.InitiateDate;
                            tblEODFile.Status = false;
                            tblEODFile.SiteId = cashPayoutModel.SiteId;
                            db.tbl_EODFile.AddObject(tblEODFile);
                        }
                        db.SaveChanges();

                        // Deleting Existing Records.
                        var empCashPayoutLst = db.Tbl_EODCashPayoutEmployee.Where(cc => cc.EODCashpayoutID == tblEODCashOut.EODCashpayoutID).ToList();
                        foreach (var emp in empCashPayoutLst)
                        {
                            db.Tbl_EODCashPayoutEmployee.DeleteObject(emp);
                            db.SaveChanges();
                        }

                        // Saving Record In EOD CashPayout to Employee.
                        foreach (var itemEmployeeCashPayout in cashPayoutModel.CashPayoutEmployeeList)
                        {
                            tblEODCashPayoutEmployee = new Tbl_EODCashPayoutEmployee();
                            tblEODCashPayoutEmployee.tbl_EODCashOut = tblEODCashOut;
                            if (itemEmployeeCashPayout.SessionEntryDate != DateTime.MinValue)
                                tblEODCashPayoutEmployee.SessionEntryDate = itemEmployeeCashPayout.SessionEntryDate;
                            tblEODCashPayoutEmployee.CreatedBy = itemEmployeeCashPayout.CreatedBy;
                            tblEODCashPayoutEmployee.EmployeeCode = itemEmployeeCashPayout.EmployeeCode;
                            tblEODCashPayoutEmployee.EmployeeName = itemEmployeeCashPayout.EmployeeName;
                            tblEODCashPayoutEmployee.EmployeeAmount = itemEmployeeCashPayout.CashPaidAmount;
                            tblEODCashPayoutEmployee.EntryDate = DateTime.Now;
                            if (itemEmployeeCashPayout.EODCashPayoutEmployeeId == 0)
                                db.Tbl_EODCashPayoutEmployee.AddObject(tblEODCashPayoutEmployee);
                        }

                        // Saving Record In EOD CashPayout to Management Employee.
                        foreach (var itemManagementEmployeeCashPayout in cashPayoutModel.CashPayoutManagementEmployeeList)
                        {
                            tblEODCashPayoutManagement = new Tbl_EODCashPayoutManagement();
                            tblEODCashPayoutManagement.tbl_EODCashOut = tblEODCashOut;
                            if (itemManagementEmployeeCashPayout.SessionEntryDate != DateTime.MinValue)
                                tblEODCashPayoutManagement.SessionEntryDate = itemManagementEmployeeCashPayout.SessionEntryDate;
                            tblEODCashPayoutManagement.CreatedBy = itemManagementEmployeeCashPayout.CreatedBy;
                            tblEODCashPayoutManagement.ManagementEmpCode = itemManagementEmployeeCashPayout.ManagementEmpCode;
                            tblEODCashPayoutManagement.ManagementEmpName = itemManagementEmployeeCashPayout.ManagementEmpName;
                            tblEODCashPayoutManagement.ManagementEmpAmount = itemManagementEmployeeCashPayout.ManagementEmpAmount;
                            tblEODCashPayoutManagement.EntryDate = DateTime.Now;
                            if (itemManagementEmployeeCashPayout.EODCashPayoutManagementId == 0)
                                db.Tbl_EODCashPayoutManagement.AddObject(tblEODCashPayoutManagement);
                        }
                        db.SaveChanges();
                    }
                    return cashPayoutModel.EODCashpayoutId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return 0;
            }
        }
        #endregion
    }
}
