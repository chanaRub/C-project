using Dal.Do;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.DalApi
{
    public interface IMeetingRepo
    {
       
            public List<Meeting> GetAll();
            public Meeting Add(Meeting meeting);
            public Meeting Update(Meeting meeting, int code);
            public Meeting Delete(int id);
        
    }
}
