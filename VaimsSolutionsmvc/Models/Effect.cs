using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace VaimsSolutionsmvc.Models
{
    [Table("effect")]
    public class Effect
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int voucherid { get; set; }
        public string prefix { get; set; }
        public string suffix { get; set; }
        public int startvoucher { get; set; }
        public DateTime effectdate { get; set; }
        public int userid { get; set; }
        private DateTime _fdate = DateTime.Now;
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
    }
}