namespace KolokwiumApi.DTOs;

public class WeddingOverviewResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime WeddingDate { get; set; }
    public decimal Budget { get; set; }
    public string ClientFullName { get; set; } = string.Empty;
    public List<HallResponse> Halls { get; set; } = [];
    public List<WeddingServiceResponse> Services { get; set; } = [];
}

public class HallResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int GuestCount { get; set; }
}

public class WeddingServiceResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ProviderName { get; set; } = string.Empty;
    public int ProductCount { get; set; }
}

public class ClassroomResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int LessonCount { get; set; }
}
