using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using VaimsSolutionsmvc.Models;
using Newtonsoft.Json;

namespace VaimsSolutionsmvc.Controllers
{
    public class LoginApiController : ApiController
    {
        [HttpPost]
        public HttpResponseMessage Post([FromBody] MobileUserLogin value)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == value.vaofficeid).ToList();
            string id = "",domain="";
            //string subdomain = rs.FirstOrDefault().subdomain;
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            string firstname = "";
            if (rs.Count() > 0)
            {
                domain = rs.FirstOrDefault().domainname;
                string ip = "97.74.80.135";
                string database = rs.FirstOrDefault().databasename;
                string username = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;
                MySqlConnection con = new MySqlConnection("Data Source=" + ip + "; Initial Catalog=" + database + "; User ID=" + username + "; Password='" + password + "'");
                con.Open();
                MySqlCommand cmd = new MySqlCommand("select clientuserid,firstname from client where clientuserid='" + value.clientuserid + "' and password='" + value.pass +  "' and status='Active' ", con);
                MySqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    if (dr.Read())
                    {
                        id = dr["clientuserid"].ToString().Trim();
                        firstname = dr["firstname"].ToString().Trim();
                    }
                }
                dr.Close();
                con.Close();
            }
            string taccess = "";
            if (id != "")
            {
                httpcode = HttpStatusCode.OK;
                string ip = "97.74.80.135";
                string database = rs.FirstOrDefault().databasename;
                string username = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;
                Guid gid = Guid.NewGuid();
                taccess = gid.ToString();
                MySqlConnection con = new MySqlConnection("Data Source=" + ip + "; Initial Catalog=" + database + "; User ID=" + username + "; Password='" + password + "';");
                con.Open();
                MySqlCommand cmd1 = new MySqlCommand("update client set tokenaccess='" + gid + "' where clientuserid='" + value.clientuserid + "' and password='" + value.pass + "' and status='Active'  ",con);
                cmd1.ExecuteNonQuery();
                con.Close();
            }

            string sw1 = "{" + "error" + ":" + "false" + "," + "vaofficeid" + ":'" + value.vaofficeid + "'," + "clientuserid" + ":'" + id + "'," + "tokenaccess" + ":'" + taccess + "'," + "firstname" + ":'" + firstname + "'," + "domain" + ":'" + domain + "'}";
            return Request.CreateResponse(httpcode, JsonConvert.DeserializeObject(sw1));
        }
        [HttpGet]
        public HttpResponseMessage get(string vaofficeid, string clientuserid)
        {
            DatabaseContext db1 = new DatabaseContext();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            string msg = "";
            if (rs.Count() > 0)
            {
                string ip = "97.74.80.135";
                string database = rs.FirstOrDefault().databasename;
                string username = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;

                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";
                using (DatabaseContext db = new DatabaseContext(constring))
                {
                    if (!string.IsNullOrEmpty(clientuserid))
                    {
                        msg = db.Database.SqlQuery<String>("select status from client where clientuserid='" + clientuserid + "' ").FirstOrDefault();
                    }
                }
            }
            httpcode = HttpStatusCode.OK;
            return Request.CreateResponse(httpcode, msg);
        }
        [HttpGet]
        [Route("api/LoginApi/GetOfficeStatus")]
        public HttpResponseMessage get(string vaofficeid)
        {
            DatabaseContext db1 = new DatabaseContext();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            var rs = db1.clientregistration.FirstOrDefault(a => a.clientid == vaofficeid && a.status=="Active");
            string msg = "Deactive";
            if (rs!=null)
            {
                msg ="Active";
            }
            httpcode = HttpStatusCode.OK;
            return Request.CreateResponse(httpcode, msg);
        }
    }
}