namespace Rebloom.Api.Dtos;

/// <summary>Reserva de un lote (contrato, "Operación del lote").</summary>
public record ReservaDto(Guid Id, Guid LoteId, string Estado, DateTime CreadaEn, DateTime ExpiraEn);
