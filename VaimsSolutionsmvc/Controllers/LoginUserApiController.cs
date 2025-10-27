using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using VaimsSolutionsmvc.Models;
using Newtonsoft.Json;
using VaimsSolutionsmvc.HelperClass;

namespace VaimsSolutionsmvc.Controllers
{
    public class LoginUserApiController : ApiController
    {
        [HttpPost]
        public HttpResponseMessage Post([FromBody] UserLogin value)
        {
            DatabaseContext db1 = new DatabaseContext();
            var rs = db1.clientregistration.Where(a => a.clientid == value.vaofficeid).ToList();
            string id = "", msg = "",domain="";
            //string subdomain = rs.FirstOrDefault().subdomain;
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            string firstname = "", encodingPasswordString = "", usertype = "0", employeeid = "";
            if (rs.Count() > 0)
            {
                domain = rs.FirstOrDefault().domainname;
                string ip = "97.74.80.135";
                string database = rs.FirstOrDefault().databasename;
                string username = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;

                MySqlConnection con = new MySqlConnection("Data Source=" + ip + "; Initial Catalog=" + database + "; User ID=" + username + "; Password='" + password + "'");
                con.Open();

                string vcode = "";

                MySqlCommand cmd = new MySqlCommand("select Vcode from users where username='" + value.username + "' and Inactive='True' ", con);
                MySqlDataReader dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    if (dr.Read())
                    {
                        vcode = dr["Vcode"].ToString().Trim();
                    }
                }
                dr.Close();

                var hashCode = vcode;
                encodingPasswordString = Helper.EncodePassword(value.pass, hashCode);

                //MySqlCommand cmd1 = new MySqlCommand("select userid,username from user where username='" + value.username + "' and password='" + encodingPasswordString + "' and Inactive='True' ", con);
                MySqlCommand cmd1 = new MySqlCommand("select distinct users.userid,users.username,roles.issysadmin,employeeid from lnk_user_role,roles,users where lnk_user_role.role_Id=roles.role_id and users.userid=lnk_user_role.user_id and users.username='" + value.username + "' and users.password='" + encodingPasswordString + "' and users.Inactive='True' ", con);
                MySqlDataReader dr1 = cmd1.ExecuteReader();
                if (dr1.HasRows)
                {
                    if (dr1.Read())
                    {
                        id = dr1["userid"].ToString().Trim();
                        firstname = dr1["username"].ToString().Trim();
                        usertype = dr1["issysadmin"].ToString().Trim();
                        employeeid = dr1["employeeid"].ToString().Trim();
                    }
                }
                dr1.Close();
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
                MySqlCommand cmd1 = new MySqlCommand("update users set tokenaccess='" + gid + "' where username='" + value.username + "' and password='" + encodingPasswordString + "' and Inactive='True'  ", con);
                cmd1.ExecuteNonQuery();
                con.Close();
            }
            else
            {
                msg = "Check User ID or Password";
            }

            string sw1 = "{" + "msg" + ":'" + msg + "'," + "vaofficeid" + ":'" + value.vaofficeid + "'," + "userid" + ":'" + id + "'," + "tokenaccess" + ":'" + taccess + "'," + "username" + ":'" + firstname + "'," + "administrator" + ":" + usertype + "," + "employeeid" + ":'" + employeeid + "'," + "domain" + ":'" + domain + "'}";
            return Request.CreateResponse(httpcode, JsonConvert.DeserializeObject(sw1));
        }

        [HttpGet]
        public HttpResponseMessage get (string vaofficeid, int userid)
        {
            DatabaseContext db1 = new DatabaseContext();
            HttpStatusCode httpcode = HttpStatusCode.NotFound;
            var rs = db1.clientregistration.Where(a => a.clientid == vaofficeid).ToList();
            string  msg = "";
            if (rs.Count() > 0)
            {
                string ip = "97.74.80.135";
                string database = rs.FirstOrDefault().databasename;
                string username = rs.FirstOrDefault().databaseuser;
                string password = rs.FirstOrDefault().password;

                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";
                using (DatabaseContext db = new DatabaseContext(constring))
                {
                    if (userid>0)
                    {
                        msg = db.Database.SqlQuery<String>("select Inactive from users where userid='" + userid + "' ").FirstOrDefault();
                    }
                }
            }
            httpcode = HttpStatusCode.OK;
            return Request.CreateResponse(httpcode, msg);
        }
    }
}