using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ShrDSC
{
    public class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public int Qantity { get; set; }

    }
    interface IExpired
    {
        bool ISExpired();
    }
    interface IsShippe
    {
        string GetName();
        double GetWeghit();
    }
   
    class Chesse : Product, IExpired, IsShippe
    {
        public DateTime ExpiredDate { get; set; }
        public double Wight {  get; set; }
        public string GetName()
        {
            return Name;
        }

        public double GetWeghit()
        {
            return Wight;
        }

        public bool ISExpired()
        {
            if(ExpiredDate < DateTime.Now)
                return true;
            return false;
        }
    }
    class TV : Product, IsShippe
    {
        public double Weghit { get; set; }
        public string GetName()
        {
            return Name;
        }

        public double GetWeghit()
        {
            return Weghit;
        }
    }
    class Biscuit : Product, IExpired
    {
        public DateTime ExpiredDate { get; set; }

        public bool ISExpired()
        {
            return DateTime.Now > ExpiredDate;
        }
    }
    class MobileScratchCards : Product
    {

    }
    class CartItem
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }
    }
    class Customer
    {
        public string Name { get; set; }
        public double Balance { get; set; }
        public Customer(string Name, double Balance)
        {
            this.Name = Name;
            this.Balance = Balance;
        }
        public List<CartItem> Cart = new List<CartItem>();
        // add to cart
        public void AddToCard(Product product, int quantity)
        {
            try
            {
                if (product == null)
                    throw new Exception(" Product Mustn't Be Null");
                if (product.Qantity < quantity)
                    throw new Exception($" Availbe Qantity is {product.Qantity}");
                Cart.Add(new CartItem
                {
                    Product = product,
                    Quantity = quantity
                });
                Console.WriteLine($" Item {product.Name} added Successfully. ");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error {ex.Message}");
            }
        }
        //remove from cart
        public void RemoveFromCard(string name)
        {
            var find = Cart.FirstOrDefault(o => o.Product.Name == name);
            if (find != null)
                Cart.Remove(find);
        }
    }
    
     class  ShipService
    {
        public static int Ship(List<CartItem> shipedItems)
        {
            Console.WriteLine("** Shipment notice **");
            double TotalWeghit = 0;
            foreach(var  item in shipedItems)
            {
                if(item.Product is IsShippe ship)
                {
                    double ItemWight = ship.GetWeghit(); 
                    TotalWeghit += ItemWight * item.Quantity;
                    Console.WriteLine($"{item.Quantity}x {ship.GetName()}  {ItemWight*item.Quantity}");
                }
            }
            Console.WriteLine($"Total package weight {TotalWeghit/1000}kg");
            return 30;
        }
    }
    class CheckoutService
    {
        public static void Checkout(Customer customer)
        {
            if(!customer.Cart.Any())
            {
                Console.WriteLine(" Cart Is Empty");
                return;
            }
            double SubTotal = 0;
            List<CartItem> ShippesdItem = new List<CartItem>();
            foreach(var item in customer.Cart)
            {
                if(item.Product is IExpired exp && exp.ISExpired())
                {
                    Console.WriteLine($" Item {item.Product.Name} IsExpired");
                    return;
                }
                SubTotal += item.Product.Price * item.Quantity;
                if(item.Product is IsShippe )
                    ShippesdItem.Add(item);
            }
            double shiping = ShippesdItem.Any() ? ShipService.Ship(ShippesdItem) :0;

            double Amount = SubTotal + shiping;
            if (Amount > customer.Balance) 
            {
                Console.WriteLine(" Invalid Balance");
                return;
            }
            customer.Balance -= Amount;
            Console.WriteLine("**  Checkout receipt  **");
            foreach(var item in customer.Cart)
            {
                Console.WriteLine($"{item.Quantity}x {item.Product.Name}   {item.Product.Price * item.Quantity} ");
            }
            Console.WriteLine("------------------------");
            Console.WriteLine($"SubTotal     {SubTotal}");
            Console.WriteLine($"Shipping      {shiping}");
            Console.WriteLine($"Amount        {Amount}");

                
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            //S1.deleteProduct("TV");
            var chesse = new Chesse
            {
                Name="Chesse",
                Price = 200,
                Qantity=10,
                Wight=400,
                ExpiredDate= DateTime.Now.AddDays(30),
            };
            var tv = new TV
            {
                Name = "TV",
                Price = 5000,
                Qantity=5,
                Weghit=5000
            };
            var card = new MobileScratchCards
            {
                Name = "MobileScratchCards",
                Price=1000,
                Qantity=5,
            };
            var Biscuit = new Biscuit
            {
                Name = "Biscuit",
                Price = 150,
                Qantity = 5,
                ExpiredDate = DateTime.Now.AddDays(90)
            };
       
            Customer c1 = new Customer("Sara", 3000);
            c1.AddToCard(chesse, 2);
            c1.AddToCard(Biscuit, 1);
            CheckoutService.Checkout(c1);

        }
    }



}
