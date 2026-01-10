using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Framework;
using tasksApi.Enums;
using tasksApi.Models;

namespace tasksApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TasksController : ControllerBase
    {
        private static readonly Tasks[] _tasks = Enumerable.Range(1, 5).Select(index => new Tasks
        {
            Id = Guid.NewGuid().ToString(),
            Title = "Title " + index,
            Description = "Description " + index,
            Status = StatusEnum.Pending,
            CreatedAt = DateTimeOffset.UtcNow.AddDays(index == 0 ? index : (-index)),
            UpdatedAt = DateTimeOffset.UtcNow,
        })
            .ToArray();

        [HttpGet(Name = "Tasks")]
        public IEnumerable<Tasks> Get()
        {
            return _tasks;
        }

        [HttpPost(Name = "Tasks")]
        public IEnumerable<Tasks> Post([FromBody] Tasks body)
        {
            body.Status = StatusEnum.Pending;
            body.CreatedAt = DateTimeOffset.UtcNow;
            body.UpdatedAt = DateTimeOffset.UtcNow;
            return _tasks.Append(body);
        }

        [HttpPut(Name = "Tasks/{id}")]
        public IEnumerable<Tasks> Put(Guid id, [FromBody] Tasks body)
        {
            return _tasks;
        }

        [HttpDelete(Name = "Tasks/{id}")]
        public IEnumerable<Tasks> Delete(Guid id)
        {
            return _tasks;
        }
    }
}
