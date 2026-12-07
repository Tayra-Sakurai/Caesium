// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: AGPL-3.0-or-later

using Barium.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barium.Contexts
{
    public partial class BariumContext : DbContext
    {
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Note> Notes { get; set; }

        public BariumContext(DbContextOptions<BariumContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Subject>()
                .HasIndex(s => s.Name)
                .IsUnique();
            modelBuilder.Entity<Note>();
        }
    }
}
