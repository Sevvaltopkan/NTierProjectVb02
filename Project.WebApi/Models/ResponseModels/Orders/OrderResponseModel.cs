using Project.Entities.Enums;

namespace Project.WebApi.Models.ResponseModels.Orders
{
    public class OrderResponseModel
    {
        public string ShippingAddress { get; set; }
        public int? AppUserId { get; set; }
        public DataStatus Status { get; set; }
    }
}

