namespace DelightAppartment.Core.Services
{
    public interface IRequestService
    {
        void CreateRequest(ApartmentRequest request);
        ApartmentRequest GetRequestById(int id);
        IEnumerable<ApartmentRequest> GetAllRequests();
        void UpdateRequest(ApartmentRequest request);
        void DeleteRequest(int id);
    }
}