using ClosedXML.Excel;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class BillApiController : ApiController
    {
        [HttpGet]
        public HttpResponseMessage get(string vaofficeid,string clientuserid,string tokenaccess)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            List<ReportBill> rslist = new List<ReportBill>();
            if (rs.Count() > 0)
            {
                 string ip = "97.74.80.135";
               // string ip = "localhost";
                string database = rs.FirstOrDefault().databasename;
                string username = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;
                httpcode = HttpStatusCode.OK;
                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";
                using (DatabaseContext db = new DatabaseContext(constring))
                {
                    if (!string.IsNullOrEmpty(tokenaccess))
                    {
                        string clid = "";
                        var wlid = db.client.FirstOrDefault(a => a.clientuserid == clientuserid && a.tokenaccess == tokenaccess);
                        if (wlid != null)
                        {
                            clid = wlid.id.ToString();
                            String sql2 = "select date_format(date,'%d-%M-%Y') as date,printinvno,netamt,concat(servicetype,' ',invoice_details.serviceremarks) as servicetype from invoice,invoice_details where invoice.id=invoice_details.billno and invoice.name='" + wlid.ledgername + "' ";
                            rslist = db.Database.SqlQuery<ReportBill>(sql2).ToList();
                        }
                    }
                }
               
            }
            return Request.CreateResponse(httpcode, rslist);
        }
        [HttpGet]
        [Route("api/BillApi/GetFile")]
        public HttpResponseMessage Download(string vaofficeid, string clientuserid, string tokenaccess)
        {
            HttpStatusCode httpcode = HttpStatusCode.OK;
            AppTransactionReport data = new AppTransactionReport();

            List<Transaction> tr = new List<Transaction>();
            //DataTable dt = new DataTable("Grid");
            //dt.Columns.Add("S.No.");
            //dt.Columns.Add("Date");
            //dt.Columns.Add("VNO");
            //dt.Columns.Add("Particular");
            //dt.Columns.Add("Voucher");
            //dt.Columns.Add("Debit Amount");
            //dt.Columns.Add("Credit Amount");
            //dt.Columns.Add("Ref. No");
            //dt.Columns.Add("Invoice No");

            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            List<ReportBill> rslist = new List<ReportBill>();
            Decimal opbal = 0, gclosing = 0;
            string closingtype ="", orgnization="",address="";
            string optype = "";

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

                    orgnization = db.organization.Where(a => a.isdefault == "Yes").FirstOrDefault().organization;
                    address = db.organization.Where(a => a.isdefault == "Yes").FirstOrDefault().address;

                    var rs1 = (from s in db.ledger.Where(a => a.ledgername == clid) select s).ToList();
                    opbal =(Decimal) rs1.FirstOrDefault().opbal;
                    optype = rs1.FirstOrDefault().optype;
                    Decimal gdramt = 0, gcramt = 0;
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
                                vouchertype = "Reimbursement";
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
                            if (item.actype == "Dr")
                                gdramt += dramt;
                            else
                                gcramt += cramt;

                            d++;
                            //dt.Rows.Add(d, item.date, item.vno, concat, item.vouchertype, dramt, cramt, item.refno, printinv);
                        }

                        if (optype == "Dr")
                            gdramt += opbal;
                        else
                            gcramt += opbal;

                        gclosing = gdramt - gcramt;
                        if (gdramt >= gcramt)
                            closingtype = "Dr";
                        else
                            closingtype = "Cr";
                    }

                }
            }

            data.orgnization = orgnization;
            data.address = address;
            data.opbal = opbal;
            data.closingbal = gclosing;
            data.closingtype = closingtype;
            data.mem = tr;
            return Request.CreateResponse(httpcode,data);
        }
        public class AppTransactionReport
        {
            public string orgnization { get; set; }
            public string address { get; set; }
            public Decimal opbal { get; set; }
            public Decimal closingbal { get; set; }
            public string closingtype { get; set; }
            public List<Transaction> mem { get; set; }
        }
    }
}