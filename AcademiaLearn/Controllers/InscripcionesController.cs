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
    public class InscripcionesController : Controller
    {
        private AcademiaLearnContext db = new AcademiaLearnContext();

        // GET: Inscripciones
        public ActionResult Index()
        {
            var inscripciones = db.Inscripciones.Include(i => i.Curso).Include(i => i.Estudiante);
            return View(inscripciones.ToList());
        }

        // GET: Inscripciones/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Inscripcion inscripcion = db.Inscripciones.Find(id);
            if (inscripcion == null)
            {
                return HttpNotFound();
            }
            return View(inscripcion);
        }

        // GET: Inscripciones/Create
        public ActionResult Create()
        {
            Inscripcion inscripcion = new Inscripcion();

            inscripcion.FechaInscripcion = DateTime.Now;
            inscripcion.Codigo = "Automático";
            ViewBag.CursoId = new SelectList(db.Cursos, "CursoId", "FullName");
            ViewBag.EstudianteId = new SelectList(db.Estudiantes, "estudianteId", "FullName");
            
            return View(inscripcion);

        }

        // POST: Inscripciones/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "InscripcionId,Codigo,CursoId,EstudianteId,FechaInscripcion")] Inscripcion inscripcion)
        {
            if (inscripcion.FechaInscripcion < DateTime.Today)
            {
                ModelState.AddModelError("FechaInscripcion", "La fecha de inscripción no puede ser anterior a hoy.");
            }
            if (ModelState.IsValid)
            {
                
                Random ran= new Random();
                inscripcion.Curso= db.Cursos.Find(inscripcion.CursoId);
                inscripcion.Codigo= inscripcion.Curso.Nombre.Substring(0, 3).ToUpper() + ran.Next(100, 100000) + "";
                db.Inscripciones.Add(inscripcion);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CursoId = new SelectList(db.Cursos, "CursoId", "FullName", inscripcion.CursoId);
            ViewBag.EstudianteId = new SelectList(db.Estudiantes, "estudianteId", "FullName", inscripcion.EstudianteId);
            return View(inscripcion);
        }

        // GET: Inscripciones/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Inscripcion inscripcion = db.Inscripciones.Find(id);
            if (inscripcion == null)
            {
                return HttpNotFound();
            }
            ViewBag.CursoId = new SelectList(db.Cursos, "CursoId", "FullName", inscripcion.CursoId);
            ViewBag.EstudianteId = new SelectList(db.Estudiantes, "estudianteId", "FullName", inscripcion.EstudianteId);
            return View(inscripcion);
        }

        // POST: Inscripciones/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "InscripcionId,Codigo,CursoId,EstudianteId,FechaInscripcion")] Inscripcion inscripcion)
        {
            if (ModelState.IsValid)
            {
                db.Entry(inscripcion).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CursoId = new SelectList(db.Cursos, "CursoId", "Codigo", inscripcion.CursoId);
            ViewBag.EstudianteId = new SelectList(db.Estudiantes, "estudianteId", "tipoDocumento", inscripcion.EstudianteId);
            return View(inscripcion);
        }

        // GET: Inscripciones/Delete/5
        public ActionResult Delete(int id)
        {
            Inscripcion inscripcion = db.Inscripciones.Find(id);
            if (inscripcion != null)
            {
                try
                {
                    db.Inscripciones.Remove(inscripcion);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception e)
                {
                    if (e.InnerException?.InnerException?.Message.Contains("REFERENCE") == true)
                    {
                        TempData["Error"] = "No se puede eliminar una inscripcion que esté relacionado con otros registros.";
                    }
                    else
                    {
                        TempData["Error"] = e.Message;
                    }
                }
            }

            return RedirectToAction("Index");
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
