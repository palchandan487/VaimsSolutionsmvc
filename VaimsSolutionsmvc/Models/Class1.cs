using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace VaimsSolutionsmvc.Models
{
    public class Class1
    {
        DatabaseContext db = new DatabaseContext();
        MySqlConnection con = new MySqlConnection(ConfigurationManager.ConnectionStrings["DatabaseContext"].ConnectionString.ToString());
        public MySqlConnection mycon
        {
            get
            {
                return con;
            }
        }
        public string userid()
        {
            var uid = db.user.Single(s => s.username == System.Web.HttpContext.Current.User.Identity.Name).userid;
            string ff = uid.ToString();
            return ff;
        }

        public string stringreplace(string st)
        {
            st = st.Replace("'", "");
            st = st.Replace("&", "and");
            st = st.Replace("/", "-");
            return st;
        }

        private static String[] units = { "Zero", "One", "Two", "Three",
    "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven",
    "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen",
    "Seventeen", "Eighteen", "Nineteen" };
        private static String[] tens = { "", "", "Twenty", "Thirty", "Forty",
    "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };
        public  String ConvertAmount(Double amount)
        {
            try
            {
                Int64 amount_int = (Int64)amount;
                Int64 amount_dec = (Int64)Math.Round((amount - (double)(amount_int)) * 100);
                if (amount_dec == 0)
                {
                    return Convert(amount_int) + " Only.";
                }
                else
                {
                    return Convert(amount_int) + " Point " + Convert(amount_dec) + " Only.";
                }
            }
            catch (Exception e)
            {
                // TODO: handle exception  
            }
            return "";
        }

        public static String Convert(Int64 i)
        {
            if (i < 20)
            {
                return units[i];
            }
            if (i < 100)
            {
                return tens[i / 10] + ((i % 10 > 0) ? " " + Convert(i % 10) : "");
            }
            if (i < 1000)
            {
                return units[i / 100] + " Hundred"
                        + ((i % 100 > 0) ? " And " + Convert(i % 100) : "");
            }
            if (i < 100000)
            {
                return Convert(i / 1000) + " Thousand "
                + ((i % 1000 > 0) ? " " + Convert(i % 1000) : "");
            }
            if (i < 10000000)
            {
                return Convert(i / 100000) + " Lakh "
                        + ((i % 100000 > 0) ? " " + Convert(i % 100000) : "");
            }
            if (i < 1000000000)
            {
                return Convert(i / 10000000) + " Crore "
                        + ((i % 10000000 > 0) ? " " + Convert(i % 10000000) : "");
            }
            return Convert(i / 1000000000) + " Arab "
                    + ((i % 1000000000 > 0) ? " " + Convert(i % 1000000000) : "");
        }

        public static IEnumerable<SelectListItem> StateListItems()
        {
            var items = new List<SelectListItem>
            {
                new SelectListItem() {Text="Select State",Value=""},
                new SelectListItem() {Value="Delhi", Text="Delhi"},
                new SelectListItem() {Value="Bihar",Text="Bihar"},
                new SelectListItem() { Value="Madhya Pradesh",Text="Madhya Pradesh"},
                new SelectListItem() { Value="Himachal Pradesh",Text="Himachal Pradesh"},
                new SelectListItem() { Value="Uttar Pradesh",Text="Uttar Pradesh"},
                new SelectListItem() { Value="Chhattisgarh",Text="Chhattisgarh"},
                new SelectListItem() { Value="Uttarakhand",Text="Uttarakhand"},
                new SelectListItem() { Value="Arunachal Pradesh",Text="Arunachal Pradesh"},
                new SelectListItem() { Value="Karnataka",Text="Karnataka"},
                new SelectListItem() { Value="Kerala",Text="Kerala"},
                new SelectListItem() { Value="Maharastra",Text="Maharastra"},
                new SelectListItem() { Value="West Bangal",Text="West Bangal"},
                new SelectListItem() { Value="Jammu and kashmmir",Text="Jammu and kashmmir"},
                new SelectListItem() { Value="Rajasthan",Text="Rajasthan"},
                new SelectListItem() { Value="Haryana",Text="Haryana"},
                new SelectListItem() { Value="Punjab",Text="Punjab"},
                new SelectListItem() { Value="Gujrat",Text="Gujrat"},
                new SelectListItem() { Value="Mijoram",Text="Mijoram"},
                new SelectListItem() { Value="Nagaland",Text="Nagaland"},
                new SelectListItem() { Value="Andman and Nicobar Island",Text="Andman and Nicobar Island"},
                new SelectListItem() { Value="Andhra Pradesh",Text="Andhra Pradesh"},
                new SelectListItem() { Value="Dadar and Nagar Haweli",Text="Dadar and Nagar Haweli"},
                new SelectListItem() { Value="Manipur",Text="Manipur"},
                new SelectListItem() { Value="Jharkhand",Text="Jharkhand"},
                new SelectListItem() { Value="Odisha",Text="Odisha"},
                new SelectListItem() { Value="Tamilnadu",Text="Tamilnadu"},
                new SelectListItem() { Value="Tripura",Text="Tripura"},
                new SelectListItem() { Value="Telangana",Text="Telangana"},
                new SelectListItem() { Value="Sikkim",Text="Sikkim"},
                new SelectListItem() { Value="Meghalaya",Text="Meghalaya"}
            };
            return items;
        }
        public IEnumerable<SelectListItem> Getgroupnature()
        {
            var items = new List<SelectListItem>
            {
                new SelectListItem() {Text="Select",Value=""},
                new SelectListItem() {Text="Assets",Value="Assets"},
                new SelectListItem() {Text="Expenses",Value="Expenses"},
                new SelectListItem() {Text="Income",Value="Income"},
                new SelectListItem() {Text="Liabilities",Value="Liabilities"}
            };
            return items;
        }
        public String datareader(string sql)
        {
            Class1 cc = new Class1();
            MySqlConnection con = cc.mycon;
            con.Open();
            MySqlCommand cmd = new MySqlCommand(sql, con);
            MySqlDataReader dr = cmd.ExecuteReader();
            string ff = "";
            if (dr.HasRows)
            {
                if (dr.Read())
                {
                    if (dr[0].ToString().Trim() != "")
                        ff = dr[0].ToString().Trim();
                }
            }
            dr.Close();
            con.Close();
            return ff;

        }
        public void msgstring(string msg, string mobile)
        {
            string api;
            api = "https://www.mysmsapp.in/api/push.json?apikey=5cf8afd871186&sender=sendername&mobileno=" + mobile + "&text=" + msg + " ";
            //api = "https://www.mysmsapp.in/api/push.json?apikey=5cf8afd871186&route=dndpromo&sender=CAPUNI&mobileno=" + mobile + "&text=" + msg + " ";
            HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create(api);
            HttpWebResponse myResp = (HttpWebResponse)myReq.GetResponse();
            System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
            string responseString = respStreamReader.ReadToEnd();
            //string ss = responseString.Substring(17, 30);
            respStreamReader.Close();
            myResp.Close();
        }
    }
}