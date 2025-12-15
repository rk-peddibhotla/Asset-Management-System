import { Component } from '@angular/core';
import { Order } from '../../models/models';
import { SharedModule } from '../../shared/shared-module';
import { Api } from '../../shared/services/api';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'all-orders',
  standalone: false,
  templateUrl: './all-orders.html',
  styleUrl: './all-orders.scss',
})
export class AllOrders {
  columnsForPendingReturns: string[] = [
    'orderId',
    'userIdForOrder',
    'userNameForOrder',
    'assetId',
    'orderDate',
    'fineToPay',
  ];

  columnsForCompletedReturns: string[] = [
    'orderId',
    'userId',
    'userNameForOrder',
    'assetId',
    'orderDate',
    'returnDate',
    'finePaid',
  ];

  showProgressBar: boolean = false;
  ordersWithPendingReturns: Order[] = [];
  ordersWithCompletedReturns: Order[] = [];

  constructor(private api: Api, private snackBar: MatSnackBar) {
    api.getOrders().subscribe({
      next: (res: Order[]) => {
        this.ordersWithPendingReturns = res.filter(o => !o.returned);
        this.ordersWithCompletedReturns = res.filter(o => o.returned);
      },
      error: (err) => {
        this.snackBar.open('No Orders Found', 'OK');
      },
    });
  }


  sendEmail() {
    this.showProgressBar = true;
    this.api.sendEmail().subscribe({
      next: (res) => {
        setTimeout(() => {
          if (res === 'sent') {
            this.snackBar.open('Emails have been sent to the students!', 'OK');
          } else {
            this.snackBar.open('Emails have not been sent!', 'OK');
          }
          this.showProgressBar = false;
        });
      },
      error: () => {
        setTimeout(() => {
          this.snackBar.open('Something went wrong!', 'OK');
          this.showProgressBar = false;
        });
      }
    });
  }

  blockUsers() {}

}
 