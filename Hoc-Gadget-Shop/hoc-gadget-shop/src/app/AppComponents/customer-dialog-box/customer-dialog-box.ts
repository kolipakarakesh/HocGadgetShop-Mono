import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, inject, Input } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';

@Component({
  imports: [FormsModule, CommonModule],
  selector: 'app-customer-dialog-box',
  styleUrl: './customer-dialog-box.css',
  templateUrl: './customer-dialog-box.html',
})
export class CustomerDialogBox {
  @Input() customer: any;
  btnTxt: string = 'Add';
  disableCusIdInput = false;

  httpClient = inject(HttpClient);
  modal = inject(NgbActiveModal);
  apiUrl = 'https://localhost:7108/api/Customer';
  customerDetails = {
    CustomerId: 0,
    FirstName: '',
    LastName: '',
    PhoneNumber: '',
    RegistrationDate: '',
    Email: '',
  };
  ngOnInit() {
    if (this.customer != null) {
      this.customerDetails = this.customer;
      this.btnTxt = 'Update';
      this.disableCusIdInput = true;
    }
  }

  onSubmit() {
    if (this.disableCusIdInput == true) {
      this.httpClient.put(this.apiUrl, this.customerDetails).subscribe({
        next: (v: any) => {
          console.log('PUT Success', v);
        },
        error: (e: any) => {
          console.error(e);
        },
        complete: () => {
          alert('CustomerData Successfully Updated ' + JSON.stringify(this.customerDetails));
          this.modal.close({ event: 'closed' });
        },
      });
    } else {
      this.httpClient.post(this.apiUrl, this.customerDetails).subscribe({
        next: (v: any) => {
          console.log('POST Success', v);
        },
        error: (e: any) => {
          console.error(e);
        },
        complete: () => {
          alert('CustomerData Successfully Submitted ' + JSON.stringify(this.customerDetails));
          this.modal.close({ event: 'closed' });
        },
      });
    }
  }
}
