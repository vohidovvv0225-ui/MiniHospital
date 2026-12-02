using Domain.Models;

namespace Domain.Interfaces;

public interface IDoctor
{
    Task<List<Doctor>> GetAll();
    Task<Doctor> GetById(int id);
    Task Add(Doctor doctor);
    Task Update(Doctor doctor);
    Task Delete(int id);
}