import { Component, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CurrencyPipe } from '@angular/common';
import { OrderService } from '../services/order-service';
import { RouterLink } from '@angular/router';

// One editable line on the New order page.
// stockItemId is kept so the API knows which product to save.
interface DraftLine {
  stockItemId: number;
  description: string;
  unitPrice: number;
  quantity: number;
}

// User Story 1,  a separate page.


@Component({
  selector: 'app-reorder',
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './reorder.html',
  styleUrl: './reorder.css',
})
export class Reorder implements OnInit {
  sourceOrderId = signal(0);
  lines = signal<DraftLine[]>([]);
  loading = signal(true);
  saving = signal(false);
  error = signal('');
  // Set only after Confirm succeeds. The page then shows the saved order number.
  savedOrderId = signal<number | null>(null);

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private orderService: OrderService
  ) {}
// The order number comes from the address
  ngOnInit() {
    const id = Number(this.route.snapshot.paramMap.get('orderId'));
    this.sourceOrderId.set(id);
// Copy the previous order's items and quantities into the form.
    this.orderService.getById(id).subscribe({
      next: (order) => {
        this.lines.set(order.orderLines.map(line => ({
          stockItemId: line.stockItemId,
          description: line.description,
          unitPrice: line.unitPrice ?? 0,
          quantity: line.quantity
        })));
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load that order.');
        this.loading.set(false);
      }
    });
  }

   //  the customer can change a quantity.
  updateQuantity(stockItemId: number, value: string) {
    const quantity = Number(value);
    this.lines.update(lines =>
      lines.map(line => line.stockItemId === stockItemId
        ? { ...line, quantity: Number.isFinite(quantity) ? quantity : 0 }
        : line)
    );
  }

   //Remove takes that item off this new order only.
  removeLine(stockItemId: number) {
    this.lines.update(lines => lines.filter(line => line.stockItemId !== stockItemId));
  }

  cancel() {
    this.router.navigate(['/orders']);
  }

  confirm() {
    if (this.saving() || this.savedOrderId()) return;

    if (this.lines().length === 0) {
      this.error.set('At least one item is required.');
      return;
    }

    if (this.lines().some(line => line.quantity < 1)) {
      this.error.set('Every quantity must be at least 1.');
      return;
    }

    this.error.set('');
    this.saving.set(true);
    this.orderService.reorder({
      sourceOrderId: this.sourceOrderId(),
      lines: this.lines().map(line => ({
        stockItemId: line.stockItemId,
        quantity: line.quantity
      }))
    }).subscribe({
      next: (created) => {
        this.savedOrderId.set(created.orderId);
        this.saving.set(false);
      },
      error: () => {
        this.saving.set(false);
        this.error.set('Could not save the order. Is the API running?');
      }
    });
  }
}