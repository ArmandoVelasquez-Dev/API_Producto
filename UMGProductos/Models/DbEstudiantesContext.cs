using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace UMGProductos.Models;

public partial class DbEstudiantesContext : DbContext
{
    public DbEstudiantesContext()
    {
    }

    public DbEstudiantesContext(DbContextOptions<DbEstudiantesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TbSolicitudWhatsapp> TbSolicitudWhatsapps { get; set; }

    public virtual DbSet<TblCarrera> TblCarreras { get; set; }

    public virtual DbSet<TblEstudiante> TblEstudiantes { get; set; }

    public virtual DbSet<TblProducto> TblProductos { get; set; }

    public virtual DbSet<TblUsuario> TblUsuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("name=UMGConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TbSolicitudWhatsapp>(entity =>
        {
            entity.HasKey(e => e.IdSolicitudWhatsapp).HasName("PK__Tb_Solic__90AE73B9128AAD55");

            entity.ToTable("Tb_Solicitud_Whatsapp");

            entity.Property(e => e.IdSolicitudWhatsapp).HasColumnName("Id_Solicitud_Whatsapp");
            entity.Property(e => e.Cliente)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.Mensaje)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.UsuarioId).HasColumnName("Usuario_Id");
        });

        modelBuilder.Entity<TblCarrera>(entity =>
        {
            entity.HasKey(e => e.IdCarrera).HasName("PK__Tbl_Carr__45CC548816449301");

            entity.ToTable("Tbl_Carrera");

            entity.Property(e => e.IdCarrera).HasColumnName("Id_Carrera");
            entity.Property(e => e.NombreCarrera)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Nombre_Carrera");
        });

        modelBuilder.Entity<TblEstudiante>(entity =>
        {
            entity.HasKey(e => e.IdEstudiante).HasName("PK__Tbl_Estu__A85859D25FC99850");

            entity.ToTable("Tbl_Estudiante");

            entity.Property(e => e.IdEstudiante).HasColumnName("Id_Estudiante");
            entity.Property(e => e.ApellidoEstudiante)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("Apellido_Estudiante");
            entity.Property(e => e.IdCarrera).HasColumnName("Id_Carrera");
            entity.Property(e => e.NombreEstudiante)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Nombre_Estudiante");

            entity.HasOne(d => d.IdCarreraNavigation).WithMany(p => p.TblEstudiantes)
                .HasForeignKey(d => d.IdCarrera)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CARRERA_ESTUDIANTE");
        });

        modelBuilder.Entity<TblProducto>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PK__Tbl_Prod__2085A9CF7DDF1081");

            entity.ToTable("Tbl_Producto");

            entity.Property(e => e.IdProducto).HasColumnName("Id_Producto");
            entity.Property(e => e.Nombre)
                .HasMaxLength(75)
                .IsUnicode(false);
            entity.Property(e => e.Precio).HasColumnType("decimal(12, 2)");
        });

        modelBuilder.Entity<TblUsuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Tbl_Usua__63C76BE25881D2CD");

            entity.ToTable("Tbl_Usuario");

            entity.HasIndex(e => new { e.Usuario, e.Clave }, "UQ_USUARIO_CLAVE").IsUnique();

            entity.Property(e => e.IdUsuario).HasColumnName("Id_Usuario");
            entity.Property(e => e.ApellidosUsuario)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Apellidos_Usuario");
            entity.Property(e => e.Clave)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.NombresUsuario)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Nombres_Usuario");
            entity.Property(e => e.Usuario)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
