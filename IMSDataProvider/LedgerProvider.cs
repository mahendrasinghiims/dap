
#region [ Namespaces ]

using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Linq;

#endregion

/*
 ****************************************************
 Author: Satyendra Singh
 Created Date: 15-November-2019
 Updated Date: 15-November-2019
 ****************************************************
 */

namespace IMSDataProvider
{
    public class LedgerProvider
    {

        #region [Save Update Ledger]
        /// <summary>
        /// Data Provider - Save Update Ledger
        /// </summary>
        /// <param name="ledgerModel"></param>
        /// <returns></returns>
        public int SaveUpdateLedger(LedgerModel ledgerModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    Tbl_Ledger tbl_Ledger = new Tbl_Ledger();
                    int ledgerId = 0;
                    if (ledgerModel.LedgerId > 0)
                        tbl_Ledger = db.Tbl_Ledger.Where(cc => cc.LedgerID == ledgerModel.LedgerId).FirstOrDefault();
                    if (tbl_Ledger != null)
                    {
                        tbl_Ledger.AccountGroupID = ledgerModel.AccountGroupId;
                        tbl_Ledger.LedgerAccount = ledgerModel.LedgerAccount;
                        tbl_Ledger.LedgerAccountName = ledgerModel.LedgerAccountName;
                        if (ledgerModel.VendorId > 0)
                            tbl_Ledger.VendorID = ledgerModel.VendorId;
                        tbl_Ledger.IsSystemManaged = false;
                        tbl_Ledger.IsActive = true;
                        tbl_Ledger.UpdatedBy = 1;
                        tbl_Ledger.UpdatedDate = DateTime.Now;
                        tbl_Ledger.SubAccountGroupID = ledgerModel.SubAccountGroupId;
                        tbl_Ledger.SubSubAccountGroupID = ledgerModel.SubSubAccountGroupId;
                        if (ledgerModel.LedgerId == 0)
                        {
                            tbl_Ledger.CreatedDate = DateTime.Now; tbl_Ledger.CreatedBy = 1;
                            db.Tbl_Ledger.AddObject(tbl_Ledger);
                            db.SaveChanges();
                            ledgerId = tbl_Ledger.LedgerID;

                        }
                        if (ledgerModel.LedgerId == 0)
                        {
                            // Opening Amount will hit LedgerTransaction only when it is created new.
                            Tbl_LedgerTransaction tbl_LedgerTransaction = new Tbl_LedgerTransaction();
                            tbl_LedgerTransaction.VoucherTypeID = (int)VoucherTypeEnum.OpeningVoucher;
                            tbl_LedgerTransaction.DrAmount = ledgerModel.IsDebit ? ledgerModel.LedgerOpeningAmount : 0M;
                            tbl_LedgerTransaction.CrAmount = ledgerModel.IsDebit ? 0M : ledgerModel.LedgerOpeningAmount;
                            tbl_LedgerTransaction.LedgerID = ledgerId;
                            tbl_LedgerTransaction.CreatedBy = 1;
                            tbl_LedgerTransaction.CreatedDate = DateTime.Now;
                            tbl_LedgerTransaction.ReferenceDate = DateTime.Now;
                            tbl_LedgerTransaction.EmpId = ledgerModel.CreatedBy.ToString();
                            db.Tbl_LedgerTransaction.AddObject(tbl_LedgerTransaction);
                        }
                    }
                    db.SaveChanges();

                    return ledgerModel.LedgerId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully
                                                                          : (int)ScreenMessageEnum.RecordSavedSuccessfully;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return (int)ScreenMessageEnum.SomethingWentWorng; }
        }
        #endregion

        #region [Get All Ledgers]
        /// <summary>
        /// Data Provider - Get All Ledgers
        /// </summary>
        /// <param name="searchParam"></param>
        /// <returns></returns>
        public List<LedgerModel> GetAllLedgers(string searchParam = "")
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<LedgerModel> lstLedgers = db.Tbl_Ledger
                                          .Where(cc => !cc.IsDeleted && cc.VendorID == null &&
                                          (cc.LedgerAccountName.StartsWith(searchParam) || string.IsNullOrEmpty(searchParam)))
                                          .Select(cc => new LedgerModel
                                          {
                                              LedgerId = cc.LedgerID,
                                              VendorId = cc.VendorID ?? 0,
                                              AccountGroupId = cc.AccountGroupID,
                                              AccountGroupName = cc.Tbl_AccountGroup.AccountGroupName,
                                              // LedgerAccountNameNumber = cc.LedgerAccount + "(" + cc.LedgerAccountName + ")",
                                              LedgerAccount = cc.LedgerAccount,
                                              LedgerAccountName = cc.LedgerAccountName,
                                              IsSystemManaged = cc.IsSystemManaged,
                                              IsActive = cc.IsActive,
                                              CreatedBy = cc.CreatedBy,
                                              CreatedDate = cc.CreatedDate,
                                              SubAccountGroupId = cc.SubAccountGroupID ?? 0,
                                              SubSubAccountGroupId = cc.SubSubAccountGroupID ?? 0
                                          }).ToList();
                    return lstLedgers;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<LedgerModel>(); }
        }
        #endregion

        #region [Delete Ledger]
        /// <summary>
        /// Data Provider - Delete Ledger
        /// </summary>
        /// <param name="lederId"></param>
        /// <param name="deletedById"></param>
        /// <returns></returns>
        public int DeleteLedger(int lederId, int deletedById)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    Tbl_Ledger tbl_Ledger = new Tbl_Ledger();
                    tbl_Ledger = db.Tbl_Ledger.Where(cc => cc.LedgerID == lederId).FirstOrDefault();
                    int msgCode = 0;
                    if (tbl_Ledger != null)
                    {
                        if (!db.Tbl_LedgerTransaction.Any(cc => cc.LedgerID == lederId && cc.CrAmount!=0 && cc.DrAmount!=0))
                        {
                            tbl_Ledger.IsDeleted = true;
                            tbl_Ledger.DeletedBy = deletedById;
                            tbl_Ledger.DeletedDate = DateTime.Now;
                            db.SaveChanges();
                            msgCode = (int)ScreenMessageEnum.RecordDeletedSuccessfully;
                        }
                        else
                            msgCode = (int)ScreenMessageEnum.CannotDeleteRecordRecordIsInUse;
                    }
                    return msgCode;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                return (int)ScreenMessageEnum.SomethingWentWorng;
            }

        }
        #endregion

        #region [Get All Account Groups]
        /// <summary>
        /// Data Provider - Get All Account Groups
        /// </summary>
        /// <returns></returns>
        public List<AccountGroupModel> GetAllAccountGroups()
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<AccountGroupModel> lstAccountGroup = db.Tbl_AccountGroup
                                          .Where(cc => !cc.IsDeleted)
                                          .Select(cc => new AccountGroupModel
                                          {
                                              AccountGroupId = cc.AccountGroupID,
                                              AccountGroupName = cc.AccountGroupName,
                                              AccountGroupTypeId = cc.AccountGroupTypeID,
                                              AccountGroupTypeName = cc.Tbl_AccountGroupType.AccountGroupTypeName
                                          }).ToList();
                    return lstAccountGroup;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<AccountGroupModel>(); }
        }
        #endregion

        #region [Get All Ledgers]
        /// <summary>
        /// Data Provider - Get All Ledgers
        /// </summary>
        /// <param name="searchParam"></param>
        /// <returns></returns>
        public List<LedgerModel> GetFilterLedgers(int AccountGroupID, int SubAccountGroupID, int SubSubAccountGroupID)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<LedgerModel> lstLedgers = db.Tbl_Ledger
                                          .Where(cc => !cc.IsDeleted && (cc.AccountGroupID == AccountGroupID && cc.SubAccountGroupID == SubAccountGroupID))
                                          .Select(cc => new LedgerModel
                                          {
                                              LedgerId = cc.LedgerID,
                                              VendorId = cc.VendorID ?? 0,
                                              AccountGroupId = cc.AccountGroupID,
                                              AccountGroupName = cc.Tbl_AccountGroup.AccountGroupName,
                                              // LedgerAccountNameNumber = cc.LedgerAccount + "(" + cc.LedgerAccountName + ")",
                                              LedgerAccount = cc.LedgerAccount,
                                              LedgerAccountName = cc.LedgerAccountName,
                                              IsSystemManaged = cc.IsSystemManaged,
                                              IsActive = cc.IsActive,
                                              CreatedBy = cc.CreatedBy,
                                              CreatedDate = cc.CreatedDate,
                                              SubAccountGroupId = cc.SubAccountGroupID ?? 0,
                                              SubSubAccountGroupId = cc.SubSubAccountGroupID ?? 0
                                          }).ToList();
                    return lstLedgers;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<LedgerModel>(); }
        }
        #endregion
    }
}
