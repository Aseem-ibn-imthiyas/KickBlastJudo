using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KickBlastJudo
{
    public partial class Register : Form
    {
        KickBlastJudo.Class.CommonClass db = new KickBlastJudo.Class.CommonClass();
        public Register()
        {
            InitializeComponent();
        }

        private void Register_Load(object sender, EventArgs e)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, 20, 20, 180, 90);
            path.AddArc(Btn_Register.Width - 20, 0, 20, 20, 270, 90);
            path.AddArc(Btn_Register.Width - 20, Btn_Register.Height - 20, 20, 20, 0, 90);
            path.AddArc(0, Btn_Register.Height - 20, 20, 20, 90, 90);
            path.CloseAllFigures();

            Btn_Register.Region = new Region(path);
            Btn_Back.Region = new Region(path);
        }

        private void linkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Login l = new Login();
            l.Show();
            this.Hide();
        }

        private void Btn_Register_Click(object sender, EventArgs e)
        {
            string username = TB_Username.Text.Trim();

            string password = TB_Password.Text.Trim();

            string confirmPassword = TB_ConfirmPassword.Text.Trim();

            if (username == "" || password == "" || confirmPassword == "")
            {
                MessageBox.Show(
                    "Please fill all fields",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show(
                    "Passwords do not match",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                db.connectionString.Open();


                string checkQuery =
                    "SELECT COUNT(*) FROM AdminRegister WHERE Username = @username";

                SqlCommand checkCmd =
                    new SqlCommand(checkQuery, db.connectionString);

                checkCmd.Parameters.AddWithValue("@username", username);

                int userExists = (int)checkCmd.ExecuteScalar();

                if (userExists > 0)
                {
                    MessageBox.Show(
                        "Username already exists!",
                        "Duplicate Username",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                string insertQuery =
                    "INSERT INTO AdminRegister (Username, Password) " +
                    "VALUES (@username, @password)";

                SqlCommand cmd =
                    new SqlCommand(insertQuery, db.connectionString);

                cmd.Parameters.AddWithValue("@username", username);

                cmd.Parameters.AddWithValue("@password", password);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Registration Successful!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

 
                TB_Username.Clear();

                TB_Password.Clear();

                TB_ConfirmPassword.Clear();

                TB_Username.Focus();
            }

            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            finally
            {
                if (db.connectionString.State == ConnectionState.Open)
                {
                    db.connectionString.Close();
                }
            }
        }

        private void Btn_Back_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
