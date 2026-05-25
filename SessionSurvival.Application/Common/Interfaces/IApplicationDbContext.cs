using Microsoft.EntityFrameworkCore;
using SessionSurvival.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SessionSurvival.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Student> Students { get; }
    DbSet<Card> Cards { get; }
    DbSet<Enemy> Enemies { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}