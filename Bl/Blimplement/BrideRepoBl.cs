
using Dal;
using Bl.Bo;

using AutoMapper;


namespace Bl.Blimplement
{
    public class BrideRepoBl : BlApi.IBrideRepoBl
    {
        Dal.DalApi.IBrideRepo BrideRepo;
        IMapper map;
        public BrideRepoBl(DalManager dalManager, IMapper map)
        {
            BrideRepo = dalManager.BrideRepo;
            this.map = map;
        }
       
        public List<Bride> GetAll()
        {
            List<Bride> ApartBrideList = new();
            var data = BrideRepo.GetAll();
            data.ForEach(sin => ApartBrideList.Add(map.Map<Bride>(sin))); 
            return ApartBrideList;
        }
        
    }
}
