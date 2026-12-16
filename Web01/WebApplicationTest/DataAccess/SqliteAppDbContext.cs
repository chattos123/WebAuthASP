using Microsoft.EntityFrameworkCore;

namespace WebApplicationTest.DataAccess;

public class SqliteAppDbContext(DbContextOptions<SqliteAppDbContext> options) : AppDbContext(options);
