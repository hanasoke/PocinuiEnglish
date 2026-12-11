using Microsoft.EntityFrameworkCore;
using PocinuiEnglish.Models;

namespace PocinuiEnglish.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }

        public DbSet<Pendaftaran> PendaftaranSiswa { get; set; }

    }

}
