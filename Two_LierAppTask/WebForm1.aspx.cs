using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Two_LierAppTask
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string[] arr = { "Red", "Blue", "Yellow", "Green", "Black", "Brown" };
            //access every value from array
            var all = from s in arr select s;
            foreach(string r in all)
            {
                Response.Write(r + "<br>");
            }
        }
    }
}