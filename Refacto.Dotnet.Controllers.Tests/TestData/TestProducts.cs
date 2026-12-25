using Refacto.DotNet.Controllers.Domain.Entities;

namespace Refacto.Dotnet.Controllers.Tests.TestData
{
    public static class TestProducts
    {
        public static Product Normal(int available, int leadTime)
        {
            return new Product
            {
                Type = "NORMAL",
                Name = "USB Cable",
                Available = available,
                LeadTime = leadTime
            };
        }

        public static Product Seasonal(int available, int leadTime, DateTime seasonStart, DateTime seasonEnd)
        {
            return new Product
            {
                Type = "SEASONAL",
                Name = "Watermelon",
                Available = available,
                LeadTime = leadTime,
                SeasonStartDate = seasonStart,
                SeasonEndDate = seasonEnd
            };
        }

        public static Product Expirable(int available, DateTime expiryDate)
        {
            return new Product
            {
                Type = "EXPIRABLE",
                Name = "Milk",
                Available = available,
                LeadTime = 15,
                ExpiryDate = expiryDate
            };
        }

        public static Product OfUnknownType(int available)
        {
            return new Product
            {
                Type = "UNKNOWN",
                Name = "Mystery",
                Available = available,
                LeadTime = 10
            };
        }
    }
}
