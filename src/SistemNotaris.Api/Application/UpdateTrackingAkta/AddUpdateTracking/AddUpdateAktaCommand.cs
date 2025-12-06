using SistemNotaris.Api.Abstraction.Messaging;

namespace SistemNotaris.Api.Application.UpdateTrackingAkta.AddUpdateTracking;

public record AddUpdateAktaCommand(
    Guid IdTrackingAkta, 
    Guid IdKaryawan,
    string Keterangan,
    string Status
    
    ) : ICommand<Guid>;