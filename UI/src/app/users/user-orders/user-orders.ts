import { Component } from '@angular/core';
import { Order } from '../../models/models';
import { Api } from '../../shared/services/api';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'user-orders',
  standalone: false,
  templateUrl: './user-orders.html',
  styleUrl: './user-orders.scss',
})
export class UserOrders {
  columnsForPendingReturns: string[] = [
    'orderId',
    'assetId',
    'assetName',
    'orderDate',
    'fineToPay',
  ];

  columnsForCompletedReturns: string[] = [
    "orderId",
    "assetId",
    "assetName",
    "orderDate",
    "returnDate",
    "finePaid",
  ];

  pendingReturns: Order[] = [];
  completedReturns: Order[] = [];


  constructor(private api: Api, private snackBar: MatSnackBar) {
    let userId = this.api.getUserInfo()!.id;
    api.getOrdersOfUser(userId).subscribe({
      next: (res: Order[]) => {
        this.pendingReturns = res.filter((o) => !o.returned);
        this.completedReturns = res.filter((o) => o.returned);
      },
    });
  }

  getFineToPay(order: Order) {
    return this.api.getFine(order);

  }

}
