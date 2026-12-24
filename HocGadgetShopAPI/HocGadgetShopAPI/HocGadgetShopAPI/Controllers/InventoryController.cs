using HocGadgetShopAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;

namespace HocGadgetShopAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly string connectionString;
        public InventoryController(IConfiguration configuration) 
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpPost]
        public ActionResult SaveInventoryData(InventoryDtoRequest inventoryDto)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
                { 
                   using(SqlCommand sqlCommand = new SqlCommand("sp_Create_Inventory", connection))
                       {
                    
                            sqlCommand.CommandType = CommandType.StoredProcedure;
                            sqlCommand.Parameters.AddWithValue("@ProductId", inventoryDto.ProductId);
                            sqlCommand.Parameters.AddWithValue("@ProductName", inventoryDto.ProductName);
                            sqlCommand.Parameters.AddWithValue("@QtyAvailable", inventoryDto.QtyAvailable);
                            sqlCommand.Parameters.AddWithValue("@ReorderPoint", inventoryDto.ReorderPoint);

                            connection.Open();
                            sqlCommand.ExecuteNonQuery();
                            
                       }
                }

            return Ok(inventoryDto);
        }

        [HttpGet]
        public ActionResult GetInventoryData()
        {
            List<InventoryDtoRequest> response = new List<InventoryDtoRequest>();
            using (SqlConnection connection = new SqlConnection(connectionString))
                {
                using (SqlCommand sqlCommand = new SqlCommand("sp_GetInventoryData", connection))
                {
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    connection.Open();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {

                            InventoryDtoRequest dtoRequest = new InventoryDtoRequest();
                            dtoRequest.ProductId = Convert.ToInt32(sqlDataReader["ProductId"]);
                            dtoRequest.ProductName = Convert.ToString(sqlDataReader["ProductName"]);
                            dtoRequest.QtyAvailable = Convert.ToInt32(sqlDataReader["QtyAvailable"]);
                            dtoRequest.ReorderPoint = Convert.ToInt32(sqlDataReader["ReorderPoint"]);

                            response.Add(dtoRequest);
                        }
                    }
                }
            }
           return Ok(response);
        }

        [HttpDelete]
        public ActionResult DeleteInventoryData(int productId)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand("sp_DeleteInventoryData", connection);
            command.CommandType= CommandType.StoredProcedure;
          
            connection.Open() ;
            command.Parameters.AddWithValue("@productId", productId);
            command.ExecuteNonQuery();
            connection.Close() ;

            return Ok();
        }


        [HttpPut]
        public ActionResult UpdateInventoryData(InventoryDtoRequest inventoryDto)
        {
            SqlConnection connection = new SqlConnection(connectionString) ;
            SqlCommand sqlCommand = new SqlCommand("sp_UpdateInventoryData", connection);
            sqlCommand.CommandType= CommandType.StoredProcedure;
           
            connection.Open();
            sqlCommand.Parameters.AddWithValue("@ProductId", inventoryDto.ProductId);
            sqlCommand.Parameters.AddWithValue("@ProductName", inventoryDto.ProductName);
            sqlCommand.Parameters.AddWithValue("@QtyAvailable", inventoryDto.QtyAvailable);
            sqlCommand.Parameters.AddWithValue("@ReorderPoint", inventoryDto.ReorderPoint);
            sqlCommand.ExecuteNonQuery();
            connection.Close();

            return Ok(inventoryDto);
        }

    }
}

