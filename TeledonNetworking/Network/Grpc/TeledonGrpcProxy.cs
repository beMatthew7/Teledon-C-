using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Grpc.Core;
using Grpc.Net.Client;
using Teledon.Networking.Grpc; 
using TeledonModel.Domain;
using TeledonServices.Services;

namespace TeledonNetwork.Network.Grpc
{
    public class TeledonGrpcProxy : ITeledonServices
    {
        private readonly TeledonService.TeledonServiceClient _client;
        private readonly GrpcChannel _channel;
        private ITeledonObserver _clientObserver;

        public TeledonGrpcProxy(string host, int port)
        {
            _channel = GrpcChannel.ForAddress($"http://{host}:{port}");
            _client = new TeledonService.TeledonServiceClient(_channel);
        }

        public Volunteer Login(string username, string password, ITeledonObserver client)
        {
            var request = new LoginRequest { Username = username, Password = password };
            
            try
            {
                var response = _client.Login(request);
                _clientObserver = client;

                _ = Task.Run(() => SubscribeToUpdatesAsync(username));

                var volunteer = new Volunteer(response.Username, response.Password)
                {
                    Id = long.Parse(response.Id)
                };
                return volunteer;
            }
            catch (RpcException e)
            {
                throw new Exception($"Eroare la login: {e.Status.Detail}"); 
            }
        }

        private async Task SubscribeToUpdatesAsync(string username)
        {
            var userDto = new VolunteerDto { Username = username };
            using var call = _client.SubscribeToUpdates(userDto);

            try
            {
                await foreach (var update in call.ResponseStream.ReadAllAsync())
                {
                    if (update.Type == "CHARITY_CASE_UPDATED" && update.PayloadCase == UpdateNotification.PayloadOneofCase.CharityCase)
                    {
                        var charityCase = GetCharityCaseFromDto(update.CharityCase);
                        _clientObserver?.CharityCaseUpdated(charityCase);
                    }
                    else if (update.Type == "DONOR_UPDATED" && update.PayloadCase == UpdateNotification.PayloadOneofCase.Donor)
                    {
                        var donor = GetDonorFromDto(update.Donor);
                        _clientObserver?.DonorUpdated(donor);
                    }
                }
            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.Cancelled)
            {
                Console.WriteLine("Stream-ul de notificari a fost inchis.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Eroare la stream: {ex.Message}");
            }
        }

        public void Logout(Volunteer volunteer, ITeledonObserver client)
        {
            var request = new VolunteerDto 
            { 
                Id = volunteer.Id.ToString(), 
                Username = volunteer.Username
            };
            try
            {
                _client.Logout(request);
                _channel.Dispose(); 
            }
            catch (RpcException e)
            {
                throw new Exception($"Eroare la logout: {e.Status.Detail}");
            }
        }

        public IEnumerable<CharityCase> FindAllCharityCases()
        {
            try
            {
                var response = _client.FindAllCharityCases(new Empty());
                return response.Cases.Select(GetCharityCaseFromDto).ToList();
            }
            catch (RpcException e)
            {
                throw new Exception($"Eroare la preluarea cazurilor: {e.Status.Detail}");
            }
        }

        public Donation SaveDonation(Donation donation)
        {
            try
            {
                var request = GetDonationDto(donation);
                var response = _client.SaveDonation(request);
                return GetDonationFromDto(response);
            }
            catch (RpcException e)
            {
                throw new Exception($"Eroare la salvarea donatiei: {e.Status.Detail}");
            }
        }

        public IEnumerable<Donor> FindAllDonors()
        {
            try
            {
                var response = _client.FindAllDonors(new Empty());
                return response.Donors.Select(GetDonorFromDto).ToList();
            }
            catch (RpcException e)
            {
                throw new Exception($"Eroare la preluarea donatorilor: {e.Status.Detail}");
            }
        }

        public IEnumerable<Donor> FindDonorsByName(string name)
        {
            try
            {
                var request = new StringRequest { Value = name };
                var response = _client.FindDonorsByName(request);
                return response.Donors.Select(GetDonorFromDto).ToList();
            }
            catch (RpcException e)
            {
                throw new Exception($"Eroare la cautare donatori: {e.Status.Detail}");
            }
        }

        public void UpdateDonor(Donor donor)
        {
            try
            {
                var request = GetDonorDto(donor);
                _client.UpdateDonor(request);
            }
            catch (RpcException e)
            {
                throw new Exception($"Eroare la update donator: {e.Status.Detail}");
            }
        }

        public void UpdateCharityCaseTotal(CharityCase charityCase)
        {
            try
            {
                var request = GetCharityCaseDto(charityCase);
                _client.UpdateCharityCaseTotal(request);
            }
            catch (RpcException e)
            {
                throw new Exception($"Eroare la update caz: {e.Status.Detail}");
            }
        }

        public Donor SaveDonor(Donor donor)
        {
            try
            {
                var request = GetDonorDto(donor);
                var response = _client.SaveDonor(request);
                return GetDonorFromDto(response);
            }
            catch (RpcException e)
            {
                throw new Exception($"Eroare la salvare donator: {e.Status.Detail}");
            }
        }


        private CharityCase GetCharityCaseFromDto(CharityCaseDto dto)
        {
            return new CharityCase(dto.Name, dto.TotalAmount)
            {
                Id = long.Parse(dto.Id)
            };
        }

        private CharityCaseDto GetCharityCaseDto(CharityCase charityCase)
        {
            return new CharityCaseDto
            {
                Id = charityCase.Id == 0 ? "0" : charityCase.Id.ToString(),
                Name = charityCase.Name ?? "",
                TotalAmount = charityCase.TotalAmount
            };
        }

        private Donor GetDonorFromDto(DonorDto dto)
        {
            return new Donor(dto.FirstName, dto.LastName, dto.Address, dto.PhoneNumber)
            {
                Id = long.Parse(dto.Id)
            };
        }

        private DonorDto GetDonorDto(Donor donor)
        {
            return new DonorDto
            {
                Id = donor.Id == 0 ? "0" : donor.Id.ToString(),
                FirstName = donor.FirstName ?? "",
                LastName = donor.LastName ?? "",
                Address = donor.Address ?? "",
                PhoneNumber = donor.PhoneNumber ?? ""
            };
        }

        private Donation GetDonationFromDto(DonationDto dto)
        {
            var donor = GetDonorFromDto(dto.Donor);
            var charityCase = GetCharityCaseFromDto(dto.CharityCase);
            return new Donation(charityCase, donor, dto.Amount)
            {
                Id = long.Parse(dto.Id)
            };
        }

        private DonationDto GetDonationDto(Donation donation)
        {
            return new DonationDto
            {
                Id = donation.Id == 0 ? "0" : donation.Id.ToString(),
                Amount = donation.Amount,
                Donor = GetDonorDto(donation.Donor),
                CharityCase = GetCharityCaseDto(donation.CharityCase)
            };
        }
    }
}