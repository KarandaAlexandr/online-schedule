using System.Text.Json;
using BlazorApp.Data;
using BlazorApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp.Services;

public class ScheduleImportExportService
{
    private readonly ScheduleDbContext _db;

    public ScheduleImportExportService(ScheduleDbContext db)
    {
        _db = db;
    }

    public async Task<string> ExportAsync()
    {
        

        var events = await _db.Events
            .OrderBy(e => e.Start)
            .ToListAsync();

        return JsonSerializer.Serialize(events, new JsonSerializerOptions
        {
            WriteIndented = true
        });
    }

    public async Task ImportAsync(string json, bool clearExisting = false)
    {
        var events = JsonSerializer.Deserialize<List<Event>>(json);

        if (events == null)
            return;

        if (clearExisting)
        {
            _db.Events.RemoveRange(_db.Events);
            await _db.SaveChangesAsync();
        }

        foreach (var ev in events)
        {
            // на случай, если ID из файла конфликтует
            ev.Id = Guid.NewGuid();
            _db.Events.Add(ev);
        }

        await _db.SaveChangesAsync();
    }
}
