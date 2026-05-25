using MediatR;
using System;

namespace SessionSurvival.Application.Students.Commands.CreateStudent;

public sealed record CreateStudentCommand(string Name, string Role) : IRequest<Guid>;