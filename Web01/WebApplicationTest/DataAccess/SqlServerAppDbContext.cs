using Microsoft.EntityFrameworkCore;

namespace WebApplicationTest.DataAccess;

public class SqlServerAppDbContext(DbContextOptions<SqlServerAppDbContext> options) : AppDbContext(options);
