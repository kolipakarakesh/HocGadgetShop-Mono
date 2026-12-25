import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap/modal';
import { CustomerDialogBox } from '../customer-dialog-box/customer-dialog-box';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';

@Component({
  imports: [CommonModule],
  selector: 'app-customer.component',
  styleUrl: './customer.component.css',
  templateUrl: './customer.component.html',
})
export class CustomerComponent implements OnInit {
  private modalService = inject(NgbModal);
  httpClient = inject(HttpClient);
  apiUrl = 'https://localhost:7108/api/Customer';
  cdr = inject(ChangeDetectorRef);

  // Modal state
  showDeleteModal = false;
  selectedCustomer: any = null;
  isDeleting = false;

  openCustDialog() {
    (document.activeElement as HTMLElement)?.blur(); //some warning removed purpose i used these line
    this.modalService.open(CustomerDialogBox).result.then((data) => {
      if (data.event === 'closed') {
        this.getCustomerData();
      }
    });
  }
  customer_Details: any;

  ngOnInit() {
    this.getCustomerData();
  }

  getCustomerData(): void {
    this.httpClient.get(this.apiUrl, this.customer_Details).subscribe((result) => {
      this.customer_Details = result;
      this.cdr.detectChanges();
      console.log(result);
    });
  }

  // Open confirmation modal
  openDeleteConfirm(customer: any): void {
    this.selectedCustomer = customer;
    this.showDeleteModal = true;
  }

  // Cancel button
  cancelDelete(): void {
    if (this.isDeleting) return; // do not allow close while API running
    this.showDeleteModal = false;
    this.selectedCustomer = null;
  }

  // Confirm delete
  confirmDelete(): void {
    if (!this.selectedCustomer || this.isDeleting) return;

    const customerId = this.selectedCustomer.customerId;
    this.isDeleting = true;

    // Backend expects queryhttps://localhost:7108/api/Customer?CustomerId=1002

    const deleteUrl = `${this.apiUrl}?customerId=${customerId}`;

    this.httpClient.delete(deleteUrl).subscribe({
      next: () => {
        console.log('DELETE success:', customerId);
        this.isDeleting = false;
        this.showDeleteModal = false;
        this.selectedCustomer = null;
        this.getCustomerData(); // refresh table
      },
      error: (e) => {
        console.error('DELETE error:', e);
        this.isDeleting = false;
        alert('Unable to delete record. Please try again.');
      },
    });
  }
  openEditDialogBox(customer: any) {
    const modalRef = this.modalService.open(CustomerDialogBox);
    modalRef.componentInstance.customer = {
      CustomerId: customer.customerId,
      FirstName: customer.firstName,
      LastName: customer.lastName,
      PhoneNumber: customer.phoneNumber,
      RegistratinDate: customer.registrationDate,
      Email: customer.email,
    };
    modalRef.result.then((data) => {
      if (data.event == 'closed') {
        this.getCustomerData();
      }
    });
  }
}
