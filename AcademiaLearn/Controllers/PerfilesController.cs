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
    public class PerfilesController : Controller
    {
        private AcademiaLearnContext db = new AcademiaLearnContext();

        // GET: Perfiles
        public ActionResult Index()
        {
            var perfiles = db.Perfiles.Include(p => p.Profesor);
            return View(perfiles.ToList());
        }

        // GET: Perfiles/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Perfil perfil = db.Perfiles.Find(id);
            if (perfil == null)
                return HttpNotFound();

            return View(perfil);
        }

        // GET: Perfiles/Create
        public ActionResult Create()
        {
            var profesoresSinPerfil = (
                from profesor in db.Profesores
                where !(from perfil in db.Perfiles
                        select perfil.profesorId).Contains(profesor.ProfesorId)
                select profesor
            ).ToList();

            ViewBag.profesorId = new SelectList(profesoresSinPerfil, "ProfesorId", "FullName");
            return View();
        }

        // POST: Perfiles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "perfilId,especialidad,biografia,tituloAcademico,fechaNacimiento,profesorId")] Perfil perfil)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.Perfiles.Add(perfil);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception e)
                {
                    ViewBag.Error = e.Message;
                }
            }

            var profesoresSinPerfil = (
                from profesor in db.Profesores
                where !(from p in db.Perfiles
                        select p.profesorId).Contains(profesor.ProfesorId)
                    || profesor.ProfesorId == perfil.profesorId
                select profesor
            ).ToList();

            ViewBag.profesorId = new SelectList(profesoresSinPerfil, "ProfesorId", "FullName", perfil.profesorId);
            return View(perfil);
        }

        // GET: Perfiles/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Perfil perfil = db.Perfiles.Find(id);
            if (perfil == null)
                return HttpNotFound();

            var profesoresSinPerfil = (
                from profesor in db.Profesores
                where !(from p in db.Perfiles
                        select p.profesorId).Contains(profesor.ProfesorId)
                    || profesor.ProfesorId == perfil.profesorId
                select profesor
            ).ToList();
            ViewBag.profesorId = new SelectList(profesoresSinPerfil, "ProfesorId", "FullName", perfil.profesorId);
            return View(perfil);
        }

        // POST: Perfiles/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "perfilId,especialidad,biografia,tituloAcademico,fechaNacimiento,profesorId")] Perfil perfil)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.Entry(perfil).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception e)
                {
                    ViewBag.Error = e.Message;
                }
            }

            var profesoresSinPerfil = (
               from profesor in db.Profesores
               where !(from p in db.Perfiles
                       select p.profesorId).Contains(profesor.ProfesorId)
                   || profesor.ProfesorId == perfil.profesorId
               select profesor
           ).ToList();
            ViewBag.profesorId = new SelectList(profesoresSinPerfil, "ProfesorId", "FullName", perfil.profesorId);
            return View(perfil);
        }

        // GET: Perfiles/Delete/5
        public ActionResult Delete(int id)
        {
            Perfil perfil = db.Perfiles.Find(id);
            if (perfil != null)
            {
                try
                {
                    db.Perfiles.Remove(perfil);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception e)
                {
                    if (e.InnerException?.InnerException?.Message.Contains("REFERENCE") == true)
                    {
                        TempData["Error"] = "No se puede eliminar un perfil que esté relacionado con otros registros.";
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
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
