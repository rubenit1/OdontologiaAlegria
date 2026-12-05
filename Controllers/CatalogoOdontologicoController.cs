using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DTOs.CatalogoOdontologico;

[ApiController]
[Route("api/catalogos-odontologicos")]
[Authorize]
public sealed class CatalogoOdontologicoController : ControllerBase
{
    private readonly CatalogoOdontologicoRepo _repo;

    public CatalogoOdontologicoController(CatalogoOdontologicoRepo repo)
    {
        _repo = repo;
    }

    // GET /api/catalogos-odontologicos/todos
    [HttpGet("todos")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CatalogosOdontologicosDto))]
    public async Task<ActionResult<CatalogosOdontologicosDto>> GetTodos()
    {
        var catalogos = await _repo.ObtenerTodosCatalogosAsync();
        return Ok(catalogos);
    }

    // GET /api/catalogos-odontologicos/vitalidad-dental
    [HttpGet("vitalidad-dental")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<CatalogoSimpleDto>))]
    public async Task<ActionResult<IEnumerable<CatalogoSimpleDto>>> GetVitalidadDental()
    {
        var catalogo = await _repo.ListarVitalidadDentalAsync();
        return Ok(catalogo);
    }

    // GET /api/catalogos-odontologicos/nivel-caries
    [HttpGet("nivel-caries")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<CatalogoSimpleDto>))]
    public async Task<ActionResult<IEnumerable<CatalogoSimpleDto>>> GetNivelCaries()
    {
        var catalogo = await _repo.ListarNivelCariesAsync();
        return Ok(catalogo);
    }

    // GET /api/catalogos-odontologicos/superficie-dental
    [HttpGet("superficie-dental")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<CatalogoSimpleDto>))]
    public async Task<ActionResult<IEnumerable<CatalogoSimpleDto>>> GetSuperficieDental()
    {
        var catalogo = await _repo.ListarSuperficieDentalAsync();
        return Ok(catalogo);
    }

    // GET /api/catalogos-odontologicos/tipo-infeccion
    [HttpGet("tipo-infeccion")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<CatalogoSimpleDto>))]
    public async Task<ActionResult<IEnumerable<CatalogoSimpleDto>>> GetTipoInfeccion()
    {
        var catalogo = await _repo.ListarTipoInfeccionAsync();
        return Ok(catalogo);
    }

    // GET /api/catalogos-odontologicos/tipo-mordida
    [HttpGet("tipo-mordida")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<CatalogoSimpleDto>))]
    public async Task<ActionResult<IEnumerable<CatalogoSimpleDto>>> GetTipoMordida()
    {
        var catalogo = await _repo.ListarTipoMordidaAsync();
        return Ok(catalogo);
    }

    // GET /api/catalogos-odontologicos/estudios-complementarios
    // Catálogo clínico de solo lectura para la exploración (P19): basta [Authorize], como los demás.
    [HttpGet("estudios-complementarios")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<EstudioComplementarioDto>))]
    public async Task<ActionResult<IEnumerable<EstudioComplementarioDto>>> GetEstudiosComplementarios()
    {
        var catalogo = await _repo.ListarEstudiosComplementariosAsync();
        return Ok(catalogo);
    }

    // GET /api/catalogos-odontologicos/tipo-radiografia
    [HttpGet("tipo-radiografia")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<CatalogoSimpleDto>))]
    public async Task<ActionResult<IEnumerable<CatalogoSimpleDto>>> GetTipoRadiografia()
    {
        var catalogo = await _repo.ListarTipoRadiografiaAsync();
        return Ok(catalogo);
    }

    // GET /api/catalogos-odontologicos/tratamiento-catalogo
    [HttpGet("tratamiento-catalogo")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<TratamientoCatalogoDto>))]
    public async Task<ActionResult<IEnumerable<TratamientoCatalogoDto>>> GetTratamientoCatalogo()
    {
        var catalogo = await _repo.ListarTratamientoCatalogoAsync();
        return Ok(catalogo);
    }

    // GET /api/catalogos-odontologicos/tratamiento-catalogo/{id}
    [HttpGet("tratamiento-catalogo/{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TratamientoCatalogoDto))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TratamientoCatalogoDto>> GetTratamientoCatalogo(int id)
    {
        var tratamiento = await _repo.ObtenerTratamientoCatalogoAsync(id);

        if (tratamiento is null)
        {
            return NotFound($"Tratamiento con ID {id} no encontrado.");
        }

        return Ok(tratamiento);
    }
}