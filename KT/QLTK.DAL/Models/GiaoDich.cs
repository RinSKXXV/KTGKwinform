using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QLTK.DAL.Models
{
    public class GiaoDich
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int SoTien { get; set; }

        [StringLength(255)]
        public string? NoiDung { get; set; }

        [Required]
        [StringLength(10)]
        public string STK { get; set; } = string.Empty;

        // Khóa ngoại và Navigation Property
        [ForeignKey(nameof(STK))]
        public TaiKhoan TaiKhoan { get; set; } = null!;
    }
}
