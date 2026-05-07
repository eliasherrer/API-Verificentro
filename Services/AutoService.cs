using AutoMapper;
using Test2.DTOs;
using Test2.Models;
using Test2.Repository;

namespace Test2.Services
{
    public class AutoService : ICommunService<AutoDto, AutoInsertDto, AutoUpdateDto>
    {
        private IMapper _mapper;
        private IRepository<Auto> _repository;

        public AutoService(IMapper mapper, IRepository<Auto> repository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task<IEnumerable<AutoDto>> Get()
        {
            var auto = await _repository.Get();
            if (auto != null)
            {
                return auto.Select(a => _mapper.Map<AutoDto>(a));
            }

            return null;
        }

        public async Task<AutoDto> GetById(int id)
        {
            var auto = await _repository.GetById(id);
            if(auto != null)
            {
                var autoDto = _mapper.Map<AutoDto>(auto);

                return autoDto;
            }

            return null;

        }

        public async Task<AutoDto> Add(AutoInsertDto autoInsertDto)
        {
            var auto = _mapper.Map<Auto>(autoInsertDto);


            await _repository.Add(auto);
            await _repository.Save();

            var autoDto = _mapper.Map<AutoDto>(auto);

            return autoDto;
            
        }

        public async Task<AutoDto> Update(AutoUpdateDto autoUpdateDto, int id)
        {

            var auto = await _repository.GetById(id);

            if(auto != null)
            {
                _mapper.Map(autoUpdateDto, auto);
                _repository.Update(auto);

                await _repository.Save();

                var autoDto = _mapper.Map<AutoDto>(auto);
                return autoDto;

            }
            return null;
        }


        public async Task<AutoDto> Delete(int id)
        {
            var auto = await _repository.GetById(id);

            if(auto!= null)
            {

                var autoDto = _mapper.Map<AutoDto>(auto);
                _repository.Delete(auto);
                await _repository.Save();

                return autoDto;
            }
            return null;
        }

    }
}
