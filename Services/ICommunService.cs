using Microsoft.AspNetCore.Mvc;

using Test2.DTOs;

namespace Test2.Services
{
    public interface ICommunService<T, TI, TU>
    {
        Task<IEnumerable<T>> Get();
        Task<T> GetById(int id);
        Task<T> Add(TI pagoInsertDto);
        Task<T> Update(TU pagoUpdateDto, int id);

        Task<T> Delete(int id);


    }
}
