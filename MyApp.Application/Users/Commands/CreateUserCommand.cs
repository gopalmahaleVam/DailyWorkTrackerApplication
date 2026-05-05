using MediatR;
using MyApp.Application.Users.DTOs;

namespace MyApp.Application.Users.Commands;

public record CreateUserCommand(CreateUserDto Dto) : IRequest<int>;