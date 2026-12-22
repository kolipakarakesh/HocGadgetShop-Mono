import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule, CommonModule],
  selector: 'app-inventory.component',
  styleUrl: './inventory.component.css',
  templateUrl: './inventory.component.html',
})
export class InventoryComponent implements OnInit {
  httpClient = inject(HttpClient);
  cdr = inject(ChangeDetectorRef);

  inventoryData = {
    productId: '',
    productName: '',
    qtyAvailable: 0,
    reorderPoint: 0,
  };

  disableProductId = false;

  inventoryDetails: any[] = [];

  apiUrl = 'https://localhost:7108/api/Inventory';

  // Modal state
  showDeleteModal = false;
  selectedInventory: any = null;
  isDeleting = false;

  ngOnInit() {
    this.getInventoryDetails();
  }

  getInventoryDetails(): void {
    this.httpClient.get<any[]>(this.apiUrl).subscribe({
      next: (data) => {
        this.inventoryDetails = data;
        this.cdr.detectChanges();
        console.log(this.inventoryDetails);
        console.log('total records: ' + data.length);
      },
      error: (e) => console.error('GET error:', e),
    });
    this.inventoryData = {
      productId: '',
      productName: '',
      qtyAvailable: 0,
      reorderPoint: 0,
    };
    this.disableProductId = false;
  }

  onSubmit(): void {
    // let httpOptions = {
    //   headers: new HttpHeaders({
    //     Authorization: 'my-auth-token',
    //     'Content-Type': 'application/json',
    //   }),
    // };

    if (this.disableProductId == true) {
      this.httpClient.put(this.apiUrl, this.inventoryData).subscribe({
        next: (v) => {
          console.log('PUT success', v);
        },
        error: (e) => {
          console.log('PUT error', e);
        },
        complete: () => {
          alert('Form updated successfully : ' + JSON.stringify(this.inventoryData));
          this.getInventoryDetails(); // refresh table
        },
      });
    } else {
      this.httpClient.post(this.apiUrl, this.inventoryData).subscribe({
        next: (v) => {
          console.log('POST success', v);
        },
        error: (e) => {
          console.log('POST error', e);
        },
        complete: () => {
          alert('Form submitted successfully : ' + JSON.stringify(this.inventoryData));
          this.getInventoryDetails(); // refresh table
        },
      });
    }
  }

  // Open confirmation modal
  openDeleteConfirm(inventory: any): void {
    this.selectedInventory = inventory;
    this.showDeleteModal = true;
  }

  // Cancel button
  cancelDelete(): void {
    if (this.isDeleting) return; // do not allow close while API running
    this.showDeleteModal = false;
    this.selectedInventory = null;
  }

  // Confirm delete
  confirmDelete(): void {
    if (!this.selectedInventory || this.isDeleting) return;

    const productId = this.selectedInventory.productId;
    this.isDeleting = true;

    // Backend expects query param: ?productId=1002
    const deleteUrl = `${this.apiUrl}?productId=${productId}`;

    this.httpClient.delete(deleteUrl).subscribe({
      next: () => {
        console.log('DELETE success:', productId);
        this.isDeleting = false;
        this.showDeleteModal = false;
        this.selectedInventory = null;
        this.getInventoryDetails(); // refresh table
      },
      error: (e) => {
        console.error('DELETE error:', e);
        this.isDeleting = false;
        alert('Unable to delete record. Please try again.');
      },
    });
  }
  populateFormForEdit(inventory: any) {
    this.inventoryData.productId = inventory.productId;
    this.inventoryData.productName = inventory.productName;
    this.inventoryData.qtyAvailable = inventory.qtyAvailable;
    this.inventoryData.reorderPoint = inventory.reorderPoint;
    this.disableProductId = true;
  }
}
