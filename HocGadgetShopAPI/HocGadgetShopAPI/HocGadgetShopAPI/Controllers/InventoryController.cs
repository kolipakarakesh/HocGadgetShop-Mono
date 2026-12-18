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

            return Ok("Inventory Details Saved Successfully");
        }
    }
}

