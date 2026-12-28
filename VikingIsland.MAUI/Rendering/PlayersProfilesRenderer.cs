using VikingIsland.Core.Enums.Hex;
using VikingIsland.Core.Models.Player;
using VikingIsland.MAUI.Enums;
using VikingIsland.MAUI.Mappers;

namespace VikingIsland.MAUI.Rendering;

public class PlayersProfilesRenderer
{
    private readonly Layout _container;

    public PlayersProfilesRenderer(Layout container)
    {
        _container = container;
    }

    public void RenderProfiles(IEnumerable<PlayerObject> players)
    {
        _container.Children.Clear();

        foreach (var player in players)
        {
            _container.Children.Add(CreateProfile(player));
        }
    }

    private View CreateProfile(PlayerObject player)
    {
        var profile = new Grid
        {
            WidthRequest = 310,
            ColumnSpacing = 0,
            HorizontalOptions = LayoutOptions.Start,
            ColumnDefinitions =
            {
                new ColumnDefinition(55),
                new ColumnDefinition(60),
                new ColumnDefinition(60),
                new ColumnDefinition(55)
            }
        };

        var background = new Image
        {
            Source = "player_profile.png",
            Aspect = Aspect.Fill,
            WidthRequest = 310,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Fill
        };
        Grid.SetColumnSpan(background, 4);

        var name = new Label
        {
            Text = player.Name,
            FontSize = 14,
            FontFamily = "VikingCyr",
            TextColor = Colors.Black,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Start,
            HorizontalTextAlignment = TextAlignment.Center,
            Margin = new Thickness(0, 45, 0, 0)
        };
        Grid.SetColumnSpan(name, 4);

        var heroImage = new Image
        {
            Source = HeroMapping.Map[player.Color],
            WidthRequest = 64,
            Aspect = Aspect.AspectFit,
            HorizontalOptions = LayoutOptions.Center
        };

        var heroCountLabel = new Label
        {
            Text = $"x{player.RemainingHeroes}",
            FontSize = 14,
            FontFamily = "VikingCyr",
            TextColor = Colors.Black,
            HorizontalOptions = LayoutOptions.Center,
            HorizontalTextAlignment = TextAlignment.Center
        };

        var heroBlock = new VerticalStackLayout
        {
            Spacing = 1,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            Children = { heroImage, heroCountLabel }
        };
        Grid.SetColumn(heroBlock, 0);
        heroBlock.Margin = new Thickness(0, 35, 0, 0);

        var leftBlockResource = CreateLeftBlockResources(player);
        leftBlockResource.Margin =  new Thickness(0, 35, 0, 0);
        Grid.SetColumn(leftBlockResource, 1);

        var rightBlockResource = CreateRightBlockResources(player);
        Grid.SetColumn(rightBlockResource, 2);
        rightBlockResource.Margin =  new Thickness(0, 35, 0, 0);

        var thirdBlockResource = CreateThirdBlockResources(player);
        Grid.SetColumn(thirdBlockResource, 3);
        thirdBlockResource.Margin =  new Thickness(0, 35, 0, 0);

        profile.Children.Add(background);
        profile.Children.Add(name);
        profile.Children.Add(heroBlock);
        profile.Children.Add(leftBlockResource);
        profile.Children.Add(rightBlockResource);
        profile.Children.Add(thirdBlockResource);
        return profile;
    }

    private VerticalStackLayout CreateLeftBlockResources(PlayerObject player)
    {
        var forestResourceCount = CreateCountResourceString(
            ResourceType.Forest,
            ProfileLogoType.Forest,
            player);

        var goldResourceCount = CreateCountResourceString(
            ResourceType.Golden,
            ProfileLogoType.Golden,
            player);

        var sheepResourceCount = CreateCountResourceString(
            ResourceType.Sheep,
            ProfileLogoType.Sheep,
            player);

        return new VerticalStackLayout
        {
            Spacing = 2,
            HorizontalOptions = LayoutOptions.Start,
            VerticalOptions = LayoutOptions.Center,
            Children = {
                forestResourceCount,
                goldResourceCount,
                sheepResourceCount
            }
        };
    }

    private VerticalStackLayout CreateRightBlockResources(PlayerObject player)
    {
        var axeResourceCount = CreateCountResourceString(
            ResourceType.Axe,
            ProfileLogoType.Axe,
            player);

        var homeResourceCount = CreateCountResourceString(
            ResourceType.Home,
            ProfileLogoType.Home,
            player);

        var towerResourceCount = CreateCountResourceString(
            ResourceType.Tower,
            ProfileLogoType.Tower,
            player);

        return new VerticalStackLayout
        {
            Spacing = 2,
            HorizontalOptions = LayoutOptions.Start,
            VerticalOptions = LayoutOptions.Center,
            Children = {
                axeResourceCount,
                homeResourceCount,
                towerResourceCount
            }
        };
    }

    private VerticalStackLayout CreateThirdBlockResources(PlayerObject player)
    {
        var castleResourceCount = CreateCountResourceString(
            ResourceType.Castle,
            ProfileLogoType.Castle,
            player);

        var drakkarResourceCount = CreateCountResourceString(
            ResourceType.Drakkar,
            ProfileLogoType.Drakkar,
            player);

        return new VerticalStackLayout
        {
            Spacing = 2,
            HorizontalOptions = LayoutOptions.Start,
            VerticalOptions = LayoutOptions.Center,
            Children = {
                castleResourceCount,
                drakkarResourceCount
            }
        };
    }

    private HorizontalStackLayout CreateCountResourceString(
        ResourceType resourceType,
        ProfileLogoType logoType,
        PlayerObject player)
    {
        var forestLogo = new Image
        {
            Source = ProfileLogoImageMapping.Map(logoType),
            WidthRequest = 32,
            Aspect = Aspect.AspectFit,
            HorizontalOptions = LayoutOptions.Center
        };

        var countForest = new Label
        {
            Text = $"{player.Inventory.GetCount(resourceType)}",
            FontSize = 14,
            FontFamily = "VikingCyr",
            TextColor = Colors.Black,
            VerticalOptions = LayoutOptions.Center
        };

        return new HorizontalStackLayout
        {
            Spacing = 3,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            Children = { forestLogo, countForest }
        };
    }
}