using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace DataCenterApp.Entities
{
    [Table("ConnectionStrings")]
    public class ConnectionString
    {
        [Key]
        [Column(TypeName = "varchar(50)")]
        public string ProjectKey { get; set; }

        [Required]
        [Column(TypeName = "varchar(MAX)")]
        public string EncryptedConnectionString { get; set; }

        public DateTime LastModified { get; set; }
    }
}
