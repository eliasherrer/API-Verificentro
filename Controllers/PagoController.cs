using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Test2.Context;
using Test2.DTOs;
using Test2.Models;
using Test2.Services;

namespace Test2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PagoController : ControllerBase
    {

        private ICommunService<PagoDto, PagoInsertDto, PagoUpdateDto> _pagoService;

        public PagoController([FromKeyedServices("PagoService")]ICommunService<PagoDto, PagoInsertDto, PagoUpdateDto> pagoService)
        {
            _pagoService = pagoService;
        }

        [HttpGet]
        public async Task<IEnumerable<PagoDto>> Get() =>
            await _pagoService.Get();

        [HttpGet("{id}")]
        public async Task<ActionResult<PagoDto>> GetById(int id)
        {
            var pago = await _pagoService.GetById(id);

            

            return pago == null ? NotFound() : Ok(pago);
        }

        [HttpPost]
        public async Task<ActionResult<PagoDto>> Add(PagoInsertDto pagoInsertDto)
        {
            var pagoDto = await _pagoService.Add(pagoInsertDto);
            return CreatedAtAction(nameof(GetById), new {id = pagoDto.PagoId}, pagoDto);
            
        }

        [HttpPut("{id}")]

        public async Task<ActionResult<PagoDto>> Update(PagoUpdateDto pagoUpdateDto, int id)
        {
            var pago = await _pagoService.Update(pagoUpdateDto, id);

            return pago == null ? NotFound() : Ok(pago);

        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<PagoDto>> Delete(int id)
        {
            var pago = await _pagoService.Delete(id);

            return pago == null ? NotFound() : Ok(pago);


        }
    }
}
