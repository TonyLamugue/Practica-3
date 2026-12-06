using Practica_3.EF;
using Practica_3.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Practica_3.Controllers
{
    public class RegistroController : Controller
    {
        // Cargar la vista con las compras pendientes
        public ActionResult Index()
        {
            using (var context = new PracticaS13Entities())
            {
                var comprasPendientes = context.Principal
                    .Where(p => p.Estado == EstadosCompra.Pendiente)
                    .OrderBy(p => p.Id_Compra)
                    .ToList();

                ViewBag.ComprasPendientes = comprasPendientes;
                return View();
            }
        }

        // devuelve el saldo de una compra específica
        [HttpGet]
        public JsonResult ObtenerSaldo(long idCompra)
        {
            using (var context = new PracticaS13Entities())
            {
                var compra = context.Principal.FirstOrDefault(p => p.Id_Compra == idCompra);

                if (compra == null)
                {
                    return Json(new { success = false, message = "Compra no encontrada" }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { success = true, saldo = compra.Saldo }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Abonar(long Id_Compra, decimal Abono)
        {
            if (Abono <= 0)
            {
                ModelState.AddModelError("Abono", "El abono debe ser mayor a cero.");
                return RedirectToAction("Index");
            }

            using (var context = new PracticaS13Entities())
            {
                var compra = context.Principal.FirstOrDefault(p => p.Id_Compra == Id_Compra);

                if (compra == null || compra.Estado != EstadosCompra.Pendiente)
                {
                    ModelState.AddModelError("", "La compra seleccionada no es válida o ya está cancelada.");
                    return RedirectToAction("Index");
                }

                // Validar que el abono no sea mayor al saldo
                if (Abono > compra.Saldo)
                {
                    ModelState.AddModelError("Abono", "El abono no puede ser mayor al saldo anterior.");
                    ViewBag.ComprasPendientes = context.Principal
                        .Where(p => p.Estado == EstadosCompra.Pendiente).ToList();
                    return View("Index");
                }

                // Registrar el abono en la tabla Abonos
                var nuevoAbono = new Abonos
                {
                    Id_Compra = Id_Compra,
                    Monto = Abono,
                    Fecha = DateTime.Now
                };
                context.Abonos.Add(nuevoAbono);

                // Descontar del saldo en la tabla Principal
                compra.Saldo -= Abono;

                // Si el saldo queda en cero, actualizar estado a Cancelado
                if (compra.Saldo == 0)
                {
                    compra.Estado = EstadosCompra.Cancelado;
                }

                context.SaveChanges();
            }

            return RedirectToAction("Index", "Consulta");
        }
    }
}