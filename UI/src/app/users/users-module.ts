import { NgModule } from '@angular/core';
import { UserOrders } from './user-orders/user-orders';
import { SharedModule } from '../shared/shared-module';
import { ApprovalRequests } from './approval-requests/approval-requests';
import { AllOrders } from './all-orders/all-orders';



@NgModule({
  declarations: [UserOrders, AllOrders],
  imports: [SharedModule],
})
export class UsersModule { }
