using System.Collections.Generic;

namespace Api.Web.DTOs
{
    public record CursoListaDto(Guid Id, string Nome, int CargaHoraria);
    public record AulaDto(Guid Id, string Titulo, string? MaterialUrl);
    public record CursoDetalheDto(Guid Id, string Nome, string Descricao, int CargaHoraria, List<AulaDto> Aulas);
}

