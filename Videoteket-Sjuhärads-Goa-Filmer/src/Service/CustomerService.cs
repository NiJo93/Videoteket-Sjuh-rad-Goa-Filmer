using DB;
using CORE;

namespace Service;

public class CustomerService
{
    private readonly CustomerRepository customerRepo;
    private readonly InputService input;

    public CustomerService(CustomerRepository customerRepository, InputService inputservice)
    {
        customerRepo = customerRepository;
        input = inputservice;
    }

    public void AddCustomer()
    {
        Customer newCustomer = new();
        input.GetCustomerInput(newCustomer);
        customerRepo.AddCustomer(newCustomer);
    }

}
