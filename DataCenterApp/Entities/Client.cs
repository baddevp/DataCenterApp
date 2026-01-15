using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataCenterApp.Entities
{
    [Table("Clients")]
    public class Client
    {
        [Key]
        [Column(TypeName = "varchar(50)")]
        public string ProjectKey { get; set; }

        [Required]
        [Column(TypeName = "varchar(255)")]
        public string HmacSecretKey { get; set; }

        [Required]
        [Column(TypeName = "varchar(MAX)")]
        public string RsaPublicKey { get; set; }
    }
}
