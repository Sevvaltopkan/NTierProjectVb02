using Project.Entities.Enums;

namespace Project.WebApi.Models.ResponseModels.AppUserProfiles
{
    public class AppUserProfileResponseModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DataStatus Status { get; set; }
    }
}

