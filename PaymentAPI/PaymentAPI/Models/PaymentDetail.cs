using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaymentAPI.Models
{
    public class PaymentDetail
    {
        [Key]
        public int PaymentDetailId { get; set; }

        [Column(TypeName = "nvarchar(100)")]
        public String CardOwnerName { get; set; } = "";

        [Column(TypeName = "nvarchar(16)")]
        public String CardOwnerNumber { get; set; } = "";

        [Column(TypeName = "nvarchar(5)")]

        public String ExpirationDate { get; set; } = "";

        [Column(TypeName = "nvarchar(3)")]

        public String SecurityCode { get; set; } = "";

    }
}
