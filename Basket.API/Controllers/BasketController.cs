using Basket.API.DTOs;
using Basket.API.Entities;
using BuildingBlocks.Messaging.Events;
using MassTransit;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace Basket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasketController : ControllerBase
    {
        private readonly IDistributedCache _redisCache;
        private readonly IPublishEndpoint _publishEndpoint;
        public BasketController(IDistributedCache redisCache, IPublishEndpoint publishEndpoint)
        {
            _redisCache = redisCache;
            _publishEndpoint = publishEndpoint;
        }

        [HttpGet("{username}")]
        public async Task<ActionResult<ShoppingCart>> GetaBasket(string username)
        {
            var basketString  = await _redisCache.GetStringAsync(username);

            //if basket empty, return a new basket
            if(string.IsNullOrEmpty(basketString))
            {
                return Ok(new ShoppingCart(username));
            }

            return Ok(JsonSerializer.Deserialize<ShoppingCart>(basketString));

        }

        [HttpPost]
        public async  Task<ActionResult<ShoppingCart>> UpdateBasket([FromBody] ShoppingCart basket)
        {
            //Serialize the object to json
            var json = JsonSerializer.Serialize(basket);

            //Save to Radis (Key = Username)
            await _redisCache.SetStringAsync(basket.UserName, json);

            return Ok(basket);
        }

        [HttpDelete("{username}")]
        public async Task<IActionResult> DeleteBasket(string username)
        {
            await _redisCache.RemoveAsync(username);

            return Ok();
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] BasketCheckoutDto basketCheckoutDto)
        {
            //1.get existing basket
            var basketString  = await _redisCache.GetStringAsync(basketCheckoutDto.UserName);
            if (string.IsNullOrEmpty(basketString))
            {
                return BadRequest("Basket is empty");
            }

            var basket = JsonSerializer.Deserialize<ShoppingCart>(basketString);

            //2.create event
            var eventMessage = new BasketCheckoutEvent
            {
                UserName = basketCheckoutDto.UserName,
                TotalPrice = basket.TotalPrice,
                FirstName = basketCheckoutDto.FirstName,
                LastName = basketCheckoutDto.LastName,
                EmailAddress = basketCheckoutDto.EmailAddress
            };

            //3.publish event to RabbitMQ
            await _publishEndpoint.Publish(eventMessage);

            //4.empty the basket
            await _redisCache.RemoveAsync(basketCheckoutDto.UserName);

            return Accepted();
        }

    }
}
