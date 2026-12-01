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

reorderSource = signal<Order | null>(null);
reorderPo = signal('');
reorderLines = signal<ReorderDraftLine[]>([]);

confirmOpen = signal(false);
saving = signal(false);
successMessage = signal('');
formError = signal('');

reorderTotal = computed(() =>
  this.reorderLines().reduce((sum, line) => sum + line.unitPrice * line.quantity, 0)
);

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


updateQuantity(stockItemId: number, value: string) {
  const quantity = Number(value);
  this.reorderLines.update(lines =>
    lines.map(line => line.stockItemId === stockItemId
      ? { ...line, quantity: Number.isFinite(quantity) ? quantity : 0 }
      : line)
  );
}

removeLine(stockItemId: number) {
  this.reorderLines.update(lines => lines.filter(line => line.stockItemId !== stockItemId));
}

startReorder(order: Order) {
  this.successMessage.set('');
  this.formError.set('');
  this.confirmOpen.set(false);
  this.reorderSource.set(order);
  this.reorderPo.set('');
  this.reorderLines.set(order.orderLines.map(line => ({
    stockItemId: line.stockItemId,
    description: line.description,
    unitPrice: line.unitPrice ?? 0,
    quantity: line.quantity
  })));
}

cancelReorder() {
  this.reorderSource.set(null);
  this.reorderLines.set([]);
  this.reorderPo.set('');
  this.confirmOpen.set(false);
  this.formError.set('');
}

reviewReorder() {
  if (this.reorderLines().length === 0) {
    this.formError.set('At least one line is required.');
    return;
  }
  if (this.reorderLines().some(line => line.quantity < 1)) {
    this.formError.set('Every quantity must be at least 1.');
    return;
  }
  this.formError.set('');
  this.confirmOpen.set(true);
}

saveReorder() {
  const source = this.reorderSource();
  if (!source || this.saving()) return;

  const po = this.reorderPo().trim();
  this.saving.set(true);
  this.orderService.reorder({
    sourceOrderId: source.orderId,
    customerPurchaseOrderNumber: po || undefined,
    lines: this.reorderLines().map(line => ({
      stockItemId: line.stockItemId,
      quantity: line.quantity
    }))
  }).subscribe({
    next: (created) => {
      this.successMessage.set(`Order #${created.orderId} was created.`);
      this.saving.set(false);
      this.cancelReorder();
      this.loadPage(1);
    },
    error: () => {
      this.saving.set(false);
      this.formError.set('Could not save the reorder. Is the API running?');
    }
  });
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
interface ReorderDraftLine {
  stockItemId: number;
  description: string;
  unitPrice: number;
  quantity: number;
}