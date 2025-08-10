using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using AcademiaLearn.Models;

namespace AcademiaLearn.Controllers
{
    public class ProfesoresController : Controller
    {
        private AcademiaLearnContext db = new AcademiaLearnContext();

        public ActionResult Index()
        {
            var profesores = db.Profesores.Include(p => p.Curso);
            return View(profesores.ToList());
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Profesor profesor = db.Profesores.Find(id);
            if (profesor == null)
                return HttpNotFound();

            return View(profesor);
        }

        public ActionResult Create()
        {
            ViewBag.TiposDocumento = TiposDocumento();
            ViewBag.CursoId = new SelectList(db.Cursos, "CursoId", "Nombre");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ProfesorId,TipoDocumento,Documento,Nombre,Apellido,Email,FechaContratacion,Telefono,CursoId")] Profesor profesor)
        {
            if (ModelState.IsValid)  
            {
                if (ValidarTipoDoc(profesor.TipoDocumento))
                {
                    try
                    {
                        db.Profesores.Add(profesor);
                        db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                    catch (Exception e)
                    {
                        AnalizarError(e);
                    }

                }
                else
                {
                    ModelState.AddModelError("TipoDocumento", "Seleccione un tipo de documento válido.");

                }
            }    

            ViewBag.TiposDocumento = TiposDocumento();
            ViewBag.CursoId = new SelectList(db.Cursos, "CursoId", "Nombre", profesor.CursoId);
            return View(profesor);
        }

        public ActionResult Edit(int? id)
        {

            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Profesor profesor = db.Profesores.Find(id);
            if (profesor == null)
                return HttpNotFound();

            ViewBag.TiposDocumento = TiposDocumento();
            ViewBag.CursoId = new SelectList(db.Cursos, "CursoId", "Nombre", profesor.CursoId);
            return View(profesor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ProfesorId,TipoDocumento,Documento,Nombre,Apellido,Email,FechaContratacion,Telefono,CursoId")] Profesor profesor)
        {
            if (ModelState.IsValid)
            {
                if (ValidarTipoDoc(profesor.TipoDocumento))
                {
                    try
                    {
                        db.Entry(profesor).State = EntityState.Modified;
                        db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                    catch (Exception e)
                    {
                        AnalizarError(e);
                    }

                }
                else
                {
                    ModelState.AddModelError("TipoDocumento", "Seleccione un tipo de documento válido.");

                }
            }

            ViewBag.TiposDocumento = TiposDocumento();
            ViewBag.CursoId = new SelectList(db.Cursos, "CursoId", "Nombre", profesor.CursoId);
            return View(profesor);
        }

        public ActionResult Delete(int id)
        {
            Profesor profesor = db.Profesores.Find(id);
            if (profesor != null)
            {
                try
                {
                    db.Profesores.Remove(profesor);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception e)
                {
                    if (e.InnerException?.InnerException?.Message.Contains("REFERENCE") == true)
                    {
                        TempData["Error"] = "No se puede eliminar un Profesor que esté relacionado con otros registros (perfil).";
                    }
                    else
                    {
                        TempData["Error"] = e.Message;
                    }
                }
            }

            return RedirectToAction("Index");
        }

        private List<SelectListItem> TiposDocumento()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Text = "Seleccionar", Value = "", Selected = true },
                new SelectListItem { Text = "CE", Value = "CE" },
                new SelectListItem { Text = "CC", Value = "CC" },
                new SelectListItem { Text = "TI", Value = "TI" },
                new SelectListItem { Text = "PAS", Value = "PAS" }
            };
        }

        private void AnalizarError(Exception e)
        {
            if (e.InnerException?.InnerException?.Message.Contains("IndexDocumento") == true)
                ViewBag.Doc = "No se pueden registrar documentos repetidos.";
            else if (e.InnerException?.InnerException?.Message.Contains("IndexTelefono") == true)
                ViewBag.Cel = "No se pueden registrar teléfonos repetidos.";
            else if (e.InnerException?.InnerException?.Message.Contains("IndexCorreo") == true)
                ViewBag.Correo = "No se pueden registrar correos repetidos.";
            else
                ViewBag.Error = e.Message;
        }

        //  Validación personalizada del tipo de documento
        private bool ValidarTipoDoc(string tipo)
        {
            return tipo.Equals("CE") || tipo.Equals("CC") || tipo.Equals("TI") || tipo.Equals("PAS");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
 