export interface OrderLine {
  orderLineId: number;
  orderId: number;
  stockItemId: number;
  description: string;
  quantity: number;
  unitPrice?: number;
}