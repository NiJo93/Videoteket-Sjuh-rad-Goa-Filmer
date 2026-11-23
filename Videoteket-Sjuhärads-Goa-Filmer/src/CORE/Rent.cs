namespace CORE;

<<<<<<< HEAD
namespace CORE;
{
    public class Rent
    {
        public int Id { get; set; }
        public int CustomerId {  get; set; }
        public Customer Customer { get; set; } = null;
        public RentStatus Status { get; set; } = RentStatus.Active;
        public List<MovieToRent> Items { get; set;} = new();
    }
}
=======
public class Rent : RentStatus
{
    public int Id {get; set;}
    public int CustomerId {get; set;}
    public ERentStatus eRentStatus {get; set;} = ERentStatus.Active;

}
>>>>>>> 00cf1477b5d787226b1c645f36afb1ce491e9bc9
