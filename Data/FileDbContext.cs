using Microsoft.EntityFrameworkCore;
using upload_download_file.Model;

namespace upload_download_file.Data
{
    public class FileDbContext: DbContext
    {
        public FileDbContext(DbContextOptions<FileDbContext> options) : base(options)
        {

        }
        public DbSet<User> Users { get; set; }
    }
}
