using PJATK_APBD_Cw7_s30628.Models;

namespace PJATK_APBD_Cw7_s30628.Infrastructure;


using Microsoft.EntityFrameworkCore;

public class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
{
    public DbSet<Pc> Pcs { get; set; }
    public DbSet<PcComponent> PcComponents { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pc>().HasData(
            new Pc
            {
                Id = 1,
                Name = "Gaming Beast X",
                Weight = 12.5,
                Warranty = 36,
                CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0),
                Stock = 5
            },
            new Pc
            {
                Id = 2,
                Name = "Office Pro Slim",
                Weight = 6.2,
                Warranty = 24,
                CreatedAt = new DateTime(2026, 5, 8, 9, 15, 0),
                Stock = 12
            },
            new Pc
            {
                Id = 3,
                Name = "Workstation Ultra",
                Weight = 18.9,
                Warranty = 48,
                CreatedAt = new DateTime(2026, 5, 8, 9, 30, 0),
                Stock = 2
            },
            new Pc
            {
                Id = 4,
                Name = "Budget Home PC",
                Weight = 7.4,
                Warranty = 12,
                CreatedAt = new DateTime(2026, 5, 8, 10, 0, 0),
                Stock = 20
            }
        );
        
        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer
            {
                Id = 1,
                Abbreviation = "AMD",
                FullName = "Advanced Micro Devices",
                FoundationDate = new DateTime(1969, 5, 1)
            },
            new ComponentManufacturer
            {
                Id = 2,
                Abbreviation = "INTEL",
                FullName = "Intel Corporation",
                FoundationDate = new DateTime(1968, 7, 18)
            },
            new ComponentManufacturer
            {
                Id = 3,
                Abbreviation = "NVIDIA",
                FullName = "NVIDIA Corporation",
                FoundationDate = new DateTime(1993, 4, 5)
            }
        );
        
        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType
            {
                Id = 1,
                Abbreviation = "CPU",
                Name = "Processor"
            },
            new ComponentType
            {
                Id = 2,
                Abbreviation = "GPU",
                Name = "Graphics Card"
            },
            new ComponentType
            {
                Id = 3,
                Abbreviation = "RAM",
                Name = "Memory"
            }
        );
        
        modelBuilder.Entity<Component>().HasData(
            new Component
            {
                Code = "CPU0000001",
                Name = "Ryzen 7 7800X3D",
                Description = "8-core gaming processor",
                ComponentManufacturersId = 1,
                ComponentTypesId = 1
            },
            new Component
            {
                Code = "CPU0000002",
                Name = "Intel i7-14700K",
                Description = "High performance desktop CPU",
                ComponentManufacturersId = 2,
                ComponentTypesId = 1
            },
            new Component
            {
                Code = "GPU0000001",
                Name = "RTX 4070",
                Description = "Mid-high range GPU",
                ComponentManufacturersId = 3,
                ComponentTypesId = 2
            }
        );
        
        modelBuilder.Entity<PcComponent>().HasData(
            new PcComponent
            {
                PcId = 1,
                ComponentCode = "CPU0000001",
                Amount = 1
            },
            new PcComponent
            {
                PcId = 1,
                ComponentCode = "GPU0000001",
                Amount = 1
            },
            new PcComponent
            {
                PcId = 2,
                ComponentCode = "CPU0000002",
                Amount = 1
            },
            new PcComponent
            {
                PcId = 3,
                ComponentCode = "CPU0000001",
                Amount = 2
            }
        );
    }
}