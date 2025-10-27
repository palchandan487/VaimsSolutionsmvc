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
    [Table("subcategory")]
    public class SubCategory
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [DisplayName("Category Name")]
        public string categoryid { get; set; }
        [DisplayName("Sub Category Name")]
        public string subcategoryname { get; set; }
        public IEnumerable<SelectListItem> categorylist { get; set; }
    }
}