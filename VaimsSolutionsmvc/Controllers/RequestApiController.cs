using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class RequestApiController : ApiController
    {
        [HttpPost]
        public HttpResponseMessage Post([FromBody] Request value)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == value.vaofficeid).ToList();
            //string subdomain = rs.FirstOrDefault().subdomain;
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            if (rs.Count() > 0)
            {
                string ip = "97.74.80.135";
                string database = rs.FirstOrDefault().databasename;
                string username = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;

                if (!string.IsNullOrEmpty(value.remarks))
                {
                    string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";
                    string clid = "";
                    using (DatabaseContext db = new DatabaseContext(constring))
                    {
                        if (!string.IsNullOrEmpty(value.tokenaccess))
                        {
                            Request rs2 = new Request();
                            rs2.clientid = value.clientid;
                            rs2.vaofficeid = value.vaofficeid;
                            rs2.requesttype = value.requesttype;
                            rs2.remarks = value.remarks;
                            db.request.Add(rs2);
                            db.SaveChanges();
                            int t = rs2.id;
                            if (t > 0)
                                httpcode = HttpStatusCode.OK;
                        }
                    }
                }
            }

            return Request.CreateResponse(httpcode);
        }

    }

}