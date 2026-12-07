// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: AGPL-3.0-or-later

using Barium.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barium.Fakes
{
    public class FakeBariumContextFactory : IDesignTimeDbContextFactory<BariumContext>
    {
        public BariumContext CreateDbContext(string[] args)
        {
            DbContextOptionsBuilder<BariumContext> optionsBuilder = new();
            optionsBuilder
                .UseSqlite("Data Source=Database.sqlite3");

            return new(optionsBuilder.Options);
        }
    }
}
