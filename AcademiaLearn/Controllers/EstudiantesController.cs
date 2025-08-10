using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using AcademiaLearn.Models;

namespace AcademiaLearn.Controllers
{
    public class EstudiantesController : Controller
    {
        private AcademiaLearnContext db = new AcademiaLearnContext();

        // GET: Estudiantes
        public ActionResult Index()
        {
            return View(db.Estudiantes.ToList());
        }

        // GET: Estudiantes/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Estudiante estudiante = db.Estudiantes.Find(id);
            if (estudiante == null)
            {
                return HttpNotFound();
            }
            return View(estudiante);
        }

        // GET: Estudiantes/Create
        public ActionResult Create()
        {
            ViewBag.TiposDocumento = TiposDocumento();
            ViewBag.TiposSangre = TiposSangre();
            return View();
        }

        // POST: Estudiantes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "estudianteId,tipoDocumento,documento,nombre,apellido,celular,correo,fechaNacimiento,tipoSangre")] Estudiante estudiante)
        {
            if (ModelState.IsValid)
            {
                if (ValidarTipoDoc(estudiante.tipoDocumento) && ValidarTipoSangre(estudiante.tipoSangre))
                {
                    try
                    {
                        db.Estudiantes.Add(estudiante);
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
                    ViewBag.Tip = "Debe seleccionar un tipo de documento y tipo de sangre válidos.";
                }
            }
            ViewBag.TiposDocumento = TiposDocumento();
            ViewBag.TiposSangre = TiposSangre();
            return View(estudiante);
        }

        // GET: Estudiantes/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Estudiante estudiante = db.Estudiantes.Find(id);
            if (estudiante == null)
            {
                return HttpNotFound();
            }
            ViewBag.TiposDocumento = TiposDocumento();
            ViewBag.TiposSangre = TiposSangre();
            return View(estudiante);
        }

        // POST: Estudiantes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "estudianteId,tipoDocumento,documento,nombre,apellido,celular,correo,fechaNacimiento,tipoSangre")] Estudiante estudiante)
        {
            if (ModelState.IsValid)
            {
                if (ValidarTipoDoc(estudiante.tipoDocumento) && ValidarTipoSangre(estudiante.tipoSangre))
                {
                    try
                    {
                        db.Entry(estudiante).State = EntityState.Modified;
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
                    ViewBag.Tip = "Debe seleccionar un tipo de documento y tipo de sangre válidos.";
                }
            }
            ViewBag.TiposDocumento = TiposDocumento();
            ViewBag.TiposSangre = TiposSangre();
            return View(estudiante);
        }

        public ActionResult Delete(int id)
        {
            Estudiante estudiante = db.Estudiantes.Find(id);
            if (estudiante != null)
            {
                try
                {
                    db.Estudiantes.Remove(estudiante);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception e)
                {
                    if (e.InnerException?.InnerException?.Message.Contains("REFERENCE") == true)
                    {
                        TempData["Error"] = "No se puede eliminar un estudiante que esté relacionado con otros registros.";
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

        private List<SelectListItem> TiposSangre()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Text = "Seleccionar", Value = "Seleccionar", Selected = true },
                new SelectListItem { Text = "A+", Value = "A+" },
                new SelectListItem { Text = "A-", Value = "A-" },
                new SelectListItem { Text = "B+", Value = "B+" },
                new SelectListItem { Text = "B-", Value = "B-" },
                new SelectListItem { Text = "AB+", Value = "AB+" },
                new SelectListItem { Text = "AB-", Value = "AB-" },
                new SelectListItem { Text = "O+", Value = "O+" },
                new SelectListItem { Text = "O-", Value = "O-" }
            };
        }

        private bool ValidarTipoDoc(string tipo)
        {
            return tipo.Equals("CE") || tipo.Equals("CC") || tipo.Equals("TI") || tipo.Equals("PAS"); 
        }
        private bool ValidarTipoSangre(string tipo)
        {
            return tipo.Equals("A+") || tipo.Equals("A-") || tipo.Equals("B+") || tipo.Equals("B-") ||
                   tipo.Equals("AB+") || tipo.Equals("AB-") || tipo.Equals("O+") || tipo.Equals("O-");
        }

        private void AnalizarError(Exception e)
        {
            if (e.InnerException?.InnerException?.Message.Contains("indexDocumento") == true)
                ViewBag.Doc = "No se pueden registrar documentos repetidos.";
            else if (e.InnerException?.InnerException?.Message.Contains("indexCelular") == true)
                ViewBag.Cel = "No se pueden registrar celulares repetidos.";
            else if (e.InnerException?.InnerException?.Message.Contains("indexCorreo") == true)
                ViewBag.Correo = "No se pueden registrar correos repetidos.";
            else
                ViewBag.Error = e.Message;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
