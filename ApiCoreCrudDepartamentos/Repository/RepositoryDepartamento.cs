using ApiCoreCrudDepartamentos.Data;
using ApiCoreCrudDepartamentos.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiCoreCrudDepartamentos.Repository
{
    public class RepositoryDepartamento
    {
        private DepartamentoContext context;

        public RepositoryDepartamento(DepartamentoContext context)
        {
            this.context = context;
        }

        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            return await this.context.Departamentos.ToListAsync();
        }

        public async Task<Departamento> GetDepartamentoAsync(int id)
        {
            return await this.context.Departamentos.FirstOrDefaultAsync(d => d.IdDepartamento == id);
        }

        public async Task InsertarDepartamentoAsync(int id, string nombre, string localidad)
        {
            Departamento dep = new Departamento
            {
                IdDepartamento = id,
                Nombre = nombre,
                Localidad = localidad,
            };
            await this.context.Departamentos.AddAsync(dep);
            await this.context.SaveChangesAsync();
        }

        public async Task UpdateDepartamentoAsync(int id, string nombre, string localidad)
        {
            Departamento dep = await this.GetDepartamentoAsync(id);
            dep.Nombre = nombre;
            dep.Localidad = localidad;
            await this.context.SaveChangesAsync();
        }

        public async Task DeleteDepartamentoAsync (int id)
        {
            Departamento dep = await this.GetDepartamentoAsync(id);
            this.context.Departamentos.Remove(dep);
            await this.context.SaveChangesAsync();
        }
    }
}
