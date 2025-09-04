using Bl.BlApi;

using Dal.DalApi;
using Bl.Bo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Bl;

namespace Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BridesController : ControllerBase
    {
        IBrideRepoBl brideRepo;
        public BridesController(BlManager blManager)
        {
            brideRepo = blManager.brides;
        }
        [HttpGet]
        public ActionResult<List<Bride>> GetAll()
        {
            return brideRepo.GetAll();
        }


    }
}
