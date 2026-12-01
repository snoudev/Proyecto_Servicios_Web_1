using Microsoft.EntityFrameworkCore;
using Proyecto_Instituto_API.Models.Entities;

namespace Proyecto_Instituto_API.Data;

public class InstitutoDbContext(DbContextOptions<InstitutoDbContext> options) : DbContext(options)
{
    public DbSet<Alumno> Alumnos => Set<Alumno>();
    public DbSet<Carrera> Carreras => Set<Carrera>();
    public DbSet<Ciclo> Ciclos => Set<Ciclo>();
    public DbSet<Curso> Cursos => Set<Curso>();
    public DbSet<DetalleMalla> DetallesMalla => Set<DetalleMalla>();
    public DbSet<DetalleMatricula> DetallesMatricula => Set<DetalleMatricula>();
    public DbSet<MallaCurricular> MallasCurriculares => Set<MallaCurricular>();
    public DbSet<Matricula> Matriculas => Set<Matricula>();
    public DbSet<MedioPago> MediosPago => Set<MedioPago>();
    public DbSet<Modalidad> Modalidades => Set<Modalidad>();
    public DbSet<PagoMatricula> PagosMatricula => Set<PagoMatricula>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<TipoDocumento> TiposDocumento => Set<TipoDocumento>();
    public DbSet<Turno> Turnos => Set<Turno>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alumno>(e =>
        {
            e.HasKey(x => x.IdAlumno);
            e.ToTable("tb_alumno");

            e.HasIndex(x => new { x.IdTipoDocumento, x.Documento })
                .IsUnique()
                .HasDatabaseName("UQ_tb_alumno_documento");

            e.Property(x => x.IdAlumno).HasColumnName("id_alumno");
            e.Property(x => x.Apellidos).HasMaxLength(100).HasColumnName("apellidos");
            e.Property(x => x.Correo).HasMaxLength(120).HasColumnName("correo");
            e.Property(x => x.CreadoEn)
                .HasDefaultValueSql("CONVERT(DATE, SYSDATETIME())")
                .HasColumnName("creado_en");
            e.Property(x => x.Documento).HasMaxLength(25).HasColumnName("documento");
            e.Property(x => x.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            e.Property(x => x.IdTipoDocumento).HasColumnName("id_tipo_documento");
            e.Property(x => x.Nombres).HasMaxLength(100).HasColumnName("nombres");
            e.Property(x => x.Telefono).HasMaxLength(20).HasColumnName("telefono");

            e.HasOne(x => x.TipoDocumento)
                .WithMany(x => x.Alumnos)
                .HasForeignKey(x => x.IdTipoDocumento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_alumno_tipo_documento");
        });

        modelBuilder.Entity<Carrera>(e =>
        {
            e.HasKey(x => x.IdCarrera);
            e.ToTable("tb_carrera");

            e.HasIndex(x => x.Nombre)
                .IsUnique()
                .HasDatabaseName("UQ_tb_carrera_nombre");

            e.Property(x => x.IdCarrera).HasColumnName("id_carrera");
            e.Property(x => x.Descripcion).HasMaxLength(250).HasColumnName("descripcion");
            e.Property(x => x.Nombre).HasMaxLength(100).HasColumnName("nombre");
        });

        modelBuilder.Entity<Ciclo>(e =>
        {
            e.HasKey(x => x.IdCiclo);
            e.ToTable("tb_ciclo");

            e.HasIndex(x => x.NumeroCiclo)
                .IsUnique()
                .HasDatabaseName("UQ_tb_ciclo_numero");

            e.Property(x => x.IdCiclo).HasColumnName("id_ciclo");
            e.Property(x => x.DuracionMeses).HasColumnName("duracion_meses");
            e.Property(x => x.NumeroCiclo).HasColumnName("numero_ciclo");
        });

        modelBuilder.Entity<Curso>(e =>
        {
            e.HasKey(x => x.IdCurso);
            e.ToTable("tb_curso");

            e.Property(x => x.IdCurso).HasColumnName("id_curso");
            e.Property(x => x.Descripcion).HasMaxLength(250).HasColumnName("descripcion");
            e.Property(x => x.Nombre).HasMaxLength(120).HasColumnName("nombre");
            e.Property(x => x.PrecioBase)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("precio_base");
        });

        modelBuilder.Entity<DetalleMalla>(e =>
        {
            e.HasKey(x => x.IdDetalleMalla);
            e.ToTable("tb_detalle_malla");

            e.HasIndex(x => new { x.IdMalla, x.IdCurso })
                .IsUnique()
                .HasDatabaseName("UQ_tb_detalle_malla");

            e.Property(x => x.IdDetalleMalla).HasColumnName("id_detalle_malla");
            e.Property(x => x.IdCurso).HasColumnName("id_curso");
            e.Property(x => x.IdMalla).HasColumnName("id_malla");

            e.HasOne(x => x.Curso)
                .WithMany(x => x.DetallesMallas)
                .HasForeignKey(x => x.IdCurso)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_detalle_malla_curso");

            e.HasOne(x => x.MallaCurricular)
                .WithMany(x => x.DetallesMallas)
                .HasForeignKey(x => x.IdMalla)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_detalle_malla_malla");
        });

        modelBuilder.Entity<DetalleMatricula>(e =>
        {
            e.HasKey(x => x.IdDetalleMatricula);
            e.ToTable("tb_detalle_matricula");

            e.HasIndex(x => new { x.IdMatricula, x.IdCurso })
                .IsUnique()
                .HasDatabaseName("UQ_tb_detalle_matricula");

            e.Property(x => x.IdDetalleMatricula).HasColumnName("id_detalle_matricula");
            e.Property(x => x.IdCurso).HasColumnName("id_curso");
            e.Property(x => x.IdMatricula).HasColumnName("id_matricula");
            e.Property(x => x.PrecioAplicado)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("precio_aplicado");

            e.HasOne(x => x.Curso)
                .WithMany(x => x.DetallesMatriculas)
                .HasForeignKey(x => x.IdCurso)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_detalle_matricula_curso");

            e.HasOne(x => x.Matricula)
                .WithMany(x => x.DetallesMatriculas)
                .HasForeignKey(x => x.IdMatricula)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_detalle_matricula_matricula");
        });

        modelBuilder.Entity<MallaCurricular>(e =>
        {
            e.HasKey(x => x.IdMalla);
            e.ToTable("tb_malla_curricular");

            e.HasIndex(x => new { x.IdCarrera, x.IdCiclo })
                .IsUnique()
                .HasDatabaseName("UQ_tb_malla_carrera_ciclo");

            e.Property(x => x.IdMalla).HasColumnName("id_malla");
            e.Property(x => x.IdCarrera).HasColumnName("id_carrera");
            e.Property(x => x.IdCiclo).HasColumnName("id_ciclo");

            e.HasOne(x => x.Carrera)
                .WithMany(x => x.MallasCurriculares)
                .HasForeignKey(x => x.IdCarrera)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_malla_carrera");

            e.HasOne(x => x.Ciclo)
                .WithMany(x => x.MallasCurriculares)
                .HasForeignKey(x => x.IdCiclo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_malla_ciclo");
        });

        modelBuilder.Entity<Matricula>(e =>
        {
            e.HasKey(x => x.IdMatricula);
            e.ToTable("tb_matricula");

            e.HasIndex(x => x.IdPagoMatricula)
                .IsUnique()
                .HasDatabaseName("UQ_tb_matricula_pago");

            e.Property(x => x.IdMatricula).HasColumnName("id_matricula");
            e.Property(x => x.FechaMatricula)
                .HasDefaultValueSql("CONVERT(DATE, SYSDATETIME())")
                .HasColumnName("fecha_matricula");
            e.Property(x => x.IdAlumno).HasColumnName("id_alumno");
            e.Property(x => x.IdMalla).HasColumnName("id_malla");
            e.Property(x => x.IdModalidad).HasColumnName("id_modalidad");
            e.Property(x => x.IdPagoMatricula).HasColumnName("id_pago_matricula");
            e.Property(x => x.IdTurno).HasColumnName("id_turno");
            e.Property(x => x.IdUsuario).HasColumnName("id_usuario");
            e.Property(x => x.TotalCiclo)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("total_ciclo");

            e.HasOne(x => x.Alumno)
                .WithMany(x => x.Matriculas)
                .HasForeignKey(x => x.IdAlumno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_matricula_alumno");

            e.HasOne(x => x.MallaCurricular)
                .WithMany(x => x.Matriculas)
                .HasForeignKey(x => x.IdMalla)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_matricula_malla");

            e.HasOne(x => x.Modalidad)
                .WithMany(x => x.Matriculas)
                .HasForeignKey(x => x.IdModalidad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_matricula_modalidad");

            e.HasOne(x => x.Turno)
                .WithMany(x => x.Matriculas)
                .HasForeignKey(x => x.IdTurno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_matricula_turno");

            e.HasOne(x => x.Usuario)
                .WithMany(x => x.Matriculas)
                .HasForeignKey(x => x.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_matricula_usuario");

            e.HasOne(x => x.PagoMatricula)
                .WithMany(x => x.Matriculas)
                .HasPrincipalKey(x => new { x.IdPagoMatricula, x.IdAlumno })
                .HasForeignKey(x => new { x.IdPagoMatricula, x.IdAlumno })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_matricula_pago_alumno");
        });

        modelBuilder.Entity<MedioPago>(e =>
        {
            e.HasKey(x => x.IdMedioPago);
            e.ToTable("tb_medio_pago");

            e.HasIndex(x => x.Nombre)
                .IsUnique()
                .HasDatabaseName("UQ_tb_medio_pago_nombre");

            e.Property(x => x.IdMedioPago).HasColumnName("id_medio_pago");
            e.Property(x => x.Nombre).HasMaxLength(50).HasColumnName("nombre");
        });

        modelBuilder.Entity<Modalidad>(e =>
        {
            e.HasKey(x => x.IdModalidad);
            e.ToTable("tb_modalidad");

            e.HasIndex(x => x.Nombre)
                .IsUnique()
                .HasDatabaseName("UQ_tb_modalidad_nombre");

            e.Property(x => x.IdModalidad).HasColumnName("id_modalidad");
            e.Property(x => x.Nombre).HasMaxLength(40).HasColumnName("nombre");
        });

        modelBuilder.Entity<PagoMatricula>(e =>
        {
            e.HasKey(x => x.IdPagoMatricula);
            e.ToTable("tb_pago_matricula");

            e.Property(x => x.IdPagoMatricula).HasColumnName("id_pago_matricula");
            e.Property(x => x.FechaPago)
                .HasDefaultValueSql("SYSDATETIME()")
                .HasColumnName("fecha_pago");
            e.Property(x => x.IdAlumno).HasColumnName("id_alumno");
            e.Property(x => x.IdMedioPago).HasColumnName("id_medio_pago");
            e.Property(x => x.IdUsuario).HasColumnName("id_usuario");
            e.Property(x => x.Monto)
                .HasDefaultValue(200.00m)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("monto");

            e.HasOne(x => x.Alumno)
                .WithMany(x => x.PagosMatricula)
                .HasForeignKey(x => x.IdAlumno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_pago_matricula_alumno");

            e.HasOne(x => x.MedioPago)
                .WithMany(x => x.PagosMatriculas)
                .HasForeignKey(x => x.IdMedioPago)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_pago_matricula_medio");

            e.HasOne(x => x.Usuario)
                .WithMany(x => x.PagosMatricula)
                .HasForeignKey(x => x.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_pago_matricula_usuario");
        });

        modelBuilder.Entity<Rol>(e =>
        {
            e.HasKey(x => x.IdRol);
            e.ToTable("tb_rol");

            e.HasIndex(x => x.Nombre)
                .IsUnique()
                .HasDatabaseName("UQ_tb_rol_nombre");

            e.Property(x => x.IdRol).HasColumnName("id_rol");
            e.Property(x => x.Nombre).HasMaxLength(50).HasColumnName("nombre");
        });

        modelBuilder.Entity<TipoDocumento>(e =>
        {
            e.HasKey(x => x.IdTipoDocumento);
            e.ToTable("tb_tipo_documento");

            e.HasIndex(x => x.Nombre)
                .IsUnique()
                .HasDatabaseName("UQ_tb_tipo_documento_nombre");

            e.Property(x => x.IdTipoDocumento).HasColumnName("id_tipo_documento");
            e.Property(x => x.Nombre).HasMaxLength(50).HasColumnName("nombre");
        });

        modelBuilder.Entity<Turno>(e =>
        {
            e.HasKey(x => x.IdTurno);
            e.ToTable("tb_turno");

            e.HasIndex(x => x.Nombre)
                .IsUnique()
                .HasDatabaseName("UQ_tb_turno_nombre");

            e.Property(x => x.IdTurno).HasColumnName("id_turno");
            e.Property(x => x.Nombre).HasMaxLength(30).HasColumnName("nombre");
        });

        modelBuilder.Entity<Usuario>(e =>
        {
            e.HasKey(x => x.IdUsuario);
            e.ToTable("tb_usuario");

            e.HasIndex(x => x.Correo)
                .IsUnique()
                .HasDatabaseName("UQ_tb_usuario_correo");

            e.Property(x => x.IdUsuario).HasColumnName("id_usuario");
            e.Property(x => x.Correo).HasMaxLength(120).HasColumnName("correo");
            e.Property(x => x.CreadoEn)
                .HasDefaultValueSql("CONVERT(DATE, SYSDATETIME())")
                .HasColumnName("creado_en");
            e.Property(x => x.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            e.Property(x => x.IdRol).HasColumnName("id_rol");
            e.Property(x => x.NombreCompleto).HasMaxLength(120).HasColumnName("nombre_completo");
            e.Property(x => x.PasswordHash).HasMaxLength(255).HasColumnName("password_hash");

            e.HasOne(x => x.Rol)
                .WithMany(x => x.Usuarios)
                .HasForeignKey(x => x.IdRol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tb_usuario_rol");
        });
    }
}