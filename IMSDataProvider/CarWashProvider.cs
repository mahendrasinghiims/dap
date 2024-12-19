using IMSCommon;
using IMSEntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSDataProvider
{
    public class CarWashProvider
    {
        public CarsWashModel GetCarWash(DateTime initDate, string SiteCode)
        {
            using (RetailERPEntitiesPark db = new RetailERPEntitiesPark())
            {
                CarsWashModel result = db.tbl_CarWash.Where(cc => cc.Date == initDate && cc.SiteCode == SiteCode)
                    .Select(cc => new CarsWashModel
                    {
                        Id = cc.ID,
                        ItemSalePos = cc.ItemSalePos ?? 0M,
                        GSTCollected = cc.GSTCollected ?? 0M,
                        TotalSalePos = cc.TotalSalePos ?? 0M,
                        TotalPos = cc.TotalPos ?? 0M,
                        TapWashPayment = cc.TapWashPayment ?? 0M,
                        CanadianCash = cc.CanadianCash ?? 0M,
                        Diff = cc.Diff ?? 0M,
                        AutomativeProdOther = cc.AutomativeProdOther ?? 0M,
                        GSTOnAutomative = cc.GSTOnAutomative ?? 0M,
                        TapWash = cc.TapWash ?? 0M,
                        OneMinCarWash = cc.OneMinCarWash ?? 0M,
                        GSTOnOneMinCarWash = cc.GSTOnOneMinCarWash ?? 0M,
                        Total = cc.Total ?? 0M,
                        SaleDiff = cc.SaleDiff ?? 0M,
                        DummyCoinSold = cc.DummyCoinSold ?? 0M,
                        CarWashMoneyCoins = cc.CarWashMoneyCoins ?? 0M,
                        DummyCoins = cc.DummyCoins ?? 0M,
                        TotalCoins = cc.TotalCoins ?? 0M,
                        CashDiff = cc.CashDiff ?? 0M,
                        Date = cc.Date,
                        AccupumpTapWash = cc.AccupumpTapWash ?? 0M,
                        AccupumpCashIncomeIncludeDummy = cc.AccupumpCashIncomeIncludeDummy ?? 0M,
                        DiffCashAccuVSActual = cc.DiffCashAccuVSActual ?? 0M,
                        CarwasRentPDI = cc.CarwasRentPDI ?? 0M,
                        CarwashRentCalculation = cc.CarwashRentCalculation ?? 0M,
                        CarwashDiffLast = cc.CarwashDiffLast ?? 0M,
                        TotalCarWashSale = cc.TotalCarWashSale ?? 0M,
                        Remark=cc.Remark
                    }).FirstOrDefault();
                return result;
            }
        }
    }
}
