using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Entities
{
    public class BaseModel
    {
        public int Id { get; set; }
        public bool Status { get; set; }
        public DateTime Create_Date { get; set; }
        public int Create_User { get; set; }
        public DateTime Write_Date { get; set; }
        public int Write_User { get; set; }
    }
}
