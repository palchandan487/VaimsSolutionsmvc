using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace VaimsSolutionsmvc.Models
{
    [Table("issue")]
    public class Issue
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int? clientid { get; set; }
        public string vaofficeid { get; set; }
        [DisplayName("Issue")]
        public string issue { get; set; }
        [DisplayName("File")]
        public string file { get; set; }
        public int? userid { get; set; }
        public string usertype { get; set; }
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
    public class ReportIssue
    {
        public int id { get; set; }
        public int clientid { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string state { get; set; }
        public string phone { get; set; }
        public string whatsappno { get; set; }
        [DisplayName("Issue")]
        public string issue { get; set; }
        [DisplayName("File")]
        public string file { get; set; }
        public DateTime created_date { get; set; }
    }
}