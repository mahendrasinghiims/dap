using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSCommon
{
    public class CommonModel
    {
        public decimal EODFileId { get; set; }
        public string SaleType { get; set; }
        public string SaleLink { get; set; }
        public string PhysicalName { get; set; }
        public string InitBy { get; set; }
        public string SiteId { get; set; }
        public decimal FuelSale { get; set; }
        public decimal Merchandise { get; set; }
        public DateTime InitDate { get; set; }
        public string Date { get; set; }
        public string DataEntryStatus { get; set; }

        public int Status { get; set; }

        public int DEOEntryDateId { get; set; }
        public string CompId { get; set; }
        public DateTime LastUpdatedDate { get; set; }
        public DateTime EntryDate { get; set; }

        //Fuel Survey Properties
        public decimal OurFuelPrice { get; set; }
        public decimal CompetitorPrice { get; set; }

        // MOP Properties
        public string MOPName { get; set; }
        public int MOPId { get; set; }

        // Pending Invoice
        public string PhysicalFileName { get; set; }
        public string StrInitDate { get; set; }

        public string CompletedStatus { get; set; }
        public string SiteName { get; set; }

        // Employee
        public string EmpId { get; set; }
        public string EmpName { get; set; }

        // Approvers
        public string App1 { get; set; }
        public string App2 { get; set; }


        public string PayrollCompanyId { get; set; }
        public string PayrollCompanyName { get; set; }
            
    }
}
