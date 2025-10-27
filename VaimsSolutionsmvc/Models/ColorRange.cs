using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace VaimsSolutionsmvc.Models
{
    [Table("colorrange")]
    public class ColorRange
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [DisplayName("Day From")]
        public int dayfrom { get; set; }
        [DisplayName("To Day")]
        public int dayto { get; set; }
        public string colorcode { get; set; }
    }
}