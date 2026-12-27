using System;
using System.Collections.Generic;
using FinanceTrack.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceTrack.Data;

public partial class FinanceTrackContext : DbContext
{
    public FinanceTrackContext(DbContextOptions<FinanceTrackContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<Transaco> Transacoes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.CategoriaId).HasName("PK__Categori__F353C1C5EF9D0D95");

            entity.Property(e => e.CategoriaId).HasColumnName("CategoriaID");
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Transaco>(entity =>
        {
            entity.HasKey(e => e.TransacaoId).HasName("PK__Transaco__5582351012868F01");

            entity.Property(e => e.TransacaoId).HasColumnName("TransacaoID");
            entity.Property(e => e.CategoriaId).HasColumnName("CategoriaID");
            entity.Property(e => e.Descricao)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Valor).HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.Categoria).WithMany(p => p.Transacos)
                .HasForeignKey(d => d.CategoriaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transacoes_Categorias");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
