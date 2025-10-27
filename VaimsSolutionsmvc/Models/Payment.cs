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
    [Table("payment")]
    public class Payment
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int invno { get; set; }
        [DisplayName("Client")]
        public int clientid { get; set; }
        [DisplayName("Date")]
        public DateTime date { get; set; }
        [DisplayName("Paid Amount")]
        public decimal paidamt { get; set; }
        [DisplayName("Discount")]
        public decimal discount { get; set; }
        [DisplayName("Remarks")]
        public string remarks { get; set; }
        [DisplayName("Mode")]
        public string mode { get; set; }
        [DisplayName("Bank Name")]
        public string bankname { get; set; }
        [DisplayName("Cheque Number")]
        public string bankchequeno { get; set; }
        [DisplayName("Cheque Date")]
        public DateTime? chequedate { get; set; }
        [DisplayName("Ref No")]
        public string refno { get; set; }
        private DateTime _fdate = DateTime.Now;
        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}", ApplyFormatInEditMode = true)]
        [DisplayName("Created Date")]
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
        public IEnumerable<SelectListItem> clientlist { get; set; }

    }
    [Table("payment_details")]
    public class Payment_details
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int invno { get; set; }
        public string month { get; set; }
    }
}