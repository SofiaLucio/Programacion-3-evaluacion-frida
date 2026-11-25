using System;
using System.Collections.Generic;
using InventarioApi.Models;
using Microsoft.EntityFrameworkCore;

namespace InventarioApi.Data;

public partial class InventarioContext : DbContext
{
    public InventarioContext(DbContextOptions<InventarioContext> options)
        : base(options)
    {
    }

    public virtual DbSet<categoria> categorias { get; set; }

    public virtual DbSet<producto> productos { get; set; }

    public virtual DbSet<proveedore> proveedores { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<categoria>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.nombre, "uq_categorias_nombre").IsUnique();

            entity.Property(e => e.activo)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.actualizado_en)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.creado_en)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.descripcion).HasMaxLength(255);
            entity.Property(e => e.nombre).HasMaxLength(80);
        });

        modelBuilder.Entity<producto>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => new { e.activo, e.precio }, "ix_productos_activo_precio");

            entity.HasIndex(e => e.categoria_id, "ix_productos_categoria");

            entity.HasIndex(e => e.nombre, "ix_productos_nombre");

            entity.HasIndex(e => e.proveedor_id, "ix_productos_proveedor");

            entity.HasIndex(e => e.sku, "uq_productos_sku").IsUnique();

            entity.Property(e => e.activo)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.actualizado_en)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.creado_en)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.descripcion).HasMaxLength(500);
            entity.Property(e => e.nombre).HasMaxLength(120);
            entity.Property(e => e.precio).HasPrecision(10, 2);
            entity.Property(e => e.sku).HasMaxLength(30);

            entity.HasOne(d => d.categoria).WithMany(p => p.productos)
                .HasForeignKey(d => d.categoria_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_productos_categoria");

            entity.HasOne(d => d.proveedor).WithMany(p => p.productos)
                .HasForeignKey(d => d.proveedor_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_productos_proveedor");
        });

        modelBuilder.Entity<proveedore>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.correo, "uq_proveedores_correo").IsUnique();

            entity.HasIndex(e => e.nombre, "uq_proveedores_nombre").IsUnique();

            entity.Property(e => e.activo)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.actualizado_en)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.correo).HasMaxLength(150);
            entity.Property(e => e.creado_en)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.nombre).HasMaxLength(120);
            entity.Property(e => e.telefono).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
