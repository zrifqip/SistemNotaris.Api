using MediatR;
using SistemNotaris.Api.Application.Karyawan.AddKaryawan;
using SistemNotaris.Api.Application.Karyawan.GetKaryawan.GetKaryawanById;
using SistemNotaris.Api.Application.Karyawan.GetKaryawan.SearchKaryawan;
using SistemNotaris.Api.Application.Karyawan.UpdateKaryawan.UpdateKaryawanRecord;
using SistemNotaris.Api.Abstraction;
using SistemNotaris.Api.Contracts.Karyawan;
using SistemNotaris.Api.Entities;

namespace SistemNotaris.Api.Endpoint;

internal static class KaryawanEndpoint
{
    internal static void MapKaryawanEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/karyawan").WithTags("Karyawan");

        group.MapPost("/", async (CreateKaryawanCommand command,IMediator mediator) =>
        {
            var karyawanId = await mediator.Send(command);
            return karyawanId;
        });
        group.MapGet("/{id}", async (Guid id, IMediator mediator) =>
        {
            var karyawan = await mediator.Send(new GetKaryawanQuery(id));
            return karyawan;
        });
        group.MapGet("/", async (IMediator mediator) =>
        {
            var karyawans = await mediator.Send(new SearchKaryawanByNameQuery(null));
            return karyawans;
        });
        group.MapGet("/search", async (string name, IMediator mediator) =>
        {
            var karyawans = await mediator.Send(new SearchKaryawanByNameQuery(name));
            return karyawans;
        });
        group.MapPut("/{id}/AddRecord", async (Guid id,IMediator mediator) =>
        {
            var updatedKaryawanId = await mediator.Send(new UpdateRecordCommand(id));
            return updatedKaryawanId;
        });
    }
}