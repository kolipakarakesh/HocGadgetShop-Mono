import { Routes } from '@angular/router';
import { InventoryComponent } from './AppComponents/inventory.component/inventory.component';
import { CustomerComponent } from './AppComponents/customer.component/customer.component';

export const routes: Routes = [
  { path: 'inventory', component: InventoryComponent },

  { path: 'customer', component: CustomerComponent },
];
