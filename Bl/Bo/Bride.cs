using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dal.Do;

namespace Bl.Bo
{
    public class Bride
    {
        public string FirstName { get; set; } = null;                                                                                                                                                                                                                      
        public string LastName { get; set; } = null!;
        public string Cell { get; set; } = null!;
        public virtual ICollection<Meeting> Meetings { get; set; } = new List<Meeting>();
    }
}
