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
    [Table("package")]
    public class Package
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [DisplayName("Product")]
        public int productid { get; set; }
        [DisplayName("Name")]
        public string name { get; set; }
        [NotMapped]
        public string productname { get; set; }
        [DisplayName("Price")]
        public decimal price { get; set; }
        [DisplayName("Client Access")]
        public int clientaccess { get; set; }
        [DisplayName("Active User")]
        public int activeuser { get; set; }
        [DisplayName("Frequency")]
        public string frequency { get; set; }
        private DateTime _fdate = DateTime.Now;
        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}", ApplyFormatInEditMode = true)]
        [DisplayName("Created Date")]
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
        public IEnumerable<SelectListItem> productlist { get; set; }
    }
}