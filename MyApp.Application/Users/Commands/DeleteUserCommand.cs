using MediatR;

namespace MyApp.Application.Users.Commands;

public record DeleteUserCommand(int Id) : IRequest<bool>;
