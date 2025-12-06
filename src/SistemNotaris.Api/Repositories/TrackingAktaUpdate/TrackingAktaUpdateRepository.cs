using Microsoft.EntityFrameworkCore;
using SistemNotaris.Api.Contracts.UpdateTrackingAkta;
using SistemNotaris.Api.Entities;

namespace SistemNotaris.Api.Repositories.TrackingAktaUpdate;

internal sealed class TrackingAktaUpdateRepository : Repository<TrackingAktaUpdates, Guid>,ITrackingAktaUpdateRepository
{
    public TrackingAktaUpdateRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }
    public async Task<List<TrackingAktaUpdateResponse>> GetByTrackingIdAsync(Guid id)
    {
        var query = DbContext.TrackingAktaUpdates.Where(x => x.TrackingAktaId == id)
                .Join(
                    DbContext.Karyawan,
                    update => update.KaryawanId,
                    karyawan => karyawan.Id,
                    (update, karyawan) => new TrackingAktaUpdateResponse
                        {
                            Id = update.Id,
                            NamaKaryawan = karyawan.Nama,
                            Status = update.Status,
                            DeskripsiPengerjaan = update.DeskripsiPengerjaan,
                            createdAt = update.CreatedAt
                        }
                )
                .OrderByDescending(x => x.createdAt);
        return await query.ToListAsync();
    }
}