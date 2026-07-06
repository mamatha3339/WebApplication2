using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication2
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string username=Request.QueryString["Username"];
            string password = Request.QueryString["Password"];
            lbldisplay.Text = "Username:" + username + "<br/>Password:" + password;
            if(username!=null&&password!=null)
            {
                lbldisplay.Text += "<br/>QueryString Parameters are present:";
            }
        }
    }
}