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
    [Table("product")]
    public class Product
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [DisplayName("Name")]
        public string name { get; set; }
        [DisplayName("Description")]
        public string description { get; set; }
        [DisplayName("Product Category")]
        public string category { get; set; }
        [DisplayName("Product Sub Category")]
        public string subcategory { get; set; }
        [DisplayName("Monthly Amount")]
        public string monthlyamt { get; set; }
        [DisplayName("Yearly Amount")]
        public string yearlyamt { get; set; }
        private DateTime _fdate = DateTime.Now;
        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}", ApplyFormatInEditMode = true)]
        [DisplayName("Created Date")]
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
        public IEnumerable<SelectListItem> categorylist { get; set; }
        public IEnumerable<SelectListItem> subcategorylist { get; set; }
    }
}