using iTextSharp.text;
using iTextSharp.text.pdf;
using KickBlastJudo.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KickBlastJudo
{
    public partial class CostCalculation : Form
    {
        CostCalculationClass Cost = new CostCalculationClass();
        public CostCalculation()
        {
            InitializeComponent();
        }

        private void CostCalculation_Load(object sender, EventArgs e)
        {
            Cost.LoadAthletes(CB_Athlete);
        }

        private void Btn_Load_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt =
                    Cost.GetCostDetails(
                        CB_Athlete.Text);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];


                    LBL_AthleteName.Text =
                        row["AthleteName"].ToString();

                    LBL_TrainingPlan.Text =
                        row["TrainingPlan"].ToString();

                    LBL_CurrentWeight.Text =
                        row["CurrentWeight"].ToString();

                    LBL_WeightCategory.Text =
                        row["WeightCategory"].ToString();



                    LBL_TrainingCost.Text =
                        "Rs. " +
                        Convert.ToDouble(
                        row["TrainingCost"])
                        .ToString("0.00");

                    LBL_CompetitionCost.Text =
                        "Rs. " +
                        Convert.ToDouble(
                        row["CompetitionCost"])
                        .ToString("0.00");

                    LBL_CoachingCost.Text =
                        "Rs. " +
                        Convert.ToDouble(
                        row["CoachingCost"])
                        .ToString("0.00");

                    LBL_TotalCost.Text =
                        "Rs. " +
                        Convert.ToDouble(
                        row["TotalCost"])
                        .ToString("0.00");


                    double weight =
                        Convert.ToDouble(
                        row["CurrentWeight"]);

                    string category =
                        row["WeightCategory"]
                        .ToString();

                    LBL_WeightResult.Text =
                        Cost.GetWeightMessage(
                            weight,
                            category);
                }

                else
                {
                    MessageBox.Show(
                        "No data found.");
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Btn_Clear_Click(object sender, EventArgs e)
        {
            CB_Athlete.SelectedIndex = -1;

            LBL_AthleteName.Text = ".";

            LBL_TrainingPlan.Text = ".";

            LBL_CurrentWeight.Text = ".";

            LBL_WeightCategory.Text = ".";

            LBL_TrainingCost.Text = ".";

            LBL_CompetitionCost.Text = ".";

            LBL_CoachingCost.Text = ".";

            LBL_TotalCost.Text = ".";

            LBL_WeightResult.Text = ".";
        }

        private void Btn_ExportPDF_Click(object sender, EventArgs e)
        {
            if (LBL_AthleteName.Text != ".")
            {
                SaveFileDialog sfd = new SaveFileDialog();

                sfd.Filter = "PDF Files (*.pdf)|*.pdf";

                sfd.FileName =
                    LBL_AthleteName.Text +
                    "_Receipt.pdf";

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


                        Paragraph title =
                            new Paragraph(
                                "KickBlast Judo Athlete Receipt\n\n");

                        title.Alignment =
                            Element.ALIGN_CENTER;

                        title.Font.Size = 20;

                        doc.Add(title);

                        Paragraph date =
                            new Paragraph(
                                "Generated Date : " +
                                DateTime.Now.ToString());

                        date.Alignment =
                            Element.ALIGN_RIGHT;

                        doc.Add(date);

                        doc.Add(new Paragraph("\n"));

                        doc.Add(
                            new Paragraph(
                                "Athlete Name : " +
                                LBL_AthleteName.Text));

                        doc.Add(
                            new Paragraph(
                                "Training Plan : " +
                                LBL_TrainingPlan.Text));

                        doc.Add(
                            new Paragraph(
                                "Current Weight : " +
                                LBL_CurrentWeight.Text));

                        doc.Add(
                            new Paragraph(
                                "Weight Category : " +
                                LBL_WeightCategory.Text));

                        doc.Add(new Paragraph("\n"));

                        doc.Add(
                            new Paragraph(
                                "Training Cost : " +
                                LBL_TrainingCost.Text));

                        doc.Add(
                            new Paragraph(
                                "Competition Cost : " +
                                LBL_CompetitionCost.Text));

                        doc.Add(
                            new Paragraph(
                                "Coaching Cost : " +
                                LBL_CoachingCost.Text));

                        doc.Add(
                            new Paragraph(
                                "Total Monthly Cost : " +
                                LBL_TotalCost.Text));

                        doc.Add(new Paragraph("\n"));

                        Paragraph weight =
                            new Paragraph(
                                "Weight Comparison Result :\n\n" +
                                LBL_WeightResult.Text);

                        weight.Font.Size = 14;

                        doc.Add(weight);

                        doc.Add(new Paragraph("\n"));

                        Paragraph footer =
                            new Paragraph(
                                "Thank You For Using KickBlast Judo System");

                        footer.Alignment =
                            Element.ALIGN_CENTER;

                        footer.Font.Size = 12;

                        doc.Add(footer);


                        doc.Close();

                        fs.Close();

                        MessageBox.Show(
                            "Receipt Exported Successfully!",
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
                    "Please load an athlete first.");
            }
        }

        private void CB_Athlete_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
