using Microsoft.Data.SqlClient;
using PizzaMizza.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaMizza.Service.Impl
{
    public class PizzaService : IService<Pizza>
    {
        private readonly string _connectionUrl = "Server = .; Database = PizzaMizzaDb; Trusted_connection = true; TrustServerCertificate = true";

       
        public Pizza Create(Pizza entity)
        {
            return null;
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<Pizza> GetAll()
        {
            List<Pizza> pizzas = new List<Pizza>();
            SqlConnection _connection = new SqlConnection(_connectionUrl);
            _connection.Open();
            SqlCommand cmd = new SqlCommand("Select * from Pizzas",_connection);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataSet dataSet = new();
            adapter.Fill(dataSet);
            foreach (Pizza row in dataSet.Tables[0].Rows)
            {
                pizzas.Add(row);
            }

            return pizzas;
        }

        public Pizza GetById(int id)
        {
            throw new NotImplementedException();
        }
    }
}
