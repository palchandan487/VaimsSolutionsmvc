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
    [Table("prejobs")]
    public class PreJobs
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [DisplayName("Start Date")]
        public DateTime? startdate { get; set; }
        [DisplayName("Title")]
        public string title { get; set; }
        [DisplayName("Details")]
        public string details { get; set; }
        [DisplayName("Status")]
        public string status { get; set; }
        [DisplayName("Job ID")]
        public int? jobid { get; set; }
        public string isimportant { get; set; }
        public string priority { get; set; }
        public int userid { get; set; }
        private DateTime _fdate = DateTime.Now;
        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}", ApplyFormatInEditMode = true)]
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
        [NotMapped]
        [DisplayName("Office ID")]
        public string vaofficeid { get; set; }
        [NotMapped]
        public string tokenaccess { get; set; }
    }
    public class ReportPreJobs
    {
        public int id { get; set; }
        [DisplayName("Start Date")]
        public string startdate { get; set; }
        [DisplayName("Title")]
        public string title { get; set; }
        [DisplayName("Details")]
        public string details { get; set; }
        [DisplayName("Status")]
        public string status { get; set; }
        [DisplayName("Job ID")]
        public int? jobid { get; set; }
        public int userid { get; set; }
        [DisplayName("Created Date")]
        public string created_date { get; set; }
    }
}