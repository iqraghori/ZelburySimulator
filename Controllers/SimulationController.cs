using Microsoft.AspNetCore.Mvc;
using ZelburySimulator.Models;
using ZelburySimulator.Services;

namespace ZelburySimulator.Controllers
{
    public class SimulationController : Controller
    {
        // Declare all services at the top
        private readonly MM1Service _mm1Service;
        private readonly MG1Service _mg1Service;
        private readonly GG1Service _gg1Service;
        private readonly MMSService _mmsService;
        private readonly MGSService _mgsService;
        private readonly GGSService _ggsService;

        // Constructor
        public SimulationController()
        {
            _mm1Service = new MM1Service();
            _mg1Service = new MG1Service();
            _gg1Service = new GG1Service();
            _mmsService = new MMSService();
            _mgsService = new MGSService();
            _ggsService = new GGSService();
        }

        // ── M/M/1 ───────────────────────────────
        [HttpGet]
        public IActionResult MM1()
        {
            return View(new MM1InputModel());
        }

        [HttpPost]
        public IActionResult MM1(MM1InputModel input)
        {
            var result = _mm1Service.Calculate(
                input.Lambda, input.Mu,
                input.LambdaUnit, input.MuUnit
            );
            return View("MM1Result", result);
        }

        // ── M/G/1 ───────────────────────────────
        [HttpGet]
        public IActionResult MG1()
        {
            return View(new MG1InputModel());
        }

        [HttpPost]
        public IActionResult MG1(MG1InputModel input)
        {
            var result = _mg1Service.Calculate(input);
            return View("MG1Result", result);
        }

        // ── G/G/1 ───────────────────────────────
        [HttpGet]
        public IActionResult GG1()
        {
            return View(new GG1InputModel());
        }

        [HttpPost]
        public IActionResult GG1(GG1InputModel input)
        {
            var result = _gg1Service.Calculate(input);
            return View("GG1Result", result);
        }

        // ── M/M/s ───────────────────────────────
        [HttpGet]
        public IActionResult MMS()
        {
            return View(new MMSInputModel());
        }

        [HttpPost]
        public IActionResult MMS(MMSInputModel input)
        {
            var result = _mmsService.Calculate(input);
            return View("MMSResult", result);
        }

        // ── M/G/s ───────────────────────────────
        [HttpGet]
        public IActionResult MGS()
        {
            return View(new MGSInputModel());
        }

        [HttpPost]
        public IActionResult MGS(MGSInputModel input)
        {
            var result = _mgsService.Calculate(input);
            return View("MGSResult", result);
        }

        // ── G/G/s ───────────────────────────────
        [HttpGet]
        public IActionResult GGS()
        {
            return View(new GGSInputModel());
        }

        [HttpPost]
        public IActionResult GGS(GGSInputModel input)
        {
            var result = _ggsService.Calculate(input);
            return View("GGSResult", result);
        }
    }
}
