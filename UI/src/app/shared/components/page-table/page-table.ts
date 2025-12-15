import { Component, EventEmitter, Input, Output } from '@angular/core';
import { AccountStatus, Order, User, UserType } from '../../../models/models';
import { Api } from '../../services/api';

@Component({
  selector: 'page-table',
  standalone: false,
  templateUrl: './page-table.html',
  styleUrl: './page-table.scss',
})
export class PageTable {
  @Input()
  columns: string[] = ['userId', 'userName'];

  @Input()
  dataSource: any[] = [];

  @Output()
  approve = new EventEmitter<User>();

  getFineToPay(order: Order) {
    return this.api.getFine(order);
  }

  constructor(private api: Api) {}

}
