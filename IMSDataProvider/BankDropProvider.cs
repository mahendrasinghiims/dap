using System;
using System.Collections.Generic;
using System.Data.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IMSCommon;
using IMSEntityModel;

namespace IMSDataProvider
{
    public class BankDropProvider
    {
        #region [Get Bank Drop Amount From CashPayout]
        /// <summary>
        /// Data Provider - Get Bank Drop Amount From CashPayout
        /// </summary>
        /// <param name="transactionDocDate"></param>
        /// <returns></returns>
        public decimal GetBankDropAmountFromCashPayout(DateTime transactionDocDate, string SiteID)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal bankDropAmount = db.tbl_EODCashOut.Where(cc => cc.TransactionDocDate == transactionDocDate && cc.SiteId == SiteID)
                    .Select(cc => cc.AvailableCashToDepositInBank ?? 0M).FirstOrDefault();
                return bankDropAmount;
            }
        }
        #endregion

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
                    decimal generateDocNo = db.tbl_EODBankDrop.Count();
                    if (generateDocNo == 0) documentNumber = $"{str}1";
                    else documentNumber = str + (++generateDocNo);
                    return documentNumber;
                }
            }
            catch (Exception) { return string.Empty; }
        }
        #endregion

        #region [Get InvoiceNo For Dropdown]
        /// <summary>
        /// Data Provider: Get InvoiceNo For Dropdown
        /// </summary>
        /// <param name="initiateDate"></param>
        /// <returns></returns>
        public List<InvoiceModel> GetInvoiceNoForDropdown(DateTime initiateDate, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {

                var result = (from c in db.tbl_Invoice
                              join e in db.Tbl_InvoiceDetail
               on c.InvoiceID equals e.InvoiceID
                              where (c.SiteId == SiteCode && e.IsShortage == true && e.ClaimDate == initiateDate)
                              select new InvoiceModel
                              {
                                  InvoiceId = e.InvoiceID,
                                  InvoiceNo = e.tbl_Invoice.InvoiceNo,
                                  ClaimFormNo = e.ClaimNo,
                              }).ToList();
                //  var result =(from c in db.tbl_Invoice
                //               join e in db.Tbl_InvoiceDetail
                //on c.InvoiceID equals e.InvoiceID Where(cc => cc.IsShortage && cc.ClaimDate == initiateDate).Select(cc => new InvoiceModel
                //  {
                //      InvoiceId = cc.InvoiceID,
                //      InvoiceNo = cc.tbl_Invoice.InvoiceNo,
                //      ClaimFormNo = cc.ClaimNo,
                //  }).ToList();
                return result;
            }
        }
        #endregion

        #region [Save Update Bankdrop]
        /// <summary>
        /// Data Provider : Save Update Bankdrop
        /// </summary>
        /// <param name="bankDropModel"></param>
        /// <returns></returns>
        public int SaveUpdateBankdrop(BankDropModel bankDropModel)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                tbl_EODBankDrop tblEODBankDrop = new tbl_EODBankDrop();
                tbl_EODBankDropDetailA tblChequeDetail = new tbl_EODBankDropDetailA();
                tbl_EODBankDropDetailB tblCashDetail = new tbl_EODBankDropDetailB();
                tbl_EODBankDrop tblEODBankDropnew = new tbl_EODBankDrop();
                tblEODBankDropnew = db.tbl_EODBankDrop.Where(cc => cc.SiteId == bankDropModel.SiteId && cc.SaleDocDate==bankDropModel.SaleDocDate).FirstOrDefault();
                if(tblEODBankDropnew!=null)
                {
                    bankDropModel.BankDropId = tblEODBankDropnew.BankDropID;
                }
                if (bankDropModel.BankDropId > 0) 
                    tblEODBankDrop = db.tbl_EODBankDrop.Where(cc => cc.BankDropID == bankDropModel.BankDropId).FirstOrDefault();
                if (tblEODBankDrop != null)
                {
                    tblEODBankDrop.BankDropID = bankDropModel.BankDropId;
                    tblEODBankDrop.SNo = bankDropModel.SNo;
                    tblEODBankDrop.SaleDocId = bankDropModel.SaleDocId;
                    tblEODBankDrop.SaleDocDate = bankDropModel.SaleDocDate;
                    tblEODBankDrop.Bank = bankDropModel.Bank;
                    tblEODBankDrop.Particular = bankDropModel.Particular;
                    tblEODBankDrop.App1 = bankDropModel.App1;
                    if (bankDropModel.App1Date != DateTime.MinValue)
                        tblEODBankDrop.App1Date = bankDropModel.App1Date;
                    tblEODBankDrop.App1Comment = bankDropModel.App1Comment;
                    tblEODBankDrop.App2 = bankDropModel.App2;
                    if (bankDropModel.App2Date != DateTime.MinValue)
                        tblEODBankDrop.App2Date = bankDropModel.App2Date;
                    tblEODBankDrop.App2Comment = bankDropModel.App2Comment;
                    tblEODBankDrop.App3 = bankDropModel.App3;
                    if (bankDropModel.App3Date != DateTime.MinValue)
                        tblEODBankDrop.App3Date = bankDropModel.App3Date;
                    tblEODBankDrop.App3Comment = bankDropModel.App3Comment;
                    tblEODBankDrop.App4 = bankDropModel.App4;
                    if (bankDropModel.App4Date != DateTime.MinValue)
                        tblEODBankDrop.App4Date = bankDropModel.App4Date;
                    tblEODBankDrop.App4Comment = bankDropModel.App4Comment;
                    tblEODBankDrop.App5 = bankDropModel.App5;
                    if (bankDropModel.App5Date != DateTime.MinValue)
                        tblEODBankDrop.App5Date = bankDropModel.App5Date;
                    tblEODBankDrop.App5Comment = bankDropModel.App5Comment;
                    tblEODBankDrop.PrintComment = bankDropModel.PrintComment;
                    tblEODBankDrop.Status = bankDropModel.Status;
                    if (bankDropModel.PrintDate != DateTime.MinValue)
                        tblEODBankDrop.PrintDate = bankDropModel.PrintDate;
                    tblEODBankDrop.CompId = bankDropModel.CompId;
                    tblEODBankDrop.SiteId = bankDropModel.SiteId;
                    tblEODBankDrop.CashPaidToEmp = bankDropModel.CashPaidToEmp;
                    tblEODBankDrop.CashPaidToEmpNm = bankDropModel.CashPaidToEmpNm;
                    tblEODBankDrop.IsApproved = bankDropModel.IsApproved;
                    tblEODBankDrop.ActualBankDropAmount = bankDropModel.ActualBankDropAmount;
                    tblEODBankDrop.InitiateBy = bankDropModel.InitiateBy;
                    tblEODBankDrop.InitiateComment = bankDropModel.InitiateComment;
                    tblEODBankDrop.InitiateDate = bankDropModel.InitiateDate;
                    if (bankDropModel.BankDropId == 0)
                    {
                        db.tbl_EODBankDrop.AddObject(tblEODBankDrop);
                    }

                    // Deleting Existing Records.
                    var chequeDetailList = db.tbl_EODBankDropDetailA.Where(cc => cc.BankDropID == tblEODBankDrop.BankDropID).ToList();
                    foreach (var item in chequeDetailList)
                    {
                        db.tbl_EODBankDropDetailA.DeleteObject(item);
                        db.SaveChanges();
                    }

                    foreach (var item in bankDropModel.ChequeDetailList)
                    {
                        tblChequeDetail = new tbl_EODBankDropDetailA();
                        tblChequeDetail.tbl_EODBankDrop = tblEODBankDrop;
                        tblChequeDetail.InvoiceNo = item.InvoiceNo;
                        tblChequeDetail.SaleDocId = bankDropModel.SaleDocId;
                        tblChequeDetail.SaleDocDate = bankDropModel.SaleDocDate;
                        tblChequeDetail.BankName = item.BankName;
                        tblChequeDetail.ClaimNo = item.ClaimNo;
                        tblChequeDetail.ChequeNo = item.ChequeNo;
                        tblChequeDetail.ChequeDate = item.ChequeDate;
                        tblChequeDetail.ChequeAmt = item.ChequeAmount;
                        if (item.CreatedDate != DateTime.MinValue)
                            tblChequeDetail.CreatedDate = item.CreatedDate;
                        tblChequeDetail.CreatedBy = item.CreatedBy;
                        db.tbl_EODBankDropDetailA.AddObject(tblChequeDetail);
                    }

                    // Deleting Existing Records.
                    var cashDetailList = db.tbl_EODBankDropDetailB.Where(cc => cc.BankDropID == tblEODBankDrop.BankDropID).ToList();
                    foreach (var itemCash in cashDetailList)
                    {
                        db.tbl_EODBankDropDetailB.DeleteObject(itemCash);
                        db.SaveChanges();
                    }

                    foreach (var itemCash in bankDropModel.CashDetailList)
                    {
                        tblCashDetail = new tbl_EODBankDropDetailB();
                        tblCashDetail.tbl_EODBankDrop = tblEODBankDrop;
                        tblCashDetail.SaleDocId = bankDropModel.SaleDocId;
                        tblCashDetail.SaleDocDate = bankDropModel.SaleDocDate;
                        if (itemCash.CashCAD > 0M)
                            tblCashDetail.CashCAD = itemCash.CashCAD;
                        if (itemCash.CashUSD > 0M)
                            tblCashDetail.CashUSD = itemCash.CashUSD;
                        tblCashDetail.CashAmount = itemCash.CashCAD + itemCash.CashUSD;
                        db.tbl_EODBankDropDetailB.AddObject(tblCashDetail);
                    }
                    db.SaveChanges();
                }
                return bankDropModel.BankDropId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
            }
        }
        #endregion

        #region [Get Eod Bank Drop Id]
        /// <summary>
        /// Data Provider : Get Eod Bank Drop Id
        /// </summary>
        /// <param name="loginId"></param>
        /// <param name="sessionEntryDate"></param>
        /// <returns></returns>
        public decimal GetEodBankDropId(string loginId, DateTime sessionEntryDate, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal id = db.tbl_EODBankDrop.Where(cc => cc.InitiateBy == loginId && cc.SaleDocDate == sessionEntryDate && cc.SiteId == SiteCode).Select(cc => cc.BankDropID).FirstOrDefault();
                return id;
            }
        }
        #endregion

        #region [Get Bank Drop Details]
        /// <summary>
        /// Data Provide : Get Bank Drop Details
        /// </summary>
        /// <param name="bankDropId"></param>
        /// <param name="loginId"></param>
        /// <param name="sessionEntryDate"></param>
        /// <returns></returns>
        public BankDropModel GetBankDropDetails(decimal bankDropId, string loginId, DateTime sessionEntryDate, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    BankDropModel result = db.tbl_EODBankDrop.Where(cc => cc.InitiateBy == loginId && cc.SaleDocDate == sessionEntryDate && cc.SiteId == SiteCode).ToList()
                        .Select(cc => new BankDropModel
                        {
                            BankDropId = cc.BankDropID,
                            SNo = cc.SNo,
                            SaleDocId = cc.SaleDocId,
                            SaleDocDate = cc.SaleDocDate,
                            Bank = cc.Bank,
                            Particular = cc.Particular,
                            CashPaidToEmp = cc.CashPaidToEmp ?? 0M,
                            CashPaidToEmpNm = cc.CashPaidToEmpNm,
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
                            IsApproved=cc.IsApproved,
                            ChequeDetailList = cc.tbl_EODBankDropDetailA.Select(ii => new BankDropDetailModel
                            {
                                BankDropChequeDetailId = ii.BankDropChequeDetailID,
                                BankDropId = ii.BankDropID,
                                SaleDocId = ii.SaleDocId,
                                SaleDocDate = ii.SaleDocDate ?? default(DateTime),
                                BankName = ii.BankName,
                                InvoiceNo = ii.InvoiceNo,
                                ChequeNo = ii.ChequeNo,
                                ChequeDate = ii.ChequeDate,
                                ChequeAmount = ii.ChequeAmt,
                                CreatedBy = ii.CreatedBy,
                                StrChequeDate = ii.ChequeDate.ToString("dd-MMM-yyyy"),
                            }).ToList(),
                            CashDetailList = cc.tbl_EODBankDropDetailB.Select(cd => new BankDropDetailModel
                            {
                                BankDropCashDetailId = cd.BankDropCashDetailID,
                                BankDropId = cd.BankDropID,
                                SaleDocId = cd.SaleDocId,
                                SaleDocDate = cd.SaleDocDate ?? default(DateTime),
                                CashCAD = cd.CashCAD ?? 0M,
                                CashUSD = cd.CashUSD ?? 0M,
                                CashAmount = cd.CashAmount,

                            }).ToList(),
                        }).FirstOrDefault();
                    return result;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return new BankDropModel();
            }
        }
        #endregion

        public decimal GetActualBankDepositByBankdropId(decimal bankDropId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                decimal actualBankDropAmount = db.tbl_EODBankDrop.Where(cc => cc.BankDropID == bankDropId)
                    .Select(cc => cc.ActualBankDropAmount ?? 0M).FirstOrDefault();
                return actualBankDropAmount;
            }
        }

        #region [Get BankDropDetails For BankDropStatus]
        /// <summary>
        /// Data Provide : Get BankDropDetails For BankDropStatus
        /// </summary>
        /// <param name="startDt"></param>
        /// <param name="endDate"></param>
        /// <param name="siteId"></param>
        /// <returns></returns>
        public List<BankDropModel> GetBankDropDetailsForBankDropStatus(DateTime startDt, DateTime endDate, string siteId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<BankDropModel> result = db.tbl_EODBankDrop.Where(cc => cc.SiteId == siteId && EntityFunctions.TruncateTime(cc.InitiateDate) >= startDt && EntityFunctions.TruncateTime(cc.InitiateDate) <= endDate).ToList()
                        .Select(cc => new BankDropModel
                        {
                            BankDropId = cc.BankDropID,
                            SNo = cc.SNo,
                            SaleDocId = cc.SaleDocId,
                            SaleDocDate = cc.SaleDocDate,
                            StrSaleDocDate = cc.SaleDocDate.ToString("dd MMM yyyy"),
                            Bank = cc.Bank,
                            Particular = cc.Particular,
                            CashPaidToEmp = cc.CashPaidToEmp ?? 0M,
                            CashPaidToEmpNm = cc.CashPaidToEmpNm,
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
                            CashAmount = cc.tbl_EODBankDropDetailB.Sum(bb => bb.CashAmount),
                            ChequeAmount = cc.tbl_EODBankDropDetailA.Sum(aa => aa.ChequeAmt),
                            ChequeDetailList = cc.tbl_EODBankDropDetailA.Select(ii => new BankDropDetailModel
                            {
                                BankDropChequeDetailId = ii.BankDropChequeDetailID,
                                BankDropId = ii.BankDropID,
                                SaleDocId = ii.SaleDocId,
                                SaleDocDate = ii.SaleDocDate ?? default(DateTime),
                                BankName = ii.BankName,
                                InvoiceNo = ii.InvoiceNo,
                                ChequeNo = ii.ChequeNo,
                                ChequeDate = ii.ChequeDate,
                                ChequeAmount = ii.ChequeAmt,
                                CreatedBy = ii.CreatedBy,
                                StrChequeDate = ii.ChequeDate.ToString("dd-MMM-yyyy"),
                            }).ToList(),
                            CashDetailList = cc.tbl_EODBankDropDetailB.Select(cd => new BankDropDetailModel
                            {
                                BankDropCashDetailId = cd.BankDropCashDetailID,
                                BankDropId = cd.BankDropID,
                                SaleDocId = cd.SaleDocId,
                                SaleDocDate = cd.SaleDocDate ?? default(DateTime),
                                CashCAD = cd.CashCAD ?? 0M,
                                CashUSD = cd.CashUSD ?? 0M,
                                CashAmount = cd.CashAmount,

                            }).ToList(),
                        }).ToList();
                    return result;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return new List<BankDropModel>();
            }
        }
        #endregion

        #region [Get BankDropDetails For BankDropStatus By Id]
        /// <summary>
        /// Data Provide : Get BankDropDetails For BankDropStatus By Id
        /// </summary>
        /// <param name="bankDropId"></param>
        /// <returns></returns>
        public BankDropModel GetBankDropDetailsForBankDropStatusById(decimal bankDropId, string SiteCode)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    BankDropModel result = db.tbl_EODBankDrop.Where(cc => cc.BankDropID == bankDropId && cc.SiteId == SiteCode).ToList()
                        .Select(cc => new BankDropModel
                        {
                            BankDropId = cc.BankDropID,
                            SNo = cc.SNo,
                            SaleDocId = cc.SaleDocId,
                            SaleDocDate = cc.SaleDocDate,
                            Bank = cc.Bank,
                            Particular = cc.Particular,
                            CashPaidToEmp = cc.CashPaidToEmp ?? 0M,
                            CashPaidToEmpNm = cc.CashPaidToEmpNm,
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
                            IsApproved=cc.IsApproved,
                            CashAmount = cc.tbl_EODBankDropDetailB.Sum(bb => bb.CashAmount),
                            ChequeAmount = cc.tbl_EODBankDropDetailA.Sum(aa => aa.ChequeAmt),
                            ChequeDetailList = cc.tbl_EODBankDropDetailA.Select(ii => new BankDropDetailModel
                            {
                                BankDropChequeDetailId = ii.BankDropChequeDetailID,
                                BankDropId = ii.BankDropID,
                                SaleDocId = ii.SaleDocId,
                                SaleDocDate = ii.SaleDocDate ?? default(DateTime),
                                BankName = ii.BankName,
                                InvoiceNo = ii.InvoiceNo,
                                ChequeNo = ii.ChequeNo,
                                ChequeDate = ii.ChequeDate,
                                ChequeAmount = ii.ChequeAmt,
                                CreatedBy = ii.CreatedBy,
                                StrChequeDate = ii.ChequeDate.ToString("dd-MMM-yyyy"),
                            }).ToList(),
                            CashDetailList = cc.tbl_EODBankDropDetailB.Select(cd => new BankDropDetailModel
                            {
                                BankDropCashDetailId = cd.BankDropCashDetailID,
                                BankDropId = cd.BankDropID,
                                SaleDocId = cd.SaleDocId,
                                SaleDocDate = cd.SaleDocDate ?? default(DateTime),
                                CashCAD = cd.CashCAD ?? 0M,
                                CashUSD = cd.CashUSD ?? 0M,
                                CashAmount = cd.CashAmount,

                            }).ToList(),

                        }).FirstOrDefault();
                    return result;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return new BankDropModel();
            }
        }
        #endregion

        public List<CashPayoutDetailModel> GetInterPaymentList(string employeeId, DateTime sessionDate)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<CashPayoutDetailModel> result = db.Tbl_EODCashPayoutEmployee.Where(cc => cc.CreatedBy == employeeId &&
                  cc.SessionEntryDate == sessionDate).ToList().Select(cc => new CashPayoutDetailModel
                  {
                      EmployeeName = cc.EmployeeName,
                      CashPaidAmount = cc.EmployeeAmount,
                  }).ToList();
                return result;
            }
        }
    }
}
