import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-inventory.component',
  styleUrl: './inventory.component.css',
  templateUrl: './inventory.component.html',
})
export class InventoryComponent {
  inventoryData = {
    productId: '',
    productName: '',
    availableQty: 0,
    reorderPoint: 0,
  };

  onSubmit(): void {
    alert('form submitted successfully : ' + JSON.stringify(this.inventoryData));
  }
}
