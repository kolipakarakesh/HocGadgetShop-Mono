using HocGadgetShopAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using System.Text.Json.Serialization;


namespace HocGadgetShopAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        [HttpPost]
        public ActionResult SaveInventoryData(InventoryDtoRequest inventoryDto)
        {
            SqlConnection connection = new SqlConnection
            {
                ConnectionString = "Data Source=Rakesh;Initial Catalog=HocGadgetShop;Integrated Security=True;" +
                                    "TrustServerCertificate=True;Encrypt=False;"
            };
            SqlCommand sqlCommand = new SqlCommand()
            {
                CommandText = "sp_Create_Inventory",
                CommandType = CommandType.StoredProcedure,
                Connection = connection
            };
            connection.Open();
            sqlCommand.Parameters.AddWithValue("@ProductId", inventoryDto.ProductId);
            sqlCommand.Parameters.AddWithValue("@ProductName", inventoryDto.ProductName);
            sqlCommand.Parameters.AddWithValue("@QtyAvailable", inventoryDto.QtyAvailable);
            sqlCommand.Parameters.AddWithValue("@ReorderPoint", inventoryDto.ReorderPoint);
            sqlCommand.ExecuteNonQuery();
            connection.Close();

            return Ok(inventoryDto);
        }

        [HttpGet]
        public ActionResult GetInventoryData()
        {
            SqlConnection connection = new SqlConnection
            {
                ConnectionString = "Data Source=Rakesh;Initial Catalog=HocGadgetShop;Integrated Security=true;" +
                                "TrustServerCertificate=true;Encrypt=false;"
            };
            SqlCommand sqlCommand = new SqlCommand()
            {
                CommandText = "sp_GetInventoryData",
                CommandType = CommandType.StoredProcedure,
                Connection = connection
            };
            List<InventoryDtoRequest> response = new List<InventoryDtoRequest>();
            connection.Open();
            using(SqlDataReader sqlDataReader= sqlCommand.ExecuteReader())
            {
                while (sqlDataReader.Read())
                {

                    InventoryDtoRequest dtoRequest=new InventoryDtoRequest();
                    dtoRequest.ProductId = Convert.ToInt32(sqlDataReader["ProductId"]);
                    dtoRequest.ProductName = Convert.ToString(sqlDataReader["ProductName"]);
                    dtoRequest.QtyAvailable = Convert.ToInt32(sqlDataReader["QtyAvailable"]);
                    dtoRequest.ReorderPoint = Convert.ToInt32(sqlDataReader["ReorderPoint"]);

                    response.Add(dtoRequest);
                }
            }
            connection.Close();
            //return Ok(JsonConvert.SerializeObject(response));
            return Ok(response);
        }

        [HttpDelete]
        public ActionResult DeleteInventoryData(int productId)
        {
            SqlConnection connection = new SqlConnection
            {
                ConnectionString = "Data Source=Rakesh;Initial Catalog=HocGadgetShop;Integrated Security=true;" +
                                "TrustServerCertificate=true;Encrypt=false;"
            };
            SqlCommand command = new SqlCommand()
            {
                CommandText = "sp_DeleteInventoryData",
                CommandType= CommandType.StoredProcedure,
                Connection=connection
            };
            connection.Open() ;
            command.Parameters.AddWithValue("@productId", productId);
            command.ExecuteNonQuery();
            connection.Close() ;

            return Ok();
        }


        [HttpPut]
        public ActionResult UpdateInventoryData(InventoryDtoRequest inventoryDto)
        {
            SqlConnection connection = new SqlConnection
            {
                ConnectionString = "Data Source=Rakesh;Initial Catalog=HocGadgetShop;Integrated Security=True;" +
                                    "TrustServerCertificate=True;Encrypt=False;"
            };
            SqlCommand sqlCommand = new SqlCommand()
            {
                CommandText = "sp_UpdateInventoryData",
                CommandType = CommandType.StoredProcedure,
                Connection = connection
            };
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

