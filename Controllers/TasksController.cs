using DevSimple.DTOs;
using DevSimple.Entities;
using DevSimple.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DevSimple.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IProjectRepository _projectRepository;
        private readonly IUserRepository _userRepository;

        public TasksController(
            ITaskRepository taskRepository,
            IProjectRepository projectRepository,
            IUserRepository userRepository)
        {
            _taskRepository = taskRepository;
            _projectRepository = projectRepository;
            _userRepository = userRepository;
        }

        [HttpPost]
        public async Task<ActionResult<TaskDto>> CreateTask([FromBody] CreateTaskDto createDto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            // Verificar se o projeto existe e pertence ao usuário
            var project = await _projectRepository.GetByIdAsync(createDto.ProjectId);
            if (project == null || project.UserId != userId)
                return BadRequest(new { message = "Projeto inválido" });

            // Verificar se o usuário atribuído existe (se informado)
            if (createDto.AssignedToId.HasValue)
            {
                var assignedUser = await _userRepository.GetByIdAsync(createDto.AssignedToId.Value);
                if (assignedUser == null)
                    return BadRequest(new { message = "Usuário atribuído não encontrado" });
            }

            var task = new TaskItem
            {
                Title = createDto.Title,
                Description = createDto.Description,
                Status = "Pending",
                Priority = createDto.Priority,
                DueDate = createDto.DueDate,
                ProjectId = createDto.ProjectId,
                AssignedToId = createDto.AssignedToId,
                CreatedAt = DateTime.UtcNow
            };

            await _taskRepository.AddAsync(task);
            await _taskRepository.SaveChangesAsync();

            var taskDto = await GetTaskDto(task.Id);
            return Ok(taskDto);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskDto>>> GetAllTasks([FromQuery] int? projectId)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            IEnumerable<TaskItem> tasks;

            if (projectId.HasValue)
            {
                // Verificar se o projeto pertence ao usuário
                var project = await _projectRepository.GetByIdAsync(projectId.Value);
                if (project == null || project.UserId != userId)
                    return BadRequest(new { message = "Projeto inválido" });

                tasks = await _taskRepository.GetTasksByProjectIdAsync(projectId.Value);
            }
            else
            {
                tasks = await _taskRepository.GetTasksByUserIdAsync(userId);
            }

            var taskDtos = new List<TaskDto>();
            foreach (var task in tasks)
            {
                taskDtos.Add(new TaskDto
                {
                    Id = task.Id,
                    Title = task.Title,
                    Description = task.Description,
                    Status = task.Status,
                    Priority = task.Priority,
                    DueDate = task.DueDate,
                    ProjectId = task.ProjectId,
                    ProjectName = task.Project?.Name,
                    AssignedToId = task.AssignedToId,
                    AssignedToName = task.AssignedTo?.Name
                });
            }

            return Ok(taskDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskDto>> GetTaskById(int id)
        {
            var taskDto = await GetTaskDto(id);
            if (taskDto == null)
                return NotFound();

            // Verificar se o projeto pertence ao usuário
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var project = await _projectRepository.GetByIdAsync(taskDto.ProjectId);

            if (project == null || project.UserId != userId)
                return NotFound();

            return Ok(taskDto);
        }

        [HttpPut("{id}/status")]
        public async Task<ActionResult<TaskDto>> UpdateTaskStatus(int id, [FromBody] UpdateTaskStatusDto statusDto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var task = await _taskRepository.GetTaskWithDetailsAsync(id);

            if (task == null)
                return NotFound();

            // Verificar se o projeto pertence ao usuário
            if (task.Project == null || task.Project.UserId != userId)
                return NotFound();

            task.Status = statusDto.Status;
            task.UpdatedAt = DateTime.UtcNow;

            await _taskRepository.UpdateAsync(task);
            await _taskRepository.SaveChangesAsync();

            var taskDto = await GetTaskDto(id);
            return Ok(taskDto);
        }

        private async Task<TaskDto?> GetTaskDto(int id)
        {
            var task = await _taskRepository.GetTaskWithDetailsAsync(id);
            if (task == null)
                return null;

            return new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                Priority = task.Priority,
                DueDate = task.DueDate,
                ProjectId = task.ProjectId,
                ProjectName = task.Project?.Name,
                AssignedToId = task.AssignedToId,
                AssignedToName = task.AssignedTo?.Name
            };
        }
    }
}