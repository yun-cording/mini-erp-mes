namespace ERP.Core.Theming;

// 화면 테마 4종의 단일 출처. site.css의 .page[data-app-theme="..."] 선택자와 코드값이 일치해야 한다.
public static class ThemeCatalog
{
    public static readonly IReadOnlyList<ThemeOption> Themes = new List<ThemeOption>
    {
        new("light", "라이트", "#f4f6f9", "#2f6fd6"),
        new("dark", "다크", "#20242b", "#5b8def"),
        new("blue", "소프트 블루", "#eaf2fb", "#2f6fd6"),
        new("green", "포레스트 그린", "#eef6ee", "#2f8f5b"),
    };

    public static readonly string DefaultTheme = "light";

    public static bool IsValid(string? themeName) => themeName is not null && Themes.Any(t => t.Code == themeName);
}

public record ThemeOption(string Code, string Name, string PreviewBackground, string PreviewAccent);
