using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace parku.Models;

public partial class ParkuContext : DbContext
{
    public ParkuContext()
    {
    }

    public ParkuContext(DbContextOptions<ParkuContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CeldaParqueo> CeldaParqueos { get; set; }

    public virtual DbSet<Celdum> Celda { get; set; }

    public virtual DbSet<IngresoSalidum> IngresoSalida { get; set; }

    public virtual DbSet<Parqueadero> Parqueaderos { get; set; }

    public virtual DbSet<Permiso> Permisos { get; set; }

    public virtual DbSet<PermisoRol> PermisoRols { get; set; }

    public virtual DbSet<Pqr> Pqrs { get; set; }

    public virtual DbSet<Reserva> Reservas { get; set; }

    public virtual DbSet<Rol> Rols { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Vehiculo> Vehiculos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CeldaParqueo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__celda_pa__3213E83FC0C48DB6");

            entity.ToTable("celda_parqueo");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Celda).HasColumnName("celda");
            entity.Property(e => e.Vehiculo).HasColumnName("vehiculo");

            entity.HasOne(d => d.CeldaNavigation).WithMany(p => p.CeldaParqueos)
                .HasForeignKey(d => d.Celda)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__celda_par__celda__7E37BEF6");

            entity.HasOne(d => d.VehiculoNavigation).WithMany(p => p.CeldaParqueos)
                .HasForeignKey(d => d.Vehiculo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__celda_par__vehic__7D439ABD");
        });

        modelBuilder.Entity<Celdum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__celda__3213E83F05F516B2");

            entity.ToTable("celda");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.Parqueadero).HasColumnName("parqueadero");

            entity.HasOne(d => d.ParqueaderoNavigation).WithMany(p => p.Celda)
                .HasForeignKey(d => d.Parqueadero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__celda__parqueade__74AE54BC");
        });

        modelBuilder.Entity<IngresoSalidum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ingreso___3213E83FC1908521");

            entity.ToTable("ingreso_salida");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Celda).HasColumnName("celda");
            entity.Property(e => e.FechaHora)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("fecha_hora");
            entity.Property(e => e.Tipo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("tipo");
            entity.Property(e => e.Vehiculo).HasColumnName("vehiculo");

            entity.HasOne(d => d.CeldaNavigation).WithMany(p => p.IngresoSalida)
                .HasForeignKey(d => d.Celda)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ingreso_s__celda__03F0984C");

            entity.HasOne(d => d.VehiculoNavigation).WithMany(p => p.IngresoSalida)
                .HasForeignKey(d => d.Vehiculo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ingreso_s__vehic__02FC7413");
        });

        modelBuilder.Entity<Parqueadero>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__parquead__3213E83F333D4B49");

            entity.ToTable("parqueadero");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Permiso>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__permiso__3213E83F1F8E2F85");

            entity.ToTable("permiso");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<PermisoRol>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__permiso___3213E83FF9EDC25A");

            entity.ToTable("permiso_rol");

            entity.HasIndex(e => new { e.Rol, e.Permiso }, "UC_permiso_rol").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Permiso).HasColumnName("permiso");
            entity.Property(e => e.Rol).HasColumnName("rol");

            entity.HasOne(d => d.PermisoNavigation).WithMany(p => p.PermisoRols)
                .HasForeignKey(d => d.Permiso)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__permiso_r__permi__628FA481");

            entity.HasOne(d => d.RolNavigation).WithMany(p => p.PermisoRols)
                .HasForeignKey(d => d.Rol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__permiso_rol__rol__619B8048");
        });

        modelBuilder.Entity<Pqr>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__pqrs__3213E83F62451295");

            entity.ToTable("pqrs");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasDefaultValue((byte)0)
                .HasColumnName("estado");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.Usuario).HasColumnName("usuario");

            entity.HasOne(d => d.UsuarioNavigation).WithMany(p => p.Pqrs)
                .HasForeignKey(d => d.Usuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__pqrs__usuario__6E01572D");
        });

        modelBuilder.Entity<Reserva>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__reserva__3213E83F0C777BFC");

            entity.ToTable("reserva");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Celda).HasColumnName("celda");
            entity.Property(e => e.Estado)
                .HasDefaultValue((byte)0)
                .HasColumnName("estado");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.FechaHoraReserva)
                .HasColumnType("datetime")
                .HasColumnName("fecha_hora_reserva");
            entity.Property(e => e.Vehiculo).HasColumnName("vehiculo");

            entity.HasOne(d => d.CeldaNavigation).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.Celda)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__reserva__celda__7A672E12");

            entity.HasOne(d => d.VehiculoNavigation).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.Vehiculo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__reserva__vehicul__797309D9");
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__rol__3213E83F90EFC9BF");

            entity.ToTable("rol");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__usuario__3213E83FD2AED266");

            entity.ToTable("usuario");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.Rol).HasColumnName("rol");

            entity.HasOne(d => d.RolNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.Rol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__usuario__rol__656C112C");
        });

        modelBuilder.Entity<Vehiculo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__vehiculo__3213E83FE23AFC75");

            entity.ToTable("vehiculo");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Conductor).HasColumnName("conductor");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            entity.Property(e => e.Marca)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("marca");
            entity.Property(e => e.Placa)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("placa");
            entity.Property(e => e.Tipo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("tipo");

            entity.HasOne(d => d.ConductorNavigation).WithMany(p => p.Vehiculos)
                .HasForeignKey(d => d.Conductor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__vehiculo__conduc__693CA210");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
