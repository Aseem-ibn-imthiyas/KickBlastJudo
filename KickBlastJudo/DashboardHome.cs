using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KickBlastJudo.Class;
using System.Drawing.Drawing2D;

namespace KickBlastJudo
{
 
    public partial class DashboardHome : Form
    {
        DashboardHomeClass Dash = new DashboardHomeClass();
        public DashboardHome()
        {
            InitializeComponent();
        }

        private void RoundPanel(Panel panel, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.StartFigure();
            path.AddArc(new Rectangle(0, 0, radius, radius), 180, 90);
            path.AddArc(new Rectangle(panel.Width - radius, 0, radius, radius), 270, 90);
            path.AddArc(new Rectangle(panel.Width - radius, panel.Height - radius, radius, radius), 0, 90);
            path.AddArc(new Rectangle(0, panel.Height - radius, radius, radius), 90, 90);
            path.CloseFigure();
            panel.BackColor = Color.Black;
            panel.Region = new Region(path);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void DashboardHome_Load_1(object sender, EventArgs e)
        {
            LBL_TotalAthletes.Text = Dash.GetTotalAthletes().ToString();

            LBL_Beginner.Text = Dash.GetBeginnerCount().ToString();

            LBL_Intermediate.Text = Dash.GetIntermediateCount().ToString();

            LBL_Elite.Text = Dash.GetEliteCount().ToString();



            RoundPanel(panel1, 20);
            RoundPanel(panel2, 20);
            RoundPanel(panel3, 20);
            RoundPanel(panel4, 20);
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
