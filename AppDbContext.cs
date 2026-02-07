using System;
using gRPC_Demo.Entities;
using Microsoft.EntityFrameworkCore;

namespace gRPC_Demo;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Item> Items { get; set; }
}
