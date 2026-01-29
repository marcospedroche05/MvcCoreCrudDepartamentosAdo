using Microsoft.AspNetCore.Mvc;
using MvcCoreCrudDepartamentosAdo.Models;
using MvcCoreCrudDepartamentosAdo.Repositories;
using System.Threading.Tasks;

namespace MvcCoreCrudDepartamentosAdo.Controllers
{
    public class DepartamentosController : Controller
    {
        RepositoryDepartamentos repo;
        public DepartamentosController()
        {
            this.repo = new RepositoryDepartamentos();
        }
        public async Task<IActionResult> Index()
        {
            List<Departamento> departamentos = await this.repo.GetAllDepartamentosAsync();
            return View(departamentos);
        }

        public async Task<IActionResult> DetailsDepartamento(int id)
        {
            Departamento dept = await this.repo.FindDepartamentoAsync(id);
            return View(dept);
        }

        public IActionResult InsertDepartamento()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> InsertDepartamento(Departamento departamento)
        {
            await this.repo.InsertDepartamentoAsync(departamento.DeptNo, departamento.Nombre, departamento.Localidad);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> EditDepartamento(int id)
        {
            Departamento dept = await this.repo.FindDepartamentoAsync(id);
            return View(dept);
        }

        [HttpPost]
        public async Task<IActionResult> EditDepartamento(Departamento dept)
        {
            await this.repo.UpdateDepartamentoAsync(dept.DeptNo, dept.Nombre, dept.Localidad);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteDepartamento(int id)
        {
            await this.repo.DeleteDepartamentoAsync(id);
            return RedirectToAction("Index");
        }
    }
}
