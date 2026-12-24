import { Component, inject } from '@angular/core';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap/modal';
import { CustomerDialogBox } from '../customer-dialog-box/customer-dialog-box';

@Component({
  imports: [],
  selector: 'app-customer.component',
  styleUrl: './customer.component.css',
  templateUrl: './customer.component.html',
})
export class CustomerComponent {
  private modalService = inject(NgbModal);

  openCustDialog() {
    this.modalService.open(CustomerDialogBox);
  }
}
