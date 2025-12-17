using Microsoft.Data.SqlClient;
using PizzaMizza.Models;
using PizzaMizza.Service;
using PizzaMizza.Service.Impl;
using System.Data;

namespace PizzaMizza
{
    public class Program
    {
        static void Main(string[] args)
        {
            SqlConnection connection = new SqlConnection("Server = .; Database = PizzaMizzaDb; Trusted_connection = true; TrustServerCertificate = true");
            connection.Open();
        start:
            Console.WriteLine("--------------------PizzaMizza - ya Xos Gelmisiniz--------------------");
            Console.WriteLine("1. Butun Pizzalari gor");
            Console.WriteLine("2. Pizza elave et");
            Console.WriteLine("3. Pizza Sil");
            Console.WriteLine("4. EXIT");
            Console.Write("Secim edin: ");
            string? input = Console.ReadLine();


            switch (input)
            {
                case "1":
                    GetAllPizza(connection);
                    break;
                case "2":
                    Console.WriteLine("--------------------Pizza Elave et--------------------");
                nameInp:
                    Console.Write("Pizza Name dagil edin: ");
                    string? pizzaName = Console.ReadLine();
                    if (pizzaName == null || pizzaName.Length < 3)
                    {
                        Console.WriteLine("Zehmet Olmasa Duzgun deeyr gonderin");
                        goto nameInp;
                    }

                priceInp:
                    Console.Write("Pizza qiymetin dagil edin: ");
                    string? pizzaPrice = Console.ReadLine();
                    var isParse = decimal.TryParse(pizzaPrice, out decimal price);
                    if (!isParse || price < 0)
                    {
                        Console.WriteLine("Zehmet Olmasa Duzgun deeyr gonderin");
                        goto priceInp;
                    }

                ingrediInp:
                    Console.Write("Pizza ingrident sayini dagil edin: ");
                    string? ingrCo = Console.ReadLine();
                    var isParseIng = int.TryParse(ingrCo, out int ingredientCount);
                    if (!isParseIng)
                    {
                        Console.WriteLine("Zehmet Olmasa Duzgun deeyr gonderin");
                        goto ingrediInp;
                    }

                    SqlCommand insertCommand = new SqlCommand($"insert into Pizzas(Name , Price ,Ingredient_count) values(@Name,@Price,@IngredientCount)", connection);
                    insertCommand.Parameters.AddWithValue("@Name", pizzaName);
                    insertCommand.Parameters.AddWithValue("@Price", price);
                    insertCommand.Parameters.AddWithValue("@IngredientCount", ingredientCount);
                    var insertResult = insertCommand.ExecuteNonQuery();
                    if (insertResult > 0)
                        Console.WriteLine("Pizza ugurlar elave olundu");
                    break;
                case "3":
                    GetAllPizza(connection);
                deletIdInp:
                    Console.Write("Silmek istediyiniz pizzani secin: ");
                    string? pizzaId = Console.ReadLine();
                    var realId =  int.TryParse(pizzaId, out int id);
                    if(!realId)
                    {
                        Console.WriteLine("Zehmet Olmasa Duzgun deeyr gonderin");
                        goto deletIdInp;
                    }

                    SqlCommand command = new SqlCommand($"Delete from Pizzas where id = @Id" , connection);
                    command.Parameters.AddWithValue("@Id", id);
                    var resultSet = command.ExecuteNonQuery();
                    if (resultSet == 0)
                    {
                        Console.WriteLine("Daxil etdiyinz ID uygun mehsul yoxdur");
                    }else
                    {
                        Console.WriteLine("Mehsul ugurnan silindi");
                    }
                    break;
                case "4":
                    connection.Close();
                    return;
                default:
                    Console.WriteLine("Duzgun dagil olunmayib");
                    break;
            }
            goto start;


        }

        private static void GetAllPizza(SqlConnection connection)
        {
            Console.WriteLine("--------------------Butun Pizzalar \\--------------------");
            SqlCommand command = new SqlCommand("select * from Pizzas", connection);
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataSet ds = new();
            adapter.Fill(ds);
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                Console.WriteLine($"{row["Id"]}.  {row["Name"]}  ,  {row["Price"]}  , {row["Ingredient_count"]}");
            }
        }
    }
}
