using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace VaimsSolutionsmvc.Models
{
    [Table("clientproduct")]
    public class ClientService
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [DisplayName("Client Name")]
        [Required(ErrorMessage = "Client Name is Required")]
        public int clientid { get; set; }
        [NotMapped]
        [DisplayName("Client Name")]
        public string clientname { get; set; }
        [NotMapped]
        [DisplayName("Product Name")]
        public string product { get; set; }
        [DisplayName("Product Name")]
        [Required(ErrorMessage = "Product Name is Required")]
        public int productid { get; set; }
        [DisplayName("Package Name")]
        [Required(ErrorMessage = "Package Name is Required")]
        public int packageid { get; set; }
        [DisplayName("Start Date")]
        [Required(ErrorMessage = "Start Date is Required")]
        public DateTime? startdate { get; set; }
        [DisplayName("Issue Date")]
        [Required(ErrorMessage = "Issue Date is Required")]
        public DateTime? issuedate { get; set; }
        [DisplayName("Expiry Date")]
        [Required(ErrorMessage = "Expiry Date is Required")]
        public DateTime? expirydate { get; set; }
        [DisplayName("Active User")]
        [Required(ErrorMessage = "Active User is Required")]
        public int activeuser { get; set; }
        [DisplayName("Client Access")]
        [Required(ErrorMessage = "Client Access is Required")]
        public int clientaccess { get; set; }
        [DisplayName("Status")]
        public string clientstatus { get; set; }
        [DisplayName("Amount")]
        public int amt { get; set; }
        [DisplayName("Frequency")]
        public string frequency { get; set; }
        public int userid { get; set; }
        private DateTime _fdate = DateTime.Now;
        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}", ApplyFormatInEditMode = true)]
        [DisplayName("Created Date")]
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
        public IEnumerable<SelectListItem> clientlist { get; set; }
        public IEnumerable<SelectListItem> productlist { get; set; }
        public IEnumerable<SelectListItem> packagelist { get; set; }

    }
    [Table("duedate")]
    public class duedate
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int clientid { get; set; }
        public int? amount { get; set; }
        public int userid { get; set; }
        public DateTime? date { get; set; }
        public DateTime? startdate { get; set; }
        public string frequency { get; set; }
        public int productid { get; set; }
        public string remarks { get; set; }
        public IEnumerable<SelectListItem> clientlist { get; set; }
        public IEnumerable<SelectListItem> productlist { get; set; }
    }
    public class ReportClientService
    {

        public int id { get; set; }
        public int clientid { get; set; }
        public string clientname { get; set; }
        public string product { get; set; }
        public string productid { get; set; }
        public DateTime? startdate { get; set; }
        public DateTime? issuedate { get; set; }
        public DateTime? expirydate { get; set; }
        public int activeuser { get; set; }
    }
}