using MudBlazor;

namespace FunSail.Client.Shared.Themes
{
    public static class FunSailTheme
    {
        public static MudTheme OceanTheme => new MudTheme()
        {
            PaletteLight = new PaletteLight()
            {
                Primary = "#0EA5E9",         // Vibrant Sky Blue
                Secondary = "#0F172A",       // Deep Slate Navy
                Success = "#10B981",         // Forest Green (Correct answer)
                Warning = "#F59E0B",         // XP / Golden Stars
                Error = "#F43F5E",           // Sunset Coral / Red (Incorrect answer)
                Background = "#F0FDFA",      // Sea Foam Light
                Surface = "#FFFFFF",         // Clean Cloud White
                AppbarBackground = "#0EA5E9",
                AppbarText = "#FFFFFF",
                TextPrimary = "#0F172A",
                TextSecondary = "#475569",
                ActionDefault = "#0EA5E9",
                ActionDisabled = "#94A3B8"
            },
            LayoutProperties = new LayoutProperties()
            {
                DefaultBorderRadius = "16px"  // Friendly, rounded styling
            },
            Typography = new Typography()
            {
                Default = new DefaultTypography()
                {
                    FontFamily = new[] { "Outfit", "Inter", "Helvetica", "Arial" },
                    FontSize = "1rem",
                    LineHeight = "1.5"
                },
                H1 = new H1Typography()
                {
                    FontFamily = new[] { "Outfit" },
                    FontSize = "1.75rem",
                    FontWeight = "700",
                    LineHeight = "1.3"
                },
                H2 = new H2Typography()
                {
                    FontFamily = new[] { "Outfit" },
                    FontSize = "1.375rem",
                    FontWeight = "600",
                    LineHeight = "1.3"
                },
                Body1 = new Body1Typography()
                {
                    FontFamily = new[] { "Inter" },
                    FontSize = "1rem",
                    LineHeight = "1.6"
                },
                Button = new ButtonTypography()
                {
                    FontFamily = new[] { "Outfit" },
                    FontSize = "0.95rem",
                    FontWeight = "600",
                    LetterSpacing = "0.02em"
                }
            }
        };
    }
}
