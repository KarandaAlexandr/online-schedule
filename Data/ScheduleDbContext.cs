using BlazorApp.Models; // <-- СМЕНИ, если Models в другом namespace
using Microsoft.EntityFrameworkCore;

namespace BlazorApp.Data; // <-- СМЕНИ под имя ТВОЕГО проекта

public class ScheduleDbContext : DbContext
{
    public ScheduleDbContext(DbContextOptions<ScheduleDbContext> options)
        : base(options)
    {
    }

    public DbSet<Event> Events => Set<Event>();
}
