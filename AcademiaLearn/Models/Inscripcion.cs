using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace AcademiaLearn.Models
{
    public class Inscripcion
    {


        [Key]
        public int InscripcionId { get; set; }

        

        [Required(ErrorMessage = "El campo {0} debe ser llenado.")]
        [StringLength(10, MinimumLength = 6, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres.")]
        [Index("IndexCodigo", IsUnique = true)]
        public string Codigo { get; set; }
        

        [Required(ErrorMessage = "El campo {0} debe ser llenado.")]        
        public int CursoId { get; set; }


        [Required(ErrorMessage = "El campo {0} debe ser llenado.")]        
        public int EstudianteId { get; set; }

        


        [Required(ErrorMessage = "El campo {0} debe ser llenado.")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [DataType(DataType.Date)]
        public DateTime FechaInscripcion { get; set; }


        // Navigation properties
        public virtual Curso Curso { get; set; }
        public virtual Estudiante Estudiante { get; set; }

        // Constructor
        public Inscripcion()
        {
            FechaInscripcion = DateTime.Now;
        }
    }
}