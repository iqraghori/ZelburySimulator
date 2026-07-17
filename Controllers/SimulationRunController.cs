using Microsoft.AspNetCore.Mvc;
using ZelburySimulator.Models;
using ZelburySimulator.Services;

namespace ZelburySimulator.Controllers
{
    public class SimulationRunController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult MM1Sim()
        {
            return View(new MM1SimInputModel());
        }

        [HttpPost]
        public IActionResult MM1Sim(MM1SimInputModel input)
        {
            var result = MM1SimService.Run(input.Lambda, input.Mu);
            return View("MM1SimResult", result);
        }

        [HttpGet]
        public IActionResult MM2Sim()
        {
            return View(new MM2SimInputModel());
        }

        [HttpPost]
        public IActionResult MM2Sim(MM2SimInputModel input)
        {
            var result = MM2SimService.Run(input.Lambda, input.Mu);
            return View("MM2SimResult", result);
        }

        [HttpGet]
        public IActionResult MG1Sim()
        {
            return View(new MG1SimInputModel());
        }

        [HttpPost]
        public IActionResult MG1Sim(MG1SimInputModel input)
        {
            var result = MG1SimService.Run(input.Lambda, input.ServiceDistType, input.ServiceP1, input.ServiceP2);
            return View("MG1SimResult", result);
        }

        [HttpGet]
        public IActionResult MG2Sim()
        {
            return View(new MG2SimInputModel());
        }

        [HttpPost]
        public IActionResult MG2Sim(MG2SimInputModel input)
        {
            var result = MG2SimService.Run(input.Lambda, input.ServiceDistType, input.ServiceP1, input.ServiceP2);
            return View("MG2SimResult", result);
        }
    }
}