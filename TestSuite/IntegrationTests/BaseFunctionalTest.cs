namespace TestSuite.IntegrationTests
{
    public class BaseFunctionalTest : IClassFixture<CustomWebApplicationFactory>
    {
        public BaseFunctionalTest(CustomWebApplicationFactory factory)
        {
            HttpClient = factory.CreateClient();

        }
        protected HttpClient HttpClient { get; init; }
    }
}
