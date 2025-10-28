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

public partial class FeedbackS : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        string from = "unknown";
    //    string to = "calitrano@msn.com";
        string subject = "";
        string body = "";

       from =  TextBox2.Text;
     //  to = TextBox1.Text;
       subject = TextBox4.Text;
       body = TextBox3.Text;

       try
       {
           MailMessage mail = new MailMessage();
           //    mail.To.Add(to);
           mail.To.Add("CalitranoN@gmail.com");
           mail.From = new MailAddress("CalitranoN@gmail.com");
           mail.Subject = subject;

           //  string Body = TextBox3.Text;
           mail.Body = "From: " + TextBox2.Text + "  Email: " + TextBox1.Text + "   " + body;

           mail.IsBodyHtml = true;
           SmtpClient smtp = new SmtpClient();
           smtp.Host = "smtp.gmail.com"; //Or Your SMTP Server Address
           smtp.Port = 587;
           smtp.UseDefaultCredentials = false;
           smtp.Credentials = new System.Net.NetworkCredential
                ("CalitranoN@gmail.com", "avellino");
           //Or your Smtp Email ID and Password
           smtp.EnableSsl = true;

           smtp.Send(mail);


           Label4.Text = "THANKS! YOUR FEEDBACK SENT TO NICK";
       }
       catch (Exception)
       {


           Label4.Text = "SERVER ERROR! PLEASE EMAIL NICK AT --->>> Calitrano@msn.com Thanks!! ";
       }

       

       //  MailMessage mail = new MailMessage(from,to,subject,body);
       //  SmtpClient smtp = new SmtpClient("smtp.gmail.com", 995);
        
        // 587 465 
      //   smtp.Send(mail);

  

    }
}
