using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class ProfileApiController : ApiController
    {
        [HttpGet]
        public HttpResponseMessage get(string vaofficeid,string clientuserid,string tokenaccess)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            List<Reportclient> rslist = new List<Reportclient>();
            if (rs.Count() > 0)
            {
                //string sq1 = "select *from transaction where particular= ";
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
                        var ledgername = db.client.FirstOrDefault(a => a.clientuserid==clientuserid).ledgername;
                        var opbal = db.ledger.FirstOrDefault(a => a.ledgername == ledgername).opbal;
                        var optype = db.ledger.FirstOrDefault(a => a.ledgername == ledgername).optype;

                        var dr =db.transaction.Where(a=>a.particular==ledgername && a.status!="Cancel" && a.actype=="Dr").Sum(a=>a.amt);
                        var cr = db.transaction.Where(a => a.particular == ledgername && a.status != "Cancel" && a.actype=="Cr").Sum(a => a.amt);
                        
                        Decimal dramt = 0, cramt = 0;
                        //String closingtype = "";
                        dramt = Convert.ToDecimal(dr);
                        cramt = Convert.ToDecimal(cr);

                        if (optype == "Dr")
                            dramt += Convert.ToDecimal(opbal);
                        else
                            cramt += Convert.ToDecimal(opbal);

                        Decimal closingamt =dramt-cramt;

                        //if(dramt>=cramt)
                        //{
                        //    closingtype =closing+ "Dr";
                        //}
                        //else
                        //{
                        //    closingtype = "Cr";
                        //}
                        rslist = db.Database.SqlQuery<Reportclient>("select *,(select group_concat(gst_no) from client_statutory where client_statutory.clientid=client.id) as gstno,(select count(*) from client_service where client_service.clientid=client.id) as totalservice, " + closingamt + " as closingamt from client where clientuserid='" + clientuserid + "' and status='Active' and tokenaccess='" + tokenaccess + "' ").ToList();
                    }
                }
            }
            return Request.CreateResponse(httpcode, rslist);
        }
    }
}