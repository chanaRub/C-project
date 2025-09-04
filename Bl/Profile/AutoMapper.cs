using AutoMapper;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bl.AutoMapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Bo.Bride, Dal.Do.Bride>()
                 .ReverseMap();

            CreateMap<Bo.Practy, Dal.Do.Practy>()
                 .ReverseMap();
        }
    }

}


