using System.ComponentModel.DataAnnotations.Schema;

namespace Grafica_Usuarios.Models
{
    public class Tarea
    {
        public Guid ID { get; set; }
        public DateTime FECHA_ASIGNACION { get; set; }
        public DateTime? FECHA_ENTREGA { get; set; }
        public string ESTADO { get; set; }
        public string TEMA { get; set; }
        public string TAREA { get; set; }
        [Column("RESPONSABLE")]
        public int ResponsableId { get; set; }
        [Column("AUTORIZADOR")]
        public int AutorizadorId { get; set; }
        [Column("CONSULTADO")]
        public int ConsultadoId { get; set; }
        [Column("INFORMADO")]
        public int InformadoId { get; set; }
        public Usuario RESPONSABLE { get; set; }
        public Usuario AUTORIZADOR { get; set; }
        public Usuario CONSULTADO { get; set; }
        public Usuario INFORMADO { get; set; }
    }






}


