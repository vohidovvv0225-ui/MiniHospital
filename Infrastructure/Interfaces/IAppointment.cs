using Domain.Models;

namespace Domain.Interfaces;

public interface IAppointment
{
    Task<List<Appointment>> GetAll();
    Task<Appointment> GetById(int id);
    Task Add(Appointment appointment);
    Task Update(Appointment appointment);
    Task Delete(int id);
}