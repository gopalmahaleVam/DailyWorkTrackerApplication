using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Users.Commands;
using MyApp.Infrastructure.Data;

namespace MyApp.Application.Users.Handlers;

public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, bool>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public UpdateUserHandler(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<bool> Handle(
        UpdateUserCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

        if (user == null)
            return false;

        // Map updated fields
        _mapper.Map(request.Dto, user);

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
