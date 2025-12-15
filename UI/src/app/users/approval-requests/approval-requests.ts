import { Component } from '@angular/core';
import { SharedModule } from '../../shared/shared-module';
import { AccountStatus, User } from '../../models/models';
import { Api } from '../../shared/services/api';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'approval-requests',
  imports: [SharedModule],
  templateUrl: './approval-requests.html',
  styleUrl: './approval-requests.scss',
})
export class ApprovalRequests {
  columns: string[] = ['userId', 'userName', 'email', 'userType', 'createdOn', 'approve'];
  users: User[] = [];

  constructor(private api: Api, private snackBar: MatSnackBar) {
    api.getUsers().subscribe({
      next: (res: User[]) => {
        console.log(res);
        this.users = res.filter(
          (r) => r.accountStatus == AccountStatus.UNAPPROVED
        );
      },
    });
  }

  approve(user: User){
    this.api.approveRequest(user.id).subscribe({
      next: (res) => {
        if (res === 'approved') {
          this.snackBar.open(`Approved for ${user.id}`, 'OK');
        } else this.snackBar.open(`Not Approved`, 'OK');
      },
    });
  }

}
