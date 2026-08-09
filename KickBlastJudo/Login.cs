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
    public partial class Login : Form
    {
        KickBlastJudo.Class.CommonClass db = new KickBlastJudo.Class.CommonClass();
        public Login()
        {
            InitializeComponent();
        }

        private void TB_Username_TextChanged(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, 20, 20, 180, 90);
            path.AddArc(Btn_Login.Width - 20, 0, 20, 20, 270, 90);
            path.AddArc(Btn_Login.Width - 20, Btn_Login.Height - 20, 20, 20, 0, 90);
            path.AddArc(0, Btn_Login.Height - 20, 20, 20, 90, 90);
            path.CloseAllFigures();

            Btn_Login.Region = new Region(path);
            Btn_Back.Region = new Region(path);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Register r = new Register();
            r.Show();
            this.Hide();
        }

        private void TB_Password_TextChanged(object sender, EventArgs e)
        {

        }

        private void Btn_Back_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Btn_Login_Click(object sender, EventArgs e)
        {
            string username = TB_Username.Text.Trim();

            string password = TB_Password.Text.Trim();


            if (username == "" || password == "")
            {
                MessageBox.Show(
                    "Please enter Username and Password",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                db.connectionString.Open();


                string query =
                    "SELECT * FROM AdminRegister " +
                    "WHERE Username = @username " +
                    "AND Password = @password";

                SqlCommand cmd =
                    new SqlCommand(query, db.connectionString);

                cmd.Parameters.AddWithValue("@username", username);

                cmd.Parameters.AddWithValue("@password", password);

                SqlDataReader dr = cmd.ExecuteReader();


                if (dr.HasRows)
                {
                    MessageBox.Show(
                        "Login Successful!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    Dashboard d = new Dashboard();

                    d.Show();

                    this.Hide();
                }

                else
                {
                    MessageBox.Show(
                        "Invalid Username or Password!",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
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
    }



}
