// Body sent to POST /api/Orders/reorder.
export interface ReorderRequest {
  sourceOrderId: number;
  customerPurchaseOrderNumber?: string;
  lines: ReorderLine[];
}

export interface ReorderLine {
  stockItemId: number;
  quantity: number;
}
