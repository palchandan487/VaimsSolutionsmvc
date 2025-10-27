using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace VaimsSolutionsmvc.Models
{
    [Table("uploadsoftware")]
    public class Uploadsoftware
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public string file { get; set; }
        public int productid {  get; set; }
        public string version { get; set; }
        public string os { get; set; }
        [NotMapped]
        public IEnumerable<SelectListItem> productlist { get; set; }
    }
}