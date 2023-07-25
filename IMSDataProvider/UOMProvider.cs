
#region [Namespaces]
using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
#endregion

/*#######################################################################
       [ TIMES ANGLE ]
  Author: Rupam Singh
  Created Date: 07-April-2020
  Updated Date: 07-April-2020
  #######################################################################*/

namespace IMSDataProvider
{
    public class UOMProvider
    {
        #region [Save Update UOM]
        /// <summary>
        ///Data Provider- Save Update UOM
        /// </summary>
        /// <param name="unit"></param>
        /// <returns></returns>
        public int SaveUpdateUOM(UOMModel unit)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    bool IsDuplicate = db.tbl_UOMMaster.Any(cc => cc.UOMName == unit.UOMName && cc.CreatedBy == unit.CreatedBy && cc.UOMID != unit.UOMId && !cc.IsDeleted);
                    tbl_UOMMaster unitofmeasure = new tbl_UOMMaster();
                    if (!IsDuplicate)
                    {
                        if (unit.UOMId > 0) unitofmeasure = db.tbl_UOMMaster.Where(cc => cc.UOMID == unit.UOMId).FirstOrDefault();
                        if (unitofmeasure != null)
                        {
                            unitofmeasure.UOMName = unit.UOMName;
                            unitofmeasure.UOMCompoundID = unit.UOMCompoundId;
                            unitofmeasure.UOMCompoundValue = unit.UOMCompoundValue;
                            unitofmeasure.Description = unit.Description;
                            unitofmeasure.IsActive = unit.IsActive;
                            unitofmeasure.UpdatedBy = unit.CreatedBy;
                            unitofmeasure.UpdatedDate = DateTime.Now;
                            if (unitofmeasure.UOMID == 0)
                            {
                                unitofmeasure.CreatedBy = unit.CreatedBy;
                                unitofmeasure.CreatedDate = DateTime.Now;
                                db.tbl_UOMMaster.AddObject(unitofmeasure);
                            }
                            db.SaveChanges();
                            return unit.UOMId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully : (int)ScreenMessageEnum.RecordSavedSuccessfully;
                        }
                        else return (int)ScreenMessageEnum.SomethingWentWorng;
                    }
                    else return (int)ScreenMessageEnum.RecordAlreadyExists;
                }
            }
            catch (Exception ex)
            {

                // Returns error message code
                string errorMsg = ex.Message; return (int)ScreenMessageEnum.SomethingWentWorng;
            }
        }
        #endregion

        #region[Delete UOM]
        /// <summary>
        /// Delete UOM
        /// </summary>
        /// <param name="unitid"></param>
        /// <param name="deletedby"></param>
        /// <returns></returns>

        public int deleteUOM(int unitid, int deletedby)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    tbl_UOMMaster unit = new tbl_UOMMaster();
                    bool Result = false;
                    unit = db.tbl_UOMMaster.Where(cc => cc.UOMID == unitid).FirstOrDefault();
                    if (unit != null)
                    {
                        unit.IsDeleted = true;
                        unit.DeletedDate = DateTime.Now;
                        unit.DeletedBy = deletedby;
                        db.SaveChanges();
                        Result = true;
                    }
                    return Result ? (int)ScreenMessageEnum.RecordDeletedSuccessfully : (int)ScreenMessageEnum.SomethingWentWorng;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                // Returning Msg Code:  Cannot delete record, Record is in use
                if (errorMsg.Contains("The DELETE statement conflicted with the REFERENCE constraint")) return 9;
                // Returning Msg Code:  Oops, something went worng
                else return (int)ScreenMessageEnum.SomethingWentWorng;
            }

        }
        #endregion

        #region [Get UOM]
        /// <summary>
        /// Data Provider-Get UOM
        /// </summary>
        /// <returns></returns>

        public List<UOMModel> GetUOM(UOMModel uomModel, out int recordCount)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    List<UOMModel> result = db.tbl_UOMMaster.Where(cc => !cc.IsDeleted && (cc.UOMName.Contains(uomModel.SearchKeyword) || string.IsNullOrEmpty(uomModel.SearchKeyword)))
                    .Select(cc => new UOMModel
                    {
                        UOMId = cc.UOMID,
                        UOMName = cc.UOMName,
                        IsActive = cc.IsActive,
                        ActiveStatus = cc.IsActive ? "Active" : "Inactive",
                        Description = cc.Description,
                        //UOMCompoundValue = cc.UOMCompoundValue ?? 0M,
                        UOMValue = cc.UOMCompoundValue ?? 0M,
                        UOMCompoundId = cc.UOMCompoundID ?? 0,
                        TypeOfUnit = cc.UOMCompoundID != 0 ? "Compounded" : "Simple",
                    }).ToList();
                    recordCount = result.Count;
                    return uomModel.StartIndex == 0 ? result : result.OrderByDescending(cc => cc.UOMId).Skip(uomModel.StartIndex - 1).Take(uomModel.PageSize).ToList();
                }
            }
            catch (Exception ex)
            {
                // Returns error message code
                recordCount = 0;
                string errorMsg = ex.Message; return new List<UOMModel>();
            }
        }
        #endregion
        public List<UOMModel> GetUOMList()
        {

            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                var result = db.spGetUOMList().Select(cc => new UOMModel
                {
                    UOMId = cc.UOMID,
                    UOMName = cc.UOMName,
                    Description = cc.Description,
                    UOMCompoundValue = cc.UOMCompoundValue ?? 0M,
                    UOMValue = cc.UOMCompoundValue ?? 0M,
                    UOMCompoundId = cc.UOMCompoundID ?? 0,
                    TypeOfUnit = cc.UOMCompoundID != 0 ? "Compounded" : "Simple",
                    StrUOMCompoundValue = cc.CombinedUOMName,
                }).ToList();

                return result;
            }
        }
        #region [Get UOM by Id]
        /// <summary>
        /// Data Provider-Get UOM by Id
        /// </summary>
        /// <param name="uomId"></param>
        /// <returns></returns>
        public UOMModel GetUOMById(int uomId)
        {
            try
            {
                using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
                {
                    UOMModel result = db.tbl_UOMMaster.Where(cc => !cc.IsDeleted && cc.UOMID == uomId)
                    .Select(cc => new UOMModel
                    {
                        UOMId = cc.UOMID,
                        UOMName = cc.UOMName,
                        IsActive = cc.IsActive,
                        ActiveStatus = cc.IsActive ? "Active" : "Inactive",
                        Description = cc.Description,
                        UOMCompoundValue = cc.UOMCompoundValue ?? 0M,
                        UOMCompoundId = cc.UOMCompoundID ?? 0,
                        TypeOfUnit = cc.UOMCompoundID != 0 ? "Compounded" : "Simple",
                    }).FirstOrDefault();
                    return result;
                }
            }
            catch (Exception ex)
            {
                // Returns error message code
                string errorMsg = ex.Message; return new UOMModel();
            }
        }
        #endregion
    }
}
