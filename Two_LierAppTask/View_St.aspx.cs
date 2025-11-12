using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace Two_LierAppTask
{
    public partial class View_Students : System.Web.UI.Page
    {
        ConCls cls = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GridBind();
            }
        }
        public void GridBind()
        {
            string s = "select * from Students";
            DataSet ds = cls.fn_Dataset(s);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }

        protected void GridView1_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            Label1.Visible = true;
            Label2.Visible = true;
            GridViewRow rw = GridView1.Rows[e.NewSelectedIndex];
            Label1.Text = rw.Cells[1].Text;
            Label2.Text = rw.Cells[2].Text + " Years old";
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int getid = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);
            string qry = $"delete from Students where Id={getid}";
            int i = cls.fn_ExecuteNoneQuery(qry);
            if (i == 1)
            {
                GridBind();
            }
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            GridBind();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            GridBind();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int i = e.RowIndex;
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);
            TextBox txtage = (TextBox)GridView1.Rows[i].Cells[2].Controls[0];
            TextBox txtaddr = (TextBox)GridView1.Rows[i].Cells[3].Controls[0];
            string qry = $"update Students set age={txtage.Text},address='{txtaddr.Text}' where Id={getid}";
            cls.fn_ExecuteNoneQuery(qry);

            GridView1.EditIndex = -1;
            GridBind();
        }
    }
}