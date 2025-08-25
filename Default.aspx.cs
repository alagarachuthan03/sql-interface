using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace AdoNetWebApp
{
    public partial class Default : System.Web.UI.Page
    {
        private string masterConnection = "Server=YOUR_SERVER;Database=master;Trusted_Connection=True;";
        private static string connectionString = ""; // will be set when DB is selected

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDatabases();
            }
        }

        private void LoadDatabases()
        {
            using (SqlConnection con = new SqlConnection(masterConnection))
            {
                string query = "SELECT name FROM sys.databases WHERE database_id > 4";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                DropDownList1.DataSource = dt;
                DropDownList1.DataTextField = "name";
                ddlDatabases.DataValueField = "name";
                ddlDatabases.DataBind();
            }
        }

        protected void btnCreateDb_Click(object sender, EventArgs e)
        {
            string dbName = txtDbName.Text.Trim();
            if (dbName == "") return;

            using (SqlConnection con = new SqlConnection(masterConnection))
            {
                string query = $"IF NOT EXISTS(SELECT * FROM sys.databases WHERE name='{dbName}') CREATE DATABASE {dbName}";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            LoadDatabases();
        }

        protected void btnUseDb_Click(object sender, EventArgs e)
        {
            connectionString = $"Server=YOUR_SERVER;Database={ddlDatabases.SelectedValue};Trusted_Connection=True;";
            CreateTables();
        }

        private void CreateTables()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string queryDept = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Departments' AND xtype='U')
                CREATE TABLE Departments (
                    DeptId INT PRIMARY KEY IDENTITY(1,1),
                    DeptName NVARCHAR(50)
                );";

                string queryUsers = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
                CREATE TABLE Users (
                    Id INT IDENTITY(1,1),
                    Name NVARCHAR(50),
                    Email NVARCHAR(100),
                    DeptId INT NULL
                );";

                con.Open();
                new SqlCommand(queryDept, con).ExecuteNonQuery();
                new SqlCommand(queryUsers, con).ExecuteNonQuery();
                con.Close();
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Users (Name, Email) VALUES (@Name, @Email)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            LoadData();
        }

        protected void btnRead_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Users", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (GridView1.SelectedRow == null) return;

            int id = Convert.ToInt32(GridView1.SelectedRow.Cells[1].Text);
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE Users SET Name=@Name, Email=@Email WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            LoadData();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (GridView1.SelectedRow == null) return;

            int id = Convert.ToInt32(GridView1.SelectedRow.Cells[1].Text);
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Users WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            LoadData();
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtName.Text = GridView1.SelectedRow.Cells[2].Text;
            txtEmail.Text = GridView1.SelectedRow.Cells[3].Text;
        }

        protected void btnAddPK_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "ALTER TABLE Users ADD CONSTRAINT PK_Users PRIMARY KEY (Id)";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                try { cmd.ExecuteNonQuery(); }
                catch (Exception ex) { Response.Write(ex.Message); }
                con.Close();
            }
        }

        protected void btnAddFK_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "ALTER TABLE Users ADD CONSTRAINT FK_Users_Department FOREIGN KEY (DeptId) REFERENCES Departments(DeptId)";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                try { cmd.ExecuteNonQuery(); }
                catch (Exception ex) { Response.Write(ex.Message); }
                con.Close();
            }
        }
    }
}

