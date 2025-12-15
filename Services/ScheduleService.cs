using Microsoft.EntityFrameworkCore;
using BlazorApp.Data;
using BlazorApp.Models;

namespace BlazorApp.Services;

public class ScheduleService
{
    private readonly ScheduleDbContext _db;

    public ScheduleService(ScheduleDbContext db)
    {
        _db = db;
    }

    public async Task<List<Event>> GetAllAsync()
    {
        return await _db.Events
            .OrderBy(e => e.Start)
            .ToListAsync();
    }

    public async Task<Event?> GetByIdAsync(Guid id)
    {
        return await _db.Events.FindAsync(id);
    }

    public async Task AddAsync(Event ev)
    {
        _db.Events.Add(ev);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Event ev)
    {
        _db.Events.Update(ev);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var ev = await _db.Events.FindAsync(id);
        if (ev != null)
        {
            _db.Events.Remove(ev);
            await _db.SaveChangesAsync();
        }
    }
}
