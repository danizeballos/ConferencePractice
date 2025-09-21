using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Entities
{
    public class Participant : Contact
    {
        public DateTime RegisterDate { get; set; }


        public Participant(string documentNumber, string firstName, string lastName, string phone, string email, string ocupation, DateTime registerDate,
            bool status, DateTime create_date, int create_user, DateTime write_date, int write_user)
        {
            DocumentNumber = documentNumber;
            FirstName = firstName;
            LastName = lastName;
            Phone = phone;
            Email = email;
            Ocupation = ocupation;
            RegisterDate = registerDate;
            Status = status;
            Create_Date = create_date;
            Create_User = create_user;
            Write_Date = write_date;
            Write_User = write_user;
        }
        

        public Participant()
        {
        }
    }
}
