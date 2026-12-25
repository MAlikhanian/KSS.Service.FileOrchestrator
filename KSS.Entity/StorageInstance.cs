using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KSS.Entity
{
    public class StorageInstance
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(5)]
        [Unicode(false)]
        public string InstanceCode { get; set; }

        [Required]
        [MaxLength(200)]
        [Unicode(false)]
        public string BaseUrl { get; set; }

        public int CurrentPersonCount { get; set; }

        public int MaxPersonCount { get; set; }

        public bool IsActive { get; set; }

        [Required]
        [MaxLength(50)]
        [Unicode(false)]
        public string Category { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
