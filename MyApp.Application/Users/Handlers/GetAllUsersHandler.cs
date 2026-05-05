using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Users.DTOs;
using MyApp.Application.Users.Queries;
using MyApp.Infrastructure.Data;

namespace MyApp.Application.Users.Handlers;

public class GetAllUsersHandler
    : IRequestHandler<GetAllUsersQuery, List<UserResponseDto>>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public GetAllUsersHandler(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<UserResponseDto>> Handle(
        GetAllUsersQuery request,
        CancellationToken cancellationToken)
    {
        var users = await _context.Users
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<UserResponseDto>>(users);
    }
}