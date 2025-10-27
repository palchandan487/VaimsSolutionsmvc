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

    [Table("transactions")]
    public class Transaction
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int vno { get; set; }
        public int invno { get; set; }
        public string actype { get; set; }
        public string particular { get; set; }
        public Decimal? amt { get; set; }
        public DateTime? date { get; set; }
        public string vouchertype { get; set; }
        public string status { get; set; }
        public int? clientid { get; set; }
        [NotMapped]
        public Decimal? debitamt { get; set; }
        [NotMapped]
        public Decimal? creditamt { get; set; }
        public string refno { get; set; }
        [NotMapped]
        public DateTime datefrom { get; set; }
        [NotMapped]
        public DateTime dateto { get; set; }
        [NotMapped]
        public string narration { get; set; }
        public string organization { get; set; }
        [NotMapped]
        public string url { get; set; }
        public string printinvno { get; set; }
    }
    [Table("employeetransaction")]
    public class EmployeeTransaction
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public int vno { get; set; }
        public string actype { get; set; }
        public string particular { get; set; }
        public Decimal? amt { get; set; }
        public DateTime? date { get; set; }
        public string vouchertype { get; set; }
        [NotMapped]
        public Decimal debitamt { get; set; }
        [NotMapped]
        public Decimal creditamt { get; set; }
    }

    public class TransactionGroup
    {
        public int id { get; set; }
        public string particular { get; set; }
        public Decimal? debitamt { get; set; }
        public Decimal? creditamt { get; set; }
        public Decimal? totaldr { get; set; }
        public Decimal? totalcr { get; set; }
        public List<TransactionLedgerGroup> mileclservice { get; set; }
    }
    public class TransactionLedgerGroup
    {
        public int id { get; set; }
        public string particular { get; set; }
        public Decimal? debitamt { get; set; }
        public Decimal? creditamt { get; set; }
        
    }
    public class TransactionChart
    {
        public int vno { get; set; }
        public string actype { get; set; }
        public string particular { get; set; }
        public Decimal? amt { get; set; }
        public DateTime? date { get; set; }
        public string vouchertype { get; set; }
        public Decimal? debitamt { get; set; }
        public Decimal? creditamt { get; set; }
        public string monthname { get; set; }
    }
    public class ReportOutstanding
    {
        public string actype { get; set; }
        public string fullname { get; set; }
        public string vouchertype { get; set; }
        public string clientgroup { get; set; }
        public int? clientid { get; set; }
        public string mobile { get; set; }
        public Decimal? opbal { get; set; }
        public Decimal? debitamt { get; set; }
        public Decimal? creditamt { get; set; }
        public Decimal? closingbalance { get; set; }
        public string narration { get; set; }
        public string url { get; set; }
        public string outstandingstatus { get; set; }
        public string followstatus { get; set; }
        [NotMapped]
        public IEnumerable<SelectListItem> banknamelist { get; set; }
        public IEnumerable<SelectListItem> clientgrouplist { get; set; }
        public IEnumerable<SelectListItem> billstatuslist { get; set; }
        public IEnumerable<SelectListItem> followstatuslist { get; set; }
        public IEnumerable<SelectListItem> ledgerlist1 { get; set; }

    }
}
