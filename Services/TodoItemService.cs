
namespace gRPC_Demo.Services;
using gRPC_Demo.Protos;
using Grpc.Core;
using System.Threading.Tasks;
using gRPC_Demo.Entities;
using Google.Protobuf.WellKnownTypes;
using Microsoft.EntityFrameworkCore;

public class TodoItemService(AppDbContext db) : TodoService.TodoServiceBase
{
    public override async Task<TodoItem> CreateTodo(CreateTodoRequest request, ServerCallContext context)
    {
        var item = new Item
        {
            Name = request.Title,
            Description = request.Description,
        };

        db.Items.Add(item);
        await db.SaveChangesAsync();

        return new TodoItem
        {
            Id = item.Id,
            Title = item.Name,
            Description = item.Description,
        };
    }

    public override async Task<TodoItem> GetTodo(TodoId request, ServerCallContext context)
    {
        var item = await db.Items.FindAsync(request.Id);
        if (item == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Item not found"));
        }

        return new TodoItem
        {
            Id = item.Id,
            Title = item.Name,
            Description = item.Description,
        };
    }

    public override async Task<Empty> DeleteTodo(TodoId request, ServerCallContext context)
    {
        var item = await db.Items.FindAsync(request.Id);

        if (item == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Item not found"));
        }

        db.Items.Remove(item);
        await db.SaveChangesAsync();

        return new Empty();
    }

    public override async Task<TodoItem> UpdateTodo(UpdateTodoRequest request, ServerCallContext context)
    {
        var item = await db.Items.FindAsync(request.Id);

        if (item == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Item not found"));
        }

        item.Name = request.Title;
        item.Description = request.Description;

        await db.SaveChangesAsync();

        return new TodoItem
        {
            Id = item.Id,
            Title = item.Name,
            Description = item.Description,
        };
    }

    public override async Task<GetAllTodosResponse> GetAllTodos(Empty request, ServerCallContext context)
    {
        var items = await db.Items.ToListAsync();
        var response = new GetAllTodosResponse();

        response.Todos.AddRange(items.Select(item => new TodoItem
        {
            Id = item.Id,
            Title = item.Name,
            Description = item.Description,
        }));

        return response;
    }

}
