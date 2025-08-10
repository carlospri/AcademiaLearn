using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace AcademiaLearn.Models
{
    [Table("Perfil")]
    public class Perfil
    {
        [Key]
        public int perfilId { get; set; }        

        [Required(ErrorMessage = "el campo {0} debe de ser llenado")]
        [StringLength(40, MinimumLength = 3, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres.")]
        public string especialidad { get; set; } 

        [Column(TypeName = "nvarchar(MAX)")] // Mantenemos el mapeo a NVARCHAR(MAX)
        [Required(ErrorMessage ="El campo{0} debe ser llenado")]
        public string biografia { get; set; } // Puede ser nulo si no se especifica Required

        [Required(ErrorMessage ="EL CAMPO {0} debe ser llennado")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres.")]
        public string tituloAcademico { get; set; } 

        [Required(ErrorMessage = "el campo {0} debe de ser llenado")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime fechaNacimiento { get; set; } 

        //llave foranea con profesor
        [Required(ErrorMessage = "El campo {0} es obligatorio para el perfil.")]
        [Index("ProfesorIndex", IsUnique = true)] // Índice único para la FK en la relación 1:1
        public int profesorId { get; set; }

        // Propiedad de navegación (Relación)
       
        public virtual Profesor Profesor { get; set; } // Relación 1:1 con Profesor se coloca asi pq en esta tabla no esta la llave foranea
    }
}