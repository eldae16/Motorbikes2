using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace Motorbikes2_Chernyshov.ModelEF
{
    public partial class ModelDB : DbContext
    {
        public ModelDB()
            : base("name=ModelDB")
        {
        }

        public virtual DbSet<Motorbike> Motorbike { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Motorbike>()
                .Property(e => e.model)
                .IsUnicode(false);

            modelBuilder.Entity<Motorbike>()
                .Property(e => e.brand)
                .IsUnicode(false);

            modelBuilder.Entity<Motorbike>()
                .Property(e => e.price)
                .HasPrecision(12, 2);
        }
    }
}
