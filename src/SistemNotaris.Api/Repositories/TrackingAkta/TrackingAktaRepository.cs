using Microsoft.EntityFrameworkCore;
using SistemNotaris.Api.Contracts.TrackingAkta;
using SistemNotaris.Api.Entities;

namespace SistemNotaris.Api.Repositories.TrackingAKta;

internal sealed class TrackingAktaRepository : Repository<TrackingAkta,Guid>,ITrackingAktaRepository
{
    public TrackingAktaRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<List<TrackingAktaResponse>> GetAllTrackingAsync()
    {
        var query = DbContext.TrackingAkta
            .Join(
                DbContext.Akta,
                tracking => tracking.AktaId,
                akta => akta.Id,
                (tracking, akta) => new { Tracking = tracking, Akta = akta }
            )
            .Join(
                DbContext.Karyawan,
                combined => combined.Tracking.KaryawanId,
                karyawan => karyawan.Id,
                (combined, karyawan) => new { combined.Tracking, combined.Akta, Karyawan = karyawan }
                )
            .Join(
                DbContext.Clients,
                combined => combined.Akta.Nik,
                client => client.Id,
                (combined, client) => new TrackingAktaResponse
                {
                    Id = combined.Tracking.Id,
                    NamaKaryawan = combined.Karyawan.Nama,
                    NamaAkta = combined.Akta.JenisAkta,
                    NamaClient = client.Nama,
                    Status = combined.Tracking.Status.ToString(),
                    DeskripsiPengerjaan = combined.Tracking.TugasSekarang,
                    createdAt = combined.Tracking.CreatedAt
                    
                }
            );
        return await query.ToListAsync();
    }

    public async Task<TrackingAktaResponse?> GetDetailTrackingAsync(Guid id)
    {
        var query = DbContext.TrackingAkta
            .Join(
                DbContext.Akta,
                tracking => tracking.AktaId,
                akta => akta.Id,
                (tracking, akta) => new { Tracking = tracking, Akta = akta }
            )
            .Join(
                DbContext.Karyawan,
                combined => combined.Tracking.KaryawanId,
                karyawan => karyawan.Id,
                (combined, karyawan) => new { combined.Tracking, combined.Akta, Karyawan = karyawan }
            )
            .Join(
                DbContext.Clients,
                combined => combined.Akta.Nik,
                client => client.Id,
                (combined, client) => new TrackingAktaResponse
                {
                    Id = combined.Tracking.Id,
                    NamaKaryawan = combined.Karyawan.Nama,
                    NamaAkta = combined.Akta.JenisAkta,
                    NamaClient = client.Nama,
                    Status = combined.Tracking.Status.ToString(),
                    DeskripsiPengerjaan = combined.Tracking.TugasSekarang,
                    createdAt = combined.Tracking.CreatedAt
                    
                }
            ).Where(t => t.Id == id);
        return await query.FirstOrDefaultAsync();
    }
}