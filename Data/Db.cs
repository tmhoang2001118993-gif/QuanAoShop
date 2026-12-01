using Microsoft.Data.SqlClient;

namespace QuanAoShop.Data
{
    /// <summary>Lớp trợ giúp ADO.NET: mở kết nối, chạy truy vấn có tham số.</summary>
    public class Db
    {
        private readonly string _cs;

        public Db(IConfiguration cfg)
        {
            _cs = cfg.GetConnectionString("DefaultConnection")
                  ?? throw new InvalidOperationException("Thiếu chuỗi kết nối DefaultConnection trong appsettings.json");
        }

        public SqlConnection Connect()
        {
            var c = new SqlConnection(_cs);
            c.Open();
            return c;
        }

        public static SqlParameter P(string name, object? value) =>
            new SqlParameter(name, value ?? DBNull.Value);

        public List<T> Query<T>(string sql, Func<SqlDataReader, T> map, params SqlParameter[] ps)
        {
            using var c = Connect();
            using var cmd = new SqlCommand(sql, c);
            cmd.Parameters.AddRange(ps);
            using var r = cmd.ExecuteReader();
            var list = new List<T>();
            while (r.Read()) list.Add(map(r));
            return list;
        }

        public T? One<T>(string sql, Func<SqlDataReader, T> map, params SqlParameter[] ps) where T : class
        {
            return Query(sql, map, ps).FirstOrDefault();
        }

        public object? Scalar(string sql, params SqlParameter[] ps)
        {
            using var c = Connect();
            using var cmd = new SqlCommand(sql, c);
            cmd.Parameters.AddRange(ps);
            var o = cmd.ExecuteScalar();
            return o == DBNull.Value ? null : o;
        }

        public int Exec(string sql, params SqlParameter[] ps)
        {
            using var c = Connect();
            using var cmd = new SqlCommand(sql, c);
            cmd.Parameters.AddRange(ps);
            return cmd.ExecuteNonQuery();
        }
    }
}
