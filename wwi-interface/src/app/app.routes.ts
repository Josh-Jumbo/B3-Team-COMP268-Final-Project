import { Routes } from '@angular/router';
import { Home } from './home/home';
import { Customers } from './customers/customers';
import { Orders } from './orders/orders';

export const routes: Routes = [
  { path: '', component: Home },
  {path: 'customers', component: Customers},
  // User Story 3: browse all orders of a searched customer, 5 per page
  {path: 'orders', component: Orders},
];