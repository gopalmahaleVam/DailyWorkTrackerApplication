using MediatR;
using MyApp.Application.Users.DTOs;

namespace MyApp.Application.Users.Queries;

public record GetUserByIdQuery(int Id) : IRequest<UserResponseDto?>;
