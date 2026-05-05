using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Users.DTOs;
using MyApp.Application.Users.Queries;
using MyApp.Infrastructure.Data;

namespace MyApp.Application.Users.Handlers;

public class GetUserByIdHandler
    : IRequestHandler<GetUserByIdQuery, UserResponseDto?>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public GetUserByIdHandler(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<UserResponseDto?> Handle(
        GetUserByIdQuery request,
        CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

        if (user == null)
            return null;

        return _mapper.Map<UserResponseDto>(user);
    }
}
