using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static KickBlastJudo.Class.CommonClass;

namespace KickBlastJudo.Class
{
    internal class CoachRegistrationClass : CommonClass
    {

        public int CoachID { get; set; }

        public string CoachName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string NIC { get; set; }

        public DateTime DOB { get; set; }

        public int Age { get; set; }

        public string Gender { get; set; }

        public string Address { get; set; }

        public string Specialization { get; set; }

        public int ExperienceYears { get; set; }

        public double Salary { get; set; }

        public DataGridView dataGridView { get; set; }



        public void insert()
        {
            string sql =

            "INSERT INTO CoachRegistration " +

            "(CoachName,Email,Phone,NIC,DOB,Age,Gender,Address,Specialization,ExperienceYears,Salary) " +

            "VALUES " +

            "('" + CoachName + "','" +
            Email + "','" +
            Phone + "','" +
            NIC + "','" +
            DOB + "','" +
            Age + "','" +
            Gender + "','" +
            Address + "','" +
            Specialization + "','" +
            ExperienceYears + "','" +
            Salary + "')";

            if (ExecuteQuery(sql, functiontype.insert))
            {
                View();
            }
        }




        public void update()
        {
            string sql =

            "UPDATE CoachRegistration SET " +

            "CoachName = '" + CoachName + "', " +

            "Email = '" + Email + "', " +

            "Phone = '" + Phone + "', " +

            "NIC = '" + NIC + "', " +

            "DOB = '" + DOB + "', " +

            "Age = '" + Age + "', " +

            "Gender = '" + Gender + "', " +

            "Address = '" + Address + "', " +

            "Specialization = '" + Specialization + "', " +

            "ExperienceYears = '" + ExperienceYears + "', " +

            "Salary = '" + Salary + "' " +

            "WHERE CoachID = '" + CoachID + "'";

            if (ExecuteQuery(sql, functiontype.update))
            {
                View();
            }
        }



        public void delete()
        {
            string sql =

            "DELETE FROM CoachRegistration " +

            "WHERE CoachID = '" + CoachID + "'";

            if (ExecuteQuery(sql, functiontype.delete))
            {
                View();
            }
        }


        public void View()
        {
            string sql =

            "SELECT * FROM CoachRegistration";

            ShowingDataFromGridView(sql, dataGridView);
        }
    }
}
