namespace ConnectorLib.JSON.Tests;

[TestClass]
public class VersionResponseTests
{
    [TestMethod]
    public void SourceTypesExposeExpectedBehavior() =>
        MethodBehaviorAssertions.AssertSourceTypeBehavior(typeof(ConnectorLib.JSON.EffectResponse).Assembly, new[] { "ConnectorLib.JSON.VersionResponse" });

    [TestMethod]
    public void TryParseReadsOptionalVersionMetadata()
    {
        const string payload = "{\"id\":0,\"type\":252,\"version\":\"9.3.1\",\"codename\":\"Dewey Bravo\",\"team\":\"github.com/harbourmasters\",\"commit\":\"d4bf652\"}";

        Assert.IsTrue(SimpleJSONResponse.TryParse(payload, out SimpleJSONResponse? response));
        VersionResponse versionResponse = (VersionResponse)response!;

        Assert.AreEqual((uint)0, versionResponse.id);
        Assert.AreEqual(ResponseType.Version, versionResponse.type);
        Assert.AreEqual("9.3.1", versionResponse.version.ToString());
        Assert.AreEqual("Dewey Bravo", versionResponse.codename);
        Assert.AreEqual("github.com/harbourmasters", versionResponse.team);
        Assert.AreEqual("d4bf652", versionResponse.commit);
    }

    [TestMethod]
    public void TryParseAllowsVersionMetadataToBeOmitted()
    {
        const string payload = "{\"id\":0,\"type\":252,\"version\":\"9.3.1\"}";

        Assert.IsTrue(SimpleJSONResponse.TryParse(payload, out SimpleJSONResponse? response));
        VersionResponse versionResponse = (VersionResponse)response!;

        Assert.IsNull(versionResponse.codename);
        Assert.IsNull(versionResponse.team);
        Assert.IsNull(versionResponse.commit);
    }
}
