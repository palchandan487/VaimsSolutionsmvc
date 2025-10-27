using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace VaimsSolutionsmvc.Models
{
    //public class Jobs
    //{
    //    public int? clientid { get; set; }
    //    public int? employeeid { get; set; }
    //    public string remarks { get; set; }
    //    public string jobtype { get; set; }
    //    public string vaofficeid { get; set; }
    //    public int userid { get; set; }
    //    public string tokenaccess { get; set; }
    //}
    [Table("jobs")]
    public class Jobs 
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int? manualid { get; set; }
        public string job { get; set; }
        public int clientid { get; set; }
        public string servicecategory { get; set; }
        public string servicetype { get; set; }
        public int? employeeid { get; set; }
        public string finacialyear { get; set; }
        public string priority { get; set; }
        public string remarks { get; set; }
        public string period { get; set; }
        public DateTime? startdate { get; set; }
        public DateTime? duedate { get; set; }
        public string status { get; set; }
        public string notes { get; set; }
        public string lastdonetask { get; set; }
        public string billed { get; set; }
        public string ismyday { get; set; }
        public DateTime? mydaydate { get; set; }
        public string isimportant { get; set; }
        public string mydaystatus { get; set; }
        public string teamname { get; set; }
        public string assignto { get; set; }
        public DateTime? done_date { get; set; }
        public int userid { get; set; }
        private DateTime _fdate = DateTime.UtcNow.AddHours(5.5);
        [Display(Name = "Created Date")]
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
        [NotMapped]
        public string jobtype { get; set; }
        [NotMapped]
        public string vaofficeid { get; set; }
        [NotMapped]
        public string tokenaccess { get; set; }
    }
    public class ReportJobs
    {
        public int id { get; set; }
        public string job { get; set; }
        public int clientid { get; set; }
        public string servicecategory { get; set; }
        public string servicetype { get; set; }
        public int? employeeid { get; set; }
        public string finacialyear { get; set; }
        public string priority { get; set; }
        public string remarks { get; set; }
        public string period { get; set; }
        public String startdate { get; set; }
        public String duedate { get; set; }
        public string status { get; set; }
        public string clientgroup { get; set; }
        public string fullname { get; set; }
        public string color { get; set; }
    }
      
}
