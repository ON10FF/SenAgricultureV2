using System.Collections.Generic;

namespace SenAgriculture.Repositories
{
    /// <summary>
    /// Contrat générique pour tous les repositories
    /// </summary>
    public interface IRepository<T> where T : class
    {
        List<T> GetAll();
        T GetById(int id);
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
    }
}
