using System.Data;
using Npgsql;

namespace Responsi
{
    internal class Database
    {
        // TODO: change Password (and Database if needed) to match your PostgreSQL
        private readonly string connString =
            "Host=localhost;Port=5432;Username=postgres;Password=YOUR_PASSWORD;Database=developer";

        public DataTable get_developer()
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT * FROM select_developer()", conn);
            var dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            return dt;
        }

        public DataTable get_project()
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id_proyek, nama_proyek FROM proyek ORDER BY nama_proyek", conn);
            var dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            return dt;
        }

        public bool insert_developer(Developer d)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT insert_developer(@nama, @status, @fitur, @bug, @proyek)", conn);
            cmd.Parameters.AddWithValue("@nama", d.Name);
            cmd.Parameters.AddWithValue("@status", d.ContractStatus);
            cmd.Parameters.AddWithValue("@fitur", d.FeaturesCompleted);
            cmd.Parameters.AddWithValue("@bug", d.BugsFound);
            cmd.Parameters.AddWithValue("@proyek", d.ProjectId);
            return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
        }

        public bool update_developer(Developer d)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT update_developer(@id, @nama, @status, @fitur, @bug, @proyek)", conn);
            cmd.Parameters.AddWithValue("@id", d.Id);
            cmd.Parameters.AddWithValue("@nama", d.Name);
            cmd.Parameters.AddWithValue("@status", d.ContractStatus);
            cmd.Parameters.AddWithValue("@fitur", d.FeaturesCompleted);
            cmd.Parameters.AddWithValue("@bug", d.BugsFound);
            cmd.Parameters.AddWithValue("@proyek", d.ProjectId);
            return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
        }

        public bool delete_developer(string id)
        {
            using var conn = new NpgsqlConnection(connString);
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT delete_developer(@id)", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
        }
    }
}
