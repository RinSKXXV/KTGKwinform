using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QLTK.DAL.Models
{
    public class TaiKhoan
    {
        [Key]
        [StringLength(10)]
        public string STK { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string TenNH { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,0)")]
        public decimal SoDuDauKy { get; set; }

        // Quan hệ 1 - nhiều
        public ICollection<GiaoDich> GiaoDiches { get; set; }
            = new List<GiaoDich>();
    }
}
