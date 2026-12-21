import { HttpClient } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-inventory.component',
  styleUrl: './inventory.component.css',
  templateUrl: './inventory.component.html',
})
export class InventoryComponent {
  httpClient = inject(HttpClient);

  inventoryData = {
    productId: '',
    productName: '',
    QtyAvailable: 0,
    reorderPoint: 0,
  };

  onSubmit(): void {
    let apiUrl = 'https://localhost:7108/api/Inventory';
    // let httpOptions = {
    //   headers: new HttpHeaders({
    //     Authorization: 'my-auth-token',
    //     'Content-Type': 'application/json',
    //   }),
    // };
    this.httpClient.post(apiUrl, this.inventoryData).subscribe({
      next: (v) => console.log(v),
      error: (e) => console.log(e),
      complete: () => {
        alert('form submitted successfully : ' + JSON.stringify(this.inventoryData));
      },
    });
  }
}
