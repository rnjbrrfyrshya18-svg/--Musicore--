using api.DTOs;
using api.Models;
using api.Settings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using MongoDB.Bson;
using MongoDB.Driver;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    #region Db and Token Settings
    private readonly IMongoCollection<AppUser> _collection;

    // constructor - dependency injections
    public AccountController(IMongoClient client, IMongoDbSettings dbSettings)
    {
        var dbName = client.GetDatabase(dbSettings.DatabaseName);
        _collection = dbName.GetCollection<AppUser>("users");
    }
    #endregion

    [HttpPost("register")]
    public async Task<ActionResult<LoggedInDto>> RegisterAsync(RegisterDto userInput, CancellationToken cancellationToken)
    {
        if (userInput.Password != userInput.ConfirmPassword)
        {
            return BadRequest("Password do not match!");
        }

        AppUser? user = await _collection.Find(doc => doc.Email == userInput.Email).FirstOrDefaultAsync(cancellationToken);

        if (user is not null)
        {
            return BadRequest("Email is alredy exist");
        }

        AppUser appUser = new AppUser
        (
            Id: null,
            UserName: userInput.UserName,
            Email: userInput.Email,
            Password: userInput.Password,
            ConfirmPassword: userInput.ConfirmPassword,
            Country: userInput.Country,
            DateOfBirth: userInput.DateOfBirth,
            Gender: userInput.Gender,
            Bio: "",
            FollowersCounts: 0,
            FollowingCounts: 0,
            RepositoryCount: 0,
            Instruments: []
        );

        await _collection.InsertOneAsync(appUser, null, cancellationToken);

        LoggedInDto loggedInDto = new LoggedInDto
        (
            Email: appUser.Email,
            UserName: appUser.UserName
        );

        return Ok(loggedInDto);
    }

    [HttpGet("get-all")]
    public async Task<ActionResult<MemberDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        List<AppUser> appUsers = await _collection.Find(new BsonDocument()).ToListAsync(cancellationToken);

        if (appUsers.Count == 0) return NoContent();

        List<MemberDto> memberDtos = [];

        foreach (AppUser appUser in appUsers)
        {
            MemberDto memberDto = new MemberDto
            (
                Name: appUser.UserName,
                Country: appUser.Country,
                Gender: appUser.Gender
            );

            memberDtos.Add(memberDto);
        }

        return Ok(memberDtos);
    }

    [HttpGet("get-by-name/{userName}")]
    public async Task<ActionResult<MemberDto>> GetByName(string userName, CancellationToken cancellationToken)
    {
        AppUser? appUser = await _collection.Find(doc => doc.UserName == userName).FirstOrDefaultAsync(cancellationToken);

        if (appUser is null)
        {
            return NotFound();
        }

        MemberDto memberDto = new MemberDto
        (
            Name: appUser.UserName,
            Country: appUser.Country,
            Gender: appUser.Gender
        );

        return Ok(memberDto);
    }
}