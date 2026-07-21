using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Grafica_Usuarios.Models
{
    public class Usuario
    {
      
        [Key]
        [Column("ID_USUARIO")]
        public int Id { get; set; }

        public string NOMBRE { get; set; }
        public string NOMBRE2 { get; set; }
        public string APATERNO { get; set; }
        
        
    }
}