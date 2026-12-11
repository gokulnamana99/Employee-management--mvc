
namespace mvcdatabase.Models
{
    public class CustomerSQLRepository : ICustomerRepository
    {
        private readonly MVCCoreDbcontext context;

        public CustomerSQLRepository(MVCCoreDbcontext context)
        {
            this.context = context;
        }
        public List<Customer> Customers_Select()
        {
            var Customers = context.Customers.Where(C => C.Status == true).ToList();
            return Customers;
        }

        public void Customer_Delete(int Custid)
        {
            Customer customer = context.Customers.Find(Custid);
            customer.Status = false;
            context.SaveChanges();
        }

        public void Customer_Insert(Customer customer)
        {
            context.Customers.Add(customer);
            context.SaveChanges();
        }

        public Customer Customer_Select(int Custid)
        {
            Customer Customer = context.Customers.Find(Custid);
            if(Customer == null)
            {
                throw new Exception("No Customer ");
            }
            return Customer;
        }

        public void Customer_Update(Customer customer)
        {
            customer.Status = true;
            context.Update(customer);
            context.SaveChanges();
        }
    }
}
