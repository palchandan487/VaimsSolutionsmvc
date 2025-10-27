using ClosedXML.Excel;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.SessionState;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class ProfileController : Controller
    {
        private DatabaseContext db = new DatabaseContext();
        [Authorize]
        public ActionResult Index(int id)
        {
            ClientRegistration us = db.clientregistration.FirstOrDefault(a => a.id == id);
            return View(us);
        }
        [Authorize]
        public JsonResult Profiledata(int id)
        {
            string sql = "SELECT * FROM clientregistration where id=" + id + "";
            var vs = db.Database.SqlQuery<ClientRegistration>(sql).ToList();
            string sql2 = "SELECT count(id) as count FROM clientproduct where clientid='" + id + "'";
            var vs2 = db.Database.SqlQuery<clientticket>(sql2).ToList();
            string sql3 = "select ticketraise.id,ticketraise.ticketno,ticketraise.photo,(select name from product where product.id=ticketraise.productid) as productid,ticketraise.problem,ticketraise.created_date from ticketraise,product where ticketraise.productid=product.id and ticketraise.clientid='" + id + "'";
            var vs3 = db.Database.SqlQuery<clientticket>(sql3).ToList();
            string sql4 = "select count(id) as counttotalticket from ticketraise where ticketraise.clientid='" + id + "'";
            var vs4 = db.Database.SqlQuery<totalticket>(sql4).ToList();
            string sql5 = "SELECT invoice.id,invoice.billno,invoice_details.servicetype,invoice.netamt FROM invoice,invoice_details,ledger where invoice.billno=invoice_details.billno and invoice.name=(select ledger.ledgername from ledger where ledger.clientid='" + id + "')";
            var vs5 = db.Database.SqlQuery<clientinvoice>(sql5).ToList();
            var result = new { data1 = vs, data2 = vs4, data3 = vs2, data4 = vs3,data5=vs5 };

            return Json(result,JsonRequestBehavior.AllowGet);
        }
      [HttpGet]
        public FileResult Download(string vaofficeid, string clientuserid, string tokenaccess)
        {
            List<Transaction> tr = new List<Transaction>();
            DataTable dt = new DataTable("Grid");
            dt.Columns.Add("S.No.");
            dt.Columns.Add("Date");
            dt.Columns.Add("VNO");
            dt.Columns.Add("Particular");
            dt.Columns.Add("Voucher");
            dt.Columns.Add("Debit Amount");
            dt.Columns.Add("Credit Amount");
            dt.Columns.Add("Ref. No");
            dt.Columns.Add("Invoice No");

            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            List<ReportBill> rslist = new List<ReportBill>();
            if (rs.Count() > 0)
            {
                string ip = "97.74.80.135";
                // string ip = "localhost";
                string database = rs.FirstOrDefault().databasename;
                string username = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;
                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";
                string clid = "";
                using (DatabaseContext db = new DatabaseContext(constring))
                {
                    if (!string.IsNullOrEmpty(tokenaccess))
                    {
                        var wlid = db.client.FirstOrDefault(a => a.clientuserid == clientuserid && a.tokenaccess == tokenaccess);
                        if (wlid != null)
                        {
                            clid = wlid.ledgername.ToString();
                        }
                    }


                    var rs1 = (from s in db.ledger.Where(a => a.ledgername == clid) select s).ToList();
                    foreach (var item1 in rs1)
                    {
                        var ts = db.ledger.FirstOrDefault(a => a.id == item1.id).ledgername;
                        var query = from dq in db.transaction.Where(a => a.particular == ts && a.status != "Cancel")
                                    group dq by new { dq.vno, dq.date, dq.vouchertype, dq.actype, dq.refno, dq.organization } into g
                                    select new
                                    {
                                        g.Key.vno,
                                        g.Key.date,
                                        g.Key.vouchertype,
                                        g.Key.actype,
                                        g.Key.refno,
                                        g.Key.organization,
                                        amt = g.Sum(a => a.amt)
                                    };
                        int d = 0;
                        foreach (var item in query.ToList())
                        {
                            var concat = string.Join(",", db.transaction.Where(p => p.vno == item.vno && p.actype != item.actype && p.vouchertype == item.vouchertype && p.status != "Cancel").Select(p => p.particular.ToString()));

                            string vouchertype = "";
                            if (item.vouchertype == "Sales")
                                vouchertype = "Invoice";
                            else if (item.vouchertype == "Reimbursement")
                                vouchertype = "";
                            else if (item.vouchertype == "IndividualBill")
                                vouchertype = "";
                            else if (item.vouchertype == "Receipt")
                                vouchertype = "receipt";
                            else if (item.vouchertype == "Payment")
                                vouchertype = "payment";
                            else
                                vouchertype = item.vouchertype;

                            string printinv = "";
                            if (vouchertype != "")
                            {
                                MySqlConnection con1 = new MySqlConnection(constring);
                                con1.Open();
                                string sql = "select printinvno from " + vouchertype + " where id=" + item.vno + " ";
                                MySqlCommand cmd = new MySqlCommand(sql, con1);
                                MySqlDataReader dr = cmd.ExecuteReader();
                                if (dr.HasRows)
                                {
                                    if (dr.Read())
                                    {
                                        if (dr[0].ToString().Trim() != "")
                                            printinv = dr[0].ToString().Trim();
                                    }
                                }
                                dr.Close();
                                con1.Close();
                            }
                            tr.Add(new Transaction()
                            {
                                date = item.date,
                                vno = item.vno,
                                particular = concat,
                                vouchertype = item.vouchertype,
                                debitamt = item.actype == "Dr" ? item.amt : 0,
                                creditamt = item.actype == "Cr" ? item.amt : 0,
                                refno = item.refno,
                                printinvno = printinv
                            });
                            Decimal dramt = item.actype == "Dr" ? Convert.ToDecimal(item.amt) : 0;
                            Decimal cramt = item.actype == "Cr" ? Convert.ToDecimal(item.amt) : 0;
                            d++;
                            dt.Rows.Add(d, item.date, item.vno, concat, item.vouchertype, dramt, cramt, item.refno, printinv);
                        }
                    }

                }
            }
            string filename = "Ledger" + ".xlsx";
            using (XLWorkbook wb = new XLWorkbook()) //Install ClosedXml from Nuget for XLWorkbook  
            {
                wb.Worksheets.Add(dt);
                using (MemoryStream stream = new MemoryStream()) //using System.IO;  
                {
                    wb.SaveAs(stream);
                     return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", filename);
                   
                }
            }
        }
    }
}

public class clientticket
{
    public int id { get; set; }
    public string ticketno { get; set; }
    public string photo { get; set; }
    public string productid { get; set; }
    public string problem { get; set; }
    public DateTime created_date { get; set; }
    public string count { get; set; }
}
public class totalticket
{
    public string counttotalticket { get; set; }
}
public class clientinvoice
{
    public int id { get; set; }
    public string billno { get; set; }
    public string netamt { get; set; }
    public string servicetype { get; set; }
}