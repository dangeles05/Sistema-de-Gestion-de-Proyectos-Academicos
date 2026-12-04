using Microsoft.EntityFrameworkCore;
using SistemaBusqueda.Models;

namespace SistemaBusqueda.Data
{
    public class SGPAContext : DbContext
    {
        public SGPAContext(DbContextOptions<SGPAContext> options)
            : base(options)
        {
        }

        public DbSet<Documento> Documentos { get; set; }
        public DbSet<Proyecto> Proyectos { get; set; }
        public DbSet<ProyectoIntegrante> ProyectoIntegrantes { get; set; }
        public DbSet<Linvestigacion> LineasInvestigacion { get; set; }
        public DbSet<Linintegrante> LineaIntegrantes { get; set; }
        public DbSet<Informe> Informes { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // -----------------------------
            // DOCUMENTOS
            // -----------------------------

            modelBuilder.Entity<Documento>()
                .ToTable("Documentos");

            // -----------------------------
            // PROYECTOS
            // -----------------------------

            modelBuilder.Entity<Proyecto>()
                .ToTable("Proyectos");

            modelBuilder.Entity<Proyecto>()
                .HasOne<Documento>()
                .WithOne()
                .HasForeignKey<Proyecto>(p => p.DocumentoId)
                .OnDelete(DeleteBehavior.Restrict);

            // -----------------------------
            // PROYECTO INTEGRANTES
            // -----------------------------

            modelBuilder.Entity<ProyectoIntegrante>()
                .ToTable("ProyectoIntegrantes");

            modelBuilder.Entity<ProyectoIntegrante>()
                .HasOne<Proyecto>()
                .WithMany()
                .HasForeignKey(pi => pi.ProyectoId)
                .OnDelete(DeleteBehavior.Cascade);

            // -----------------------------
            // LINEAS DE INVESTIGACIÓN
            // -----------------------------

            modelBuilder.Entity<Linvestigacion>()
                .ToTable("LineasInvestigacion");

            modelBuilder.Entity<Linvestigacion>()
                .HasOne<Documento>()
                .WithOne()
                .HasForeignKey<Linvestigacion>(l => l.DocumentoId)
                .OnDelete(DeleteBehavior.Restrict);

            // -----------------------------
            // LINEA INTEGRANTES
            // -----------------------------

            modelBuilder.Entity<Linintegrante>()
                .ToTable("LineaIntegrantes");

            modelBuilder.Entity<Linintegrante>()
                .HasOne<Linvestigacion>()
                .WithMany()
                .HasForeignKey(li => li.LineaInvestigacionId)
                .OnDelete(DeleteBehavior.Cascade);

            // -----------------------------
            // INFORMES
            // -----------------------------

            modelBuilder.Entity<Informe>()
                .ToTable("Informes");

            modelBuilder.Entity<Informe>()
                .HasOne<Documento>()
                .WithOne()
                .HasForeignKey<Informe>(i => i.DocumentoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}