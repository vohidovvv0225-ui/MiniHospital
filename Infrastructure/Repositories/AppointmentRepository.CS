
using Dapper;
using Domain.Models;
using Domain.Interfaces;
using Infrastructure.Data;



public class AppointmentRepository : IAppointment
{
       private Database database=new Database();
        public async Task<List<Appointment>> GetAll()
    {
        using var con = database.Connection();

        string sql = "SELECT * FROM appointments";

        var appointments = await con.QueryAsync<Appointment>(sql);

        return appointments.ToList();
    }

    public async Task<Appointment?> GetById(int id)
    {
        using var con = database.Connection();

        string sql = "SELECT * FROM appointments WHERE id = @Id";

        return await con.QueryFirstOrDefaultAsync<Appointment>(
            sql, new { Id = id });
    }

    public async Task Add(Appointment appointment)
    {
        using var con = database.Connection();

        string sql = """ INSERT INTO appointments (patient_id, doctor_id, appointment_date, description) VALUES (@PatientId, @DoctorId, @AppointmentDate, @Description)""";

        await con.ExecuteAsync(sql, appointment);
    }

    public async Task Update(Appointment appointment)
    {
        using var con = database.Connection();

        string sql = """UPDATE appointments  SET patient_id = @PatientId,  doctor_id = @DoctorId,   appointment_date = @AppointmentDate,   description = @Description WHERE id = @Id """;

        await con.ExecuteAsync(sql, appointment);
    }

    public async Task Delete(int id)
    {
        using var con = database.Connection();

        string sql = "DELETE FROM appointments WHERE id = @Id";

        await con.ExecuteAsync(sql, new { Id = id });
    }
}
