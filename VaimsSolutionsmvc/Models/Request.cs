using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace VaimsSolutionsmvc.Models
{
    [Table("request")]
    public class Request
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public string clientid { get; set; }
        public string vaofficeid { get; set; }
        [DisplayName("Request Type")]
        public string requesttype { get; set; }
        [DisplayName("Remarks")]
        public string remarks { get; set; }
        private DateTime _fdate = DateTime.Now;
        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}", ApplyFormatInEditMode = true)]
        [DisplayName("Created Date")]
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
        [NotMapped]
        public string clientuserid { get; set; }
        [NotMapped]
        public string tokenaccess { get; set; }

    }
}