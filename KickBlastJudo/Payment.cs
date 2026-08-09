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

namespace KickBlastJudo
{
    public partial class Payment : Form
    {
        PaymentClass Pay = new PaymentClass();
        public Payment()
        {
            InitializeComponent();
        }

        private void Payment_Load(object sender, EventArgs e)
        {
            Pay.dataGridView = DGV_Payment;

            Pay.View();

            Pay.LoadAthletes(CB_Athlete);

            CB_Athlete.SelectedIndex = -1;

            CB_PaymentMethod.Items.Add("Cash");
            CB_PaymentMethod.Items.Add("Card");
            CB_PaymentMethod.Items.Add("Online Transfer");

            CB_PaymentStatus.Items.Add("Paid");
            CB_PaymentStatus.Items.Add("Pending");

            DGV_Payment.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            DGV_Payment.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            DGV_Payment.RowHeadersVisible = false;
        }

        private void CB_Athlete_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CB_Athlete.SelectedValue is int)
            {
                Pay.AthleteID =
                    (int)CB_Athlete.SelectedValue;

                double total =
                    Pay.GetAthleteTotal(
                        Pay.AthleteID);

                LBL_TotalAmount.Text =
                    "Rs. " +
                    total.ToString("0.00");

                Pay.TotalAmount = total;
            }
        }

        private void CB_PaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            Pay.PaymentMethod = CB_PaymentMethod.Text;
        }

        private void CB_PaymentStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            Pay.PaymentStatus = CB_PaymentStatus.Text;
        }

        private void DTP_PaymentDate_ValueChanged(object sender, EventArgs e)
        {
            Pay.PaymentDate = DTP_PaymentDate.Value;
        }

        private void Btn_Save_Click(object sender, EventArgs e)
        {
            Pay.insert();
        }

        private void Btn_Update_Click(object sender, EventArgs e)
        {
            Pay.update();
        }

        private void Btn_Delete_Click(object sender, EventArgs e)
        {
            Pay.delete();
        }

        private void Btn_Clear_Click(object sender, EventArgs e)
        {
            CB_Athlete.SelectedIndex = -1;

            CB_PaymentMethod.SelectedIndex = -1;

            CB_PaymentStatus.SelectedIndex = -1;

            LBL_TotalAmount.Text = "Rs. 0.00";
        }

        private void Btn_ExportPDF_Click(object sender, EventArgs e)
        {
            if (CB_Athlete.Text != "")
            {
                SaveFileDialog sfd =
                    new SaveFileDialog();

                sfd.Filter =
                    "PDF Files (*.pdf)|*.pdf";

                sfd.FileName =
                    CB_Athlete.Text +
                    "_PaymentReceipt.pdf";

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
                            new Document(
                                PageSize.A4,
                                20f,
                                20f,
                                20f,
                                20f);

                        PdfWriter.GetInstance(doc, fs);

                        doc.Open();

                        // ==========================================
                        // TITLE
                        // ==========================================

                        Paragraph title =
                            new Paragraph(
                                "KickBlast Judo Payment Receipt\n\n");

                        title.Alignment =
                            Element.ALIGN_CENTER;

                        title.Font.Size = 20;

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
                        // PAYMENT DETAILS
                        // ==========================================

                        doc.Add(
                            new Paragraph(
                                "Athlete Name : " +
                                CB_Athlete.Text));

                        doc.Add(
                            new Paragraph(
                                "Total Amount : " +
                                LBL_TotalAmount.Text));

                        doc.Add(
                            new Paragraph(
                                "Payment Date : " +
                                DTP_PaymentDate.Value
                                .ToShortDateString()));

                        doc.Add(
                            new Paragraph(
                                "Payment Method : " +
                                CB_PaymentMethod.Text));

                        doc.Add(
                            new Paragraph(
                                "Payment Status : " +
                                CB_PaymentStatus.Text));

                        doc.Add(new Paragraph("\n"));

                        // ==========================================
                        // FOOTER
                        // ==========================================

                        Paragraph footer =
                            new Paragraph(
                                "Thank You For Using KickBlast Judo System");

                        footer.Alignment =
                            Element.ALIGN_CENTER;

                        footer.Font.Size = 12;

                        doc.Add(footer);

                        // ==========================================
                        // CLOSE
                        // ==========================================

                        doc.Close();

                        fs.Close();

                        MessageBox.Show(
                            "Payment Receipt Exported Successfully!",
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
                MessageBox.Show(
                    "Please select an athlete first.");
            }
        }

        private void DGV_Payment_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int rowIndex = e.RowIndex;

                Pay.PaymentID =
                    Convert.ToInt32(
                        DGV_Payment.Rows[rowIndex]
                        .Cells["PaymentID"].Value);

                CB_Athlete.Text =
                    DGV_Payment.Rows[rowIndex]
                    .Cells["AthleteName"].Value.ToString();

                LBL_TotalAmount.Text =
                    "Rs. " +
                    DGV_Payment.Rows[rowIndex]
                    .Cells["TotalAmount"].Value.ToString();

                DTP_PaymentDate.Value =
                    Convert.ToDateTime(
                        DGV_Payment.Rows[rowIndex]
                        .Cells["PaymentDate"].Value);

                CB_PaymentMethod.Text =
                    DGV_Payment.Rows[rowIndex]
                    .Cells["PaymentMethod"].Value.ToString();

                CB_PaymentStatus.Text =
                    DGV_Payment.Rows[rowIndex]
                    .Cells["PaymentStatus"].Value.ToString();
            }
        }

        
    }
}
