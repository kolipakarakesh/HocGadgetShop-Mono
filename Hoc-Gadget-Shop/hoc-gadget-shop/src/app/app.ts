import { Component, signal } from '@angular/core';
import { RouterOutlet, RouterModule } from '@angular/router';
//import { InventoryComponent } from './AppComponents/inventory.component/inventory.component';
//import { CustomerComponent } from './AppComponents/customer.component/customer.component';

@Component({
  imports: [RouterOutlet, RouterModule],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('hoc-gadget-shop');
}
