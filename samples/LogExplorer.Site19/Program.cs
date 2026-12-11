// This site's database belongs to Umbraco 19; refuse to boot on another major so it is never
// upgraded (or downgraded) by accident. Build and run it with `-p:UmbracoMajor=19` (ADR 0010, ADR 0031).
int umbracoMajor = typeof(Umbraco.Cms.Core.Constants).Assembly.GetName().Version!.Major;
if (umbracoMajor != 19)
{
    throw new InvalidOperationException(
        $"LogExplorer.Site19 needs Umbraco 19 but was built against Umbraco {umbracoMajor}. "
            + "Run it with: dotnet run --project samples/LogExplorer.Site19 -p:UmbracoMajor=19"
    );
}
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.CreateUmbracoBuilder().AddBackOffice().AddWebsite().AddComposers().Build();

WebApplication app = builder.Build();

await app.BootUmbracoAsync();

app.UseUmbraco()
    .WithMiddleware(u =>
    {
        u.UseBackOffice();
        u.UseWebsite();
    })
    .WithEndpoints(u =>
    {
        u.UseBackOfficeEndpoints();
        u.UseWebsiteEndpoints();
    });

await app.RunAsync();
