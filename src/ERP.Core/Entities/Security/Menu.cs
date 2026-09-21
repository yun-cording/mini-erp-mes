namespace ERP.Core.Entities.Security;

// 메뉴/화면 마스터: 트리 구조
public class Menu
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public Guid? ParentMenuId { get; set; }
    public string? ScreenRoute { get; set; }
    public int SortOrder { get; set; }
}
