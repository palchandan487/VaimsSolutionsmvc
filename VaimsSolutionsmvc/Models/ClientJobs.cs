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
    [Table("clientjob")]
    public class ClientJobs
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int clientid { get; set; }
        public int? manualid { get; set; }
        public int jobid { get; set; }
        public string servicecategory { get; set; }
        public string servicetypename { get; set; }
        public string task { get; set; }
        public string status { get; set; }
        public int? sequence { get; set; }
        public int userid { get; set; }
        private DateTime _fdate = DateTime.Now;
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
        [NotMapped]
        public Boolean checkvalue { get; set; }
        [NotMapped]
        public Decimal? weightage { get; set; }
        [NotMapped]
        public string taskdocument { get; set; }
        [NotMapped]
        public string checkdisabled { get; set; }
    }
    [Table("clientjobremarks")]
    public class ClientJobRemarks
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int clientid { get; set; }
        public int jobid { get; set; }
        public string servicetypename { get; set; }
        public DateTime date { get; set; }
        public string remarks { get; set; }
        public int userid { get; set; }
        private DateTime _fdate = DateTime.Now;
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
    }

}
