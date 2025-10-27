using ClinicAppointment.DTO;

namespace ClinicAppointment.Services
{
   
        public interface ICrudService<T> where T : class
        {
            Task<T> CreateAsync(T entity);
            Task<T> UpdateAsync(T entity);
            Task<bool> DeleteAsync(int id);
            Task<IEnumerable<T>> GetAllAsync();
        
        //Task<T?> GetByIdAsync(int id);

    }
    }

