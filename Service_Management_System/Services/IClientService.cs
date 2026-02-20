using Service_Management_System.Models.Entitys;

namespace Service_Management_System.Services
{
    public interface IClientService
    {
        List<Client> GetAllClients();
        Client GetClientById(int id);
        void AddClient(Client client);
        void UpdateClient(Client client);
        void DeleteClient(int id);
    }
}
