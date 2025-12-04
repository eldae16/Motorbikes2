namespace Motorbikes2_Chernyshov.ModelEF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Motorbike")]
    public partial class Motorbike
    {
        public int id { get; set; }

        [Required]
        [StringLength(100)]
        public string model { get; set; }

        [Required]
        [StringLength(100)]
        public string brand { get; set; }

        public decimal? price { get; set; }

        public int? mileage { get; set; }

        [StringLength(255)]
        public string picture { get; set; }
    }
}
