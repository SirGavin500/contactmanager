using isaiahwalkthrough.Models;
using Microsoft.EntityFrameworkCore;

namespace isaiahwalkthrough.Context;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options) {}

    public DbSet<Contact> Contact { get; set; }
    public DbSet<UserModel> Users { get; set; }
}