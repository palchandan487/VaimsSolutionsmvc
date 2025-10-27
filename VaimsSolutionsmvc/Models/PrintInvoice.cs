using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace VaimsSolutionsmvc.Models
{
    public class PrintInvoice
    {
       public string clientname { get; set; }
       public string clientaddress { get; set; }
        public string clientstate { get; set; }
        public string clientcontactno { get; set; }
        public string clientgstno { get; set; }
        public DateTime date { get; set; }
        public string invno { get; set; }
        public string placeofsupply { get; set; }
        public string statecodesupplier { get; set; }
        public string statecodereceiver { get; set; }
        public string companyname { get; set; }
        public string companyaddress { get; set; }
        public string companystate { get; set; }
        public string companyphone { get; set; }
        public string companywebsite { get; set; }
        public string companylogo { get; set; }
        public string companygstno { get; set; }
        public string signature { get; set; }
        public string bankname { get; set; }
        public string accountno { get; set; }
        public string branchname { get; set; }
        public string ifsc { get; set; }
        public string service { get; set; }
        public string sac { get; set; }
        public Decimal amount { get; set; }
        public Decimal invoiceamount { get; set; }
    }
}