using Dapper;
using Microsoft.Extensions.Configuration;
using MISA.QTSX.CORE.entities;
using MISA.QTSX.CORE.interfaces.repository;
using MISA.QTSX.CORE.misaatribiute;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MISA.QTSX.infrastructure.repository
{
    public class ShiftRepository :  BaseRepository<Shift>,IShiftRepository
    {
        public ShiftRepository(IConfiguration configuration) : base(configuration) { }

        /// <summary>
        /// Kiểm tra trùng lặp mã ca làm việc
        /// </summary>
        /// <param name="shift">Đối tượng ca làm việc cần kiểm tra</param>
        /// <returns>True nếu có trùng lặp, False nếu không có</returns>
        public bool CheckDuplicate(Shift shift)
        {
            var tableName = typeof(Shift).Name.ToLower();
            var properties = typeof(Shift).GetProperties();
            // lấy ra tên column tương ứng với ShiftCode trong CSDL
            var columnName = properties
            .Where(p => p.Name == "ShiftCode")
            .Select(p => p.GetCustomAttribute<MisaColumnName>()?.Name)
            .FirstOrDefault();
            var sqlCommand = $"SELECT COUNT(*) FROM {tableName} WHERE {columnName} = @ShiftCode";
            var count = connection.QueryFirstOrDefault<int>(sqlCommand, new { shift.ShiftCode });
            return count > 0;
        }
        /// <summary>
        /// Lấy danh sách bản ghi theo trang và tìm kiếm
        /// </summary>
        /// <param name="keyword">Tu khoa tìm kiếm</param>
        /// <param name="page">Trang hiện tại</param>
        /// <param name="pageSize">Kích thước trang</param>
        /// <returns>Danh sách bản ghi theo trang và tìm kiếm</returns>
        public List<Shift> GetListFilter(string keyword, int page, int pageSize)
        {
            // page không được nhỏ hơn 1
            page = page <= 0 ? 1 : page;
            // offset
            var offset = (page - 1) * pageSize;
            var tableName = typeof(Shift).Name;
            var properties = typeof(Shift).GetProperties();
            var primaryKey = properties.Where(p => p.Name.Equals($"{tableName}Id")).Select(p => p.GetCustomAttribute<MisaColumnName>()?.Name).FirstOrDefault();

            // Lấy tất cả các cột kiểu string để tìm kiếm
            var stringColumns = properties
                .Where(p => p.PropertyType == typeof(string))
                .Select(p => p.GetCustomAttribute<MisaColumnName>()?.Name)
                .Where(name => !string.IsNullOrEmpty(name))
                .ToList();

            var parameters = new DynamicParameters();
            parameters.Add("limit", pageSize);
            parameters.Add("offset", offset);
            parameters.Add("keyword", $"%{keyword}%");

            // Tạo mệnh đề WHERE với OR cho tất cả các cột string
            var whereConditions = stringColumns.Select(col => $"{col} LIKE @keyword").ToList();

            // Xử lý tìm kiếm theo trạng thái sử dụng (inactive)
            // inactive = false => "Đang sử dụng"
            // inactive = true => "Ngưng sử dụng"
            var keywordLower = keyword.ToLower().Trim();
            if ("đang sử dụng".Contains(keywordLower) || keywordLower.Contains("đang sử dụng"))
            {
                whereConditions.Add("inactive = 1");
            }
            if ("ngừng sử dụng".Contains(keywordLower) || keywordLower.Contains("ngừng sử dụng"))
            {
                whereConditions.Add("inactive = 0");
            }

            var whereClause = string.Join(" OR ", whereConditions);

            // Nếu không có điều kiện nào, trả về tất cả bản ghi
            var sqlCommand = string.IsNullOrEmpty(whereClause)
                ? $"SELECT * FROM {tableName} ORDER BY {primaryKey} LIMIT @limit OFFSET @offset"
                : $"SELECT * FROM {tableName} WHERE ({whereClause}) ORDER BY {primaryKey} LIMIT @limit OFFSET @offset";

            var data = connection.Query<Shift>(sqlCommand, parameters);
            return data.ToList();
        }

        /// <summary>
        /// Lấy tổng số bản ghi theo filter để tính số trang
        /// </summary>
        /// <param name="keyword">Từ khóa tìm kiếm</param>
        /// <returns>Tổng số bản ghi thỏa mãn điều kiện filter</returns>
        public int GetCountFilter(string keyword)
        {
            var tableName = typeof(Shift).Name;
            var properties = typeof(Shift).GetProperties();
            var primaryKey = properties.Where(p => p.Name.Equals($"{tableName}Id")).Select(p => p.GetCustomAttribute<MisaColumnName>()?.Name).FirstOrDefault();

            // Lấy tất cả các cột kiểu string để tìm kiếm
            var stringColumns = properties
                .Where(p => p.PropertyType == typeof(string))
                .Select(p => p.GetCustomAttribute<MisaColumnName>()?.Name)
                .Where(name => !string.IsNullOrEmpty(name))
                .ToList();

            var parameters = new DynamicParameters();
            parameters.Add("keyword", $"%{keyword}%");

            // Tạo mệnh đề WHERE với OR cho tất cả các cột string
            var whereConditions = stringColumns.Select(col => $"{col} LIKE @keyword").ToList();

            // Xử lý tìm kiếm theo trạng thái sử dụng (inactive)
            var keywordLower = keyword.ToLower().Trim();
            if ("đang sử dụng".Contains(keywordLower) || keywordLower.Contains("đang sử dụng"))
            {
                whereConditions.Add("inactive = 1");
            }
            if ("ngừng sử dụng".Contains(keywordLower) || keywordLower.Contains("ngừng sử dụng"))
            {
                whereConditions.Add("inactive = 0");
            }

            var whereClause = string.Join(" OR ", whereConditions);

            // Nếu không có điều kiện nào, đếm tất cả bản ghi
            var sqlCommand = string.IsNullOrEmpty(whereClause)
                ? $"SELECT COUNT({primaryKey}) FROM {tableName}"
                : $"SELECT COUNT({primaryKey}) FROM {tableName} WHERE ({whereClause})";

            var count = connection.QueryFirstOrDefault<int>(sqlCommand, parameters);
            return count;
        }
    }
}
