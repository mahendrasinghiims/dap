using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IMSCommon;
using IMSEntityModel;

namespace IMSDataProvider
{
    public class SiteProvider
    {
        //#region [Save Update Site]
        ///// <summary>
        ///// Data Provider - Save Update Site
        ///// </summary>
        ///// <param name="siteModel"></param>
        ///// <returns></returns>
        //public int SaveUpdateSite(SiteModel siteModel)
        //{
        //    try
        //    {
        //        using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
        //        {
        //            tbl_Site tblSite = new tbl_Site();
        //            if (siteModel.SiteId > 0)
        //                tblSite = db.tbl_Site.Where(cc => cc.SiteID == siteModel.SiteId).FirstOrDefault();
        //            if (tblSite != null)
        //            {
        //                tblSite.SiteID = siteModel.SiteId;
        //                tblSite.SNo = siteModel.SNo;
        //                tblSite.PetroBrandID = siteModel.PetroBrandId;
        //                tblSite.VendorId = siteModel.VendorId;
        //                tblSite.SiteCode = siteModel.SiteCode;
        //                tblSite.SiteCodebyVendor = siteModel.SiteCodebyVendor;
        //                tblSite.SiteName = siteModel.SiteName;
        //                tblSite.SiteAdd = siteModel.SiteAdd;
        //                tblSite.SiteCountry = siteModel.SiteCountry;
        //                tblSite.SiteState = siteModel.SiteState;
        //                tblSite.SiteCity = siteModel.SiteCity;
        //                tblSite.SitePin = siteModel.SitePin;
        //                tblSite.ContactNo = siteModel.ContactNo;
        //                tblSite.EmailId = siteModel.EmailId;
        //                tblSite.SSVR = siteModel.SSVR;
        //                tblSite.DEO = siteModel.DEO;
        //                if (siteModel.SiteId == 0)
        //                {
        //                    db.tbl_Site.AddObject(tblSite);
        //                }
        //            }
        //            db.SaveChanges();
        //            return siteModel.SiteId > 0 ? (int)ScreenMessageEnum.RecordUpdatedSuccessfully
        //                                                                  : (int)ScreenMessageEnum.RecordSavedSuccessfully;
        //        }
        //    }
        //    catch (Exception ex)
        //    { string errorMsg = ex.Message; return (int)ScreenMessageEnum.SomethingWentWorng; }
        //}
        //#endregion

        //#region [Get All Sites]
        ///// <summary>
        ///// Data Provider - Get All Sites
        ///// </summary>
        ///// <returns></returns>
        //public List<SiteModel> GetAllSites()
        //{
        //    try
        //    {
        //        using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
        //        {
        //            List<SiteModel> lstSites = db.tbl_Site
        //                                  .Where(cc => !cc.IsDeleted)
        //                                  .Select(cc => new SiteModel
        //                                  {
        //                                      SiteId = cc.SiteID,
        //                                      SNo = cc.SNo,
        //                                      PetroBrandId = cc.PetroBrandID ?? 0,
        //                                      VendorId = cc.VendorId,
        //                                      SiteCode = cc.SiteCode,
        //                                      SiteCodebyVendor = cc.SiteCodebyVendor,
        //                                      SiteName = cc.SiteName,
        //                                      SiteAdd = cc.SiteAdd,
        //                                      SiteCountry = cc.SiteCountry ?? 0,
        //                                      SiteState = cc.SiteState ?? 0,
        //                                      SiteCity = cc.SiteCity ?? 0,
        //                                      SitePin = cc.SitePin,
        //                                      ContactNo = cc.ContactNo,
        //                                      EmailId = cc.EmailId,
        //                                      SSVR = cc.SSVR,
        //                                      DEO = cc.DEO,
        //                                  }).OrderByDescending(cc => cc.SiteId).ToList();
        //            return lstSites;
        //        }
        //    }
        //    catch (Exception ex)
        //    { string errorMsg = ex.Message; return new List<SiteModel>(); }
        //}
        //#endregion

        //#region [Delete Site]
        ///// <summary>
        ///// Data Provider - Delete Site
        ///// </summary>
        ///// <param name="siteId"></param>
        ///// <returns></returns>
        //public int DeleteSite(int siteId)
        //{
        //    try
        //    {
        //        using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
        //        {
        //            tbl_Site Tbl_Site = new tbl_Site();
        //            Tbl_Site = db.tbl_Site.Where(cc => cc.SiteID == siteId).FirstOrDefault();
        //            int msgCode = 0;
        //            if (Tbl_Site != null)
        //            {
        //                //if (!db.tbl_Vendor.Any(cc => cc.SiteId == siteId))
        //                //{
        //                Tbl_Site.IsDeleted = true;
        //                Tbl_Site.DeletedDate = DateTime.Now;
        //                db.SaveChanges();
        //                msgCode = (int)ScreenMessageEnum.RecordDeletedSuccessfully;
        //                //}
        //                //else
        //                //    msgCode = (int)ScreenMessageEnum.CannotDeleteRecordRecordIsInUse;
        //            }
        //            return msgCode;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        string errorMsg = ex.Message;
        //        return (int)ScreenMessageEnum.SomethingWentWorng;
        //    }

        //}
        //#endregion
    }
}
