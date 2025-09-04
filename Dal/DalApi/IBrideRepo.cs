using Dal.Do;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.DalApi
{
    public interface IBrideRepo
    {
        public List<Bride> GetAll();
        public Bride Add(Bride bride);
        public Bride Update(Bride bride, int code);
        public Bride Delete(int code);
        
    }
}
