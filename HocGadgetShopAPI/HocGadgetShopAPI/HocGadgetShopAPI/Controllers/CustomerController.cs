using HocGadgetShopAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;

namespace HocGadgetShopAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly string connectionString;
        public CustomerController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpPost]
        public ActionResult CreateCustomerData(CustomerDtoRequest customerDtoRequest)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_CreateCustomerData", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@firstName", customerDtoRequest.FirstName);
                    cmd.Parameters.AddWithValue("@lastName", customerDtoRequest.LastName);
                    cmd.Parameters.AddWithValue("@phoneNum", customerDtoRequest.PhoneNumber);
                    cmd.Parameters.AddWithValue("@regDate", customerDtoRequest.RegistrationDate);
                    cmd.Parameters.AddWithValue("@email", customerDtoRequest.Email);
                    connection.Open();
                    cmd.ExecuteNonQuery();

                }
            }
            return Ok(customerDtoRequest);
        }

        [HttpGet]
        public ActionResult GetCustomerData()
        {
            List<CustomerDtoRequest> response = new List<CustomerDtoRequest>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_getCustomerData", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    connection.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CustomerDtoRequest customerDtoRequest = new CustomerDtoRequest();
                            customerDtoRequest.CustomerId = Convert.ToInt32(reader["CustomerId"]);
                            customerDtoRequest.FirstName = Convert.ToString(reader["FirstName"]);
                            customerDtoRequest.LastName = Convert.ToString(reader["LastName"]);
                            customerDtoRequest.PhoneNumber = Convert.ToString(reader["PhoneNumber"]);
                            customerDtoRequest.RegistrationDate = Convert.ToDateTime(reader["RegistrationDate"]);
                            customerDtoRequest.Email = Convert.ToString(reader["Email"]);
                            response.Add(customerDtoRequest);
                        }
                    }
                }

            }
            return Ok(response);
        }

        [HttpDelete]
        public ActionResult DeleteCustomerData(int CustomerId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_DeleteCustomerData", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@cusId", CustomerId);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            return Ok();
        }

        [HttpPut]
        public ActionResult UpdateCustomerData(CustomerDtoRequest dtoRequest)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_UpdateCustomerData", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@cusId", dtoRequest.CustomerId);
                    cmd.Parameters.AddWithValue("@firstName", dtoRequest.FirstName);
                    cmd.Parameters.AddWithValue("@lastName", dtoRequest.LastName);
                    cmd.Parameters.AddWithValue("@phoneNum", dtoRequest.PhoneNumber);
                    cmd.Parameters.AddWithValue("@regDate", dtoRequest.RegistrationDate);
                    cmd.Parameters.AddWithValue("@email", dtoRequest.Email);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }
                
            }

            return Ok(dtoRequest);
        }
    }
}

