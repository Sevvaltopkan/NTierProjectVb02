using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Project.Bll.Dtos;
using Project.Bll.Managers.Abstracts;
using Project.WebApi.Models.RequestModels.OrderDetails;
using Project.WebApi.Models.ResponseModels.OrderDetails;

namespace Project.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderDetailController : ControllerBase
    {
        private readonly IOrderDetailManager _orderDetailManager;
        private readonly IMapper _mapper;

        public OrderDetailController(IOrderDetailManager orderDetailManager, IMapper mapper)
        {
            _orderDetailManager = orderDetailManager;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> OrderDetailsList()
        {
            List<OrderDetailDto> values = await _orderDetailManager.GetAllAsync();
            List<OrderDetailResponseModel> responseModel = _mapper.Map<List<OrderDetailResponseModel>>(values);
            return Ok(responseModel);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderDetail(int id)
        {
            OrderDetailDto value = await _orderDetailManager.GetByIdAsync(id);
            return Ok(_mapper.Map<OrderDetailResponseModel>(value));
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderDetail(CreateOrderDetailRequestModel model)
        {
            OrderDetailDto orderDetail = _mapper.Map<OrderDetailDto>(model);
            await _orderDetailManager.CreateAsync(orderDetail);
            return Ok("Veri ekleme basarılıdır");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateOrderDetail(UpdateOrderDetailRequestModel model)
        {
            OrderDetailDto orderDetail = _mapper.Map<OrderDetailDto>(model);
            await _orderDetailManager.UpdateAsync(orderDetail);
            return Ok("Veri güncelleme basarılıdır");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PacifyOrderDetail(int id)
        {
            string mesaj = await _orderDetailManager.SoftDeleteAsync(id);
            return Ok(mesaj);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteOrderDetail(int id)
        {
            string mesaj = await _orderDetailManager.HardDeleteAsync(id);
            return Ok(mesaj);
        }
    }
}

