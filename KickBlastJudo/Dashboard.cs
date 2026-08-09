using KickBlastJudo.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KickBlastJudo
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Btn_Reports_Click(object sender, EventArgs e)
        {
            LoadForm(new Reports());
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            LoadForm(new DashboardHome());
        }
        private void LoadForm(object form)
        {
            Main_Panel.Controls.Clear();

            Form f = form as Form;
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;

            Main_Panel.Controls.Add(f);
            f.Show();
        }

        private void Btn_Dashboard_Click(object sender, EventArgs e)
        {
            LoadForm(new DashboardHome());
        }

        private void Btn_Management_Click(object sender, EventArgs e)
        {
            LoadForm(new AthleteRegistration());
        }

        private void Btn_Calculation_Click(object sender, EventArgs e)
        {
            LoadForm(new CostCalculation());
        }

        private void Btn_Payment_Click(object sender, EventArgs e)
        {
            LoadForm(new Payment());
        }

        private void Btn_Logout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Are you sure you want to logout?",
            "Logout",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Login login = new Login();
                login.Show();

                this.Hide();
            }
        }

        private void CoachRegister_Click(object sender, EventArgs e)
        {
            LoadForm(new CoachRegistration());
        }

        private void Btn_TrainningAssign_Click(object sender, EventArgs e)
        {
            LoadForm(new TrainingAssignment());
        }

        private void Btn_Training_Click(object sender, EventArgs e)
        {
            LoadForm(new PrivateTraining());
        }

        private void Btn_CompetitionRegister_Click(object sender, EventArgs e)
        {
            LoadForm(new Competition());
        }

        private void Btn_CompetitionAssign_Click(object sender, EventArgs e)
        {
            LoadForm(new CompetitionAssignment());
        }
    }
}
