using System;
using System.Collections.Generic;
// using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdminLogin : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Login1_Authenticate(object sender, AuthenticateEventArgs e)
    {

        if (Login1.Password == "nick")
        {
            Login1.Enabled = true;
            Login1.InstructionText = "you da man";

            Response.Redirect("DataLevel.aspx");

            //Login1.UserNameLabelText = "whoah your in";
        }
    }
}