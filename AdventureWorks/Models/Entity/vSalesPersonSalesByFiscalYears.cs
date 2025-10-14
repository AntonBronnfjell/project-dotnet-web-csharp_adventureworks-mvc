using System;
using System.Collections.Generic;

namespace AdventureWorks.Models.Entity
{
    public partial class vSalesPersonSalesByFiscalYears
    {
        public int? SalesPersonID { get; set; }
        public string FullName { get; set; }
        public string JobTitle { get; set; }
        public string SalesTerritory { get; set; }
        public decimal? _2002 { get; set; }
        public decimal? _2003 { get; set; }
        public decimal? _2004 { get; set; }
    }
}
