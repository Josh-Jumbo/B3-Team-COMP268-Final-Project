import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Order } from '../models/order';
import { PagedResult } from '../models/paged-result';
import { ReorderRequest } from '../models/reorder-request';

@Injectable({
  providedIn: 'root'
})
export class OrderService {
  private apiUrl = 'http://localhost:5160/api/orders';
  constructor(private http: HttpClient) {}

  //get orders by customer ID by calling the HTTP get method of the API with a query parameter
  //The query parameter is optional, so if no customerId is provided, all orders will be returned
  getByCustomer(customerId: number): Observable<Order[]> {
    return this.http.get<Order[]>(`${this.apiUrl}`, {
      params: { customerId: customerId.toString() }
    });
  }

  getById(orderId: number): Observable<Order> {
  return this.http.get<Order>(`${this.apiUrl}/${orderId}`);
}

  // User Story 3: one page of a customer's orders (newest first)
  getPagedByCustomer(customerId: number, page: number, pageSize = 5): Observable<PagedResult<Order>> {
    return this.http.get<PagedResult<Order>>(`${this.apiUrl}/customer/${customerId}`, {
      params: { page: page.toString(), pageSize: pageSize.toString() }
    });

    }
    // User Story 1: save a new order copied from a previous order.
reorder(request: ReorderRequest): Observable<Order> {
  return this.http.post<Order>(`${this.apiUrl}/reorder`, request);
}

    
}