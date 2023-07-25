using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace IMSDataProvider
{
    public class TaxProvider
    {
        #region [Save Update Taxes]
        /// <summary>
        /// Data Provider - Save Update Taxes
        /// </summary>
        /// <param name="taxModel"></param>
        /// <returns></returns>
        public int SaveUpdateTaxes(TaxModel taxModel)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    bool IsDuplicate = false;
                    Tbl_TaxMaster tbltaxMaster = new Tbl_TaxMaster();
                    //Check Duplicate...
                    IsDuplicate = db.Tbl_TaxMaster.Any(cc => (cc.Name == taxModel.Name || cc.Value == taxModel.Value) && cc.TaxID == taxModel.TaxId);
                    if (!IsDuplicate)
                    {
                        if (taxModel.TaxId > 0) tbltaxMaster = db.Tbl_TaxMaster.Where(cc => cc.TaxID == taxModel.TaxId).FirstOrDefault();
                        if (tbltaxMaster != null)
                        {
                            tbltaxMaster.Name = taxModel.Name;
                            tbltaxMaster.Value = taxModel.Value;
                            tbltaxMaster.UpdatedDate = DateTime.Now;
                            if (taxModel.TaxId == 0)
                            {
                                tbltaxMaster.CreatedDate = DateTime.Now;
                                db.Tbl_TaxMaster.AddObject(tbltaxMaster);
                            }
                        }
                        db.SaveChanges();
                        return taxModel.TaxId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully
                                                                              : (int)ScreenMessageEnum.RecordSavedSuccessfully;
                    }
                    else
                    {
                        // Returns already exists message code
                        return (int)ScreenMessageEnum.RecordAlreadyExists;
                    }
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return (int)ScreenMessageEnum.SomethingWentWorng; }
        }
        #endregion

        #region [Get All Taxes]
        /// <summary>
        /// Data Provider - Get All Taxes
        /// </summary>
        /// <returns></returns>
        public List<TaxModel> GetAllTaxes()
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<TaxModel> lstTaxes = db.Tbl_TaxMaster
                                          .Where(cc => !cc.IsDeleted).ToList()
                                          .Select(cc => new TaxModel
                                          {
                                              TaxId = cc.TaxID,
                                              Name = cc.Name,
                                              Value = cc.Value,
                                              StrValue = cc.Value.ToString("#") + "%",
                                          }).OrderByDescending(cc => cc.TaxId).ToList();
                    return lstTaxes;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new List<TaxModel>(); }
        }
        #endregion

        #region [Get Tax By Id]
        /// <summary>
        /// Data Provider - Get Taxe By Id
        /// </summary>
        /// <param name="taxId"></param>
        /// <returns></returns>
        public TaxModel GetTaxById(int taxId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    TaxModel model = db.Tbl_TaxMaster
                                          .Where(cc => !cc.IsDeleted && cc.TaxID == taxId).ToList()
                                          .Select(cc => new TaxModel
                                          {
                                              TaxId = cc.TaxID,
                                              Name = cc.Name,
                                              Value = cc.Value,
                                              StrValue = cc.Value.ToString("#") + "%",
                                          }).FirstOrDefault();
                    return model;
                }
            }
            catch (Exception ex)
            { string errorMsg = ex.Message; return new TaxModel(); }
        }
        #endregion

        #region [Delete Tax]
        /// <summary>
        /// Data Provider - Delete Account Group
        /// </summary>
        /// <param name="accountGroupId"></param>
        /// <param name="deletedById"></param>
        /// <returns></returns>
        public int DeleteAccountGroup(int taxId, int deletedById)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    Tbl_TaxMaster tblTax = new Tbl_TaxMaster();
                    tblTax = db.Tbl_TaxMaster.Where(cc => cc.TaxID == taxId).FirstOrDefault();
                    int msgCode = 0;
                    if (tblTax != null)
                    {
                        //if (!db.set.Any(cc => cc.AccountGroupID == accountGroupId))
                        //{
                        //    Tbl_AccountGroup.IsDeleted = true;
                        //    Tbl_AccountGroup.DeletedBy = deletedById;
                        //    Tbl_AccountGroup.DeletedDate = DateTime.Now;
                        //    db.SaveChanges();
                        //    msgCode = (int)ScreenMessageEnum.RecordDeletedSuccessfully;
                        //}
                        //else
                        //    msgCode = (int)ScreenMessageEnum.CannotDeleteRecordRecordIsInUse;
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
    }
}
