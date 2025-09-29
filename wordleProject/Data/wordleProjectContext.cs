using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using wordleProject.Models;

namespace wordleProject.Data
{
    public class wordleProjectContext : DbContext
    {
        internal object word;

        public wordleProjectContext (DbContextOptions<wordleProjectContext> options)
            : base(options)
        {
        }

        public DbSet<wordleProject.Models.Wordlemodel> Wordlemodel { get; set; } = default!;
    }
}
