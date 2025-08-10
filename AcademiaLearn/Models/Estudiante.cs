using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace AcademiaLearn.Models
{
    public class Estudiante
    {
        [Key]
        public int estudianteId { get; set; }

        [StringLength(3, ErrorMessage = "El campo {0} debe tener {1} caracteres.")]
        public string tipoDocumento { get; set; } // Puede ser nulo

        [Required(ErrorMessage = "El campo {0} debe ser llenado.")]
        [StringLength(11, MinimumLength = 5, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres.")]
        [Index("indexDocumento", IsUnique = true)]
        public string documento { get; set; }

        [Required(ErrorMessage = "El campo {0} debe ser llenado.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres.")]
        public string nombre { get; set; }

        [Required(ErrorMessage = "El campo {0} debe ser llenado.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres.")]
        public string apellido { get; set; }

        public String FullName { get { return this.nombre + " " + this.apellido + " " + this.documento; } }

        [Required(ErrorMessage = "el campo {0} debe de ser llenado")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "el campo {0} debe de tener entre {2} y {1} caracteres")]
        [Range(3000000000, 3999999999, ErrorMessage = "el campo {0} debe tener valores en {1} y {2}")]
        [Index("indexCelular", IsUnique = true)]
        public string celular { get; set; } // Puede ser nulo

        [Required(ErrorMessage = "El campo {0} debe ser llenado.")]
        [StringLength(40, MinimumLength = 5, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres.")]
        [EmailAddress(ErrorMessage = "El campo {0} no es una dirección de correo válida.")]
        [Index("indexCorreo", IsUnique = true)] //
        public string correo { get; set; }

        [Required(ErrorMessage = "El campo {0} debe ser llenado.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime fechaNacimiento { get; set; }

        [StringLength(3, ErrorMessage = "El campo {0} debe tener {1} caracteres.")]
        public string tipoSangre { get; set; } // Puede ser nulo

        // Propiedad de navegación (Relación)
        public virtual ICollection<Inscripcion> Inscripciones { get; set; } // Relación 1:M con Inscripcion (Estudiante puede tener muchas inscripciones)
    }
}