using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace VaimsSolutionsmvc.Models
{
    public class ReportClient
    {
        public int id { get; set; }
       public string name { get; set; }
        public string address { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string pincode { get; set; }
        public string phoneno { get; set; }
        public string whatsappno { get; set; }
        public string gstno { get; set; }
        public string panno { get; set; }
        public string package { get; set; }
        public string packagestartdate { get; set; }
        public string packageissuedate { get; set; }
        public string serviceissuedate { get; set; }
        public string servicestartdate { get; set; }
        public string serviceexpirydate { get; set; }
        public IEnumerable<SelectListItem> clientlist { get; set; }
    }
    public class ReportExpiry
    {
        public int id { get; set; }
        public string clientname { get; set; }
        public string productname { get; set; }
        public string activeuser { get; set; }
        public int? amt { get; set; }
        public string frequency { get; set; }
        public DateTime? expirydate { get; set; }
        public int daydiff { get; set; }
        public string colorcode { get; set; }
        public IEnumerable<SelectListItem> clientlist { get; set; }
    }
    public class ReportService
    {
        public int id { get; set; }
        public int clientid { get; set; }
        public int productid { get; set; }
        public string clientname { get; set; }
        public string productname { get; set; }
        public string packagename { get; set; }
        public DateTime? startdate { get; set; }
        public DateTime? issuedate { get; set; }
        public DateTime? expirydate { get; set; }
        public string activeuser { get; set; }
        public string clientaccess { get; set; }
        public string frequency { get; set; }
        public string amt { get; set; }
        public string clientstatus { get; set; }
        public IEnumerable<SelectListItem> clientlist { get; set; }
    }
}