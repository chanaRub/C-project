using Dal.DalApi;
using Dal.Do;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.Dalimplemation
{
    public class PractyRepo : IPractyRepo
    {
        serverContext serverContext;
        public List<Practy> GetAll()
        {
            IEnumerable<Practy> practy = serverContext.Practies;

            return new List<Practy>();
        }

        public Practy Add(Practy practy)
        {
            serverContext.Practies.Add(practy);
            serverContext.SaveChanges();
            return practy;
        }
        public Practy Update(Practy practy, int id)
        {
            Practy meetingToUpdate = serverContext.Practies.FirstOrDefault(practy => practy.Id == id);
            if (meetingToUpdate != null)
            {
                practy.Id = meetingToUpdate.Id;
                practy.Meetings = meetingToUpdate.Meetings;
                practy.ClassCall = meetingToUpdate.ClassCall;
                practy.ServiceWoman = meetingToUpdate.ServiceWoman;
                practy.ClassName = meetingToUpdate.ClassName;
                serverContext.SaveChanges();
                return practy;

            }
            return null;

        }
        public Practy Delete(int id)
        {
            Practy practyToUpdate = serverContext.Practies.FirstOrDefault(practy => practy.Id == id);
            if (practyToUpdate != null)
            {
                serverContext.Remove(practyToUpdate);
                serverContext.SaveChanges();
                return practyToUpdate;
            }
            return null;
        }

      
      
    }
}
