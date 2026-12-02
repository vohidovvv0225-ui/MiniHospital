
using Dapper;
using Domain.Models;
using Domain.Interfaces;
using Infrastructure.Data;

public class DoctorRepository : IDoctor
{

       private Database database=new Database();

    public async Task<List<Doctor>> GetAll()
    {
        using var con = database.Connection();

        string sql = "SELECT*FROM doctor";

        var doctors = await con.QueryAsync<Doctor>(sql);

        return doctors.ToList();
    }

    public async Task<Doctor> GetById(int id)
    {
        using var con = database.Connection();
        string sql = "SELECT doctor WHERE id = @Id";
        return await con.QueryFirstOrDefaultAsync<Doctor>(sql, new { Id = id });
    }

    public async Task Add(Doctor doctor)
    {
        using var con = database.Connection();
        string sql = """INSERT INTO doctor (full_name, special, phone) VALUES (@FullName, @Special, @Phone)""";
        await con.ExecuteAsync(sql, doctor);
    }

    public async Task Update(Doctor doctor)
    {
        using var con = database.Connection();
        string sql = """UPDATE doctors SET full_name = @FullName,  special = @Special,  phone = @PhoneWHERE id = @Id """;
        await con.ExecuteAsync(sql, doctor);
    }

    public async Task Delete(int id)
    {
        using var con = database.Connection();
        string sql = "DELETE FROM doctors WHERE id = @Id";
        await con.ExecuteAsync(sql, new { Id = id });
    }
}