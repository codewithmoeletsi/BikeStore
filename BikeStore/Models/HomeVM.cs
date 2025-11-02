using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BikeStore.Models
{
    // Combines all three datasets for the merged Home view
    public class HomeVM
    {
        public IEnumerable<staff> StaffList { get; set; }
        public IEnumerable<customer> CustomerList { get; set; }
        public IEnumerable<product> ProductList { get; set; }

        // Optional search/filter keyword
        public string SearchTerm { get; set; }
    }
}