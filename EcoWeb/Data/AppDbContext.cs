using System;
using System.Data.Common;
using EcoWeb.Features.User;
using Microsoft.EntityFrameworkCore;

namespace EcoWeb.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }
    public DbSet<User> Users { get; set; }

}
