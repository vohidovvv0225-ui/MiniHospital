using Domain.Models;

namespace Domain.Interfaces;

public interface IPatient
{
    Task<List<Patient>> GetAll();
    Task<Patient> GetById(int id);
    Task Add(Patient patient);
    Task Update(Patient patient);
    Task Delete(int id);
}