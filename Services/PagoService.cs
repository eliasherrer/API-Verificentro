using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Test2.Context;
using Test2.DTOs;
using Test2.Models;
using Test2.Repository;

namespace Test2.Services
{
    public class PagoService : ICommunService <PagoDto, PagoInsertDto, PagoUpdateDto>
    {
        
        private IRepository<Pago> _repository;
        private IMapper _mapper;
        public PagoService(IRepository<Pago> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
            
        }

        public async Task<IEnumerable<PagoDto>> Get()
        {
            var pago = await _repository.Get();

            return pago.Select(p => _mapper.Map<PagoDto>(p));
        }
        

        public async Task<PagoDto> GetById(int id)
        {
            var pago = await _repository.GetById(id);


            if (pago != null)
            {
                var pagoDto = _mapper.Map<PagoDto>(pago);

                return pagoDto;
            }

            return null;
            
        }

        public async Task<PagoDto> Add(PagoInsertDto pagoInsertDto)
        {
            var pago = _mapper.Map<Pago>(pagoInsertDto);

           

            await _repository.Add(pago);
            await _repository.Save();

            var pagoDto = _mapper.Map<PagoDto>(pago);

            return pagoDto;

        }

        public async Task<PagoDto> Update(PagoUpdateDto pagoUpdateDto, int id)
        {

            var pago = await _repository.GetById(id);
            if (pago != null)
            {
                _mapper.Map(pagoUpdateDto, pago);

                _repository.Update(pago);
                await _repository.Save();


                var pagoDto = _mapper.Map<PagoDto>(pago);

                return pagoDto;
            }
            return null;
           
        }

        public async Task<PagoDto> Delete(int id)
        {
            var pago = await _repository.GetById(id);
            if (pago != null)
            {
                var pagoDto = _mapper.Map<PagoDto>(pago);

                _repository.Delete(pago);
                await _repository.Save();

                return pagoDto;
            }


            return null;
        }


    }
}
