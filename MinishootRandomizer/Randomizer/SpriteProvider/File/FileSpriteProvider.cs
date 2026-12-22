using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace MinishootRandomizer;

public class FileSpriteProvider : ISpriteProvider
{
    private readonly ISpriteProvider _innerProvider;
    private readonly string _rootPath;
    private readonly Dictionary<string, SpriteData> _spriteCache = new Dictionary<string, SpriteData>();

    private Dictionary<string, SpriteFileData> _spriteFiles = new Dictionary<string, SpriteFileData>()
    {
        { "Archipelago", new SpriteFileData("archipelago.png", 128, 128, 0.7f) },
        { "ArchipelagoArrowUp", new SpriteFileData("archipelago_arrow_up.png", 128, 128, 0.7f) },
        { "ArchipelagoGrayscale", new SpriteFileData("archipelago_grayscale.png", 128, 128, 0.7f) },
        { "BlobEnemy", new SpriteFileData("blob_enemy.png", 100, 100) },
        { "BlueCrystal", new SpriteFileData("blue_crystal.png", 100, 100) },
        { "Bush Merchant NPC", new SpriteFileData("busher_merchant.png", 368, 332, 0.4f, -50f) },
        { "CityBuildingTop", new SpriteFileData("city_building_top.png", 100, 100) },
        { "DarkCrystal", new SpriteFileData("dark_crystal.png", 100, 100) },
        { "DeadPlayer", new SpriteFileData("dead_player.png", 100, 76)},
        { "GoldenCrystalShard", new SpriteFileData("golden_crystal_shard.png", 84, 72)},
        { "Jar Merchant NPC", new SpriteFileData("jar_merchant.png", 216, 216, 0.6f, -50f) },
        { "LaughingCat", new SpriteFileData("laughing_cat.png", 100, 96)},
        { "LocationMarker", new SpriteFileData("location_marker.png", 116, 180)},
        { "LocationMarkerSimple", new SpriteFileData("location_marker_simple.png", 116, 180)},
        { "MapsCrystalGroveTemple", new SpriteFileData("maps/crystal_grove_temple.png", 1080, 800)},
        { "MapsDesertTemple", new SpriteFileData("maps/desert_temple.png", 880, 984)},
        { "MapsDungeon1", new SpriteFileData("maps/d1.png", 1080, 768)},
        { "MapsDungeon2", new SpriteFileData("maps/d2.png", 1080, 760)},
        { "MapsDungeon3", new SpriteFileData("maps/d3.png", 1080, 956)},
        { "MapsFamilyHouseCave", new SpriteFileData("maps/family_cave.png", 1076, 752)},
        { "MapsGreenGrotto", new SpriteFileData("maps/green_grotto.png", 1080, 448)},
        { "MapsScarabTemple", new SpriteFileData("maps/scarab_temple.png", 1080, 1072)},
        { "MapsSewers", new SpriteFileData("maps/sewers.png", 1080, 748)},
        { "MapsStartingGrotto", new SpriteFileData("maps/starting_grotto.png", 1080, 716)},
        { "MapsSunkenTemple", new SpriteFileData("maps/sunken_temple.png", 1080, 852)},
        { "Medal", new SpriteFileData("medal.png", 52, 76)},
        { "MedalMarker", new SpriteFileData("medal_marker.png", 148, 172)},
        { "MedalMarkerSimple", new SpriteFileData("medal_marker_simple.png", 148, 172)},
        { "NpcMarker", new SpriteFileData("npc_marker.png", 148, 172)},
        { "NpcMarkerSimple", new SpriteFileData("npc_marker_simple.png", 148, 172)},
        { "PalmTree", new SpriteFileData("palm_tree.png", 100, 100) },
        { "PlusSign", new SpriteFileData("plus_sign.png", 100, 100) },
        { "PrimordialScarabDialog", new SpriteFileData("prim_scarab_dialog.png", 140, 116)},
        { "Rock", new SpriteFileData("rock.png", 100, 100) },
        { "Scarab", new SpriteFileData("scarab.png", 108, 108)},
        { "ScarabMarker", new SpriteFileData("scarab_marker.png", 132, 156)},
        { "ScarabMarkerSimple", new SpriteFileData("scarab_marker_simple.png", 132, 156)},
        { "SkullMarker", new SpriteFileData("skull_marker.png", 160, 188) },
        { "SkullMarkerSimple", new SpriteFileData("skull_marker_simple.png", 160, 188) },
        { "Spirit", new SpriteFileData("spirit.png", 52, 76)},
        { "SpiritMarker", new SpriteFileData("spirit_marker.png", 148, 172)},
        { "SpiritMarkerSimple", new SpriteFileData("spirit_marker_simple.png", 148, 172)},
        { "SuperCrystal", new SpriteFileData("super_crystal.png", 92, 92, 1f, -20f) },
        { "SuperCrystalPlus", new SpriteFileData("super_crystal_plus.png", 108, 104) },
        { "Tick", new SpriteFileData("tick.png", 84, 76) },
        { "TorchLit", new SpriteFileData("torch_lit.png", 100, 100) },
    };

    public FileSpriteProvider(ISpriteProvider innerProvider, string rootPath)
    {
        _innerProvider = innerProvider;
        _rootPath = rootPath;
    }

    public SpriteData GetSprite(string identifier)
    {
        if (!_spriteFiles.ContainsKey(identifier))
        {
            return _innerProvider.GetSprite(identifier);
        }

        if (_spriteCache.TryGetValue(identifier, out SpriteData cachedSprite))
        {
            return cachedSprite;
        }

        SpriteFileData spriteFileData = _spriteFiles[identifier];
        string fileName = spriteFileData.FileName.Replace("/", ".");
        string resourceName = _rootPath + "." + fileName;
        using Stream stream = StreamFactory.CreateStream(resourceName);
        Texture2D texture = new Texture2D(spriteFileData.Width, spriteFileData.Height, TextureFormat.DXT1, false);
        byte[] buffer = new byte[stream.Length];
        stream.Read(buffer, 0, buffer.Length);
        ImageConversion.LoadImage(texture, buffer);

        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect,
            Vector4.zero,
            false
        );

        SpriteData spriteData = new SpriteData(sprite, spriteFileData.Scale, spriteFileData.AngleOffset);
        _spriteCache[identifier] = spriteData;

        return spriteData;
    }
}
