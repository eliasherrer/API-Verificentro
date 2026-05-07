using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace Test2.Models
{
    public class Pago
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int PagoId { get; set; }
        public double Cantidad {get; set; }

        public int AutoId { get; set; }

        [ForeignKey("AutoId")]
        public virtual Auto Auto { get; set; }
    }
}
