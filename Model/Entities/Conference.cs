using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Entities
{
    public class Conference : BaseModel
    {
        public string Name { get; set; }
        public DateTime Start_Date { get; set; }
        public DateTime End_Date { get; set; }
        public int TotalAttendance { get; set; }
        public decimal Price { get; set; }

        public int Duration { get; set; } //In minutes
        public int TeacherId { get; set; }
        public string Address { get; set; }
        public string Dates { get; set; } //In array
        
        public virtual Assistant Assistant { get; set; }
        public virtual List<Participant> Participants { get; set; }
//-Duracion
//-Quien la va a dictar
//-Donde va a estar realizada
//-Dias
//-Datos
//-Inscritos a la conferencia 
//-Cantidad de inscritos
//-Hasta donde pueden inscribirse

    }
}
