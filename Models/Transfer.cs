using System;
using System.ComponentModel.DataAnnotations;

namespace DoAnTotNghiep.Models
{
    public class Transfer
    {
        public int Id { get; set; }

        [Required]
        public string TransferNumber { get; set; }


        public DateTime Timestamp { get; set; } = DateTime.Now;
        public virtual ICollection<StockLevel> StockLevels { get; set; } = new List<StockLevel>();

    }
}