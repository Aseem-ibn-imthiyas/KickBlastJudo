using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KickBlastJudo.Class
{
    internal class DashboardHomeClass : CommonClass
    {

        public int GetTotalAthletes()
        {
            int count = 0;

            try
            {
                connectionString.Open();

                string sql =
                    "SELECT COUNT(*) FROM AthleteRegistration";

                SqlCommand cmd =
                    new SqlCommand(sql, connectionString);

                count = (int)cmd.ExecuteScalar();
            }

            catch (Exception)
            {

            }

            finally
            {
                if (connectionString.State ==
                    System.Data.ConnectionState.Open)
                {
                    connectionString.Close();
                }
            }

            return count;
        }

        public int GetBeginnerCount()
        {
            int count = 0;

            try
            {
                connectionString.Open();

                string sql =
                    "SELECT COUNT(*) FROM TrainingAssignment " +
                    "WHERE TrainingPlan='Beginner'";

                SqlCommand cmd =
                    new SqlCommand(sql, connectionString);

                count = (int)cmd.ExecuteScalar();
            }

            catch (Exception)
            {

            }

            finally
            {
                if (connectionString.State ==
                    System.Data.ConnectionState.Open)
                {
                    connectionString.Close();
                }
            }

            return count;
        }

        public int GetIntermediateCount()
        {
            int count = 0;

            try
            {
                connectionString.Open();

                string sql =
                    "SELECT COUNT(*) FROM TrainingAssignment " +
                    "WHERE TrainingPlan='Intermediate'";

                SqlCommand cmd =
                    new SqlCommand(sql, connectionString);

                count = (int)cmd.ExecuteScalar();
            }

            catch (Exception)
            {

            }

            finally
            {
                if (connectionString.State ==
                    System.Data.ConnectionState.Open)
                {
                    connectionString.Close();
                }
            }

            return count;
        }


        public int GetEliteCount()
        {
            int count = 0;

            try
            {
                connectionString.Open();

                string sql =
                    "SELECT COUNT(*) FROM TrainingAssignment " +
                    "WHERE TrainingPlan='Elite'";

                SqlCommand cmd =
                    new SqlCommand(sql, connectionString);

                count = (int)cmd.ExecuteScalar();
            }

            catch (Exception)
            {

            }

            finally
            {
                if (connectionString.State ==
                    System.Data.ConnectionState.Open)
                {
                    connectionString.Close();
                }
            }

            return count;
        }
    }
}
