using Practica_3.EF;
using System.Linq;
using System.Web.Mvc;
using Practica_3.Models;

namespace Practica_3.Controllers
{
    public class ConsultaController : Controller
    {
        // muestra todas las compras, sin importar su estado
        public ActionResult Index()
        {
            using (var context = new PracticaS13Entities())
            {
                // pendientes primero dentro de cada grupo por codigo de compra
                var compras = context.Principal
                    .OrderBy(p => p.Estado == EstadosCompra.Pendiente ? 0 : 1)
                    .ThenBy(p => p.Id_Compra)
                    .ToList();
                return View(compras);
            }
        }
    }
}