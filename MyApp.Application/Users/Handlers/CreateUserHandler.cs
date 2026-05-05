using AutoMapper;
using MediatR;
using MyApp.Application.Users.Commands;
using MyApp.Core.Entities;
using MyApp.Infrastructure.Data;

namespace MyApp.Application.Users.Handlers;

public class CreateUserHandler : IRequestHandler<CreateUserCommand, int>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public CreateUserHandler(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<int> Handle(
        CreateUserCommand request,
        CancellationToken cancellationToken)
    {
        var user = _mapper.Map<User>(request.Dto);

        // NOTE: Password hashing can be added later
        user.PasswordHash = request.Dto.Password;

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}