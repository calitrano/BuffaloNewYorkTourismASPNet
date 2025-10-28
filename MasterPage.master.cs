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
//using System.Windows.Forms;

//public partial class MasterPage : System.Web.UI.MasterPage
public partial class MasterPage : System.Web.UI.MasterPage
{
   // Render: <meta name="keywords" content="Some words listed here" />
 // HtmlMeta ls_meta = new HtmlMeta();
 /* object o = new object();
    
   
meta.Name = "keywords";
meta.Content = "Some words listed here";
this.Header.Controls.Add(meta);
    */

  protected void Page_Load(object sender, EventArgs e)
    {

        HtmlMeta tag = new HtmlMeta();
        tag.Name = "description";
        tag.Content = "My description for this page";
       // tag.Controls.Add(tag);



         if(!IsPostBack)
         {
                  
//           this.headingLabel.Text = "teSTING CONN";

            try
            {
               SqlConnection connection = ConnectionManager.GetBuffaloDataConnection();


      //         string dt = GeneralDataAccess.GetDateTime();

               string dt = GeneralDataAccess.GetDateTimeSP();
               
               this.headingLabel.Text = dt;

         //       GeneralDataAccess.IncrementHits();
          /*

               using (SqlDataReader reader = GeneralDataAccess.GetHits())
               {

                   // string rows = 

                   this.statusLabel.Text = "Visitors ";

                   while (reader.Read())
                   {
                       m_count = reader.GetInt32(0);
                       statusLabel.Text += m_count.ToString();
                   }
                   //   Master.ResultMessage = " Command Completed ";


                   //  reader.Close();
                   //   dataConnection.Close();
               }
             */


            }
            catch (SqlException ex)
            {
              Label1.Text = "it don't work --> "+ex;
              
            }



          
            
            
            }
                      
           
            
    }
   public string HeadingMessage
   {
   
      set {headingLabel.Text = value;}
   }
   public string ErrorMessage
   {
      set
      {
         statusLabel.Text = value;
         statusLabel.CssClass = "Error";
         
      }
   }
   public string ResultMessage
   {

      set { statusLabel.Text = value;
            statusLabel.CssClass = "RESULT";
          }
   }

   private string resultMessage;

   public string ResultMessage1
   {
      get { return resultMessage; }
      set { resultMessage = value; }
   }

  
   protected void Button1_Click(object sender, EventArgs e)
   {
     Response.Redirect("~/CanadianDeals.aspx"); 
      
     
   }
   protected void ImageMap1_Click(object sender, ImageMapEventArgs e)
   {
      Response.Redirect("Bills.aspx");
   }
   protected void headingLabel_Load(object sender, EventArgs e)
   {

   }
    protected void Button1_Click1(object sender, EventArgs e)
    {
        
/*
        try
        {
              using (SqlDataReader reader = GeneralDataAccess.GetHits())
            {

                this.statusLabel.Text = "Visitors ";

                while (reader.Read())
                {
                    m_count = reader.GetInt32(0);
                    statusLabel.Text += m_count.ToString();
                }
            
            }
        }
        catch (SqlException ex)
        {
            statusLabel.Text  = " You screwed up again "+ex;
        }
 */
 
    }
}
