using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;

public partial class WebMaster : BasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        
           
           
    }
   protected void Button1_Click(object sender, EventArgs e)
   {
     // Response.Redirect("FeedbackNew.aspx");
   //   Label1.Visible = true;
      Response.Redirect("FeedbackS.aspx");
      // Label1.Text = "Sorry Under Construction Email me at Calitrano@msn.com thanks!";
      
   }
protected void  Button2_Click(object sender, EventArgs e)
{
   
          string dt = GeneralDataAccess.GetDateTime();
            
            Label2.Text = dt;
}
protected void Admin_Click(object sender, EventArgs e)
{
    Response.Redirect("AdminLogin.aspx");
}
}
