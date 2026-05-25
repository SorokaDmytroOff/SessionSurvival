using MediatR;
using SessionSurvival.Application.Common.Interfaces;
using SessionSurvival.Domain.Entities;

namespace SessionSurvival.Application.Students.Commands.CreateStudent;

public sealed class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateStudentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
    {
        int startingSleep = request.Role.ToLower() == "прокрастинатор" ? 6 : 10;
        int startingMana = request.Role.ToLower() == "відмінник" ? 4 : 3;

        var student = Student.Create(request.Name, request.Role, startingSleep, startingMana);

        _context.Students.Add(student);
        await _context.SaveChangesAsync(cancellationToken);

        return student.Id;
    }
}