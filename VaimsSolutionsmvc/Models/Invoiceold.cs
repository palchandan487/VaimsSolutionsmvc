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
    [Table("invoice")]
    public class Invoiceold
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int invno { get; set; }
        [DisplayName("Client Name")]
        [Required(ErrorMessage = "Client Name is Required")]
        public int clientid { get; set; }
        [DisplayName("Date")]
        [Required(ErrorMessage = "Date is Required")]
        public DateTime date { get; set; }
       
        public int invoicamount { get; set; }
        //public int paidamt { get; set; }
        //public int balance { get; set; }
        //public string paymode { get; set; }
        //public string bankname { get; set; }
        //public string chequeno { get; set; }
        //public DateTime? chequedate { get; set; }
        //public string refno { get; set; }
        public string remarks { get; set; }
    }
    [Table("invoice_details")]
    public class InvoiceDetailsold
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int invno { get; set; }
        [DisplayName("Month")]
        public string monthname { get; set; }
        [DisplayName("Frequency")]
        public string frequency { get; set; }
        public int productid { get; set; }
        public int amt { get; set; }
    }
    public class ReportInvoiceold
    {
        public int id { get; set; }
        public int clientid { get; set; }
        public int productid { get; set; }
        public string clientname { get; set; }
        public string productname { get; set; }
        public string invno { get; set; }
        public Decimal invoicamount { get; set; }
        public DateTime date { get; set; }
        public string frequency { get; set; }
        public IEnumerable<SelectListItem> invnolist { get; set; }
    }
}