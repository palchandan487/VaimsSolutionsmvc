using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class ClientServiceApiController : ApiController
    {
        [HttpGet]
        public HttpResponseMessage get(string vaofficeid,string clientuserid,string tokenaccess)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            List<ClientServiceData> rslist = new List<ClientServiceData>();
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
                            rslist = db.Database.SqlQuery<ClientServiceData>("select servicetypename from client_service where clientid='" + clid + "' ").ToList();
                        }
                    }
                }
               
            }
            return Request.CreateResponse(httpcode, rslist);
        }
        [HttpGet]
        [Route("api/ClientServiceApi/GetClient")]
        public HttpResponseMessage GetClient(string vaofficeid, string username,string servicecategory, string tokenaccess)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            List<ClientServiceInfo> rslist = new List<ClientServiceInfo>();
            if (rs.Count() > 0)
            {
                string ip = "97.74.80.135";
                // string ip = "localhost";
                string database = rs.FirstOrDefault().databasename;
                string username1 = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;
                httpcode = HttpStatusCode.OK;
                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username1 + ";Pwd='" + password + "';Allow User Variables=true;";
                using (DatabaseContext db = new DatabaseContext(constring))
                {
                    if (!string.IsNullOrEmpty(tokenaccess))
                    {
                        var wlid = db.user.FirstOrDefault(a => a.username == username && a.tokenaccess == tokenaccess);
                        if (wlid != null)
                        {
                            rslist = db.Database.SqlQuery<ClientServiceInfo>("select client.id,client.clientgroup,client.fullname,client.phone,servicecategory,servicetypename from client,client_service where client.status='Active' and client.id=client_service.clientid and client_service.servicecategory='" + servicecategory + "' ").ToList();
                        }
                    }
                }

            }
            return Request.CreateResponse(httpcode, rslist);
        }
    }
}
public class ClientServiceInfo
{
    public int id { get; set; }
    public string clientgroup { get; set; }
    public string fullname { get; set; }
    public string phone { get; set; }
    public string servicecategory { get; set; }
    public string servicetypename { get; set; }
}