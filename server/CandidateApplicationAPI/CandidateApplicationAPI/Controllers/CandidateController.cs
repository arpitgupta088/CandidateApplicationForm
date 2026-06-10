using CandidateApplicationAPI.Models;
using CandidateApplicationAPI.Supervisor;
using Microsoft.AspNetCore.Mvc;

namespace CandidateApplicationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidateController : ControllerBase
    {
        private readonly ICandidateSupervisor _candidateSupervisor;

        public CandidateController( ICandidateSupervisor candidateSupervisor)
        {
            _candidateSupervisor = candidateSupervisor;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCandidates()
        {
            var candidates = await _candidateSupervisor.GetAllAsync();

            return Ok(candidates);
        }

        [HttpGet("{email}")]
        public async Task<IActionResult> GetCandidateByEmail(string email)
        {
            var candidate = await _candidateSupervisor.GetByEmailAsync(email);

            if (candidate == null)
            {
                return NotFound("Candidate not found");
            }

            return Ok(candidate);
        }

        [HttpPost]
        public async Task<IActionResult> AddCandidate([FromBody]Candidate candidate)
        {
            if(string.IsNullOrWhiteSpace(candidate.Phone) || ! System.Text.RegularExpressions.Regex.IsMatch(candidate.Phone, @"^\d{10}$"))
            {
                return BadRequest("Phone Number must be of 10 digits");
            }

            if(string.IsNullOrWhiteSpace(candidate.Email))
            {
                return BadRequest("Email is Required");
            }

            var existingCandidate = await _candidateSupervisor.GetByEmailAsync(candidate.Email);

            if(existingCandidate != null)
            {
                return BadRequest("Email Already Exists");
            }

            await _candidateSupervisor.AddAsync(candidate);

            return Ok("Candidate Added Successfully");
        }
    }
}