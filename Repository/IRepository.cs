
﻿using Test2.DTOs;
using Microsoft.EntityFrameworkCore.Diagnostics;
namespace Test2.Repository
{
    public interface IRepository<TEntity>
    {
        Task<IEnumerable<TEntity>> Get();
        Task<TEntity> GetById(int entity);
        Task Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
        Task Save();
    }
}