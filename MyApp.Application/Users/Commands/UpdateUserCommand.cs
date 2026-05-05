using MediatR;
using MyApp.Application.Users.DTOs;

namespace MyApp.Application.Users.Commands;

public record UpdateUserCommand(int Id, UpdateUserDto Dto) : IRequest<bool>;