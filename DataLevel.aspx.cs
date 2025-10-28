using System;
using System.Collections.Generic;
// using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
//using System.regex;



public partial class DataLevel : System.Web.UI.Page
{
  //  ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;


    string m_Cnn = ConfigurationManager.ConnectionStrings["buffalodataConnectionString"].ConnectionString;
    DataTable table = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {

        if (btnUpload.Text != "")
        {
            
        string s = btnUpload.Text;
        ReplaceGreaterThanLessThan(s, out s);
          
        btnUpload.Text = s;

        }

        if (!IsPostBack)
    {

        Label1.Text = " Please insert some data";

     //   string sql = "select getdate()"; // STRAIGHT SQL EXAMPLE!!! 
    //    string sql = "Select * from dbo.Code"; // STORED PROC EXAMPLE !! 
        //   string sql = "sp_incrementHits"; // STORED PROC EXAMPLE !! 
       // object result;

        DataSet1 ds = new DataSet1();

        DropDownList1.Items.Add("ASP");
        DropDownList1.Items.Add("POWERSHELL");
        DropDownList1.Items.Add("COLD FUSION");
        DropDownList1.Items.Add("C#");

        DropDownList1.Items.Add("VBdotNet");
        DropDownList1.Items.Add("VBA");
        DropDownList1.Items.Add("C++");
        DropDownList1.Items.Add("VB60");
        DropDownList1.Items.Add("SAS");
        DropDownList1.Items.Add("DOS");
        DropDownList1.Items.Add("COBOL");
        DropDownList1.Items.Add("JCL");
        DropDownList1.Items.Add("ADO.NET");
        DropDownList1.Items.Add("ASP.NET");
        DropDownList1.Items.Add("KORNSHELLS");
        DropDownList1.Items.Add("UNIX");
        DropDownList1.Items.Add("DOS");
        DropDownList1.Items.Add("SQL SERVER");
        DropDownList1.Items.Add("JAVA");
        DropDownList1.Items.Add("Javascript");
        DropDownList1.Items.Add("vbscript");
        DropDownList1.Items.Add("HTML");
        DropDownList1.Items.Add("XML");
        DropDownList1.Items.Add("MISC");
        //Add the item at the first position.
        DropDownList1.Items.Insert(0, "<-- Select -->");


        DropDownList2.DataBind();
        DropDownList2.Items.Add("Read");

        DropDownList2.Items.Add("Connection");
        DropDownList2.Items.Add("Write");
        DropDownList2.Items.Add("OpenFile");

        DropDownList2.Items.Add("Loop");
        DropDownList2.Items.Add("Iteration");
        DropDownList2.Items.Add("decision");
        DropDownList2.Items.Add("Class");
        DropDownList2.Items.Add("Method");
        DropDownList2.Items.Add("Arrays");
        DropDownList2.Items.Add("Collections");
        DropDownList2.Items.Add("Encapsulation");
        DropDownList2.Items.Add("Polymorphism");
        DropDownList2.Items.Add("Abstraction");
        DropDownList2.Items.Add("EXCEL");
        DropDownList2.Items.Add("ACCESS");
        DropDownList2.Items.Add("WORD");

        DropDownList2.Items.Add("POWER POINT");

        DropDownList2.Items.Add("DROP");

        DropDownList2.Items.Add("INSERT");

        DropDownList2.Items.Add("UPDATE");

        DropDownList2.Items.Add("TRUNCATE");

        DropDownList2.Items.Add("DELETE");
        DropDownList2.Items.Add("SUB QUERY");
        DropDownList2.Items.Add("SUB QUERY WHERE");
        DropDownList2.Items.Add("SUB QUERY FROM");
        DropDownList2.Items.Add("SUB QUERY SELECT");
        DropDownList2.Items.Add("JOINS");
        DropDownList2.Items.Add("SPROCS");
        DropDownList2.Items.Add("MISC");
        //Add the item at the first position.
        DropDownList2.Items.Insert(0, "<-- Select -->");


        DropDownList2.DataBind();
        LoadGridView();
  //      GridView1.Visible = true;
        /*
        using (SqlConnection connection = new SqlConnection(m_Cnn))
        {


            SqlCommand command = new SqlCommand(sql, connection);
            // command.CommandType = CommandType.StoredProcedure;


     

            connection.Open();

            SqlDataAdapter adapter = new SqlDataAdapter(command);

            //     rowsAffected = command.ExecuteNonQuery();
    //        result = command.ExecuteScalar();

            //   string.Format(result,8);

      //      SqlDataReader reader = command.ExecuteReader();

           // command.ExecuteReader();

            adapter.Fill(table);

          //  reader = command.ExecuteReader();
            TextBox1.Text = table.Rows.Count.ToString();
            TextBox1.DataBind();
            GridView1.DataSource = table;
            GridView2.DataSource = table;
        //    GridView1.DataSource = reader;
         //   GridView1.DataBind();
        //    reader.Close();
            GridView1.DataBind();
            GridView2.DataBind();

         //   GridView1.DataBind();

           // GridView1.DataSource = command.BeginExecuteReader();
             
//GridView1.Columns[0].Visible = true; 
//GridView1.Columns[1].Visible = true;
// GridView1.DataBind();

 

        //    GridView1.DataBind();
            //  connection.Close(); // CLOSE NOT NEEDED WITH USING STATEMENT.!!! 
        }
        */

        // return "Nik was here";

      //  return result.ToString();

       }
    }
    protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
    {
        int index = GridView1.SelectedIndex;
        int li_rowIndx = 4;
        string ls_value = "Nothing here ";

        //
        // GridView1.DataBind();
        // Display the primary key value of the selected row.
       ls_value = GridView1.Rows[index].Cells[li_rowIndx].Text.ToString();

       btnUpload.Text = ls_value;
            //"The text value of the selected row is " +
               //  GridView1.Rows[index].Cells[li_rowIndx].Text.ToString();

        ////  GridView1.DataKeys[index].Value.ToString() + ".";


        //// below is better
        //Label1.Text = GridView1.SelectedRow.Cells[li_rowIndx].Text;
    }

    protected void GridView1_PreRender(object sender, EventArgs e)
    {
        GridView1.AllowPaging = true;
    }

    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView1.PageIndex = e.NewPageIndex;
        LoadGridView();
    }      
    protected void LoadGridView()
    {
        string sql = "";
        string ls_drop1 = "";
        string ls_drop2 = "";

        ls_drop1 = DropDownList1.SelectedItem.Value.ToString();
        ls_drop2 = DropDownList2.SelectedItem.Value.ToString();
        
        // string sql = "select getdate()"; // STRAIGHT SQL EXAMPLE!!! 
        if (ls_drop1 == "<-- Select -->" && ls_drop2 == "<-- Select -->")
        {

            sql = "Select * from dbo.Code"; // STORED PROC EXAMPLE !! 
            
          
        }
        else
            if (ls_drop2 == "<-- Select -->")
            {

                sql = "Select * from dbo.Code  where [Language] ='" +
              ls_drop1 + "'"
              ;
            
            }
            else
            {
                sql = "Select * from dbo.Code  where [Language] ='" +
               ls_drop1 + "'" +
               " and [SubCat] = '" +
               ls_drop2 + "'"
               ;
            }
        //switch (switch_on)
        //{
        //    default:
        //}

       // string sql = "Select * from dbo.Nick_Table2"; // STORED PROC EXAMPLE !! 

        using (SqlConnection connection = new SqlConnection(m_Cnn))

        //using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["Reporting_AnalyticsConnectionString"].ConnectionString))

        //using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["buffalodataConnectionString"].ConnectionString))
        {
            SqlCommand command = new SqlCommand(sql, connection);
            // command.CommandType = CommandType.StoredProcedure;

           // SqlDataReader reader;
            connection.Open();
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            // rowsAffected = command.ExecuteNonQuery();
            // result = command.ExecuteScalar();
            // string.Format(result,8);
            // command.ExecuteReader();
            adapter.Fill(table);
            // reader = command.ExecuteReader();
        //    TextBox1.Text = table.Rows.Count.ToString();
            btnUpload.DataBind();
            GridView1.DataSource = table;
            GridView1.DataBind();
            //GridLines = GridLines.Horizontal;
            GridView1.AllowPaging = true;
            GridView1.AllowSorting = true;
            GridView1.EnableViewState = true;
            //GridView1.EnablePersistedSelection;

        }
    }
    protected void LoadGridViewFromSearch()
    {
        string sql = "";
        string ls_drop1 = "";
        string ls_drop2 = "";

        ls_drop1 = DropDownList1.SelectedItem.Value.ToString();
        ls_drop2 = DropDownList2.SelectedItem.Value.ToString();

        //// string sql = "select getdate()"; // STRAIGHT SQL EXAMPLE!!! 
        //if (ls_drop1 == "<-- Select -->" && ls_drop2 == "<-- Select -->")
        //{

        //    sql = "Select * from dbo.Code"; // STORED PROC EXAMPLE !! 


        //}
        //else
        //    if (ls_drop2 == "<-- Select -->")
        //    {

        //        sql = "Select * from dbo.Code  where [Language] ='" +
        //      ls_drop1 + "'"
        //      ;

        //    }
        //    else
        //    {
        //        sql = "Select * from dbo.Code  where [Language] ='" +
        //       ls_drop1 + "'" +
        //       " and [SubCat] = '" +
        //       ls_drop2 + "'"
        //       ;
        //    }
        ////switch (switch_on)
        ////{
        ////    default:
        ////}

        // string sql = "Select * from dbo.Nick_Table2"; // STORED PROC EXAMPLE !! 

        using (SqlConnection connection = new SqlConnection(m_Cnn))

        //using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["Reporting_AnalyticsConnectionString"].ConnectionString))

        //using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["buffalodataConnectionString"].ConnectionString))
        {
            SqlCommand command = new SqlCommand("sp_CodeSearch", connection);
             command.CommandType = CommandType.StoredProcedure;

             string ls_trimText = TextBox2.Text.Trim();
             command.Parameters.Add("@searchStr", SqlDbType.VarChar).Value = ls_trimText;
           //  cmd.Parameters.Add("@LastName", SqlDbType.VarChar).Value = txtLastName.Text;


            // SqlDataReader reader;
            connection.Open();
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            // rowsAffected = command.ExecuteNonQuery();
            // result = command.ExecuteScalar();
            // string.Format(result,8);
            // command.ExecuteReader();
            adapter.Fill(table);
            // reader = command.ExecuteReader();
            //    TextBox1.Text = table.Rows.Count.ToString();
            btnUpload.DataBind();
            GridView1.DataSource = table;
            GridView1.DataBind();
            //GridLines = GridLines.Horizontal;
            GridView1.AllowPaging = true;
            GridView1.AllowSorting = true;
            GridView1.EnableViewState = true;
            //GridView1.EnablePersistedSelection;

        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {

        string ls_drop1 = "";
        string ls_drop2 = "";

        ls_drop1 = DropDownList1.SelectedItem.Value.ToString();
        ls_drop2 = DropDownList2.SelectedItem.Value.ToString();


        string s = btnUpload.Text.Replace(Environment.NewLine, "<br />");
      //  string s = TextBox1.Text;

        ReplaceGreaterThanLessThan(s, out s);

        if (ls_drop1 != "<-- Select -->")
        {


            /*
        // use this one
       //sproc stored procedure datareader
       //          SqlConnection sqlConnection1 = new SqlConnection("Data Source=Comrcn01lsodevx;Initial Catalog=Reporting_Analytics;Persist Security Info=True;Integrated Security=True;");
       SqlConnection sqlConnection1 = new SqlConnection("Data Source=Nick-PC;Initial Catalog=buffalodata;Persist Security Info=True;Integrated Security=True;");

       SqlCommand cmd = new SqlCommand();
       //   SqlDataReader reader;

       cmd.CommandText = "sp_InsertCD";
       cmd.CommandType = System.Data.CommandType.StoredProcedure;
       cmd.Parameters.Add("@Language", System.Data.SqlDbType.NVarChar, 20).Value = DropDownList1.SelectedItem.Value.ToString();
       cmd.Parameters.Add("@SubCat", System.Data.SqlDbType.NVarChar, 20).Value = DropDownList2.SelectedItem.Value.ToString();
       cmd.Parameters.Add("@Snippet", System.Data.SqlDbType.NVarChar, 255).Value = TextBox1.Text.ToString();
       cmd.Connection = sqlConnection1;

       sqlConnection1.Open();

       cmd.ExecuteNonQuery();


       // reader = cmd.ExecuteReader();
       // Data is accessible through the DataReader object here.

       sqlConnection1.Close();
        */


            // OR THIS ONE !!!

            string P1Value = "";
            string P2Value = "";
            string P3Value = "";

            P1Value = DropDownList1.SelectedValue.ToString();

            P2Value = DropDownList2.SelectedValue.ToString();

            P3Value = s;
           // P3Value = TextBox1.Text.ToString();

            using (SqlConnection conn = new SqlConnection(m_Cnn))
            {

                // SqlCommand cmnd = new SqlCommand("Insert Into Nick_Table2 (title, cat, text) Values (@P1, @P2, @P3)", conn);
                SqlCommand cmnd = new SqlCommand("Insert Into dbo.Code ([Language], [SubCat], [Snippet]) Values (@P1, @P2, @P3)", conn);
                cmnd.Parameters.AddWithValue("@P1", P1Value);
                cmnd.Parameters.AddWithValue("@P2", P2Value);
                cmnd.Parameters.AddWithValue("@P3", P3Value);
                conn.Open();
                cmnd.ExecuteNonQuery();
                conn.Close();
            }
            //   GridView1.DataBind();
            LoadGridView();
        }
    }
    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadGridView();
        GridView1.DataBind();
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
  //      string s = "nick";

    //    ReplaceGreaterThanLessThan(s, out s);

        LoadGridView();
        GridView1.DataBind();
    }
    protected void ReplaceGreaterThanLessThan(string p_inputString, out string p_outputString)
    { 
       // string ls_beforChg = "";
    string s = p_inputString;
     

	// Note:
	// You must assign the result of Replace to a new string.
	string v = s.Replace("<", "&lt;");
           v = v.Replace(">", "&gt;");
           btnUpload.Text = v;

        p_outputString = v;

        


    
    }
    protected void Button3_Click(object sender, EventArgs e)
    {
        LoadGridViewFromSearch();
        GridView1.DataBind();
    }

    protected void Button4_Click(object sender, EventArgs e)
    {
        FileUpload1.SaveAs(Server.MapPath("~/httpdocs/NICK_PERSONAL/" + FileUpload1.FileName));
        lblMessage.Text = "File Uploaded";
        lblMessage.ForeColor = System.Drawing.Color.Green;
    }
}