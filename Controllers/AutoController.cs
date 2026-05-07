using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using Test2.DTOs;
using Test2.Services;

namespace Test2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutoController : ControllerBase
    {
        private ICommunService<AutoDto, AutoInsertDto, AutoUpdateDto> _service;

        public AutoController([FromKeyedServices("AutoService")] ICommunService<AutoDto, AutoInsertDto, AutoUpdateDto> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IEnumerable<AutoDto>> Get()
        {
            var auto = await _service.Get();
            return auto;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AutoDto>> GetById(int id)
        {
            var auto = await _service.GetById(id);

            return auto == null ? NotFound() : Ok(auto);
        }

        [HttpPost]
        public async Task<ActionResult<AutoDto>> Add(AutoInsertDto autoInsertDto)
        {
            var autoDto = await _service.Add(autoInsertDto);

            return CreatedAtAction(nameof(GetById), new { id = autoDto.AutoId }, autoDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<AutoDto>>Update(AutoUpdateDto autoUpdateDto, int id)
        {
            var auto = await _service.Update(autoUpdateDto,id);
            return auto == null ? BadRequest(auto) : Ok(auto);


        }
        [HttpDelete("{id}")]

        public async Task<ActionResult<AutoDto>> Delete(int id)
        {
            var auto = await _service.Delete(id);

            return auto == null ? NotFound() : Ok(auto);
        }
    }
}
