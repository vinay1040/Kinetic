using System.ComponentModel.DataAnnotations;
using backend.Models.Orders;

namespace backend.DTOs.Orders;

public class OrderStatusRequest
{
    [Required]
    [EnumDataType(typeof(OrderStatus))]
    public OrderStatus? Status { get; set; }
}