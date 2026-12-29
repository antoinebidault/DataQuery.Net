using DataQuery.Net.Model;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using Xunit;

namespace DataQuery.Net.Tests
{
    public class DataQueryFilterParam_Tests : IClassFixture<DataQueryConfigFixture>
    {
        DataQueryConfigFixture fixture;

        public DataQueryFilterParam_Tests(DataQueryConfigFixture fixture)
        {
            this.fixture = fixture;
        }

        [Fact]
        public void DataQueryFilterPAramToBeWellParsed()
        {
            DataQueryFilterParams result = new DataQueryFilterParams()
            {
                Aggregate = false,
                Size = 10,
                Page = 1,
                Dimensions = new[] { "U_Name", "U_Email", "US_Date", "US_NbConnexion" },
                Asc = true,
                Filters = "U_Name=~Jean Marc%"
            };

            var cleanFilter = result.Parse(fixture.Config);

            Assert.Equal(4, cleanFilter.Dimensions.Count);
            //  Assert.Equal(cleanFilter.DateDebut.Value.Date, DateTime.Now.AddDays(-2).Date);
        }

        [Theory]
        [InlineData("U_Name==a),(U_Name==b", true)]
        [InlineData("(U_Name==a", true)]
        [InlineData("(US_NbConnexion>1;U_Name==a)", true)]
        [InlineData("(U_Name==a,U_Name==b);U_Email==c", false)]
        [InlineData("((U_Name==a,U_Name==b);U_Email==c)", false)]
        [InlineData("U_Name==a\\)", false)]
        public async Task FilterCannotCloseTheWhereGroup(string filters, bool rejected)
        {
            var filter = new DataQueryFilterParams { Dimensions = new[] { "U_Name" }, Filters = filters }.Parse(fixture.Config);
            var builder = new DataQuerySqlServerBuilder(new DataQueryOptions { ConnectionString = "" });

            // No database here: an accepted filter fails later, when the connection opens
            var error = await Record.ExceptionAsync(() => builder.QueryAsync(fixture.Config, filter));

            Assert.IsType(rejected ? typeof(DataQueryException) : typeof(InvalidOperationException), error);
        }
    }
}
