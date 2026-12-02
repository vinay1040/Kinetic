export interface OrderItem {
  productId: string;
  productTitle: string;
  thumbnail: string;
  unitPrice: number;
  quantity: number;
  lineTotal: number;
}

export interface ShippingAddress {
  fullName: string;
  phone: string;
  addressLine1: string;
  addressLine2: string;
  city: string;
  state: string;
  postalCode: string;
  country: string;
}
export interface Order {
  id: string;
  userId: string;
  items: OrderItem[];
  shippingAddress: ShippingAddress;
  subtotal: number;
  shippingCost: number;
  total: number;
  status: number;
  createdAt: string;
  updatedAt: string;
}

export interface CreateOrderRequest {
  shippingAddressId: string;
}

export interface CreateOrderResponse {
  message: string;
  order: Order;
}

export interface UpdateOrderStatusResponse {
  message: string;
  order: Order;
}
export type OrderStatus = 0 | 1 | 2 | 3 | 4 | 5;

export const OrderStatus = {
  Pending: 0,
  Confirmed: 1,
  Processing: 2,
  Shipped: 3,
  Delivered: 4,
  Cancelled: 5,
} as const;