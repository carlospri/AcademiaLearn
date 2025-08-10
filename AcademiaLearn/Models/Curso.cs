using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace AcademiaLearn.Models
{
    public class Curso
    {
        [Key]
        public int CursoId { get; set; }

        [Required(ErrorMessage = "El campo {0} debe ser llenado.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres.")]
        [Index("indexCodigo",IsUnique =true)]
        public string Codigo { get; set; }

        [Required(ErrorMessage = "el campo {0} debe de ser llenado")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "el campo {0} debe de tener entre {2} y {1} caracteres")]
        public string Nombre { get; set; }

        public String FullName { get { return this.Nombre + " " + this.Codigo; } }

        [Required(ErrorMessage = "el campo {0} debe de ser llenado")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaInicio { get; set; }


        [Required(ErrorMessage = "el campo {0} debe de ser llenado")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaFin { get; set; }

        [Required(ErrorMessage = "el campo {0} debe de ser llenado")]
        [Range(1, 1000, ErrorMessage = "el campo {0} debe de tener valores entre {1} y {2}")]
        public int Horas { get; set; }

        [Required(ErrorMessage = "el campo {0} debe de ser llenado")]
        [StringLength(25, MinimumLength = 3, ErrorMessage = "el campo {0} debe de tener entre {2} y {1} caracteres")]
        public string Salon { get; set; }

        /*[Required(ErrorMessage = "El campo {0} debe ser llenado.")]
        [Range(0.0, 5.0, ErrorMessage = "La calificación debe estar entre {1} y {2}.")]
        public decimal Calificacion { get; set; }*/

        // Propiedad de navegación (Relación)
        public virtual ICollection<Profesor> Profesores { get; set; } // Relación con Profesor
        public virtual ICollection<Inscripcion> Inscripciones { get; set; } // Relación con Inscripcion

    }
}