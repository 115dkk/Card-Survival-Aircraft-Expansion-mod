using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace AircraftExpansion;

/// <summary>
/// 추락한 비행기에 방 확장 공사 네 가지와 집 업그레이드 세 가지를 추가한다.
///
/// 게임은 공사 카드 하나의 모든 단계에 같은 시간(BuildingDaytimeCost)을 매기고, 부산물도 마지막 단계에서만 준다.
/// 그래서 단계마다 시간과 부산물이 다른 설계를 카드 여러 장으로 나누고, 앞 공사가 끝나야 다음 공사가 나오게 했다.
/// </summary>
internal static class AircraftUpgrades
{
    private const string PlaneCrash = "d20527131ef12624da48a0fd0e52cb11";
    private const string EnvCrashedPlane = "45c1bd4537ab3844998a8574e03f8472";
    private const string MudHutExpansion = "50820c24755986647a5fdc1ac29c2195";
    private const string WhiteWashedWalls = "359709c0f50d26a4fb50e82e26cdf57c";
    private const string StitchedHideFloor = "2afb6d1f2179a9742b38a4cb30d58e2d";
    private const string SeaTrophy = "ea55e9284fef6944eb0d202080fd557b";
    private const string HomeSign = "5818fb8dde656774dac9edaa52d5c0a0";

    private const string MetalScrap = "035841b923343024eafcbeece1775c4a";
    private const string DirtPile = "6d47888db6018d04ea562476cde60440";
    private const string StickLong = "3db4c94184af274409f0d3eb16870f64";
    private const string CordFiber = "f6e8281ffa0e6eb4b8bf1dc5e5ae1338";
    private const string Clay = "68c14d265ea6c874ba79444d2e1ef7b3";
    private const string Fibers = "b8885e78517570b4293c573871625e11";
    private const string Quicklime = "f21870cdd29e5a048b6cc7a2d08d5e71";
    private const string Water = "425259cb06b869d45be2e7f1b5b54aff";
    private const string WaterUnsafe = "aa33d3104cc682c4e9a163e7df9a7e13";

    // 저장 파일에 남는 값이므로 바꾸면 안 된다.
    private const string StripWallId = "7c1e5a0b94d24f3e8a6b0d2f5c7e9141";
    private const string ExcavateId = "b3f0d6c81e7a4925a4c9e2178d5f6032";
    private const string ReinforceId = "f35e8923e19646a2b5cd510be52c4563";
    private const string FinishId = "e58a27f4c6b14d0f93d17ab06e2c8f55";

    private static CardData template;
    private static CardData plane;
    private static CardData environment;

    public static void Install()
    {
        if (UniqueIDScriptable.GetFromID(StripWallId)) return;

        plane = Card(PlaneCrash);
        environment = Card(EnvCrashedPlane);
        template = Card(MudHutExpansion);
        var whiteWalls = Card(WhiteWashedWalls);

        var axe = Group("GpTag_AxeAdv");
        var shovel = Group("GpTag_Shovel");

        var constructionArt = LoadSprite("Imp_AircraftExpansion"); // 방을 파고 받치는 두 공사가 함께 쓴다.

        // 1. 내벽 해체: 1시간 30분, 날카로운 도끼
        var strip = Create(StripWallId, "Imp_AircraftStripWall", 6, Card("f6abfdb99d81cd14d8177280c9e7baa1").CardImage, plane,
            Stage(Tool(axe, 1)));
        strip.BlueprintResult = new[] { new CardDrop(Card(MetalScrap), new Vector2Int(2, 3)) };

        // 2. 절벽 굴착: 1시간 30분씩 네 번, 삽
        var dig = Create(ExcavateId, "Imp_AircraftExcavation", 6, constructionArt, strip,
            Stage(Tool(shovel, 2)), Stage(Tool(shovel, 2)), Stage(Tool(shovel, 2)), Stage(Tool(shovel, 2)));
        dig.BlueprintResult = new[] { new CardDrop(Card(DirtPile), new Vector2Int(12, 16)) };
        AddCapacity(dig, 10000f);

        // 3. 구조 보강과 접합부 밀봉: 1시간씩 세 번
        var brace = Create(ReinforceId, "Imp_AircraftExpansion", 4, constructionArt, dig,
            Stage(Item(StickLong, 3), Item(CordFiber, 2)),
            Stage(Item(StickLong, 3), Item(CordFiber, 2)),
            Stage(Item(Clay, 6), Item(Fibers, 2)));
        AddCapacity(brace, 20000f);

        // 4. 벽면 마감: 1시간
        var finish = Create(FinishId, "Imp_AircraftWallFinish", 4, LoadSprite("Imp_AircraftWallFinish"), brace,
            Stage(LimeWater(whiteWalls), Item(Quicklime, 4)));
        // 백색 벽과 같은 편안함 효과를 60%만 준다.
        finish.PassiveStatEffects = whiteWalls.PassiveStatEffects.Select(m =>
        {
            m.ValueModifier *= 0.6f;
            return m;
        }).ToArray();

        // 원작의 '진흙 오두막 확장'도 비행기 목록에 있지만 효과가 오두막에만 적용되어 재료만 버리게 된다.
        // 정착 엔딩의 집 표지판은 편안함이 1751을 넘어야 나온다. 오두막에서 얻는 편안함(벽, 바닥, 바다 트로피)을 비행기에도 모두 넣는다.
        // 표지판은 원작 비행기 목록에도 있지만 다른 모드가 목록을 바꿔도 남도록 함께 확인한다.
        var improvements = plane.EnvironmentImprovements.Where(r => r != null && r.Card != template).ToList();
        foreach (var card in new[] { strip, dig, brace, finish, whiteWalls, Card(StitchedHideFloor), Card(SeaTrophy), Card(HomeSign) })
        {
            if (improvements.All(r => r.Card != card)) improvements.Add(new CardDataRef { Card = card });
        }
        plane.EnvironmentImprovements = improvements.ToArray();

        // 가죽 바닥은 정해진 집에 한 번 들어가야 열린다. 비행기도 그 집으로 친다.
        AlsoUnlockedBy(Card(StitchedHideFloor), environment);

        Plugin.Log.LogInfo("Plane improvements: " + string.Join(", ", improvements.Select(r => r.Card.name)));
    }

    private static CardData Create(string id, string name, int ticks, Sprite image, CardData unlockedBy, params BlueprintStage[] stages)
    {
        // 빈 카드를 만들면 게임이 비어 있지 않다고 가정하는 배열이 null이 되므로 같은 종류의 카드를 복제한다.
        var card = UnityEngine.Object.Instantiate(template);
        card.hideFlags = HideFlags.DontUnloadUnusedAsset;
        card.name = name;
        card.UniqueID = id;
        card.CardName = Text(name + "_CardName", name);
        card.CardDescription = Text(name + "_CardDescription", "");
        card.CardImage = image;
        card.BuildingDaytimeCost = ticks;
        card.BlueprintStages = stages;
        card.BlueprintResult = new CardDrop[0];
        card.RemotePassiveEffects = new RemotePassiveEffect[0];
        // 조건이 하나도 없는 개선은 게임이 해금 대상으로 치지 않아 영영 나타나지 않는다.
        card.CardsOnBoard = new List<CardOnBoardSubObjective>
        {
            new CardOnBoardSubObjective { ObjectiveName = "RequiredUnlock", CompletionWeight = 1, Card = unlockedBy, Quantity = 1 }
        };
        card.StatValues = new List<StatSubObjective>();
        card.Init();
        GameLoad.Instance.DataBase.AllData.Add(card);
        return card;
    }

    private static void AddCapacity(CardData card, float grams)
    {
        card.RemotePassiveEffects = new[]
        {
            new RemotePassiveEffect
            {
                AppliesTo = new[] { new CardOrTagRef { Target = environment } },
                Effect = new PassiveEffect { EffectName = card.name, WeightCapacityModifier = grams, StatModifiers = new StatModifier[0] }
            }
        };
    }

    private static void AlsoUnlockedBy(CardData card, CardData place)
    {
        if (card.CardsOnBoard == null || card.CardsOnBoard.Count == 0 || card.CardsOnBoard.Any(c => c.Card == place)) return;
        // 이름이 같은 조건은 하나만 채우면 된다.
        card.CardsOnBoard.Add(new CardOnBoardSubObjective
        {
            ObjectiveName = card.CardsOnBoard[0].ObjectiveName, CompletionWeight = 1, Card = place, Quantity = 1
        });
    }

    private static BlueprintStage Stage(params BlueprintElement[] elements) => new BlueprintStage { RequiredElements = elements };

    private static BlueprintElement Item(string id, int quantity) =>
        Element(("RequiredCard", Card(id)), ("RequiredQuantity", quantity));

    private static BlueprintElement Tool(CardTabGroup group, float wear)
    {
        var element = Element(("RequiredTabGroup", group), ("RequiredQuantity", 1), ("DontSpend", true));
        element.EffectOnIngredient = new CardStateChange
        {
            ModType = CardModifications.DurabilityChanges, UsageChange = new Vector2(-wear, -wear)
        };
        return element;
    }

    /// <summary>백색 벽의 물 조건을 본떠 양을 0.8그릇(240)으로 줄이고 민물만 받는다.</summary>
    private static BlueprintElement LimeWater(CardData whiteWalls)
    {
        const float amount = 240f;
        var element = whiteWalls.BlueprintStages[0].RequiredElements.First(e => e.GetLiquidQuantity > 0);

        var anyWater = Group("GpTag_WaterAny");
        var water = UnityEngine.Object.Instantiate(anyWater);
        water.hideFlags = HideFlags.DontUnloadUnusedAsset;
        water.name = "GpTag_AircraftLimeWater";
        water.IncludedCards = new List<CardData> { Card(Water), Card(WaterUnsafe) };

        var content = (LiquidContentCondition)AccessTools.Field(typeof(BlueprintElement), "RequiredLiquidContent").GetValue(element);
        content.RequiredQuantity = new Vector2(amount, 0f);
        element = Element(element, ("RequiredTabGroup", water), ("RequiredLiquidContent", content));
        element.EffectOnIngredient.LiquidQuantityChange = new Vector2(-amount, -amount);
        return element;
    }

    private static BlueprintElement Element(params (string field, object value)[] fields) => Element(default, fields);

    // 재료 조건 필드는 private이라 리플렉션으로 넣는다. 구조체이므로 박싱한 값에 넣은 뒤 꺼내야 한다.
    private static BlueprintElement Element(BlueprintElement source, params (string field, object value)[] fields)
    {
        object boxed = source;
        foreach (var (field, value) in fields) AccessTools.Field(typeof(BlueprintElement), field).SetValue(boxed, value);
        return (BlueprintElement)boxed;
    }

    private static CardData Card(string id)
    {
        var card = UniqueIDScriptable.GetFromID<CardData>(id);
        return card ? card : throw new InvalidOperationException("Card not found: " + id);
    }

    private static CardTabGroup Group(string name)
    {
        var group = Resources.FindObjectsOfTypeAll<CardTabGroup>().FirstOrDefault(g => g.name == name);
        return group ? group : throw new InvalidOperationException("Card group not found: " + name);
    }

    private static LocalizedString Text(string key, string fallback) =>
        new LocalizedString { LocalizationKey = key, DefaultText = fallback };

    private static Sprite LoadSprite(string name)
    {
        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, true) { name = name, wrapMode = TextureWrapMode.Clamp };
        texture.LoadImage(File.ReadAllBytes(Path.Combine(Plugin.Folder, "Images", name + ".png")), true);
        var ppu = template.CardImage.pixelsPerUnit * texture.width / template.CardImage.rect.width;
        var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), ppu, 0, SpriteMeshType.FullRect);
        sprite.name = name;
        return sprite;
    }
}
