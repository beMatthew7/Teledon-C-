using TeledonModel.Domain;

namespace TeledonServices.Services;

public interface ITeledonObserver
{
    void CharityCaseUpdated(CharityCase updatedCharityCase);
    void DonorUpdated(Donor updatedDonor);
}