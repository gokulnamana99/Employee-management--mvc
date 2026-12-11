using Microsoft.AspNetCore.Mvc;
using mvcdatabase.Models;


namespace mvcdatabase.Controllers
{
    public class CustomerController : Controller
    {
        ICustomerRepository obj;
        public CustomerController(ICustomerRepository obj)
        {
            this.obj = obj;
        }
        public ViewResult DisplayCustomers()
        {
            return View(obj.Customers_Select());
        }
        public ViewResult DisplayCustomer(int Custid)
        {
            return View(obj.Customer_Select(Custid));
        }
        public ViewResult AddCustomer()
        {
            return View();
        }
        [HttpPost]
        public RedirectToActionResult AddCustomer(Customer customer)
        {
            obj.Customer_Insert(customer); 
            return RedirectToAction("DisplayCustomers");
        }
       
        public RedirectToActionResult UpdateCustomer(Customer customer)
        {
            obj.Customer_Update(customer); 
            return RedirectToAction("DisplayCustomers");
        }
        public RedirectToActionResult DeleteCustomer(int Custid)
        {
            obj.Customer_Delete(Custid); 
            return RedirectToAction("DisplayCustomers");
        }
        public ViewResult EditCustomer(int Custid)
        {
            return View(obj.Customer_Select(Custid));
        }
    }
}
