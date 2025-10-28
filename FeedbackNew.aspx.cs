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
using System.Net.Mail;
using System.Data.SqlClient;

public partial class FeedbackNew : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
   protected void Button1_Click(object sender, EventArgs e)
   {
      try
      {
          Form.Action="mailto:Calitrano@gmail.com";
    /*
         MailMessage message = new MailMessage(TextBox1.Text, "Calitrano@gmail.com", "Web Feedback", TextBox2.Text);
         SmtpClient emailClient = new SmtpClient("client");
         emailClient.Send(message);
         litStatus.Text = "Message Sent";
          form action="mailto:admin@example.com" enctype="text/plain" 
     */
 
      }
      catch (Exception ex)
      {
         
         litStatus.Text = ex.ToString();
      }
   }
    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        string ddListValue = DropDownList1.SelectedValue.ToString();

        switch (ddListValue.Trim())
            {
                case "USA":
                    //
                    Label4.Text = "State";
                    getUSAStates();
                    break;
                case "Canada":
                    //
                    Label4.Text = "Province";
                    getCanadianProvinces();
                    break;
                case "Italy":
                    //
                    Label4.Text = "Regione";
                    getItalianRegions();
                    break;

                default:
                    Label4.Text = "not found";
                    break;
            }
            

      }

    void getUSAStates()
    {
         Label4.Text = "State";
            try
            {
                SqlConnection connection = ConnectionManager.GetBuffaloDataConnection();

                using (SqlDataReader reader = GeneralDataAccess.PopulateListBoxUSA())
                {

                    while (reader.Read())
                    {
                        string state = reader.GetString(0);
                        ListBox1.Items.Add(state);
                    }
                }
            }
            catch (SqlException ex)
            {
                Label1.Text = " Cannot Access Province or State Data " + ex;

            }

    }  
         
     void getCanadianProvinces()
        {
          try
            {
                SqlConnection connection = ConnectionManager.GetBuffaloDataConnection();

                using (SqlDataReader reader = GeneralDataAccess.PopulateListBoxCanadian())
                {
                 
                    while (reader.Read())
                    {
                        string province = reader.GetString(0);
                        ListBox1.Items.Add(province);
                    }
                 }
            }
            catch (SqlException ex)
            {
                Label1.Text = " Cannot Access Province or State Data " + ex;

            }
         }
    void getItalianRegions()
        {
        
            try
            {
                SqlConnection connection = ConnectionManager.GetBuffaloDataConnection();

                using (SqlDataReader reader = GeneralDataAccess.PopulateListBoxItaly())
                {
                 
                    while (reader.Read())
                    {
                        string region = reader.GetString(0);
                        ListBox1.Items.Add(region);
                    }
                 }
            }
            catch (SqlException ex)
            {
                Label1.Text = " Cannot Access Province or State Data " + ex;

            }
       } 


  
    protected void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}
