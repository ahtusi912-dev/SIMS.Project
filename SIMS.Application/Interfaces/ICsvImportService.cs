using SIMS.Application.DTOs;

namespace SIMS.Application.Interfaces
{
    // Chữ 'I' đứng đầu đại diện cho Interface
    public interface ICsvImportService
    {
        // Hàm đọc file CSV khổng lồ mà không sợ đầy RAM (Sử dụng IAsyncEnumerable)
        IAsyncEnumerable<StudentCsvDto> ReadCsvStreamAsync(Stream fileStream);

        // Hàm lưu danh sách sinh viên vào Database với tốc độ cao
        Task<int> BulkInsertStudentsAsync(List<StudentCsvDto> students);
    }
}