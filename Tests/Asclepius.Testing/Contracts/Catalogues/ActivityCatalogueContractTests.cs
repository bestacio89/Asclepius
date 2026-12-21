using Asclepius.Contracts.Catalogues;
using FluentAssertions;

namespace Asclepius.Testing.Contracts.Catalogues;

public sealed class ActivityCatalogueContractTests
{
    [Fact]
    public void Catalogue_Contracts_Should_Contain_Only_Shared_Response_Data()
    {
        typeof(ActivityCatalogueResponse).GetProperties().Select(property => property.Name)
            .Should().Equal(nameof(ActivityCatalogueResponse.Roles));

        typeof(RoleCatalogueEntryResponse).GetProperties().Select(property => property.Name)
            .Should().Equal(
                nameof(RoleCatalogueEntryResponse.Id),
                nameof(RoleCatalogueEntryResponse.Name),
                nameof(RoleCatalogueEntryResponse.Description),
                nameof(RoleCatalogueEntryResponse.Templates));

        typeof(ActivityTemplateResponse).GetProperties().Select(property => property.Name)
            .Should().Equal(
                nameof(ActivityTemplateResponse.Id),
                nameof(ActivityTemplateResponse.RoleId),
                nameof(ActivityTemplateResponse.Title),
                nameof(ActivityTemplateResponse.TechSummary),
                nameof(ActivityTemplateResponse.PlainSummary));
    }
}
