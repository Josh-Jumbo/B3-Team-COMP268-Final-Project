import { Component, OnInit, computed, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { CustomerService } from '../services/customer-service';
import { OrderService } from '../services/order-service';
import { Customer } from '../customers/customers';
import { Order } from '../models/order';

// User Story 3 - Orders portal:
//  1. search for a customer (name or ID)
//  2. show ONLY that customer's orders, 5 per page
//  3. Previous / Next buttons browse all of the customer's orders
@Component({
  selector: 'app-orders',
  imports: [DatePipe, CurrencyPipe],
  templateUrl: './orders.html',
  styleUrl: './orders.css',
})
export class Orders implements OnInit {
  readonly pageSize = 5;

  customers = signal<Customer[]>([]);
  searchTerm = signal('');
  selectedCustomer = signal<Customer | null>(null);

  orders = signal<Order[]>([]);
  page = signal(1);
  totalPages = signal(0);
  totalCount = signal(0);
  loading = signal(false);
  error = signal('');

  // customers matching the search box (first 10 shown)
  matches = computed(() => {
    const term = this.searchTerm().trim().toLowerCase();
    if (!term) return [];
    return this.customers()
      .filter(c => c.customerName?.toLowerCase().includes(term) || c.customerId.toString() === term)
      .slice(0, 10);
  });

  hasPrevious = computed(() => this.page() > 1);
  hasNext = computed(() => this.page() < this.totalPages());

  constructor(private customerService: CustomerService, private orderService: OrderService) {}

  // load all customers once so the search box can filter them
  ngOnInit() {
    this.customerService.getAll().subscribe({
      next: (data) => this.customers.set(data),
      error: () => this.error.set('Could not load customers. Is the API running?')
    });
  }

  // customer chosen from the matches: load page 1 of their orders
  selectCustomer(customer: Customer) {
    this.selectedCustomer.set(customer);
    this.searchTerm.set('');
    this.loadPage(1);
  }

  next() { if (this.hasNext()) this.loadPage(this.page() + 1); }
  previous() { if (this.hasPrevious()) this.loadPage(this.page() - 1); }

  calculateOrderTotal(order: Order): number {
    return order.orderLines?.reduce((sum, l) => sum + (l.unitPrice ?? 0) * l.quantity, 0) ?? 0;
  }

  private loadPage(page: number) {
    const customer = this.selectedCustomer();
    if (!customer) return;

    this.loading.set(true);
    this.error.set('');
    this.orderService.getPagedByCustomer(customer.customerId, page, this.pageSize).subscribe({
      next: (result) => {
        this.orders.set(result.items);
        this.page.set(result.page);
        this.totalPages.set(result.totalPages);
        this.totalCount.set(result.totalCount);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load orders.');
        this.loading.set(false);
      }
    });
  }
}