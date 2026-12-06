namespace Rebloom.Api.Repositories;

/// <summary>Sumas y conteos que calcula <see cref="IImpactoRepository"/>; el servicio arma el DTO.</summary>
public record TotalesImpacto(
    int LotesPublicados,
    int LotesReservados,
    int LotesRecogidos,
    decimal KgPublicados,
    decimal KgRecogidos,
    decimal KgAceptados,
    decimal KgRechazados,
    decimal ValorReferencialBs,
    bool IncluyeDatosDemo
);
