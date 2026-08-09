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
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace KickBlastJudo.Class
{
    public partial class Reports : Form
    {
        ReportClass Rep = new ReportClass();
        public Reports()
        {
            InitializeComponent();
        }

        private void Reports_Load(object sender, EventArgs e)
        {
            CB_Athlete.Enabled = false;

            if (CB_ReportType.Items.Count > 0)
            {
                CB_ReportType.SelectedIndex = 0;
            }

            CB_ReportType.Items.Add("Full Report");

            CB_ReportType.Items.Add("Individual Athlete Report");

            CustomizeDataGridView();

            Rep.dataGridView = DGV_Report;

            Rep.LoadReport();

            LBL_TotalIncome.Text =
                "Rs. " +
                Rep.GetTotalIncome().ToString("0.00");

            LBL_TotalAthletes.Text =
                Rep.GetTotalAthletes().ToString();


            DGV_Report.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            DGV_Report.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            DGV_Report.RowHeadersVisible = false;
        }

        private void Btn_Refresh_Click(object sender, EventArgs e)
        {
            Reports_Load(sender, e);
        }

        private void BTN_Export_Click(object sender, EventArgs e)
        {
            if (DGV_Report.Rows.Count > 0)
            {
                SaveFileDialog sfd = new SaveFileDialog();

                sfd.Filter = "PDF Files (*.pdf)|*.pdf";

                sfd.FileName =
                    "KickBlastJudo_Report.pdf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        FileStream fs =
                            new FileStream(
                                sfd.FileName,
                                FileMode.Create,
                                FileAccess.Write,
                                FileShare.None);

                        Document doc =
                            new Document(PageSize.A4, 10f, 10f, 20f, 20f);

                        PdfWriter.GetInstance(doc, fs);

                        doc.Open();

                        // ==========================================
                        // TITLE
                        // ==========================================

                        Paragraph title =
                            new Paragraph(
                                "KickBlast Judo Management Report\n\n");

                        title.Alignment =
                            Element.ALIGN_CENTER;

                        title.Font.Size = 18;

                        doc.Add(title);

                        // ==========================================
                        // DATE
                        // ==========================================

                        Paragraph date =
                            new Paragraph(
                                "Generated Date : " +
                                DateTime.Now.ToString());

                        date.Alignment =
                            Element.ALIGN_RIGHT;

                        doc.Add(date);

                        doc.Add(new Paragraph("\n"));

                        // ==========================================
                        // TOTALS
                        // ==========================================

                        doc.Add(
                            new Paragraph(
                                "Total Athletes : " +
                                LBL_TotalAthletes.Text));

                        doc.Add(
                            new Paragraph(
                                "Total Income : " +
                                LBL_TotalIncome.Text));

                        doc.Add(new Paragraph("\n"));

                        // ==========================================
                        // TABLE
                        // ==========================================

                        PdfPTable table =
                            new PdfPTable(DGV_Report.Columns.Count);

                        table.WidthPercentage = 100;

                        // HEADERS

                        foreach (DataGridViewColumn column
                            in DGV_Report.Columns)
                        {
                            PdfPCell cell =
                                new PdfPCell(
                                    new Phrase(column.HeaderText));

                            table.AddCell(cell);
                        }

                        // ROWS

                        foreach (DataGridViewRow row
                            in DGV_Report.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                foreach (DataGridViewCell cell
                                    in row.Cells)
                                {
                                    table.AddCell(
                                        cell.Value?.ToString());
                                }
                            }
                        }

                        doc.Add(table);

                        doc.Close();

                        fs.Close();

                        MessageBox.Show(
                            "PDF Exported Successfully!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }

                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }

            else
            {
                MessageBox.Show("No Data Found");
            }
        }


        private void CustomizeDataGridView()
        {
            DGV_Report.BackgroundColor = Color.White;
            DGV_Report.GridColor = Color.Gray;
            DGV_Report.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
            DGV_Report.DefaultCellStyle.SelectionForeColor = Color.Black;
            DGV_Report.RowHeadersVisible = false;

            DGV_Report.AllowUserToAddRows = false;
            DGV_Report.AllowUserToDeleteRows = false;
            DGV_Report.AllowUserToResizeRows = false;
            DGV_Report.AllowUserToResizeColumns = true;

            DGV_Report.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            DGV_Report.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
            DGV_Report.ColumnHeadersDefaultCellStyle.BackColor = Color.Gray;
            DGV_Report.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            DGV_Report.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGV_Report.MultiSelect = true;
        }

        private void Panel_Customer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void CB_ReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CB_ReportType.Text == "Full Report")
            {
                CB_Athlete.Enabled = false;

                Rep.LoadReport();
            }

            else if (CB_ReportType.Text ==
                "Individual Athlete Report")
            {
                CB_Athlete.Enabled = true;

                Rep.LoadAthletes(CB_Athlete);
            }
        }

        private void CB_Athlete_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CB_Athlete.Text != "")
            {
                Rep.LoadIndividualReport(
                    CB_Athlete.Text);
            }
        }
    }
}
