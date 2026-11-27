using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Persistence;

public sealed class EyeCampDbContext(DbContextOptions<EyeCampDbContext> options)
    : DbContext(options) { }
