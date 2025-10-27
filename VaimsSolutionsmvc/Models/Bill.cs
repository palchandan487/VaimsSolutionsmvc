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
    [Table("bill")]
    public class Bill
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int billno { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        [DisplayName("Bill Date")]
        public DateTime? date { get; set; }
        public string name { get; set; }
        public string saleledger { get; set; }
        public string vouchername { get; set; }
        public string billstatus { get; set; }
        public string followstatus { get; set; }
        public Decimal netamt { get; set; }
        public string placesupply { get; set; }
        public string remarks { get; set; }
        public string organization { get; set; }
        public string printinvno { get; set; }
        public int userid { get; set; }
        private DateTime _fdate = DateTime.Now;
        public DateTime created_date
        {
            get { return _fdate; }
            set { _fdate = value; }
        }
        [NotMapped]
        public IEnumerable<SelectListItem> ledgerlist { get; set; }
        [NotMapped]
        public IEnumerable<SelectListItem> servicelist { get; set; }
        [NotMapped]
        public IEnumerable<SelectListItem> vouchertypelist { get; set; }
        [NotMapped]
        public IEnumerable<SelectListItem> accountgroup { get; set; }
        [NotMapped]
        public IEnumerable<SelectListItem> gstclassificationlist { get; set; }
        [NotMapped]
        public IEnumerable<SelectListItem> ledgereffectlist { get; set; }
        public IEnumerable<SelectListItem> saleledgerlist { get; set; }
        public IEnumerable<SelectListItem> clientlist { get; set; }
        public IEnumerable<SelectListItem> organizationlist { get; set; }
        public IEnumerable<SelectListItem> servicecategorylist { get; set; }
        [NotMapped]
        public IEnumerable<SelectListItem> statelist { get; set; }
    }
    [Table("bill_details")]
    public class BillDetails
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int billno { get; set; }
        public int? jobid { get; set; }
        public string billstatus { get; set; }
        public Decimal servicefee { get; set; }
        public Decimal? igst { get; set; }
        public Decimal? igstamt { get; set; }
        public Decimal? cgst { get; set; }
        public Decimal? cgstamt { get; set; }
        public Decimal? sgst { get; set; }
        public Decimal? sgstamt { get; set; }
        public Decimal? totaltax { get; set; }
        //public string servicetype { get; set; }
        //public string servicecategory { get; set; }
    }

    [Table("billaccount")]
    public class Billaccount
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int billno { get; set; }
        public string ledgername { get; set; }
        public string actype { get; set; }
        public Decimal amt { get; set; }
        public Decimal? igst { get; set; }
        public Decimal? igstamt { get; set; }
        public Decimal? cgst { get; set; }
        public Decimal? cgstamt { get; set; }
        public Decimal? sgst { get; set; }
        public Decimal? sgstamt { get; set; }
    }

    public class ReportBill
    {
        [DisplayName("Bill Date")]
        public String date { get; set; }
        public string printinvno { get; set; }
        public Decimal netamt { get; set; }
        public string servicetype { get; set; }
    }
}
