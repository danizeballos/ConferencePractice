using Model;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controller
{
    public class ParticipantController
    {
        #region Fields & Properties

        ConferenceDbContext context = new ConferenceDbContext();

        #endregion



        #region CRUD

        public List<Participant> GetAll(string criteria = null)
        {
            if (string.IsNullOrEmpty(criteria))
                return context.Participans.ToList();
            else
                return context.Participans.Where(w => w.FirstName.Contains(criteria) || w.LastName.Contains(criteria)).ToList();
        }

        public Participant GetById(int id)
        {
            return context.Participans.SingleOrDefault(w => w.Id == id);
        }

        public void Create(Participant participant)
        {
            context.Participans.Add(participant);
            context.SaveChanges();
        }

        public void Update(Participant participant)
        {
            Participant participantOriginal = GetById(participant.Id);
            participantOriginal.DocumentNumber = participant.DocumentNumber;
            participantOriginal.FirstName = participant.FirstName;
            participantOriginal.LastName = participant.LastName;
            participantOriginal.Phone = participant.Phone;
            participantOriginal.Email = participant.Email;
            participantOriginal.Ocupation = participant.Ocupation;
            participantOriginal.Write_Date = participant.Write_Date;
            participantOriginal.Write_User = participant.Write_User;

            context.Entry(participantOriginal).State = System.Data.Entity.EntityState.Modified;
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            Participant participant = context.Participans.SingleOrDefault(s => s.Id == id);
            context.Participans.Remove(participant);
            context.SaveChanges();
        }

        #endregion
    }
}
