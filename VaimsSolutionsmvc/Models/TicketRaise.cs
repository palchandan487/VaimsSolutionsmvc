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
    [Table("ticketraise")]
    public class TicketRaise
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [DisplayName("Ticket No")]
        public string ticketno { get; set; }
        [DisplayName("Client Name")]
        public int? clientid { get; set; }
        [DisplayName("Photo")]
        public string photo { get; set; }
        [DisplayName("Product")]
        public int? productid { get; set; }
        [DisplayName("Remarks")]
        public string remarks { get; set; }
        [DisplayName("Problem")]
        public string problem { get; set; }
        [DisplayName("Status")]
        public string status { get; set; }
        public string staff { get; set; }
        
        public string reason { get; set; }
        private DateTime _fdate = DateTime.Now;
        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}", ApplyFormatInEditMode = true)]
        [DisplayName("Created Date")]
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
        public IEnumerable<SelectListItem> clientlist { get; set; }
        public IEnumerable<SelectListItem> productlist { get; set; }
        public IEnumerable<SelectListItem> stafflist { get; set; }
        public IEnumerable<SelectListItem> moblielist { get; set; }
    }
    public class ReportTicketRaise
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        [DisplayName("Ticket No")]
        public string ticketno { get; set; }
        [DisplayName("Client Name")]
        public string clientid { get; set; }
        [DisplayName("Photo")]
        public string photo { get; set; }
        [DisplayName("Product")]
        public string productid { get; set; }
        [DisplayName("Remarks")]
        public string remarks { get; set; }
        [DisplayName("Problem")]
        public string problem { get; set; }
        [DisplayName("Status")]
        public string status { get; set; }
        public string reason { get; set; }
        public string staff { get; set; }
        public DateTime created_date { get; set; }


    }
    [Table("assignticket")]
    public class Assignticket
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int ticketid { get; set; }
        public string staff { get; set; }
        public DateTime assigndate { get; set; }
        public string remarks { get; set; }
        public DateTime? closingdate { get; set; }
        public IEnumerable<SelectListItem> stafflist { get; set; }
        public IEnumerable<SelectListItem> ticketlist { get; set; }
    }
}