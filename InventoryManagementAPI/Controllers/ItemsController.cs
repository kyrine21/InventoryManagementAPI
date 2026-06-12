using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AppServiceV2;
using ItemModels;
namespace InventoryManagementAPI.Controllers
{
    [ApiController]
    [Route("api/items")]
    public class ItemsController : ControllerBase
    {
        private readonly ItemService _appservice;

        public ItemsController()
        {
            _appservice = new ItemService();

        }

        [HttpGet]
        public ActionResult<IEnumerable<Items>> getAllItems()
        {
            var items = _appservice.getAllItems();
            return Ok(items);
        }

        [HttpPost]
        public IActionResult CreateItems([FromBody] Models.ItemViewModel items)
        {
            if (items == null)
            {
                return BadRequest("Item data is required.");
            }

            var newItem = new Items
            {
                itemName = items.itemName,
                itemCount = items.itemCount
            };

            var created = _appservice.addItem(newItem);

            if (!created)
            {
                return Conflict("Item could not be created.");
            }

            return CreatedAtAction(
                nameof(getAllItems),
                new { index = newItem.itemName },
                newItem);
        }

            [HttpPatch("{itemID}")]
            public IActionResult UpdateItem(int itemID,[FromBody] Models.ItemViewModel items){
                if (items == null)
                {
                    return BadRequest("Item data is required.");
                }

                bool updated = _appservice.updateItem(itemID, items.itemCount);

                if (!updated)
                {
                    return NotFound();
                }

                return Ok();
            }

            [HttpDelete("{itemID}")]
            public IActionResult DeleteAccount(int itemID)
            {
                var existingAccount = _appservice.getAllItems();

                if (existingAccount == null)
                {
                    return NotFound();
                }

                _appservice.deleteItem(itemID);

                return Ok();
            }


    }
}
