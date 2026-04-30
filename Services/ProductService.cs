using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using test.Context;
using test.DTOs;
using test.Models;
using test.Repository;

namespace test.Services
{
    public class ProductService : ICommunService <ProductDto, ProductInsertDto, ProductUpdateDto>
    {
        private IRepository<Product> _repository;
        private IMapper _mapper;
        public ProductService(IRepository<Product> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDto>> Get()
        {
            var product = await _repository.Get();

            return product.Select(p => _mapper.Map < ProductDto>(p));
        }

        public async Task<ProductDto> GetById(int id)
        {
            var product = await _repository.GetById(id);
            if (product != null)
            {
                var productDto = _mapper.Map<ProductDto>(product);

                return productDto;
            }

            return null;
        }
        public async Task<ProductDto> Add(ProductInsertDto productInsertDto)
        {
            var product = _mapper.Map<Product>(productInsertDto);

            await _repository.Add(product);
            await _repository.Save();

            var productDto = _mapper.Map<ProductDto>(product);

            return productDto;
        }


        public async Task<ProductDto> Update(ProductUpdateDto productUpdateDto, int id)
        {
            var product = await _repository.GetById(id);
            if (product != null)
            {
                product = _mapper.Map<ProductUpdateDto, Product>(productUpdateDto, product);
                _repository.Update(product);
                await _repository.Save();

                var productDto = _mapper.Map<ProductDto>(product);

                return productDto;
            }

            return null;
            
        }

        public async Task<ProductDto> Delete(int id)
        {
            var product = await _repository.GetById(id);

            if (product != null)
            {

                var productDto = _mapper.Map<ProductDto>(product);
                _repository.Delete(product);

                await _repository.Save();
                return productDto;
            }

            return null;

            
        }

    }
}
