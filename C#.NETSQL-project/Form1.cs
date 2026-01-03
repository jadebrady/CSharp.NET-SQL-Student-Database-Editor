using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace C_.NETSQL_project
{
    public partial class Form1 : Form
    {
        private int selectedId = -1;
        public Form1()
        {
            InitializeComponent();
        }

        public void GetAllStudents()
        {
            
            using(SqlConnection conn = Database.Db.GetConnection())
            {
                conn.Open();
                string sqlQuery = "SELECT * FROM StudentDateTable;";

                SqlDataAdapter adapter = new SqlDataAdapter(sqlQuery, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                StudentGrid.DataSource = dt;
                StudentGrid.Columns["ID"].Visible = false;
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtAge.Text) || string.IsNullOrEmpty(TxtFullName.Text) || string.IsNullOrEmpty(TxtGender.Text) || string.IsNullOrEmpty(TxtGender.Text))
            {
                MessageBox.Show("All inputs are required");

                return;            }
            try
            {
                using (SqlConnection conn = Database.Db.GetConnection())
                {
                    conn.Open();
                    string addSqlQuery = "INSERT INTO StudentDateTable(FULL_NAME,AGE,GENDER,COURSE) VALUES(@FN,@AGE,@GENDER,@COURSE);";
                    SqlCommand cmd = new SqlCommand(addSqlQuery, conn);
                    cmd.Parameters.AddWithValue("@FN", TxtFullName.Text);
                    cmd.Parameters.AddWithValue("@AGE", int.Parse(TxtAge.Text));
                    cmd.Parameters.AddWithValue("@GENDER", TxtGender.Text);
                    cmd.Parameters.AddWithValue("@COURSE", TxtCourse.Text);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Student added successfully.");
                        GetAllStudents(); // Refresh the data grid
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Failed to add Student.");
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void StudentGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GetAllStudents();
        }

        private void StudentGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = StudentGrid.Rows[e.RowIndex];
                TxtAge.Text = row.Cells["AGE"].Value.ToString();
                TxtFullName.Text = row.Cells["FULL_NAME"].Value.ToString();
                TxtGender.Text = row.Cells["GENDER"].Value.ToString();
                TxtCourse.Text = row.Cells["COURSE"].Value.ToString();

                selectedId = Convert.ToInt32(row.Cells["ID"].Value);

            }
        }
       public void ClearFields()
        {
            TxtAge.Clear();
            TxtFullName.Clear();
            TxtCourse.Text = string.Empty;
            TxtGender.Text = string.Empty;
            selectedId = -1;
        }
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
           try
            {
                using (SqlConnection conn = Database.Db.GetConnection())
                {
                    conn.Open();
                    string addSqlQuery = "UPDATE StudentDateTable SET FULL_NAME = @FN,AGE = @AGE,GENDER = @GENDER,COURSE = @COURSE WHERE ID = @id;";
                    SqlCommand cmd = new SqlCommand(addSqlQuery, conn);
                    cmd.Parameters.AddWithValue("@FN", TxtFullName.Text);
                    cmd.Parameters.AddWithValue("@AGE", int.Parse(TxtAge.Text));
                    cmd.Parameters.AddWithValue("@GENDER", TxtGender.Text);
                    cmd.Parameters.AddWithValue("@COURSE", TxtCourse.Text);
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Student updated successfully.");
                        GetAllStudents(); // Refresh the data grid
                        ClearFields(); // Clear the ui fields
                    }
                    else
                    {
                        MessageBox.Show("Failed to update Student.");
                    }
                }


            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = Database.Db.GetConnection())
                {
                    conn.Open();
                    string addSqlQuery = "DELETE FROM StudentDateTable WHERE ID = @id;";
                    SqlCommand cmd = new SqlCommand(addSqlQuery, conn);
                    cmd.Parameters.AddWithValue("@id", selectedId);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Student deleted successfully.");
                        GetAllStudents(); // Refresh the data grid
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete Student.");
                    }
                }


            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
