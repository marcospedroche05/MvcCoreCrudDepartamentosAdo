using Microsoft.Data.SqlClient;
using MvcCoreCrudDepartamentosAdo.Models;
using System.Data;

namespace MvcCoreCrudDepartamentosAdo.Repositories
{
    public class RepositoryDepartamentos
    {
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;

        public RepositoryDepartamentos()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }

        public async Task<List<Departamento>> GetAllDepartamentosAsync()
        {
            string sql = "SELECT * FROM DEPT";
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;

            await this.cn.OpenAsync();
            List<Departamento> departamentos = new List<Departamento>();
            this.reader = await this.com.ExecuteReaderAsync();
            while(await this.reader.ReadAsync())
            {
                Departamento dept = new Departamento();
                dept.DeptNo = int.Parse(this.reader["DEPT_NO"].ToString());
                dept.Nombre = this.reader["DNOMBRE"].ToString();
                dept.Localidad = this.reader["LOC"].ToString();
                departamentos.Add(dept);
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return departamentos;
        }

        public async Task<Departamento> FindDepartamentoAsync(int id)
        {
            string sql = "SELECT * FROM DEPT WHERE DEPT_NO=@deptno";
            this.com.Parameters.AddWithValue("@deptno", id);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;

            await this.cn.OpenAsync();
            Departamento dept = new Departamento();
            this.reader = await this.com.ExecuteReaderAsync();
            await this.reader.ReadAsync();
            dept.DeptNo = int.Parse(this.reader["DEPT_NO"].ToString());
            dept.Nombre = this.reader["DNOMBRE"].ToString();
            dept.Localidad = this.reader["LOC"].ToString();
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
            return dept;
        }

        public async Task InsertDepartamentoAsync(int dept_no, string dnombre, string loc)
        {
            string sql = "INSERT INTO DEPT VALUES (@deptno, @dnombre, @loc)";
            this.com.Parameters.AddWithValue("@deptno", dept_no);
            this.com.Parameters.AddWithValue("@dnombre", dnombre);
            this.com.Parameters.AddWithValue("@loc", loc);

            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;

            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
        }

        public async Task UpdateDepartamentoAsync(int dept_no, string dnombre, string loc)
        {
            string sql = "UPDATE DEPT SET DNOMBRE=@dnombre, LOC=@loc WHERE DEPT_NO=@deptno";
            this.com.Parameters.AddWithValue("@dnombre", dnombre);
            this.com.Parameters.AddWithValue("@loc", loc);
            this.com.Parameters.AddWithValue("@deptno", dept_no);

            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;

            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
        }

        public async Task DeleteDepartamentoAsync(int dept_no)
        {
            string sql = "DELETE FROM DEPT WHERE DEPT_NO=@deptno";
            this.com.Parameters.AddWithValue("@deptno", dept_no);

            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;

            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
        }
    }
}
