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
    [Table("clientregistration")]
    public class ClientRegistration
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [DisplayName("Name")]
        [Required(ErrorMessage = "Name is Required")]
        public string name { get; set; }
        [DisplayName("Address")]
        [Required(ErrorMessage = "Address is Required")]
        public string address { get; set; }
        [DisplayName("City")]
        [Required(ErrorMessage = "City is Required")]
        public string city { get; set; }
        [DisplayName("State")]
        [Required(ErrorMessage = "State is Required")]
        public string state { get; set; }
        [DisplayName("Pincode")]
        public string pincode { get; set; }
        [DisplayName("Phone No")]
        [Required(ErrorMessage = "Phone Number is Required")]
        public string phoneno { get; set; }
        [DisplayName("Whatsapp No")]
        public string whatsappno { get; set; }
        [DisplayName("GST No")]
        public string gstno { get; set; }
        [DisplayName("PAN No")]
        public string panno { get; set; }
        [DisplayName("Client Id")]
        public string clientid { get; set; }
        [DisplayName("Database Name")]
        public string databasename { get; set; }
        [DisplayName("Domain Name")]
        public string domainname { get; set; }
        [DisplayName("Database User")]
        public string databaseuser { get; set; }
        [DisplayName("Password")]
        public string password { get; set; }
        [DisplayName("Email")]
        public string email { get; set; }
        [DisplayName("Contact Person")]
        public string contactperson { get; set; }
        [DisplayName("Contact Person Number")]
        public string personno { get; set; }
        [DisplayName("Website")]
        public string website { get; set; }
        [DisplayName("Status")]
        public string status { get; set; }

        private DateTime _fdate = DateTime.Now;
        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}", ApplyFormatInEditMode = true)]
        [DisplayName("Created Date")]
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
        public IEnumerable<SelectListItem> packageplanlist { get; set; }
        public IEnumerable<SelectListItem> productlist { get; set; }
        public IEnumerable<SelectListItem> statelist { get; set; }
        public IEnumerable<SelectListItem> clientlist { get; set; }
    }
}