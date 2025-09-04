using Dal.Do;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.DalApi
{
    public interface IPractyRepo
    {
        public List<Practy> GetAll();
        public Practy Add(Practy practy);
        public Practy Update(Practy practy, int code);
        public Practy Delete(int id);
    }
}
