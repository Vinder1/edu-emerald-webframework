using Amber.Dto;
using Amber.Entities;
using Npgsql;
using SapphireOrm;

namespace Amber.Repositories;

public sealed class ProjectDbRepository : BaseRepository
{
    public ProjectDbRepository(NpgsqlExecutor executor) : base(executor)
    {
        try
        {
            using var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();
            var sql =
            """
            create table holiday.Project (
                userId INT REFERENCES holiday.User(userId),
                name VARCHAR(100) NOT NULL,
                isPrivate BOOLEAN,
                PRIMARY KEY (userId, name)
            );
            """;
            using var cmd = new NpgsqlCommand(sql, conn);

            cmd.ExecuteNonQuery();
        }
        catch { }
    }

    private static string? create;
    public async Task<string?> CreateProjectAsync(NewProjectDto info, int userId, CancellationToken ct)
    {
        create ??= SqlQuery.InsertValues<Project>().Returning("name").ToSql();

        try
        {
            var result = await Executor.ExecuteReturningScalar(create, ct, args: [
                ("userId", userId),
                ("name", info.Name),
                ("isPrivate", true),
            ]);
            return result is string s ? s : null;
        }
        catch (PostgresException e)
        {
            Console.WriteLine(e);
            return null;
        }
    }

    private static string? getByLoginSql;
    public async Task<Project?> GetByIdAndNameAsync(string name, int userId, CancellationToken ct)
    {
        getByLoginSql ??= SqlQuery.SelectFrom<Project>().Where("name = @name and userId = @userId").ToSql();

        return await Executor.ExecuteReturningSingle<Project>(getByLoginSql, ct, args: [
            ("name", name),
            ("userId", userId)
        ]);
    }

    private static string? updateSql;
    public async Task<bool> UpdatePublicity(int id, string name, bool newValue, CancellationToken ct)
    {

        updateSql ??= SqlQuery.UpdateSet<Project>("isPrivate")
            .Where("name = @name and userId = @userId").Returning("userId").ToSql();

        try
        {
            var result = await Executor.ExecuteReturningScalar(updateSql, ct, args: [
                ("name", name),
                ("userId", id),
                ("isPrivate", newValue),
            ]);
            return result is int;
        }
        catch
        {
            return false;
        }
    }

    private static string? deleteSql;
    public async Task<int?> DeleteProjectAsync(int id, string name, CancellationToken ct)
    {
        deleteSql ??= SqlQuery.DeleteFrom<Project>()
            .Where("name = @name and userId = @userId").Returning("userId").ToSql();

        var result = await Executor.ExecuteReturningScalar(deleteSql, ct, args: [
            ("name", name),
            ("userId", id),
        ]);
        return result is int dId ? dId : null;
    }

    // public async Task<bool> UpdatePublicity(int id, string name, bool newValue, CancellationToken ct)
    // {
    // }
}
