using Dal.DalApi;
using Dal.Do;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.Dalimplemation
{

    public class BrideRepo : IBrideRepo
    {
        serverContext serverContext;

        public List<Bride> GetAll()
        {
            IEnumerable<Bride> brides = serverContext.Brides;

            return new List<Bride>();
        }

        public Bride Add(Bride bride)
        {
            serverContext.Brides.Add(bride);
            serverContext.SaveChanges();
            return bride;
        }
        public Bride Update(Bride bride, int code)
        {
            Bride bridToUpdate = serverContext.Brides.FirstOrDefault(bride => bride.Id == code);
            if (bridToUpdate != null)
            {
                bride.FirstName = bridToUpdate.FirstName;
                bride.LastName = bridToUpdate.LastName;
                bride.Id = bridToUpdate.Id;
                bride.Cell = bridToUpdate.Cell;
                bride.Meetings = bridToUpdate.Meetings;
                serverContext.SaveChanges();
                return bride;

            }
            return null;

        }
        public Bride Delete(int code)
        {
            Bride bridToUpdate = serverContext.Brides.FirstOrDefault(bride => bride.Id == code);
            if (bridToUpdate != null)
            {
                serverContext.Remove(bridToUpdate);
                serverContext.SaveChanges();
                return bridToUpdate;
            }
            return null;
        }
    }

}
