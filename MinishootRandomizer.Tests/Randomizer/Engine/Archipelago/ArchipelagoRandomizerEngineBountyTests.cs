using Moq;
using Newtonsoft.Json.Linq;

namespace MinishootRandomizer.Tests;

public class ArchipelagoRandomizerEngineBountyTests
{
    private readonly Mock<IArchipelagoClient> _clientMock;
    private readonly Mock<IEventRepository> _eventRepositoryMock;
    private readonly ArchipelagoRandomizerEngine _engine;

    public ArchipelagoRandomizerEngineBountyTests()
    {
        _clientMock = new Mock<IArchipelagoClient>();
        _eventRepositoryMock = new Mock<IEventRepository>();
        _engine = new ArchipelagoRandomizerEngine(
            _clientMock.Object,
            new Mock<IItemRepository>().Object,
            new Mock<ILocationRepository>().Object,
            _eventRepositoryMock.Object,
            new Mock<IProgressionStorage>().Object,
            new Mock<IMessageDispatcher>().Object
        );
    }

    private void SetupStoredBounties(object value)
    {
        _clientMock
            .Setup(client => client.GetDataStorageValue("merchant_bounties"))
            .Returns(value);
    }

    private static JObject DefaultBounties()
    {
        // Mirrors the server-side dict(zip(merchants, bounties)) as deserialized by Artpi.
        return JObject.FromObject(new Dictionary<string, string>
        {
            { "Blacksmith", Event.AbyssTowerCleared },
            { "Bush Merchant", Event.BeachBossBeaten },
            { "Frogger Merchant", Event.CrystalGroveTempleBossBeaten },
            { "Jar Merchant", Event.CrystalGroveTowerCleared },
            { "Town Merchant", Event.DesertBossBeaten },
        });
    }

    private Event CreateEvent(string identifier)
    {
        return new Event(identifier, "description", "region", "true", EventType.Boss);
    }

    [Theory]
    [InlineData(Merchants.Blacksmith, Event.AbyssTowerCleared)]
    [InlineData(Merchants.BushMerchant, Event.BeachBossBeaten)]
    [InlineData(Merchants.FroggerMerchant, Event.CrystalGroveTempleBossBeaten)]
    [InlineData(Merchants.JarMerchant, Event.CrystalGroveTowerCleared)]
    [InlineData(Merchants.TownMerchant, Event.DesertBossBeaten)]
    public void GetBounty_ReturnsEventStoredForMerchant(Merchants merchant, string eventIdentifier)
    {
        SetupStoredBounties(DefaultBounties());
        Event expected = CreateEvent(eventIdentifier);
        _eventRepositoryMock.Setup(repository => repository.Get(eventIdentifier)).Returns(expected);

        Event actual = _engine.GetBounty(merchant);

        Assert.Same(expected, actual);
    }

    [Fact]
    public void GetBounty_PropagatesExceptionWhenKeyIsMissing()
    {
        _clientMock
            .Setup(client => client.GetDataStorageValue("merchant_bounties"))
            .Throws(new ArchipelagoLogicException("Key merchant_bounties not found in the data storage."));

        Assert.Throws<ArchipelagoLogicException>(() => _engine.GetBounty(Merchants.Blacksmith));
    }

    [Fact]
    public void GetBounty_ThrowsWhenStoredValueIsNotADictionary()
    {
        SetupStoredBounties(1L);

        Assert.Throws<ArchipelagoLogicException>(() => _engine.GetBounty(Merchants.Blacksmith));
    }

    [Fact]
    public void GetBounty_ThrowsWhenMerchantHasNoStoredBounty()
    {
        SetupStoredBounties(JObject.Parse("{ \"Blacksmith\": \"" + Event.AbyssTowerCleared + "\" }"));

        Assert.Throws<ArchipelagoLogicException>(() => _engine.GetBounty(Merchants.TownMerchant));
    }

    [Fact]
    public void GetBounty_ThrowsWhenStoredBountyIsNull()
    {
        SetupStoredBounties(JObject.Parse("{ \"Blacksmith\": null }"));

        Assert.Throws<ArchipelagoLogicException>(() => _engine.GetBounty(Merchants.Blacksmith));
    }

    [Fact]
    public void GetBounty_PropagatesExceptionWhenEventIsUnknown()
    {
        SetupStoredBounties(DefaultBounties());
        _eventRepositoryMock
            .Setup(repository => repository.Get(It.IsAny<string>()))
            .Throws(new EventNotFoundException("unknown event"));

        Assert.Throws<EventNotFoundException>(() => _engine.GetBounty(Merchants.Blacksmith));
    }

    [Fact]
    public void GetBounty_CachesEventAndDoesNotQueryDataStorageOrRepositoryAgain()
    {
        SetupStoredBounties(DefaultBounties());
        Event expected = CreateEvent(Event.AbyssTowerCleared);
        _eventRepositoryMock.Setup(repository => repository.Get(Event.AbyssTowerCleared)).Returns(expected);

        Event first = _engine.GetBounty(Merchants.Blacksmith);
        Event second = _engine.GetBounty(Merchants.Blacksmith);

        Assert.Same(expected, first);
        Assert.Same(expected, second);
        _eventRepositoryMock.Verify(repository => repository.Get(Event.AbyssTowerCleared), Times.Once);
        _clientMock.Verify(client => client.GetDataStorageValue("merchant_bounties"), Times.Once);
    }

    [Fact]
    public void Dispose_ClearsBountyCache()
    {
        SetupStoredBounties(DefaultBounties());
        _eventRepositoryMock.Setup(repository => repository.Get(Event.AbyssTowerCleared)).Returns(CreateEvent(Event.AbyssTowerCleared));

        _engine.GetBounty(Merchants.Blacksmith);
        _engine.Dispose();
        _engine.GetBounty(Merchants.Blacksmith);

        _eventRepositoryMock.Verify(repository => repository.Get(Event.AbyssTowerCleared), Times.Exactly(2));
        _clientMock.Verify(client => client.GetDataStorageValue("merchant_bounties"), Times.Exactly(2));
    }
}
