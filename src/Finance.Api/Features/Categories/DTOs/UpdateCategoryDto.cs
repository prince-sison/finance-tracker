namespace Finance.Api.Features.Categories.DTOs;

public sealed class UpdateCategoryDto
{
    public required string Name { get; set; }
    public required bool IsActive { get; set; }
    public required string Color { get; set; }
}