using VikingIsland.MAUI.Enums;

namespace VikingIsland.MAUI.Mappers;

public class ProfileLogoImageMapping
{
    public static string Map(ProfileLogoType logoType)
    {
        return logoType switch
        {
            ProfileLogoType.Tower => "tower_logo.png",
            ProfileLogoType.Castle => "castle_logo.png",
            ProfileLogoType.Axe => "axe_logo.png",
            ProfileLogoType.Golden => "golden_logo.png",
            ProfileLogoType.Forest => "forest_logo.png",
            ProfileLogoType.Drakkar => "drakkar_logo.png",
            ProfileLogoType.Home => "home_logo.png",
            ProfileLogoType.Sheep => "sheep_logo.png",
            _ => throw new ArgumentOutOfRangeException(nameof(logoType))
        };
    }
}