using System.Data;

namespace mvcdatabase.Models
{
    public class CustomerXmlrepository : ICustomerRepository
    {
        DataSet ds;
        public CustomerXmlrepository()
        {
            ds = new DataSet();
            ds.ReadXml("Customer.Xml");
            ds.Tables[0].PrimaryKey = new DataColumn[] { ds.Tables[0].Columns["Custid"] };

        }
        public List<Customer> Customers_Select()
        {

            List<Customer> customers = new List<Customer>();
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                Customer obj = new Customer
                {
                    Custid = Convert.ToInt32(dr["Custid"]),
                    Name = (string)dr["Name"],
                    Balance = Convert.ToDecimal(dr["Balance"]),
                    City = (string)dr["City"],
                    Status = Convert.ToBoolean(dr["Status"])

                };
                customers.Add(obj);
            }
            return customers;

        }
        public Customer Customer_Select(int Custid)
        {
            DataRow? dr = ds.Tables[0].Rows.Find(Custid);
            Customer customer = new Customer
            {
                Custid = Convert.ToInt32(dr["Custid"]),
                Name = Convert.ToString(dr["Name"]),
                Balance = Convert.ToDecimal(dr["Balance"]),
                City = Convert.ToString(dr["City"]),
                Status = Convert.ToBoolean(dr["Status"])
            };
            return customer;
        }
        public void Customer_Insert(Customer customer)
        {
            DataRow dr = ds.Tables[0].NewRow();
            dr["Custid"] = customer.Custid;
            dr["Name"] = customer.Name;
            dr["Balance"] = customer.Balance;
            dr["City"] = customer.City;
            dr["Status"] = customer.Status;
            ds.Tables[0].Rows.Add(dr);
            ds.WriteXml("customer.xml");
        }
        public void Customer_Update(Customer customer)
        {
            DataRow? dr = ds.Tables[0].Rows.Find(customer.Custid);
            int Index = ds.Tables[0].Rows.IndexOf(dr);
            ds.Tables[0].Rows[Index]["Name"] = customer.Name;
            ds.Tables[0].Rows[Index]["Balance"] = customer.Balance;
            ds.Tables[0].Rows[Index]["City"] = customer.City;
            ds.WriteXml("customer.xml");
        }
        public void Customer_Delete(int Custid)
        {
            DataRow? dr = ds.Tables[0].Rows.Find(Custid);
            int Index = ds.Tables[0].Rows.IndexOf(dr);
            ds.Tables[0].Rows[Index].Delete();
            ds.WriteXml("customer.xml");
        }
    }
}