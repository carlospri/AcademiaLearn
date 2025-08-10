using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace AcademiaLearn.Models
{
    public class Profesor
    {
        [Key]
        public int ProfesorId { get; set; }


        [StringLength(3, ErrorMessage = "El campo {0} debe tener {1} caracteres.")]
        public string TipoDocumento { get; set; }

        [Required(ErrorMessage = "El campo {0} debe ser llenado.")]
        [StringLength(12, MinimumLength = 7, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres.")]
        [Index("IndexDocumento", IsUnique = true)]
        public string Documento { get; set; }

        [Required(ErrorMessage = "El campo {0} debe ser llenado.")]
        [StringLength(25, MinimumLength = 3, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El campo {0} debe ser llenado.")]
        [StringLength(25, MinimumLength = 3, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres.")]
        public string Apellido { get; set; }

        [Display(Name = "Nombre Completo Profesor")]
        //Atributo de solo lectura
        public String FullName { get { return this.Nombre + " " + this.Apellido; } }

        [Required(ErrorMessage = "El campo {0} debe ser llenado.")]
        [StringLength(50, ErrorMessage = "El campo {0} debe tener máximo {1} caracteres.")]
        [DataType(DataType.EmailAddress)]
        [Index("IndexCorreo", IsUnique = true)]
        public string Email { get; set; }

        [Required(ErrorMessage = "El campo {0} debe ser llenado.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaContratacion { get; set; }

        [Required(ErrorMessage = "El campo {0} debe ser llenado.")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "El campo {0} debe tener exactamente 10 caracteres.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "El campo {0} debe contener solo números.")]
        [Index("IndexTelefono", IsUnique = true)]
        public string Telefono { get; set; }

        // Clave foránea hacia Curso
        [Required(ErrorMessage = "El campo {0} debe ser llenado.")]
        public int CursoId { get; set; }

        // Propiedad de navegación (relación muchos a uno)
        public virtual Curso Curso { get; set; }

        public virtual ICollection<Perfil> Perfiles { get; set; }

    }
}