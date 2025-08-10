using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Web;

namespace AcademiaLearn.Models
{
    public class AcademiaLearnContext: DbContext
    {
        //contructor
        public AcademiaLearnContext() : base("DefaultConnection")
        {

        }
        //impedir elimiacion en cascada
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();

            modelBuilder.Entity<Inscripcion>()
                .HasRequired(i => i.Estudiante)
                .WithMany(e => e.Inscripciones)
                .HasForeignKey(i => i.EstudianteId);

            modelBuilder.Entity<Inscripcion>()
                .HasRequired(i => i.Curso)
                .WithMany(c => c.Inscripciones)
                .HasForeignKey(i => i.CursoId);


        }

        //Atributos o entidades que van a quedar en la base de datos

        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Profesor> Profesores { get; set; }
        public DbSet<Perfil> Perfiles { get; set; }
        public DbSet<Inscripcion> Inscripciones { get; set; }
    }
}