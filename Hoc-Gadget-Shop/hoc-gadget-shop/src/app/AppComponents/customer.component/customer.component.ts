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

  showDeleteModal = false;
  selectedCustomer: any = null;
  isDeleting = false;
  customer_Details: any;

  ngOnInit() {
    this.getCustomerData();
  }

  openCustDialog() {
    (document.activeElement as HTMLElement)?.blur(); // fix aria-hidden warning
    const modalRef = this.modalService.open(CustomerDialogBox);
    modalRef.closed.subscribe(() => {
      this.getCustomerData();
    });
  }

  getCustomerData(): void {
    this.httpClient.get<any[]>(this.apiUrl).subscribe({
      next: (result) => {
        this.customer_Details = result;
        this.cdr.detectChanges();
        console.log(result);
      },
      error: (err) => {
        console.error('GET error:', err);
      },
    });
  }

  openDeleteConfirm(customer: any): void {
    this.selectedCustomer = customer;
    this.showDeleteModal = true;
  }

  cancelDelete(): void {
    if (this.isDeleting) return;
    this.showDeleteModal = false;
    this.selectedCustomer = null;
  }

  confirmDelete(): void {
    if (!this.selectedCustomer || this.isDeleting) return;

    const customerId = this.selectedCustomer.customerId;
    this.isDeleting = true;

    const deleteUrl = `${this.apiUrl}?customerId=${customerId}`;

    this.httpClient.delete(deleteUrl).subscribe({
      next: () => {
        console.log('DELETE success:', customerId);
        this.isDeleting = false;
        this.showDeleteModal = false;
        this.selectedCustomer = null;
        this.getCustomerData();
      },
      error: (e) => {
        console.error('DELETE error:', e);
        this.isDeleting = false;
        alert('Unable to delete record. Please try again.');
      },
    });
  }

  openEditDialogBox(customer: any) {
    (document.activeElement as HTMLElement)?.blur(); // fix aria-hidden warning
    const modalRef = this.modalService.open(CustomerDialogBox);
    modalRef.componentInstance.customer = {
      CustomerId: customer.customerId,
      FirstName: customer.firstName,
      LastName: customer.lastName,
      PhoneNumber: customer.phoneNumber,
      RegistratinDate: customer.registrationDate,
      Email: customer.email,
    };
    modalRef.closed.subscribe(() => {
      this.getCustomerData();
    });
  }
}
//commited
