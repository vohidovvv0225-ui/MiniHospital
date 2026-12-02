using Dapper;
using Domain.Models;
using Infrastructure.Data;

public class PatientRepository
{
    private Database database=new Database();



    public async Task<List<Patient>> GetAll()
    {
        using var con =database.Connection();
        string sql="SELECT * FROM patients";
         var patients=await con.QueryAsync<Patient>(sql);
         return patients.ToList();
    }  
    public async Task<Patient> GetById(int id)
    {
        using var con =database.Connection();
        string sql="SELECT * FROM patients WHERE id=@Id";
        var p= await con.QueryFirstOrDefaultAsync<Patient>(sql, new {id=id});
        return p;
    }
     
      public async Task Add(Patient patient)
    {
        using var con=database.Connection();
        string sql ="INSERT INTO patients(full_name, gender, phone) VALUES(@Fullname, @Gender, @Phone)";
         await con.ExecuteAsync(sql, patient);
    }
    public async Task Update(Patient patient)
    {
        using var con =database.Connection();
         string sql="UPDATE patients SET full_name= @FullName, gender = @Gender, phone = @Phone WHERE id = @Id";
          await con.ExecuteAsync(sql,patient);
    }


    public async Task Delete(int id)
    {
        using var con = database.Connection();
        string sql = "DELETE FROM patients WHERE id = @Id";
        await con.ExecuteAsync(sql, new { Id = id });
    }
}
