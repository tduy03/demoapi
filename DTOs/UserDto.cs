namespace DemoApi.DTOs
{
    public class UserInfoDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }

    public class OrderResponseDto
    {
        public int Id { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime CreatedAt { get; set; }

        public int UserId { get; set; }

        public UserInfoDto? User { get; set; }
    }

    public class OrderPerformanceResponseDto
    {
        public int UserId { get; set; }

        public int TotalRecords { get; set; }

        public double ExecutionTimeMs { get; set; }

        public List<OrderResponseDto> Data { get; set; } = new();
    }
}
