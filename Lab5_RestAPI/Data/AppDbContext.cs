using Lab5_RestAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace Lab5_RestAPI.Data;

public class AppDbContext: DbContext
{
    protected AppDbContext() {}
    
    public AppDbContext(DbContextOptions options) : base(options)
    {}
    
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<PC> PCs { get; set; }
    public DbSet<PCComponent> PcComponents { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PC>(e =>
        {
            e.HasKey(k => k.Id);

            e.Property(pc => pc.Name).HasMaxLength(50);
            e.Property(pc => pc.Weight).HasColumnType("float").HasPrecision(5, 2);
            e.Property(pc => pc.CreatedAt).HasColumnType("datetime");

            e.ToTable("PCs");
        });

        modelBuilder.Entity<PCComponent>(e =>
        {
            e.HasKey(pcComponent => new { pcComponent.PCId, pcComponent.ComponentCode });
            e.Property(pcComponent => pcComponent.ComponentCode).HasColumnType("char").HasMaxLength(10);
            
            e.HasOne(pcComponent => pcComponent.PC)
                .WithMany(pc => pc.PCComponents)
                .HasForeignKey(pcComponent => pcComponent.PCId)
                .OnDelete(DeleteBehavior.Cascade);
        
            e.HasOne(pcComponent => pcComponent.Component)
                .WithMany(component => component.PCComponents)
                .HasForeignKey(pcComponent => pcComponent.ComponentCode)
                .OnDelete(DeleteBehavior.Cascade);
            
            e.ToTable("PCComponents");
        });
        
        modelBuilder.Entity<Component>(e =>
        {
            e.HasKey(component => component.Code);
            
            e.Property(component => component.Code).HasColumnType("char").HasMaxLength(10);
            e.Property(component => component.Name).HasMaxLength(300);
            
            e.HasMany(component => component.PCComponents)
                .WithOne(pcComponent => pcComponent.Component)
                .HasForeignKey(component => component.ComponentCode)
                .OnDelete(DeleteBehavior.Cascade);
        
            e.HasOne(component => component.ComponentType)
                .WithMany(componentType => componentType.Components)
                .HasForeignKey(component => component.ComponentTypesId);
        
            e.HasOne(component => component.ComponentManufacturer)
                .WithMany(componentManufacturer => componentManufacturer.Components)
                .HasForeignKey(component => component.ComponentManufacturersId);
            
            e.ToTable("Components");
        });
        
        modelBuilder.Entity<ComponentType>(e =>
        {
        e.HasKey(componentType => componentType.Id);
             
        e.Property(componentType => componentType.Abbreviation).HasMaxLength(30);
        e.Property(componentType => componentType.Name).HasMaxLength(150);
             
        e.ToTable("ComponentTypes");
        });
        
        modelBuilder.Entity<ComponentManufacturer>(e =>
        {
            e.HasKey(componentManufacturer => componentManufacturer.Id);
        
            e.Property(componentManufacturer => componentManufacturer.Abbreviation).HasMaxLength(30);
            e.Property(componentManufacturer => componentManufacturer.FullName).HasMaxLength(300);
            e.Property(componentManufacturer => componentManufacturer.FoundationDate).HasColumnType("date");
            
            e.ToTable("ComponentManufacturers");
        });

        modelBuilder.Entity<ComponentType>().HasData(new List<ComponentType>
        {
            new() { Id = 1, Name = "Processor", Abbreviation = "CPU" },
            new() { Id = 2, Name = "Graphics Card", Abbreviation = "GPU" },
            new() { Id = 3, Name = "Memory", Abbreviation = "RAM" },
        });

        modelBuilder.Entity<ComponentManufacturer>().HasData(new List<ComponentManufacturer>
        {
            new() {Id = 1, Abbreviation = "INTEL", FullName = "Intel Corporation", FoundationDate = new DateTime(1968, 7, 18)},
            new() {Id = 2, Abbreviation = "NVIDIA", FullName = "NVIDIA Corporation", FoundationDate = new DateTime(1993, 4, 5)},
            new() {Id = 3, Abbreviation = "KINGSTON", FullName = "Kingston Technology", FoundationDate = new DateTime(1987, 10, 17)},

        });

        modelBuilder.Entity<Component>().HasData(new List<Component>
        {
            new() {Code = "CPU001",Name = "Intel Core i5-12400F",Description = "6-core desktop processor",ComponentManufacturersId = 1, ComponentTypesId = 1},
            new() {Code = "GPU001",Name= "NVIDIA RTX 3060",Description = "12GB graphics card for gaming and rendering", ComponentManufacturersId = 2,ComponentTypesId = 2},
            new() {Code="RAM001",Name= "Kingston Fury 16GB",Description = "16GB DDR4 memory module",ComponentManufacturersId = 3,ComponentTypesId = 3}
        });
        
        modelBuilder.Entity<PC>().HasData(new List<PC>
        {
            new() {Id=1, Name = "Office PC Basic", Weight = 7.5f, Warranty = 24,CreatedAt = new DateTime(2026, 5, 14),Stock= 15},
            new() {Id=2,Name = "Gaming PC Midrange", Weight = 12.3f, Warranty = 36,CreatedAt = new DateTime(2026, 5, 14), Stock= 8},
            new() {Id=3, Name ="Workstation PC",Weight =  14.8f,Warranty =  48, CreatedAt = new DateTime(2026, 5, 14),Stock=  5}
        });
        
        modelBuilder.Entity<PCComponent>().HasData(new List<PCComponent>
        {
            new() {PCId = 1, ComponentCode = "CPU001", Amount=1},
            new() {PCId =2, ComponentCode = "GPU001",Amount= 1},
            new() {PCId =3, ComponentCode = "RAM001", Amount=2}
        });
        
        base.OnModelCreating(modelBuilder);
    }
}