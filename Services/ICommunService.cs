using Microsoft.AspNetCore.Mvc;
using test.DTOs;

namespace test.Services
{
    public interface ICommunService<T,TI,TU>
    {
        Task<IEnumerable<T>> Get();
        Task <T> GetById(int id);
        Task<T> Add(TI productInsertDto);
        Task<T> Update(TU productUpdateDto, int id);
        Task<T> Delete(int id);
    }
}
