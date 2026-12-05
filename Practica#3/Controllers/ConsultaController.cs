using Practica_3.EF;
using System.Linq;
using System.Web.Mvc;

namespace Practica_3.Controllers
{
    public class ConsultaController : Controller
    {
        // muestra todas las compras, sin importar su estado
        public ActionResult Index()
        {
            using (var context = new PracticaS13Entities())
            {
                var compras = context.Principal.ToList();
                return View(compras);
            }
        }
    }
}