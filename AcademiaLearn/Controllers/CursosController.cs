using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using AcademiaLearn.Models;

namespace AcademiaLearn.Controllers
{
    public class CursosController : Controller
    {
        private AcademiaLearnContext db = new AcademiaLearnContext();

        public ActionResult Index()
        {
            return View(db.Cursos.ToList());
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Curso curso = db.Cursos.Find(id);
            if (curso == null)
                return HttpNotFound();

            var EstudiantesInscritos = db.Inscripciones
                .Where(i => i.CursoId == id)
                .Select(i => i.Estudiante)
                .ToList();
            ViewBag.EstudiantesIns = new SelectList(EstudiantesInscritos, "EstudianteId", "FullName");

            return View(curso);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "CursoId,Codigo,Nombre,FechaInicio,FechaFin,Horas,Salon")] Curso curso)
        {
            if (ModelState.IsValid)
            {
                if (curso.FechaFin>curso.FechaInicio) { 
                    try
                    {
                        db.Cursos.Add(curso);
                        db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                    catch (Exception e)
                    {
                        AnalizarError(e);
                    }
                }
            }
            return View(curso);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Curso curso = db.Cursos.Find(id);
            if (curso == null)
                return HttpNotFound();

            return View(curso);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CursoId,Codigo,Nombre,FechaInicio,FechaFin,Horas,Salon")] Curso curso)
        {
            if (ModelState.IsValid)
            {
                if (curso.FechaFin > curso.FechaInicio) {
                    try
                    {
                        db.Entry(curso).State = EntityState.Modified;
                        db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                    catch (Exception e)
                    {
                        AnalizarError(e);
                    }
                }
            }
            return View(curso);
        }

        public ActionResult Delete(int id)
        {
            Curso curso = db.Cursos.Find(id);
            if (curso != null)
            {
                try
                {
                    db.Cursos.Remove(curso);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception e)
                {
                    if (e.InnerException?.InnerException?.Message.Contains("REFERENCE") == true)
                    {
                        TempData["Error"] = "No se puede eliminar un Curso que esté relacionado con otros registros.";
                    }
                    else
                    {
                        TempData["Error"] = e.Message;
                    }
                }
            }

            return RedirectToAction("Index");
        }

        private void AnalizarError(Exception e)
        {
            if (e.InnerException?.InnerException?.Message.Contains("indexCodigo") == true)
                ViewBag.Error = "No se pueden registrar códigos repetidos.";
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
