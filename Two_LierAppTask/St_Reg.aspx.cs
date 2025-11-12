using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Two_LierAppTask
{
    public partial class St_Reg : System.Web.UI.Page
    {
        ConCls cls = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Label1.Visible = true;
            string path = "~/photo/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(path));

            string qry = $"insert into Students values('{TextBox1.Text}',{TextBox2.Text},'{TextBox3.Text}','{path}','{TextBox4.Text}','{TextBox5.Text}')";
            int i = cls.fn_ExecuteNoneQuery(qry);
            if (i == 1)
            {
                Label1.Text = "Registration Successfully!!";
            }
            else
            {
                Label1.Text = "Registration Failed!!";
            }
        }
    }
}