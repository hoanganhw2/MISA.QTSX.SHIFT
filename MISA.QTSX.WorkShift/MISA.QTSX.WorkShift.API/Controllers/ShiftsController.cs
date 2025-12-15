using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Dapper;
using MySqlConnector;
using MISA.QTSX.CORE.interfaces.services;
using MISA.QTSX.CORE.entities;
using MISA.QTSX.WorkShift.API.Response;

namespace MISA.QTSX.WorkShift.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ShiftsController : ControllerBase
    {
        private readonly IShiftService _shiftService;
        public ShiftsController(IShiftService shiftService)
        {
            _shiftService = shiftService;
        }
        //
        [HttpGet("data")]
        public IActionResult GellAll()
        {
           var data = _shiftService.GetShifts();

            var response = new MisaReponse<List<Shift>>();
            response.Code = 200;
            response.data= data;
            response.message = "Lấy dữ liệu thành công";
            response.traceId = HttpContext.TraceIdentifier;
            return Ok(response);

        }
        
        //CreateBy Phi Hoang Anh
        /// <summary>
        /// Lấy toàn bộ danh sách ca làm việc
        /// </summary>
        /// <param name="pageSize">Kích thước trang</param>
        /// <param name="page">Trang cần lấy</param>
        /// <param name="keyword">Từ khóa cần tìm kiếm</param>
        /// <returns>Danh sách tất cả các ca làm việc</returns>
        [HttpGet]
        public IActionResult GetShiftPaging( int page, int pageSize , string keyword = null)
        {
            // Kiểm tra pageSize và page
            // Nếu pageSize <= 0 thì pageSize = 10
            // Nếu page <= 0 thì page = 1
           
            pageSize = pageSize <= 0 ? 10 : pageSize;
            page = page <= 0 ? 1 : page;
            
            // Nếu keyword là null hoặc rỗng thì gán chuỗi rỗng để trả về tất cả bản ghi
            keyword = string.IsNullOrWhiteSpace(keyword) ? "" : keyword;
            
            // Lấy danh sách ca làm việc theo filter
            var data = _shiftService.GetListFilter(keyword, page, pageSize);
            // Lấy tổng số bản ghi theo filter
            var totalCount = _shiftService.GetCountFilter(keyword);
            // Tính tổng số trang
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            var response = new
            {
                Code = 200,
                message = "Tải dữ liệu thành công",
                data = data,
                totalCount = totalCount,
                page = page,
                pageSize = pageSize,
                totalPages = totalPages,
                traceId = HttpContext.TraceIdentifier
            };

            return Ok(response);
        }
        ///CreateBy Phi Hoang Anh
        /// <summary>
        /// Lấy một ca làm việc theo ID
        /// </summary>
        /// <param name="id">ID của ca làm việc cần lấy</param>
        /// <returns>Ca làm việc tương ứng với ID</returns>
        [HttpGet("{id}")]
        public IActionResult Get(Guid id)
        {
            try
            {
                MisaReponse<Shift> reponse = new MisaReponse<Shift>();
                var data = _shiftService.GetShift(id);
                reponse.Code = 200;
                reponse.data = data;
                reponse.message = "Tải dữ liệu thành công";
                reponse.traceId = HttpContext.TraceIdentifier;
                return Ok(reponse);
            }
            catch (Exception ex)
            {
                var errorResponse = new MisaReponse<string>();
                errorResponse.Code = 500;
                errorResponse.message = "Lỗi kết nối đến Server";
                errorResponse.data = ex.Message;
                errorResponse.traceId = HttpContext.TraceIdentifier;
                return  StatusCode(500,errorResponse);
            }
        }
        ///CreateBy Phi Hoang Anh
        /// <summary>
        /// Thêm mới một ca làm việc
        /// </summary>
        /// <param name="shift">Đối tượng ca làm việc cần thêm mới</param>
        /// <returns>Ca làm việc sau khi được thêm mới</returns>
        [HttpPost]
        public IActionResult Insert(Shift shift)
        {
            // 1. Validate dữ liệu trước
            if (!ModelState.IsValid)
            {
                // lấy ra danh sách lỗi 
                var errors = ModelState
                    .Where(ms => ms.Value?.Errors.Count > 0)
                    .ToDictionary(
                        kv => kv.Key,
                        kv => kv.Value!.Errors.Select(e => e.ErrorMessage).ToList()
                    );

                var errorResponse = new MisaReponse<Dictionary<string, List<string>>>
                {
                    Code = 400,
                    message = "Dữ liệu không hợp lệ",
                    data = errors,
                    traceId = HttpContext.TraceIdentifier
                };

                return StatusCode(400,errorResponse); // HTTP 400
            }

            // 2. Check duplicate
            var data = _shiftService.Insert(shift);

            if (data == null)
            {
                var response = new MisaReponse<string>
                {
                    Code = 409,
                    message = "Lỗi tạo ca làm việc",
                    data = "Mã ca đã tồn tại",
                    traceId = HttpContext.TraceIdentifier
                };

                return StatusCode(409, response); // HTTP 409
            }

            // 3. Thành công
            var successRespone = new MisaReponse<Shift>
            {
                Code = 201,
                message = "Thêm mới thành công",
                data = data,
                traceId = HttpContext.TraceIdentifier
            };

            return StatusCode(201, successRespone); // HTTP 201
        }
        ///CreateBy Phi Hoang Anh
        /// <summary>
        /// Cập nhật thông tin một ca làm việc
        /// </summary>
        /// <param name="shiftId">ID của ca làm việc cần cập nhật</param>
        /// <param name="shift">Đối tượng ca làm việc chứa dữ liệu mới</param>
        /// <returns>Ca làm việc sau khi được cập nhật</returns>
        [HttpPut]
        public IActionResult Update(Guid shiftId, Shift shift)
        {
            try
            {
                var data = _shiftService.Update(shiftId, shift);
                var successRespone = new MisaReponse<Shift>
                {
                    Code = 200,
                    message = "Cập nhật thành công",
                    data = data,
                    traceId = HttpContext.TraceIdentifier
                };
                return Ok(successRespone);
            }
            catch (Exception ex)
            {
                var errorResponse = new MisaReponse<string>();
                errorResponse.Code = 500;
                errorResponse.message = "Lỗi kết nối đến Server";
                errorResponse.data = ex.Message;
                errorResponse.traceId = HttpContext.TraceIdentifier;
                return  StatusCode(500,errorResponse);
            }
        }
        ///CreateBy Phi Hoang Anh
        /// <summary>
        /// Xóa một ca làm việc theo ID
        /// </summary>
        /// <param name="shiftId">ID của ca làm việc cần xóa</param>
        /// <returns>Kết quả xóa ca làm việc</returns>
        [HttpDelete]
        public IActionResult Delete(Guid shiftId)
        {
            try
            {
                _shiftService.Delete(shiftId);
                var successRespone = new MisaReponse<string>
                {
                    Code = 200,
                    message = "Xóa thành công",
                    data = "",
                    traceId = HttpContext.TraceIdentifier
                };
                return Ok(successRespone);
            }
            catch (Exception ex)
            {
                var errorResponse = new MisaReponse<string>();
                errorResponse.Code = 500;
                errorResponse.message = "Lỗi kết nối đến Server";
                errorResponse.data = ex.Message;
                errorResponse.traceId = HttpContext.TraceIdentifier;
                return  StatusCode(500,errorResponse);
            }
        }
        ///CreateBy Phi Hoang Anh
        /// <summary>
        /// Cập nhật trạng thái sử dụng của danh sách ca làm việc
        /// </summary>
        /// <param name="shifts">Danh sách ca làm việc cần cập nhật trạng thái</param>
        /// <param name="inactive">Trạng thái sử dụng (true: ngưng sử dụng, false: đang sử dụng)</param>
        /// <returns>Kết quả cập nhật trạng thái</returns>
        [HttpPut("inactive")]
        public IActionResult UpdateShiftsInactive(List<Shift> shifts, bool inactive) {
            try
            {
                _shiftService.ChangeShiftInactive(shifts, inactive);
                var successRespone = new MisaReponse<string>
                {
                    Code = 200,
                    message = "Cập nhật thành công",
                    data = "Cập nhật thành công",
                    traceId = HttpContext.TraceIdentifier
                };
                return Ok(successRespone);
            }
            catch (Exception ex)
            {
                var errorResponse = new MisaReponse<string>();
                errorResponse.Code = 500;
                errorResponse.message = "Lỗi kết nối đến Server";
                errorResponse.data = ex.Message;
                errorResponse.traceId = HttpContext.TraceIdentifier;
                return  StatusCode(500,errorResponse);
            }  
        }
        ///CreateBy Phi Hoang Anh
        /// <summary>
        /// Xóa nhiều ca làm việc cùng lúc
        /// </summary>
        /// <param name="shifts">Danh sách ca làm việc cần xóa</param>
        /// <returns>Kết quả xóa các ca làm việc</returns>
        [HttpDelete("all")]
        public IActionResult Deletes([FromBody] List<Shift> shifts)
        {
            try
            {
                _shiftService.DeleteShifts(shifts);
                var successRespone = new MisaReponse<string>
                {
                    Code = 200,
                    message = "Xóa thành công",
                    data = "Xóa thành công",
                    traceId = HttpContext.TraceIdentifier
                };
                return Ok(successRespone);
            }
            catch (Exception ex)
            {
                var errorResponse = new MisaReponse<string>();
                errorResponse.Code = 500;
                errorResponse.message = "Lỗi kết nối đến Server";
                errorResponse.data = ex.Message;
                errorResponse.traceId = HttpContext.TraceIdentifier;
                return  StatusCode(500,errorResponse);
            }

        }
    }
}
