using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace IMSDataProvider
{
    public class VendorProvider
    {
        #region [Generate Vendor Code]
        /// <summary>
        /// Data Provider: Generate Vendor Code
        /// </summary>
        /// <returns></returns>
        public string GenerateVendorCode()
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    string vendorCode = string.Empty;
                    decimal generateVendorCode = db.tbl_Vendor.Count();
                    if (generateVendorCode == 0) vendorCode = $"V001";
                    else vendorCode = "V00" + (++generateVendorCode);
                    return vendorCode;
                }
            }
            catch (Exception) { return string.Empty; }
        }
        public string GenerateLocalVendorCode()
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    string vendorCode = string.Empty;
                    decimal generateVendorCode = db.tbl_LocalVendor.Count();
                    if (generateVendorCode == 0) vendorCode = $"V001";
                    else vendorCode = "V00" + (++generateVendorCode);
                    return vendorCode;
                }
            }
            catch (Exception) { return string.Empty; }
        }
        #endregion

        #region [Vendor List For Dropdown]
        /// <summary>
        /// Data Provider- VendorListForDropdown
        /// </summary>
        /// <returns></returns>
        public static List<VendorModel> VendorListForDropdown(string siteId)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<VendorModel> result = db.tbl_Vendor.Where(cc => cc.SiteId == siteId).Select(cc => new VendorModel
                {
                    VendorId = cc.VendorID,
                    VendorCode = cc.VendorCode,
                    VendorName = cc.VendorName,
                    MOP = cc.MOP,
                    MOPId = cc.MOPID,
                }).ToList();
                return result;
            }
        }
        #endregion

        public int CreateVendorLedger(VendorModel vendorModel)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                Tbl_Ledger ledger = new Tbl_Ledger();
                ledger.AccountGroupID = 14;
                ledger.LedgerAccount = vendorModel.VendorId;
                string ledgerNamess = vendorModel.VendorName + vendorModel.VendorId;
                ledger.LedgerAccountName = ledgerNamess.Trim();
                ledger.CreatedBy = ledger.UpdatedBy = 1;
                ledger.IsSystemManaged = ledger.IsActive = true;
                ledger.CreatedDate = ledger.UpdatedDate = DateTime.Now;
                db.Tbl_Ledger.AddObject(ledger);
                db.SaveChanges();
                return vendorModel.VendorId;
            }
        }

        #region[Save Update Vendor]
        /// <summary>
        /// Data Provider : Save Update Vendor
        /// </summary>
        /// <param name="vendorModel"></param>
        /// <returns></returns>
        public int SaveUpdateVendor(VendorModel vendorModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    tbl_Vendor tblVendor = new tbl_Vendor();
                    Tbl_Ledger ledger = new Tbl_Ledger();

                    if (vendorModel.VendorId > 0) tblVendor = db.tbl_Vendor.Where(cc => cc.VendorID == vendorModel.VendorId).FirstOrDefault();
                    if (tblVendor != null)
                    {
                        tblVendor.VendorCode = vendorModel.VendorCode;
                        tblVendor.VendorName = vendorModel.VendorName;
                        tblVendor.GSTNo = vendorModel.GSTNo;
                        tblVendor.PANNo = vendorModel.PANNo;
                        tblVendor.TINNo = vendorModel.TINNo;
                        tblVendor.VendorAdd = vendorModel.VendorAdd;
                        tblVendor.MOP = vendorModel.MOP;
                        tblVendor.MOPID = vendorModel.MOPId;
                        tblVendor.Country = vendorModel.Country;
                        tblVendor.State = vendorModel.State;
                        tblVendor.City = vendorModel.City;
                        tblVendor.Pin = vendorModel.Pin;
                        tblVendor.ContactNo1 = vendorModel.ContactNo1;
                        tblVendor.ContactNo2 = vendorModel.ContactNo2;
                        tblVendor.EmailId = vendorModel.EmailId;
                        tblVendor.Website = vendorModel.Website;
                        tblVendor.AccountNo = vendorModel.AccountNo;
                        tblVendor.SalesRep = vendorModel.SalesRep;
                        tblVendor.SalesRepContNo = vendorModel.SalesRepContNo;
                        tblVendor.UserId = vendorModel.UserId;
                        tblVendor.UserPwd = vendorModel.UserPwd;
                        tblVendor.CompId = vendorModel.CompId;
                        tblVendor.SiteId = vendorModel.SiteId;
                        if (vendorModel.VendorId == 0)
                        {
                            db.tbl_Vendor.AddObject(tblVendor);
                            db.SaveChanges();
                        }
                        ledger.AccountGroupID = 14;
                        ledger.LedgerAccount = 100 + tblVendor.VendorID;
                        string ledgerNamess = vendorModel.VendorName + tblVendor.VendorID;
                        ledger.LedgerAccountName = ledgerNamess.Trim();
                        ledger.CreatedBy = ledger.UpdatedBy = 1;
                        ledger.IsSystemManaged = ledger.IsActive = true;
                        ledger.UpdatedDate = DateTime.Now;
                        ledger.VendorID = tblVendor.VendorID;
                        if (vendorModel.VendorId == 0)
                        {
                            ledger.CreatedDate = DateTime.Now;
                            db.Tbl_Ledger.AddObject(ledger);
                        }
                        db.SaveChanges();
                    }
                    return vendorModel.VendorId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return 0;
            }
        }
        public int SaveUpdateLocalVendor(VendorModel vendorModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    tbl_LocalVendor tblVendor = new tbl_LocalVendor();
                    Tbl_Ledger ledger = new Tbl_Ledger();

                    if (vendorModel.VendorId > 0) tblVendor = db.tbl_LocalVendor.Where(cc => cc.VendorID == vendorModel.VendorId).FirstOrDefault();
                    if (tblVendor != null)
                    {
                        tblVendor.VendorCode = vendorModel.VendorCode;
                        tblVendor.VendorName = vendorModel.VendorName;
                        tblVendor.GSTNo = vendorModel.GSTNo;
                        tblVendor.PANNo = vendorModel.PANNo;
                        tblVendor.TINNo = vendorModel.TINNo;
                        tblVendor.VendorAdd = vendorModel.VendorAdd;
                        tblVendor.MOP = vendorModel.MOP;
                        tblVendor.MOPID = vendorModel.MOPId;
                        tblVendor.Country = vendorModel.Country;
                        tblVendor.State = vendorModel.State;
                        tblVendor.City = vendorModel.City;
                        tblVendor.Pin = vendorModel.Pin;
                        tblVendor.ContactNo1 = vendorModel.ContactNo1;
                        tblVendor.ContactNo2 = vendorModel.ContactNo2;
                        tblVendor.EmailId = vendorModel.EmailId;
                        tblVendor.Website = vendorModel.Website;
                        tblVendor.AccountNo = vendorModel.AccountNo;
                        tblVendor.SalesRep = vendorModel.SalesRep;
                        tblVendor.SalesRepContNo = vendorModel.SalesRepContNo;
                        tblVendor.UserId = vendorModel.UserId;
                        tblVendor.UserPwd = vendorModel.UserPwd;
                        tblVendor.CompId = vendorModel.CompId;
                        tblVendor.SiteId = vendorModel.SiteId;
                        if (vendorModel.VendorId == 0)
                        {
                            db.tbl_LocalVendor.AddObject(tblVendor);
                            db.SaveChanges();
                        }
                        ledger.AccountGroupID = 14;
                        ledger.LedgerAccount = 100 + tblVendor.VendorID;
                        string ledgerNamess = vendorModel.VendorName + tblVendor.VendorID;
                        ledger.LedgerAccountName = ledgerNamess.Trim();
                        ledger.CreatedBy = ledger.UpdatedBy = 1;
                        ledger.IsSystemManaged = ledger.IsActive = true;
                        ledger.UpdatedDate = DateTime.Now;
                        ledger.VendorID = tblVendor.VendorID;
                        if (vendorModel.VendorId == 0)
                        {
                            ledger.CreatedDate = DateTime.Now;
                            db.Tbl_Ledger.AddObject(ledger);
                        }
                        db.SaveChanges();
                    }
                    return vendorModel.VendorId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message; return 0;
            }
        }
        #endregion

        #region [Get Vendors For Grid]
        /// <summary>
        /// Data Provider- Get Vendor For Grid
        /// </summary>
        /// <returns></returns>
        public List<VendorModel> GetVendorForGrid()
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                List<VendorModel> result = db.tbl_Vendor.Select(cc => new VendorModel
                {
                    VendorId = cc.VendorID,
                    VendorCode = cc.VendorCode,
                    VendorName = cc.VendorName,
                    GSTNo = cc.GSTNo,
                    PANNo = cc.PANNo,
                    TINNo = cc.TINNo,
                    VendorAdd = cc.VendorAdd,
                    MOP = cc.MOP,
                    MOPId = cc.MOPID,
                    Country = cc.Country,
                    State = cc.State,
                    City = cc.City,
                    Pin = cc.Pin,
                    ContactNo1 = cc.ContactNo1,
                    ContactNo2 = cc.ContactNo2,
                    EmailId = cc.EmailId,
                    Website = cc.Website,
                    AccountNo = cc.AccountNo,
                    SalesRep = cc.SalesRep,
                    SalesRepContNo = cc.SalesRepContNo,
                    UserId = cc.UserId,
                    UserPwd = cc.UserPwd,
                    CompId = cc.CompId,
                    SiteId = cc.SiteId,

                }).ToList();
                return result.OrderByDescending(cc => cc.VendorId).ToList();
            }
        }
        #endregion

        #region [Delete Vendor]
        /// <summary>
        /// Data Provider - Delete Vendor
        /// </summary>
        /// <param name="vendorId"></param>
        /// <returns></returns>
        public int DeleteVendor(int vendorId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    //Tbl_SalesDocVoucherDetail 
                    tbl_Vendor tblVendor = new tbl_Vendor();
                    Tbl_Ledger tblLedger = new Tbl_Ledger();
                    Tbl_LedgerTransaction tblLedgerTransaction = new Tbl_LedgerTransaction();
                    bool result = false;
                    tblVendor = db.tbl_Vendor.SingleOrDefault(cc => cc.VendorID == vendorId);
                    tblLedger = db.Tbl_Ledger.SingleOrDefault(cc => cc.VendorID == vendorId);

                    int ledgerId = db.Tbl_Ledger.Where(cc => cc.VendorID == vendorId).Select(cc => cc.LedgerID).FirstOrDefault();
                    tblLedgerTransaction = db.Tbl_LedgerTransaction.SingleOrDefault(cc => cc.LedgerID == ledgerId);

                    bool IsUsed = db.Tbl_LedgerTransaction.Any(cc => cc.LedgerID == ledgerId);
                    if (!IsUsed)
                    {
                        if (tblVendor != null && tblLedger != null)
                        {
                            db.tbl_Vendor.DeleteObject(tblVendor);
                            db.Tbl_Ledger.DeleteObject(tblLedger);
                            result = db.SaveChanges() > 0 ? true : false;
                        }
                        else if (tblVendor != null && tblLedger == null)
                        {
                            db.tbl_Vendor.DeleteObject(tblVendor);
                            result = db.SaveChanges() > 0 ? true : false;
                        }
                        return (int)ScreenMessageEnum.RecordDeletedSuccessfully;
                    }
                    else return (int)ScreenMessageEnum.CannotDeleteRecordRecordIsInUse;
                }
            }
            catch (Exception) { return (int)ScreenMessageEnum.SomethingWentWorng; }
        }
        public int DeleteLocalVendor(int vendorId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    //Tbl_SalesDocVoucherDetail 
                    tbl_LocalVendor tblVendor = new tbl_LocalVendor();
                    Tbl_Ledger tblLedger = new Tbl_Ledger();
                    Tbl_LedgerTransaction tblLedgerTransaction = new Tbl_LedgerTransaction();
                    bool result = false;
                    tblVendor = db.tbl_LocalVendor.SingleOrDefault(cc => cc.VendorID == vendorId);
                    tblLedger = db.Tbl_Ledger.SingleOrDefault(cc => cc.VendorID == vendorId);

                    int ledgerId = db.Tbl_Ledger.Where(cc => cc.VendorID == vendorId).Select(cc => cc.LedgerID).FirstOrDefault();
                    tblLedgerTransaction = db.Tbl_LedgerTransaction.SingleOrDefault(cc => cc.LedgerID == ledgerId);

                    bool IsUsed = db.Tbl_LedgerTransaction.Any(cc => cc.LedgerID == ledgerId);
                    if (!IsUsed)
                    {
                        if (tblVendor != null && tblLedger != null)
                        {
                            db.tbl_LocalVendor.DeleteObject(tblVendor);
                            db.Tbl_Ledger.DeleteObject(tblLedger);
                            result = db.SaveChanges() > 0 ? true : false;
                        }
                        else if (tblVendor != null && tblLedger == null)
                        {
                            db.tbl_LocalVendor.DeleteObject(tblVendor);
                            result = db.SaveChanges() > 0 ? true : false;
                        }
                        return (int)ScreenMessageEnum.RecordDeletedSuccessfully;
                    }
                    else return (int)ScreenMessageEnum.CannotDeleteRecordRecordIsInUse;
                }
            }
            catch (Exception) { return (int)ScreenMessageEnum.SomethingWentWorng; }
        }
        #endregion

        public int GetMOPIdbyVendorId(int vendorId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    int mopId = db.tbl_Vendor.Where(cc => cc.VendorID == vendorId)
                        .Select(cc => cc.MOPID).FirstOrDefault();
                    return mopId;
                }
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }
}
