using LanguageService.Dtos;
using LanguageService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Formats.Asn1;
using System.Linq.Expressions;
using System.Runtime.InteropServices;

namespace LanguageService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LanguageServiceController : ControllerBase
    {
        private ILanguageService _langService;
        private ILogger<LanguageServiceController> _logger;
        public LanguageServiceController(ILanguageService language, ILogger<LanguageServiceController> logger)
        {
            _langService = language;
            _logger = logger;
        }

        [HttpGet(nameof(getLanguages))]
        public async Task<ActionResult<IEnumerable<LanguageDto>>> getLanguages([FromQuery] bool? isActive = true)
        {
            try
            {
                var lgs = await _langService.GetLanguages(isActive);
                return Ok(lgs);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving languages");
                return StatusCode(500, "An error occurred while retrieving languages");
            }
        }

        [HttpGet("languages/{id}")]
        public async Task<ActionResult<LanguageDto>> getLanguage(int id)
        {
            try
            {
                var lg = await _langService.getLanguage(id);
                if (lg == null) { return NotFound(); }
                return Ok(lg);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving language {id}", id);
                return StatusCode(500, "An error occurred while retrieving languages");
            }
        }

        // GET: api/languages/code/fr
        [HttpGet("code/{code}")]
        public async Task<ActionResult<LanguageDto>> getLanguageByCode(string code)
        {
            try
            {
                var lg = await _langService.getLanguageByCode(code);
                if (lg == null)
                {
                    return NotFound(new { Message = $"Language with code '{code}' not found" });
                }
                return Ok(lg);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving language {code}", code);
                return StatusCode(500, "An error occurred while retrieving languages");
            }
        }

        // GET: api/languages/code/fr
        [HttpGet("exists/{code}")]
        public async Task<ActionResult<LanguageExistsDto>> LanguageExists(string code)
        {
            try
            {
                var dto = await _langService.Exists(code);
                return Ok(dto);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error retrieving language {code}", code);
                return StatusCode(500, "An error occurred while retrieving languages");
            }
        }

        [HttpPost("LanguageCreate")]
        public  async Task<ActionResult<LanguageDto>> LanguageCreate([FromBody]  LanguageCreateDto dto)
        {
            try
            {
                if(string.IsNullOrWhiteSpace(dto.Code) || dto.Code.Length > 3)
                {
                    return BadRequest(new { message = "Language code is required and must be 3 characters or less" });
                }
                if (string.IsNullOrWhiteSpace(dto.Libelle))
                {
                    return BadRequest(new { message = "Language label is required" });
                }
                // Check if code already exists
                var exists = await _langService.Exists(dto.Code);
                if (exists.Exists)
                {
                    return Conflict(new { message = $"Language with code '{dto.Code}' already exists" });
                }
                var lg = await _langService.Create(dto);
                return CreatedAtAction(nameof(getLanguage), new { id = lg.Id }, lg);  
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating language {code}", dto.Code);
                return StatusCode(500, "An error occurred while creating languages");
            }
        }

        [HttpPut("languages/{id}")]
        public async Task<ActionResult<bool>> LanguageUpdate(int id, [FromBody] LanguageUpdateDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Libelle))
                {
                    return BadRequest(new { message = "Language label is required" });
                }

                var update = await _langService.Update(id, dto);

                if(update == true)
                {
                    return NoContent();
                }

                return NotFound(new { Message = $"Language {id} not found" });

            }
            catch(Exception ex) 
            {
                _logger.LogError(ex, "Error updating language {Id}",id);
                return StatusCode(500, "An error occurred while creating languages");
            }
        }
    }
}
