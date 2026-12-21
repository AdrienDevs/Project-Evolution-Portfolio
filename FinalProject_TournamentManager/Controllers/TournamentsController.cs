using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


[ApiController]
[Route("api/tournaments")]
[Authorize]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]

public class TournamentsController : ControllerBase
{
    private readonly TournamentService _tournaments;

    public TournamentsController(TournamentService tournaments)
    {
        _tournaments = tournaments;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<TournamentSummaryDto>), StatusCodes.Status200OK)]
    public IActionResult GetAll()
    {
        var list = _tournaments.GetMyTournaments().Select(Mapper.ToSummary).ToList();
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TournamentDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        return Ok(Mapper.ToDetails(_tournaments.GetMyTournament(id)));
    }

    [HttpPost]
    [ProducesResponseType(typeof(TournamentDetailsDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Create([FromBody] CreateTournamentDto dto)
    {
        var tournament = _tournaments.CreateTournament(dto.Name, dto.Sport ?? "");
        return CreatedAtAction(nameof(GetById), new { id = tournament.Id }, Mapper.ToDetails(tournament));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Update(int id, [FromBody] UpdateTournamentDto dto)
    {
        _tournaments.UpdateTournament(id, dto.Name, dto.Sport ?? "");
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        _tournaments.DeleteTournament(id);
        return NoContent();
    }

    [HttpPost("{id:int}/teams")]
    [ProducesResponseType(typeof(TeamDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult AddTeam(int id, [FromBody] CreateTeamDto dto)
    {
        var team = _tournaments.AddTeam(id, dto.Name);
        return CreatedAtAction(nameof(GetById), new { id }, Mapper.ToTeamDto(team));
    }

    [HttpDelete("{id:int}/teams/{name}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeleteTeam(int id, string name)
    {
        if (!_tournaments.DeleteTeam(id, name))
            throw new NotFoundException("Team not found.");
        return NoContent();
    }

    [HttpPost("{id:int}/matches")]
    [ProducesResponseType(typeof(MatchDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult RecordMatch(int id, [FromBody] CreateMatchDto dto)
    {
        var match = _tournaments.RecordMatch(id, dto.HomeTeam, dto.AwayTeam,
                                             dto.HomeScore!.Value, dto.AwayScore!.Value);
        var tournament = _tournaments.GetMyTournament(id);
        return CreatedAtAction(nameof(GetById), new { id }, Mapper.ToMatchDto(tournament, match));
    }

    [HttpGet("{id:int}/standings")]
    [ProducesResponseType(typeof(List<StandingDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetStandings(int id)
    {
        return Ok(Mapper.ToStandingDtos(_tournaments.GetStandings(id)));
    }
}