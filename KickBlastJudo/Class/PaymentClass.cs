using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static KickBlastJudo.Class.CommonClass;

namespace KickBlastJudo.Class
{
    internal class PaymentClass : CommonClass
    {

        public int PaymentID { get; set; }

        public int AthleteID { get; set; }

        public double TotalAmount { get; set; }

        public DateTime PaymentDate { get; set; }

        public string PaymentMethod { get; set; }

        public string PaymentStatus { get; set; }

        public DataGridView dataGridView { get; set; }

        public void LoadAthletes(ComboBox combo)
        {
            try
            {
                connectionString.Open();

                string sql =
                    "SELECT * FROM AthleteRegistration";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, connectionString);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                combo.DataSource = dt;

                combo.DisplayMember =
                    "AthleteName";

                combo.ValueMember =
                    "AthleteID";

                combo.SelectedIndex = -1;
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            finally
            {
                connectionString.Close();
            }
        }

        public double GetAthleteTotal(int athleteID)
        {
            double total = 0;

            try
            {
                connectionString.Open();

                string sql =

                "SELECT " +

                "ISNULL(SUM(ISNULL(PT.TotalAmount,0)),0) + " +

                "ISNULL(SUM(ISNULL(CA.TotalCompetitionCost,0)),0) " +

                "FROM AthleteRegistration AR " +

                "LEFT JOIN PrivateTraining PT " +

                "ON AR.AthleteID = PT.AthleteID " +

                "LEFT JOIN CompetitionAssignment CA " +

                "ON AR.AthleteID = CA.AthleteID " +

                "WHERE AR.AthleteID = '" +
                athleteID + "'";

                SqlCommand cmd =
                    new SqlCommand(sql, connectionString);

                object result =
                    cmd.ExecuteScalar();

                if (result != null)
                {
                    total =
                        Convert.ToDouble(result);
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            finally
            {
                connectionString.Close();
            }

            return total;
        }

        public bool ValidatePayment()
        {
            if (TotalAmount <= 0)
            {
                MessageBox.Show(
                    "Invalid payment amount.");

                return false;
            }

            if (PaymentMethod == "")
            {
                MessageBox.Show(
                    "Please select payment method.");

                return false;
            }

            if (PaymentStatus == "")
            {
                MessageBox.Show(
                    "Please select payment status.");

                return false;
            }

            return true;
        }

        public void insert()
        {
            if (!ValidatePayment())
            {
                return;
            }

            string sql =

            "INSERT INTO Payments " +

            "(AthleteID,TotalAmount,PaymentDate,PaymentMethod,PaymentStatus,RegisteredDate) " +

            "VALUES " +

            "('" + AthleteID + "','" +
            TotalAmount + "','" +
            PaymentDate.ToString("yyyy-MM-dd") + "','" +
            PaymentMethod + "','" +
            PaymentStatus + "','" +
            DateTime.Now.ToString("yyyy-MM-dd") + "')";

            if (ExecuteQuery(sql, functiontype.insert))
            {
                View();
            }
        }

        public void update()
        {
            if (!ValidatePayment())
            {
                return;
            }

            string sql =

            "UPDATE Payments SET " +

            "AthleteID='" + AthleteID + "', " +

            "TotalAmount='" + TotalAmount + "', " +

            "PaymentDate='" +
            PaymentDate.ToString("yyyy-MM-dd") + "', " +

            "PaymentMethod='" + PaymentMethod + "', " +

            "PaymentStatus='" + PaymentStatus + "' " +

            "WHERE PaymentID='" +
            PaymentID + "'";

            if (ExecuteQuery(sql, functiontype.update))
            {
                View();
            }
        }

        public void delete()
        {
            string sql =

            "DELETE FROM Payments " +

            "WHERE PaymentID='" +
            PaymentID + "'";

            if (ExecuteQuery(sql, functiontype.delete))
            {
                View();
            }
        }

        public void View()
        {
            string sql =

            "SELECT " +

            "P.PaymentID, " +

            "AR.AthleteName, " +

            "P.TotalAmount, " +

            "P.PaymentDate, " +

            "P.PaymentMethod, " +

            "P.PaymentStatus, " +

            "P.RegisteredDate " +

            "FROM Payments P " +

            "INNER JOIN AthleteRegistration AR " +

            "ON P.AthleteID = AR.AthleteID";

            ShowingDataFromGridView(
                sql,
                dataGridView);
        }
    }
}