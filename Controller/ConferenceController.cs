using Model;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controller
{
    public class ConferenceController
    {
        #region Fields & Properties

        ConferenceDbContext context = new ConferenceDbContext();

        #endregion



        #region Evemts
        public IEnumerable<Conference> GetList()
        {
            //Conference conference = context.Conferences.FirstOrDefault(c => c.Id == 2);
            List<Conference> conferences = context.Conferences.ToList();
            return context.Conferences.ToList();
        }
        #endregion
    }
}
