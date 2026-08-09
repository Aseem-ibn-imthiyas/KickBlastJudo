using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KickBlastJudo.Class
{
    internal class CommonClass
    {
        public enum functiontype
        {
            insert,
            update,
            delete
        }

        public SqlConnection connectionString = new SqlConnection("Data Source=VICTUS\\SQLEXPRESS;Initial Catalog=KickBlastJudoDB;Integrated Security=True;Encrypt=False");

        public bool ExecuteQuery(string sql, functiontype funct)
        {
            bool FunctionRunStatus = false;
            bool FunctionStatus = false;

            try
            {
                if (funct == functiontype.insert)
                {
                    if (MessageBox.Show("Do you want to INSERT this data?",
                                        "Insert Confirmation",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        FunctionRunStatus = true;
                        MessageBox.Show("Data Inserted Successfully!", "Success",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    }
                }

                else if (funct == functiontype.update)
                {
                    if (MessageBox.Show("Do you want to UPDATE this data?",
                                        "Update Confirmation",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        FunctionRunStatus = true;
                        MessageBox.Show("Data Updated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                else if (funct == functiontype.delete)
                {
                    if (MessageBox.Show("Do you want to DELETE this data?",
                                        "Delete Confirmation",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        FunctionRunStatus = true;
                        MessageBox.Show("Data Deleted Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }


                if (FunctionRunStatus)
                {
                    connectionString.Open();
                    SqlCommand cmd = new SqlCommand(sql, connectionString);
                    int RowsCount = cmd.ExecuteNonQuery();

                    if (RowsCount > 0)
                    {
                        FunctionStatus = true;

                    }
                    else
                    {
                        MessageBox.Show("Error Occured");
                    }

                }
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                if (connectionString.State == ConnectionState.Open)

                {
                    connectionString.Close();
                }
            }


            return FunctionStatus;
        }





        public void ShowingDataFromGridView(string sql, DataGridView DataLoad)
        {


            SqlDataAdapter SDA = new SqlDataAdapter(sql, connectionString);
            DataTable dt = new DataTable();
            SDA.Fill(dt);
            DataLoad.DataSource = dt;
        }



        public void CustomizeDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;

            dgv.GridColor = Color.Gray;

            dgv.DefaultCellStyle.SelectionBackColor =
                Color.LightBlue;

            dgv.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dgv.RowHeadersVisible = false;

            dgv.AllowUserToAddRows = false;

            dgv.AllowUserToDeleteRows = false;

            dgv.AllowUserToResizeRows = false;

            dgv.AllowUserToResizeColumns = true;

            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Arial", 10, FontStyle.Bold);

            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                Color.Gray;

            dgv.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgv.EnableHeadersVisualStyles = false;

            dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgv.MultiSelect = true;
        }

    }
}
