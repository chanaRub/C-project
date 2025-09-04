using AutoMapper;

using Dal;
using Dal.Dalimplemation;
using Bl.Bo;


namespace Bl.Blimplement
{
    public class PractyRepoBl : BlApi.IPactyRepoBl
    {
        Dal.DalApi.IPractyRepo PractyRepo;
        IMapper map;
        public PractyRepoBl(DalManager dalManager, IMapper map)
        {
            PractyRepo = dalManager.PractyRepo;
            this.map = map;
        }

        public List<Practy> GetAll()
        {
            List<Practy> ApartPractyList = new();
            var data = PractyRepo.GetAll();
            data.ForEach(sin => ApartPractyList.Add(map.Map<Practy>(sin)));           
            return ApartPractyList;
        }
    }
}
