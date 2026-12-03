using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UsersController : ControllerBase
{
    private const int DefaultPageSize = 50;
    private const int MaximumPageSize = 100;
    private static readonly SortedList<int, User> Users = new();
    private static readonly ReaderWriterLockSlim UsersLock = new();
    private static int _nextId;

    [HttpGet]
    public ActionResult<UserPage> GetAll(
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, MaximumPageSize)] int pageSize = DefaultPageSize)
    {
        UsersLock.EnterReadLock();
        try
        {
            var totalCount = Users.Count;
            var offset = (long)(page - 1) * pageSize;
            var startIndex = (int)Math.Min(offset, totalCount);
            var items = new List<User>(Math.Min(pageSize, totalCount - startIndex));

            for (var index = startIndex; index < startIndex + pageSize && index < totalCount; index++)
            {
                items.Add(Users.Values[index]);
            }

            return Ok(new UserPage
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Items = items
            });
        }
        finally
        {
            UsersLock.ExitReadLock();
        }
    }

    [HttpGet("{id:int}")]
    public ActionResult<User> GetById(int id)
    {
        UsersLock.EnterReadLock();
        try
        {
            return Users.TryGetValue(id, out var user) ? Ok(user) : NotFound();
        }
        finally
        {
            UsersLock.ExitReadLock();
        }
    }

    [HttpPost]
    public ActionResult<User> Create(UserRequest request)
    {
        UsersLock.EnterWriteLock();
        try
        {
            var user = new User
            {
                Id = ++_nextId,
                Name = request.Name.Trim(),
                Email = request.Email.Trim()
            };

            Users.Add(user.Id, user);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
        finally
        {
            UsersLock.ExitWriteLock();
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, UserRequest request)
    {
        UsersLock.EnterWriteLock();
        try
        {
            if (!Users.ContainsKey(id))
            {
                return NotFound();
            }

            Users[id] = new User
            {
                Id = id,
                Name = request.Name.Trim(),
                Email = request.Email.Trim()
            };

            return NoContent();
        }
        finally
        {
            UsersLock.ExitWriteLock();
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        UsersLock.EnterWriteLock();
        try
        {
            if (!Users.Remove(id))
            {
                return NotFound();
            }

            return NoContent();
        }
        finally
        {
            UsersLock.ExitWriteLock();
        }
    }
}

